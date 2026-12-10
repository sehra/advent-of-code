using System.CommandLine;
using System.Reflection;
using BenchmarkDotNet.Running;
using TextCopy;

namespace AdventOfCode;

public static class Program
{
	public static int Main(string[] args)
	{
		var command = new RootCommand()
		{
			new Option<int>("--year", "-y") { Description = "Year to run", DefaultValueFactory = _ => DateTime.Now.Year },
			new Option<int>("--day", "-d") { Description = "Day to run", DefaultValueFactory = _ => DateTime.Now.Day },
			new Option<FileInfo>("--file", "-f") { Description = "Input file" }.AcceptExistingOnly(),
			new Option<bool>("--stdin") { Description = "Read input from standard input" },
			new Option<bool>("--bench") { Description = "Run benchmark (use Release configuration)" },
		};
		command.SetAction(result =>
		{
			Handler(result.InvocationConfiguration.Output,
				result.GetValue<int>("--year"), result.GetValue<int>("--day"),
				result.GetValue<bool>("--stdin"), result.GetValue<FileInfo>("--file"),
				result.GetValue<bool>("--bench"));

			return 0;
		});

		return command.Parse(args).Invoke();
	}

	private static void Handler(TextWriter console, int year, int day, bool stdin, FileInfo file, bool bench)
	{
		console.WriteLine($"Advent of Code: Year {year}, Day {day}");

		if (!bench)
		{
			var type = Type.GetType($"AdventOfCode.Year{year}.Day{day}");

			if (type is null)
			{
				console.WriteLine("Missing puzzle class.");
				return;
			}


			var trim = !Attribute.IsDefined(type, typeof(SkipInputTrimAttribute));
			var input = stdin
				? MaybeTrim(Console.In.ReadToEnd(), trim)
				: file is not null
					? MaybeTrim(File.ReadAllText(file.FullName), trim)
					: GetEmbeddedInput(year, day, trim);

			if (input is null)
			{
				console.WriteLine("Missing puzzle input.");
				return;
			}

			foreach (var method in type.GetMethods().Where(m => m.Name.StartsWith("Part")).OrderBy(m => m.Name))
			{
				Execute(console, method, input);
			}
		}
		else
		{
			var type = Type.GetType($"AdventOfCode.Bench.Year{year}.Day{day}");

			if (type is null)
			{
				console.WriteLine("Missing benchmark class.");
				return;
			}

			BenchmarkRunner.Run(type);
		}
	}

	private static void Execute(TextWriter console, MethodInfo method, string input)
	{
		console.WriteLine($"-- {method.Name.Insert(4, " ")} --");

		var type = method.DeclaringType;
		var instance = Activator.CreateInstance(type, GetConstructorArgs(type, input));
		var parameters = method.GetParameters().Select(p => p.RawDefaultValue).ToArray();

		try
		{
			var stopwatch = Stopwatch.StartNew();
			var result = method.Invoke(instance, parameters);

			if (method.ReturnType.IsGenericType && method.ReturnType.GetGenericTypeDefinition() == typeof(Task<>))
			{
				result = result.GetType().GetMethod("GetAwaiter").Invoke(result, []);
				result = result.GetType().GetMethod("GetResult").Invoke(result, []);
			}

			var output = result.ToString();
			ClipboardService.SetText(output);

			console.WriteLine(stopwatch.Elapsed.ToString());
			console.WriteLine(output);
		}
		catch (TargetInvocationException ex) when (ex.InnerException is NotImplementedException)
		{
			console.WriteLine(ex.InnerException.Message);
		}
	}

	public static object[] GetConstructorArgs(Type type, string input)
	{
		object[] args = [input];

		if (type.GetConstructor([typeof(string[])]) is not null)
		{
			args = [input.ToLines()];
		}
		else if (type.GetConstructor([typeof(int[])]) is not null)
		{
			args = [input.ToLines().ToInt32()];
		}
		else if (type.GetConstructor([typeof(long[])]) is not null)
		{
			args = [input.ToLines().ToInt64()];
		}

		return args;
	}

	public static string GetEmbeddedInput(int year, int day, bool trim = true)
	{
		using var stream = Assembly.GetExecutingAssembly()
			.GetManifestResourceStream($"AdventOfCode.Year{year}.Inputs.Day{day}.txt");

		if (stream is null)
		{
			return null;
		}

		using var reader = new StreamReader(stream);

		return MaybeTrim(reader.ReadToEnd(), trim);
	}

	private static string MaybeTrim(string value, bool trim) => trim ? value.Trim() : value;
}

[AttributeUsage(AttributeTargets.Class)]
public class SkipInputTrimAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Class)]
public class NameAttribute(string name) : Attribute
{
	public string Name { get; } = name;
}

using Microsoft.Z3;

namespace AdventOfCode.Year2026;

public partial class Day7(string[] input)
{
	public string Part1()
	{
		var clues = new Dictionary<string, Clue>();

		foreach (var clue in Parse())
		{
			clues.TryAdd(clue switch
			{
				Loc(var a, _, _) => a,
				Ref(var a, _, _, _) => a,
				Mid(var a, _, _) => a,
			}, clue);
		}

		Vec2<int> Resolve(string name) => clues[name] switch
		{
			Loc(_, var x, var y) => (x, y),
			Ref(_, var x, var y, var b) => Resolve(b) + (x, y),
			Mid(_, var b, var c) => (Resolve(b) + Resolve(c)) / 2,
		};

		var (x, y) = Resolve("SHOVEL");

		return $"{x},{y}";
	}

	public string Part2()
	{
		using var c = new Context();
		var s = c.MkSolver();

		foreach (var clue in Parse())
		{
			if (clue is Loc l)
			{
				var (ax, ay) = Pos(l.A);
				s.Assert(c.MkEq(ax, c.MkReal(l.X)));
				s.Assert(c.MkEq(ay, c.MkReal(l.Y)));
			}
			else if (clue is Ref r)
			{
				var (ax, ay) = Pos(r.A);
				var (bx, by) = Pos(r.B);
				s.Assert(c.MkEq(ax, bx + r.X));
				s.Assert(c.MkEq(ay, by + r.Y));
			}
			else if (clue is Mid m)
			{
				var (ax, ay) = Pos(m.A);
				var (bx, by) = Pos(m.B);
				var (cx, cy) = Pos(m.C);
				s.Assert(c.MkEq(ax, (bx + cx) / 2));
				s.Assert(c.MkEq(ay, (by + cy) / 2));
			}
		}

		if (s.Check() != Status.SATISFIABLE)
		{
			throw new Exception("unsat");
		}

		var model = s.Model;
		var (x, y) = Pos("X");

		return $"{model.Eval(x)},{model.Eval(y)}";

		(RealExpr, RealExpr) Pos(string name) =>
			(c.MkRealConst($"{name}_x"), c.MkRealConst($"{name}_y"));
	}

	private IEnumerable<Clue> Parse()
	{
		foreach (var line in input)
		{
			if (LocRegex.Match(line) is { Success: true } l)
			{
				var a = l.Groups["A"].Value;
				var x = l.Groups["X"].Value.ToInt32();
				var y = l.Groups["Y"].Value.ToInt32();

				yield return new Loc(a, x, y);
			}
			else if (RefRegex.Match(line) is { Success: true } r)
			{
				var a = r.Groups["A"].Value;
				var x = r.Groups["X"].Value.ToInt32();
				var y = r.Groups["Y"].Value.ToInt32();
				var b = r.Groups["B"].Value;

				yield return new Ref(a, x, y, b);
			}
			else if (MidRegex.Match(line) is { Success: true } m)
			{
				var a = m.Groups["A"].Value;
				var b = m.Groups["B"].Value;
				var c = m.Groups["C"].Value;

				yield return new Mid(a, b, c);
			}
		}
	}

	private readonly union Clue(Loc, Ref, Mid);
	private record Loc(string A, int X, int Y);
	private record Ref(string A, int X, int Y, string B);
	private record Mid(string A, string B, string C);

	[GeneratedRegex(@"^(?<A>\w+) is at (?<X>\d+),(?<Y>\d+)$")]
	private partial Regex LocRegex { get; }

	[GeneratedRegex(@"^(?<A>\w+) is (?<X>[+-]\d+),(?<Y>[+-]\d+) from (?<B>\w+)$")]
	private partial Regex RefRegex { get; }

	[GeneratedRegex(@"^(?<A>\w+) is between (?<B>\w+) and (?<C>\w+)$")]
	private partial Regex MidRegex { get; }
}

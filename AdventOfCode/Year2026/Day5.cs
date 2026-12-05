namespace AdventOfCode.Year2026;

public class Day5(string input)
{
	public int Part1()
	{
		var btns = Parse();
		var seen = new HashSet<int>();

		for (var left = 1; left <= 3; left++)
		{
			Press(left, 0);
		}

		void Press(int left, int value)
		{
			if (left is 0)
			{
				seen.Add(value);
			}
			else foreach (var btn in btns)
			{
				Press(left - 1, btn(value));
			}
		}

		return seen.Sum();
	}

	public int Part2()
	{
		var btns = Parse();
		var seen = new HashSet<int>();
		var work = new Queue<int>();
		work.Enqueue(0);

		while (work.TryDequeue(out var value))
		{
			foreach (var btn in btns)
			{
				var next = btn(value);

				if (next < 10_000 && seen.Add(next))
				{
					work.Enqueue(next);
				}
			}
		}

		return seen.Sum();
	}

	private Func<int, int>[] Parse() => [.. input
		.Split(['[', ' ', ']'], StringSplitOptions.RemoveEmptyEntries)
		.Select<string, Func<int, int>>(button => button switch
		{
			['*', char v] => n => n * Digit(v),
			['/', char v] => n => n / Digit(v),
			[char l, '-', '>', char r] => n => n.ToString().Replace(l, r).ToInt32(),
			['o', ..] => n => Convert.ToString(n, 8).ToInt32(),
			['b', ..] => n => n / 10,
			[char v] => n => n * 10 + Digit(v),
			_ => throw new Exception("button?"),
		})];

	private static int Digit(char c) => c - '0';
}

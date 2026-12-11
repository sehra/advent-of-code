namespace AdventOfCode.Year2026;

public partial class Day11(string[] input)
{
	public long Part1()
	{
		var acc = 2026L;

		foreach (var line in input)
		{
			var stmt = StmtRegex.Match(line);

			if (stmt.Groups["cond"].Success)
			{
				var cond = stmt.Groups["cond"].Value;
				var test = stmt.Groups["test"].ValueSpan.ToInt64();

				if (cond == "<" && acc >= test)
				{
					continue;
				}

				if (cond == ">" && acc <= test)
				{
					continue;
				}
			}

			if (stmt.Groups["add"].Success)
			{
				var add = stmt.Groups["add"].ValueSpan.ToInt64();
				acc = acc + add;
			}
			else
			{
				var sub = stmt.Groups["sub"].ValueSpan.ToInt64();
				acc = sub - acc;
			}
		}

		return acc;
	}

	public long Part2()
	{
		var curr = new List<(long Lo, long Hi)>() { (2026, 2026) };

		foreach (var line in input.Reverse())
		{
			var stmt = StmtRegex.Match(line);
			var next = new List<(long Lo, long Hi)>();

			var cond = stmt.Groups["cond"].Value;
			var test = cond.Length > 0
				? stmt.Groups["test"].ValueSpan.ToInt64()
				: 0;

			void Add(long lo, long hi)
			{
				if (lo <= hi)
				{
					next.Add((lo, hi));
				}
			}

			foreach (var (lo, hi) in curr)
			{
				long elo;
				long ehi;

				if (stmt.Groups["add"].Success)
				{
					var add = stmt.Groups["add"].ValueSpan.ToInt64();
					elo = lo - add;
					ehi = hi - add;
				}
				else
				{
					var sub = stmt.Groups["sub"].ValueSpan.ToInt64();
					elo = sub - hi;
					ehi = sub - lo;
				}

				if (cond == "<")
				{
					Add(elo, Math.Min(ehi, test - 1));
					Add(Math.Max(lo, test), hi);
				}
				else if (cond == ">")
				{
					Add(lo, Math.Min(hi, test));
					Add(Math.Max(elo, test + 1), ehi);
				}
				else
				{
					Add(elo, ehi);
				}
			}

			curr.Clear();
			next.Sort((a, b) => a.Lo.CompareTo(b.Lo));

			foreach (var (lo, hi) in next)
			{
				if (curr.Count == 0 || curr[^1].Hi < lo - 1)
				{
					curr.Add((lo, hi));
				}
				else
				{
					var (plo, phi) = curr[^1];
					curr[^1] = (plo, Math.Max(phi, hi));
				}
			}
		}

		var count = 0L;

		foreach (var (lo, hi) in curr)
		{
			count += hi - lo + 1;
		}

		return count;
	}

	[GeneratedRegex(@"^acc = (acc \+ (?<add>-?\d+)|(?<sub>-?\d+) - acc)( if acc (?<cond>[<>]) (?<test>-?\d+))?$")]
	private static partial Regex StmtRegex { get; }
}

namespace AdventOfCode.Year2026;

public class Day8(string[] input)
{
	public string Part1() => Solve(0);

	public string Part2() => Solve(100_000_000_000_000);

	private string Solve(long offset)
	{
		var (seed, start, length) = Parse();
		Span<char> password = stackalloc char[length];

		for (int i = 0; i < password.Length; i++)
		{
			password[i] = Get(start + offset - 1 + i);
		}

		return new(password);

		char Get(long index)
		{
			long len = seed.Length;

			while (index >= len)
			{
				long lo = 1;
				long hi = 1;

				while (len + Tri(hi) <= index)
				{
					hi *= 2;
				}

				while (lo < hi)
				{
					var mid = lo + (hi - lo) / 2;
					(lo, hi) = len + Tri(mid) > index
						? (lo, mid)
						: (mid + 1, hi);
				}

				var n = lo;
				var k = index - len - Tri(n - 1);

				index = 2 * n - 2 - k;
			}

			return seed[(int)index];

			static long Tri(long num) => num * (num + 1) / 2;
		}
	}

	private (string, int, int) Parse()
	{
		var seed = input[0][(input[0].IndexOf(':') + 2)..];
		var start = input[1].AsSpan(input[1].IndexOf(':') + 2).ToInt32();
		var length = input[2].AsSpan(input[2].IndexOf(':') + 2).ToInt32();

		return (seed, start, length);
	}
}

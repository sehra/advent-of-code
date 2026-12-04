namespace AdventOfCode.Year2026;

public class Day4(string[] input)
{
	public int Part1() => input.Sum(Solve);

	public int Part2() => Solve(String.Join("", input));

	private static int Solve(string code)
	{
		return Enumerable.Range(1, code.Length).First(Valid);

		bool Valid(int count)
		{
			for (var start = 0; start < count; start++)
			{
				var color = 0;

				for (var i = start; i < code.Length; i += count)
				{
					var curr = code[i];

					if (curr is '?')
					{
						continue;
					}

					if (color is 0)
					{
						color = curr;
					}
					else if (color != curr)
					{
						return false;
					}
				}
			}

			return true;
		}
	}
}

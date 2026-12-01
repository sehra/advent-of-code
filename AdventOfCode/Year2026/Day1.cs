namespace AdventOfCode.Year2026;

public class Day1(int[] input)
{
	public int Part1() => input
		.CountBy(x => x)
		.OrderByDescending(x => x.Value)
		.Take(3)
		.Multiply(x => x.Key);

	public int Part2() => input
		.CountBy(x => x)
		.OrderBy(x => x.Value)
		.Take(3)
		.Multiply(x => x.Key);
}

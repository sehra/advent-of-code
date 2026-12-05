namespace AdventOfCode.Year2026;

[TestClass]
public class Day5Tests
{
	private const string Input = "[9] [*9] [/2] [1->9] [oct] [bksp]";

	[TestMethod]
	[DataRow(4268, Input)]
	public void Part1(int expected, string input)
	{
		Assert.AreEqual(expected, new Day5(input).Part1());
	}

	[TestMethod]
	[DataRow(35332647, Input)]
	public void Part2(int expected, string input)
	{
		Assert.AreEqual(expected, new Day5(input).Part2());
	}
}

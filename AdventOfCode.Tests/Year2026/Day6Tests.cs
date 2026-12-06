namespace AdventOfCode.Year2026;

[TestClass]
public class Day6Tests
{
	private const string Input =
		"""
		7-8
		6-9,8
		1-4,6
		5-7,6,2
		9-2,4
		3-1
		8-3
		""";

	[TestMethod]
	[DataRow(6, Input)]
	public void Part1(int expected, string input)
	{
		Assert.AreEqual(expected, new Day6(input.ToLines()).Part1());
	}

	[TestMethod]
	[DataRow("12,22", Input)]
	public void Part2(string expected, string input)
	{
		Assert.AreEqual(expected, new Day6(input.ToLines()).Part2(true));
	}
}

namespace AdventOfCode.Year2026;

[TestClass]
public class Day1Tests
{
	private const string Input =
		"""
		57
		57
		55
		57
		76
		78
		57
		45
		43
		78
		43
		76
		43
		78
		57
		45
		57
		76
		43
		43
		76
		""";

	[TestMethod]
	[DataRow(186276, Input)]
	public void Part1(int expected, string input)
	{
		Assert.AreEqual(expected, new Day1(input.ToLines().ToInt32()).Part1());
	}

	[TestMethod]
	[DataRow(193050, Input)]
	public void Part2(int expected, string input)
	{
		Assert.AreEqual(expected, new Day1(input.ToLines().ToInt32()).Part2());
	}
}

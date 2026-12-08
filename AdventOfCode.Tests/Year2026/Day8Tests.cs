namespace AdventOfCode.Year2026;

[TestClass]
public class Day8Tests
{
	private const string Input =
		"""
		Seed: abcde
		Password start: 60
		Password length: 8
		""";

	[TestMethod]
	[DataRow("dceacbed", Input)]
	public void Part1(string expected, string input)
	{
		Assert.AreEqual(expected, new Day8(input.ToLines()).Part1());
	}

	[TestMethod]
	[DataRow("edebcaac", Input)]
	public void Part2(string expected, string input)
	{
		Assert.AreEqual(expected, new Day8(input.ToLines()).Part2());
	}
}

namespace AdventOfCode.Year2026;

[TestClass]
public class Day2Tests
{
	[TestMethod]
	[DataRow(16, "obbvb")]
	[DataRow(11, "roygbv")]
	[DataRow(30, "vbgyor")]
	[DataRow(35, "vvvvvv")]
	public void Part1(int expected, string input)
	{
		Assert.AreEqual(expected, new Day2(input).Part1());
	}

	[TestMethod]
	[DataRow(32, "rybryb")]
	[DataRow(33, "vrvbvg")]
	[DataRow(55, "groovyyoyo")]
	[DataRow(103, "roygbvroygbvroygbv")]
	public void Part2(int expected, string input)
	{
		Assert.AreEqual(expected, new Day2(input).Part2());
	}
}

namespace AdventOfCode.Year2026;

[TestClass]
public class Day9Tests
{
	private const string Input1 =
		"""
		...#..
		......
		F...F.
		L..7..
		......
		...#..
		""";
	private const string Input2 =
		"""
		..........
		.|.F..|...
		..|....-..
		...L.F-..J
		L...#...-.
		.....-...|
		..7#L..|..
		|.........
		..||..-.-.
		..........
		""";

	[TestMethod]
	[DataRow(290521, Input1)]
	[DataRow(1853455, Input2)]
	public void Part1(int expected, string input)
	{
		Assert.AreEqual(expected, new Day9(input.ToLines()).Part1());
	}

	[TestMethod]
	[DataRow(662985, Input1)]
	[DataRow(2663193, Input2)]
	public void Part2(int expected, string input)
	{
		Assert.AreEqual(expected, new Day9(input.ToLines()).Part2());
	}
}

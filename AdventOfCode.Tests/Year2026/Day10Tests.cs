namespace AdventOfCode.Year2026;

[TestClass]
public class Day10Tests
{
	private const string Input =
		"""
		###################
		#@#...#@....#@....#
		#.#.#.#.###.#.#####
		#...#.#.#.#.#.#...#
		#.#####.#.#.#.#.#.#
		#....S#...#S#...#S#
		###################

		#########################
		#@..#.#@....#@..#.#@....#
		#.###.#.#####.#.#.#####.#
		#.....#.#...#.#.#.#.#...#
		#####.#.#.###.###.#.#.###
		#....S#....S#....S#....S#
		#########################

		#########################
		#@..#...#@....#.#@......#
		#.#.#.#.#.#####.#.#.#####
		#.#...#.#.#.....#.#.....#
		#.#######.#.###.#.#####.#
		#...#...#.#...#.#.#...#.#
		#.#.#.###.###.#.#.###.#.#
		#.#....S#.....#S#...#..S#
		#########################
		""";

	[TestMethod]
	[DataRow(28 * 36 * 48, Input)]
	public void Part1(int expected, string input)
	{
		Assert.AreEqual(expected, new Day10(input).Part1());
	}

	[TestMethod]
	[DataRow(21 * 16 * 34, Input)]
	public void Part2(int expected, string input)
	{
		Assert.AreEqual(expected, new Day10(input).Part2());
	}
}

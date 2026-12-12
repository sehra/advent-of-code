namespace AdventOfCode.Year2026;

[TestClass]
public class Day12Tests
{
	private const string Input =
		"""
		Room "T":

		92tt9
		2929t
		TTt2T
		ttt29
		99t9t

		##.##
		##..#
		..#..
		#...#
		##.##


		Room "t":

		t9tt9
		9t2tt
		t9t9t
		tt22t
		9tt29

		##.##
		##..#
		..#..
		#..##
		##.##


		Room "9":

		92229
		ttt9t
		t2ttt
		t9t29
		9tt9t

		##.##
		###.#
		..#..
		#.###
		##.##


		Room "2":

		92299
		222t2
		222t2
		9t222
		29229

		##.##
		#..##
		..#..
		##..#
		##.##
		""";

	[TestMethod]
	[DataRow(40, Input, 0)]
	[DataRow(19472200, Input, 8)]
	public void Part1(int expected, string input, int depth)
	{
		Assert.AreEqual(expected, new Day12(input.ToLines()).Part1(depth));
	}
}

namespace AdventOfCode.Year2026;

public class Day2(string input)
{
	public int Part1()
	{
		const string ring = "roygbvroygbv";
		var curr = 'r';
		var dist = 0;

		foreach (var next in input)
		{
			var a = ring.IndexOf(curr);
			var b = ring.IndexOf(next, a + 1);
			dist += b - a;
			curr = next;
		}

		return dist;
	}

	public int Part2()
	{
		const string ring = "roygbvroygbv";
		var counts = input.CountBy(x => x).ToDictionary();
		var best = 0;

		foreach (var perm in ring.Where(counts.ContainsKey).Distinct().Permutations())
		{
			var curr = 'r';
			var dist = 0;

			foreach (var next in perm)
			{
				var a = ring.IndexOf(curr);
				var b = ring.IndexOf(next, a + 1);
				dist += b - a + (counts[next] - 1) * 6;
				curr = next;
			}

			best = Math.Max(best, dist);
		}

		return best;
	}
}

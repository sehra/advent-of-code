namespace AdventOfCode.Year2026;

using System.Collections.Frozen;
using Vec = Vec2<int>;

public class Day3(string[] input)
{
	public int Part1()
	{
		var (map, set) = Parse();
		var count = 0;

		for (int i = 0; i < map.Count; i++)
		{
			var tl = map[i];

			for (int j = i + 1; j < map.Count; j++)
			{
				var tr = map[j];

				if (tl.X < tr.X && tl.Y == tr.Y)
				{
					var d = new Vec(0, tr.X - tl.X);
					var bl = tl + d;
					var br = tr + d;

					if (set.Contains(bl) && set.Contains(br))
					{
						count++;
					}
				}
			}
		}

		return count;
	}

	public int Part2()
	{
		var (map, set) = Parse();
		var count = 0;

		for (int i = 0; i < map.Count; i++)
		{
			var tl = map[i];

			for (int j = i + 1; j < map.Count; j++)
			{
				var tr = map[j];

				if (tl.X < tr.X && tl.Y <= tr.Y)
				{
					var d = new Vec(tl.Y - tr.Y, tr.X - tl.X);
					var bl = tl + d;
					var br = tr + d;

					if (set.Contains(bl) && set.Contains(br))
					{
						count++;
					}
				}
			}
		}

		return count;
	}

	private (List<Vec>, FrozenSet<Vec>) Parse()
	{
		var map = new List<Vec>();

		for (int y = 0; y < input.Length; y++)
		{
			for (int x = 0; x < input[y].Length; x++)
			{
				if (input[y][x] is '#')
				{
					map.Add((x, y));
				}
			}
		}

		return (map, map.ToFrozenSet());
	}
}

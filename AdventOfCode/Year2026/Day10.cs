namespace AdventOfCode.Year2026;

using Vec = Vec2<int>;

public class Day10(string input)
{
	public long Part1()
	{
		return Parse().Multiply(map => Distances(map).Sum());

		static IEnumerable<long> Distances(Dictionary<Vec, char> map)
		{
			foreach (var (pos, _) in map.Where(kv => kv.Value is '@'))
			{
				var seen = new HashSet<Vec> { pos };
				var work = new PriorityQueue<Vec, int>();
				work.Enqueue(pos, 0);

				while (work.TryDequeue(out var curr, out var dist))
				{
					if (map[curr] is 'S')
					{
						yield return dist;
						break;
					}

					foreach (var next in Neighbors(curr))
					{
						if (!seen.Add(next) || !map.TryGetValue(next, out char c) || c is '#')
						{
							continue;
						}
						
						work.Enqueue(next, dist + 1);
					}
				}
			}
		}

		static IEnumerable<Vec> Neighbors(Vec pos)
		{
			yield return pos + new Vec(0, -1);
			yield return pos + new Vec(0, +1);
			yield return pos + new Vec(-1, 0);
			yield return pos + new Vec(+1, 0);
		}
	}

	public long Part2()
	{
		return Parse().Multiply(Distance);

		static long Distance(Dictionary<Vec, char> map)
		{
			var cells = map
				.Where(cell => cell.Value is not '#')
				.Select((cell, i) => (cell.Key, i))
				.ToDictionary();
			var dirs = new[] { new Vec(0, -1), new Vec(0, 1), new Vec(-1, 0), new Vec(1, 0) };
			var moves = new int[cells.Count, dirs.Length];
			var goals = new bool[cells.Count];

			foreach (var (pos, i) in cells)
			{
				goals[i] = map[pos] is 'S';

				for (var d = 0; d < dirs.Length; d++)
				{
					moves[i, d] = cells.TryGetValue(pos + dirs[d], out var next) ? next : i;
				}
			}

			var robots = map
				.Where(cell => cell.Value is '@')
				.Select(cell => cells[cell.Key])
				.Order()
				.ToArray();
			var bits = Math.Max(1, BitOperations.Log2((uint)cells.Count) + 1);
			var mask = (UInt128.One << bits) - 1;
			Debug.Assert(bits * robots.Length <= 128);

			UInt128 start = 0;

			for (var robot = 0; robot < robots.Length; robot++)
			{
				start |= (UInt128)(uint)robots[robot] << (bits * robot);
			}

			var sdist = new int[cells.Count];
			sdist.AsSpan().Fill(int.MaxValue);
			var swork = new Queue<int>();

			for (var cell = 0; cell < cells.Count; cell++)
			{
				if (goals[cell])
				{
					sdist[cell] = 0;
					swork.Enqueue(cell);
				}
			}

			while (swork.TryDequeue(out var cell))
			{
				for (var d = 0; d < dirs.Length; d++)
				{
					var next = moves[cell, d];

					if (sdist[next] == int.MaxValue)
					{
						sdist[next] = sdist[cell] + 1;
						swork.Enqueue(next);
					}
				}
			}

			var dists = new Dictionary<UInt128, int> { [start] = 0 };
			var work = new PriorityQueue<UInt128, (int Est, int NegDist)>();
			var positions = new int[robots.Length];
			var nexts = new int[robots.Length];
			work.Enqueue(start, (robots.Max(robot => sdist[robot]), 0));

			while (work.TryDequeue(out var state, out var prio))
			{
				var dist = -prio.NegDist;

				if (dists[state] != dist)
				{
					continue;
				}

				var active = 0;

				for (var robot = 0; robot < robots.Length; robot++)
				{
					var pos = (int)((state >> (bits * robot)) & mask);

					if (pos == cells.Count)
					{
						break;
					}

					positions[active++] = pos;
				}

				if (prio.Est == dist)
				{
					return dist;
				}

				for (var d = 0; d < dirs.Length; d++)
				{
					for (var robot = 0; robot < active; robot++)
					{
						nexts[robot] = moves[positions[robot], d];
					}

					Array.Sort(nexts, 0, active);
					var unique = 0;

					for (var robot = 0; robot < active; robot++)
					{
						if (unique == 0 || nexts[robot] != nexts[unique - 1])
						{
							nexts[unique++] = nexts[robot];
						}
					}

					UInt128 next = 0;
					var heur = 0;

					for (var robot = 0; robot < robots.Length; robot++)
					{
						var pos = robot < unique ? nexts[robot] : cells.Count;
						next |= (UInt128)(uint)pos << (bits * robot);

						if (robot < unique)
						{
							heur = Math.Max(heur, sdist[pos]);
						}
					}

					if (!dists.TryGetValue(next, out var best) || dist + 1 < best)
					{
						dists[next] = dist + 1;
						work.Enqueue(next, (dist + 1 + heur, -(dist + 1)));
					}
				}
			}

			throw new Exception("not found");
		}
	}

	private Dictionary<Vec, char>[] Parse()
	{
		return [.. input
			.ToLines(StringSplitOptions.TrimEntries)
			.GroupWhile((c, p) => p.Length > 0)
			.Select(Parse)];

		static Dictionary<Vec, char> Parse(IEnumerable<string> lines) => lines
			.SelectMany((line, y) => line.Select((c, x) => (new Vec(x, y), c)))
			.ToDictionary();
	}
}

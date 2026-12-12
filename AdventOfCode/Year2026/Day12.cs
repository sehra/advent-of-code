namespace AdventOfCode.Year2026;

using Vec = Vec2<int>;

[SkipInputTrim]
public class Day12(string input)
{
	private static readonly Vec[] _dirs = [(0, -1), (1, 0), (0, 1), (-1, 0)];

	public long Part1(int depth = 8)
	{
		var rooms = Parse();
		var rsize = rooms['T'].Rec.Count;
		var msize = rooms['T'].Mun.Count;
		var dists = new Dictionary<char, long[,]>();
		Vec[] doors = [(msize / 2, 0), (msize - 1, msize / 2), (msize / 2, msize - 1), (0, msize / 2)];

		foreach (var room in rooms.Values)
		{
			var lookup = new long[4, 4];
			lookup.Fill(long.MaxValue);

			for (int a = 0; a < 4; a++)
			{
				for (int b = 0; b < 4; b++)
				{
					if (room.Dists.TryGetValue((doors[a], doors[b]), out int dist))
					{
						lookup[a, b] = dist;
					}
				}
			}

			dists.Add(room.Name, lookup);
		}

		for (int level = 0; level <= depth; level++)
		{
			var next = new Dictionary<char, long[,]>();

			foreach (var room in rooms.Values)
			{
				var graph = Graph(room, dists, rsize);
				var lookup = new long[4, 4];
				lookup.Fill(long.MaxValue);

				for (int a = 0; a < 4; a++)
				{
					var bests = Dijkstra(graph, Door(rsize, a));

					for (int b = 0; b < 4; b++)
					{
						lookup[a, b] = bests[Door(rsize, b)];
					}
				}

				next.Add(room.Name, lookup);
			}

			dists = next;
		}

		return dists['T'][3, 1];
	}

	public static string Part2() => "get 23 stars";

	private static int Door(int size, int dir)
	{
		int mid = size / 2;

		return dir + 4 * (dir switch
		{
			0 => mid,
			1 => mid * size + size - 1,
			2 => (size - 1) * size + mid,
			3 => mid * size,
			_ => throw new Exception("dir?"),
		});
	}

	private static List<(int, long)>[] Graph(Room room, Dictionary<char, long[,]> dists, int size)
	{
		var graph = new List<(int, long)>[size * size * 4];

		for (int i = 0; i < graph.Length; i++)
		{
			graph[i] = [];
		}

		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				var dist = dists[room.Rec[y][x]];
				int cell = (y * size + x) * 4;

				for (int a = 0; a < 4; a++)
				{
					for (int b = 0; b < 4; b++)
					{
						if (b != a && dist[a, b] != long.MaxValue)
						{
							graph[cell + a].Add((cell + b, dist[a, b]));
						}
					}

					int nx = x + _dirs[a].X;
					int ny = y + _dirs[a].Y;

					if (nx >= 0 && nx < size && ny >= 0 && ny < size)
					{
						graph[cell + a].Add((((ny * size + nx) * 4) + (a + 2) % 4, 1));
					}
				}
			}
		}

		return graph;
	}

	private static long[] Dijkstra(List<(int, long)>[] graph, int start)
	{
		var bests = new long[graph.Length];
		bests.AsSpan().Fill(long.MaxValue);
		bests[start] = 0;
		var work = new PriorityQueue<int, long>();
		work.Enqueue(start, 0);

		while (work.TryDequeue(out var curr, out var dist))
		{
			if (dist != bests[curr])
			{
				continue;
			}

			foreach (var (next, weight) in graph[curr])
			{
				var cost = dist + weight;

				if (cost < bests[next])
				{
					bests[next] = cost;
					work.Enqueue(next, cost);
				}
			}
		}

		return bests;
	}

	private class Room(char name)
	{
		public char Name { get; } = name;
		public List<string> Mun { get; } = [];
		public List<string> Rec { get; } = [];
		public Dictionary<(Vec A, Vec B), int> Dists { get; } = [];

		public void Init()
		{
			var doors = new HashSet<Vec>();

			for (int y = 0; y < Mun.Count; y++)
			{
				for (int x = 0; x < Mun[y].Length; x++)
				{
					if (Mun[y][x] is '.' && (y == 0 || y == Mun.Count - 1 || x == 0 || x == Mun[y].Length - 1))
					{
						doors.Add((x, y));
					}
				}
			}

			foreach (var start in doors)
			{
				var seen = new HashSet<Vec>() { start };
				var work = new Queue<(Vec Pos, int Dist)>();
				work.Enqueue((start, 0));

				while (work.TryDequeue(out var curr))
				{
					if (doors.Contains(curr.Pos))
					{
						Dists[(start, curr.Pos)] = curr.Dist;
					}

					foreach (var d in _dirs)
					{
						var next = curr.Pos + d;

						if (next.Y < 0 || next.Y >= Mun.Count || next.X < 0 || next.X >= Mun[next.Y].Length
							|| Mun[next.Y][next.X] is not '.' || !seen.Add(next))
						{
							continue;
						}

						work.Enqueue((next, curr.Dist + 1));
					}
				}
			}
		}
	}

	private Dictionary<char, Room> Parse()
	{
		var rooms = new Dictionary<char, Room>();
		var state = ParseState.Name;
		char name = default;

		foreach (var line in input.ToLines(StringSplitOptions.TrimEntries))
		{
			switch (state)
			{
				case ParseState.Name when (line.Length == 0):
					break;
				case ParseState.Name:
					name = line[line.IndexOf('"') + 1];
					rooms.Add(name, new(name));
					state = ParseState.Rec;
					break;
				case ParseState.Rec when (line.Length > 0):
					rooms[name].Rec.Add(line);
					break;
				case ParseState.Rec when (rooms[name].Rec.Count > 0):
					state = ParseState.Mun;
					break;
				case ParseState.Rec:
					break;
				case ParseState.Mun when (line.Length > 0):
					rooms[name].Mun.Add(line);
					break;
				case ParseState.Mun:
					state = ParseState.Name;
					break;
			}
		}

		foreach (var room in rooms.Values)
		{
			room.Init();
		}

		return rooms;
	}

	private enum ParseState { Name, Rec, Mun };
}

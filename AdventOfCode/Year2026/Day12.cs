namespace AdventOfCode.Year2026;

using Vec = Vec2<int>;

public class Day12(string[] input)
{
	public long Part1(int depth = 8)
	{
		var rooms = Parse();
		var doors = rooms.ToDictionary(kv => kv.Key, kv => Doors(kv.Value.Mun));
		var curr = new Dictionary<char, Dictionary<(Vec, Vec), long>>();

		Vec[] dirs = [(-1, 0), (1, 0), (0, -1), (0, 1)];
		int[] dinv = [1, 0, 3, 2];

		foreach (var (name, room) in rooms)
		{
			curr[name] = DoorDist(room);
		}

		for (int level = 0; level <= depth; level++)
		{
			var next = new Dictionary<char, Dictionary<(Vec, Vec), long>>();

			foreach (var (name, room) in rooms)
			{
				var dists = new Dictionary<(Vec, Vec), long>();
				var cells = Doors(room.Rec);

				for (int src = 0; src < dirs.Length; src++)
				{
					var init = new State(name, cells[src], src);
					var seen = new Dictionary<State, long> { [init] = 0 };
					var work = new PriorityQueue<State, long>();
					work.Enqueue(init, 0);

					while (work.TryDequeue(out var state, out var dist))
					{
						if (dist != seen[state])
						{
							continue;
						}

						if (state.Pos == cells[state.Door] && state.Door != src)
						{
							dists[(doors[name][src], doors[name][state.Door])] = dist;
						}

						var rname = room.Rec[state.Pos];
						var rdoors = doors[rname];

						for (int dst = 0; dst < dirs.Length; dst++)
						{
							if (curr[rname].TryGetValue((rdoors[state.Door], rdoors[dst]), out var cost))
							{
								Enqueue(new(state.Room, state.Pos, dst), dist + cost);
							}
						}

						var nbor = state.Pos + dirs[state.Door];

						if (room.Rec.ContainsKey(nbor))
						{
							Enqueue(new(state.Room, nbor, dinv[state.Door]), dist + 1);
						}

						void Enqueue(State state, long cost)
						{
							if (!seen.TryGetValue(state, out var prev) || cost < prev)
							{
								seen[state] = cost;
								work.Enqueue(state, cost);
							}
						}
					}
				}

				next[name] = dists;
			}

			curr = next;
		}

		return curr['T'][(doors['T'][0], doors['T'][1])];

		static Vec[] Doors(Dictionary<Vec, char> grid)
		{
			var xmax = grid.Max(kv => kv.Key.X);
			var ymax = grid.Max(kv => kv.Key.Y);

			return [(0, ymax / 2), (xmax, ymax / 2), (xmax / 2, 0), (xmax / 2, ymax)];
		}

		static Dictionary<(Vec, Vec), long> DoorDist(Room room)
		{
			var doors = Doors(room.Mun);

			var dists = new Dictionary<(Vec, Vec), long>();

			foreach (var door in doors)
			{
				var seen = new HashSet<Vec>() { door };
				var work = new PriorityQueue<Vec, int>();
				work.Enqueue(door, 0);

				while (work.TryDequeue(out var curr, out var dist))
				{
					if (doors.Contains(curr) && curr != door)
					{
						dists[(door, curr)] = dist;
					}

					foreach (var next in Ortho(curr))
					{
						if (room.Mun.TryGetValue(next, out var c) && c is '.' && seen.Add(next))
						{
							work.Enqueue(next, dist + 1);
						}
					}
				}
			}

			return dists;

			static IEnumerable<Vec> Ortho(Vec v)
			{
				yield return v + (-1, 0);
				yield return v + (+1, 0);
				yield return v + (0, -1);
				yield return v + (0, +1);
			}
		}
	}

	private readonly record struct State(char Room, Vec Pos, int Door);

	private sealed class Room(char name)
	{
		public char Name { get; } = name;
		public Dictionary<Vec, char> Mun { get; } = [];
		public Dictionary<Vec, char> Rec { get; } = [];
	}

	private Dictionary<char, Room> Parse()
	{
		var rooms = new Dictionary<char, Room>();
		char name = default;
		var my = 0;
		var ry = 0;

		foreach (var line in input)
		{
			if (line.Length == 0)
			{
				continue;
			}

			if (line.StartsWith("Room "))
			{
				name = line[line.IndexOf('"') + 1];
				rooms[name] = new Room(name);
				my = 0;
				ry = 0;
			}
			else if (line[0] is '#' or '.')
			{
				for (int x = 0; x < line.Length; x++)
				{
					rooms[name].Mun.Add((x, my), line[x]);
				}

				my++;
			}
			else
			{
				for (int x = 0; x < line.Length; x++)
				{
					rooms[name].Rec.Add((x, ry), line[x]);
				}

				ry++;
			}
		}

		return rooms;
	}
}

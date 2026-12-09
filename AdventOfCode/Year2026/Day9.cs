using Microsoft.Z3;

namespace AdventOfCode.Year2026;

using Vec = Vec2<long>;

public class Day9(string[] input)
{
	private static readonly char[] Shapes = ['|', '-', 'F', '7', 'L', 'J'];
	private static readonly (long X, long Y, char Dir, char Opp)[] Offsets =
	[
		(0, -1, 'N', 'S'),
		(0, +1, 'S', 'N'),
		(-1, 0, 'W', 'E'),
		(+1, 0, 'E', 'W'),
	];

	public long Part1() => Time(Solve());

	public long Part2()
	{
		var board = Solve();

		using var ctx = new Context();
		var slv = ctx.MkSolver();

		var graph = CreateGraph(ctx, board);
		var edges = graph.Edges;
		var incident = graph.Incident;

		foreach (var (pos, trace) in board.Where(kv => kv.Value is not ('#' or '.')))
		{
			foreach (var edge in incident[pos])
			{
				slv.Assert(ctx.MkEq(edge.Used, ctx.MkBool(Connects(trace, Direction(pos, edge.Other(pos))))));
			}
		}

		foreach (var connected in incident.Values)
		{
			slv.Assert(ctx.MkPBEq([.. Enumerable.Repeat(1, connected.Count)], [.. connected.Select(edge => edge.Used)], 2));
		}

		while (slv.Check() == Status.SATISFIABLE)
		{
			var selected = edges
				.Where(edge => slv.Model.Eval(edge.Used, true).IsTrue)
				.ToArray();
			var adjacency = Adjacency(incident.Keys, selected);
			var components = Components(incident.Keys, adjacency);

			if (components.Count == 1)
			{
				Complete(board, adjacency);
				return Time(board);
			}

			foreach (var component in components)
			{
				var cut = edges
					.Where(edge => component.Contains(edge.A) != component.Contains(edge.B))
					.Select(edge => edge.Used);

				slv.Assert(ctx.MkOr(cut));
			}
		}

		throw new Exception("not found");
	}

	private Dictionary<Vec, char> Solve()
	{
		var grid = new Dictionary<Vec, char>();

		for (var y = 0; y < input.Length; y++)
		{
			for (var x = 0; x < input[y].Length; x++)
			{
				grid[(x, y)] = input[y][x];
			}
		}

		while (true)
		{
			var deductions = new Dictionary<Vec, char>();

			foreach (var (pos, _) in grid.Where(kv => kv.Value == '.').ToArray())
			{
				var possible = Shapes
					.Where(candidate => CanFit(grid, pos, candidate))
					.ToArray();

				if (possible.Length == 1)
				{
					deductions[pos] = possible[0];
				}
			}

			if (deductions.Count == 0)
			{
				return grid;
			}

			foreach (var (pos, tile) in deductions)
			{
				grid[pos] = tile;
			}
		}
	}

	private static bool CanFit(Dictionary<Vec, char> grid, Vec pos, char candidate)
	{
		foreach (var (dx, dy, direction, opposite) in Offsets)
		{
			var connects = Connects(candidate, direction);

			if (!grid.TryGetValue(pos + (dx, dy), out var nbor))
			{
				if (connects)
				{
					return false;
				}

				continue;
			}

			if (nbor == '#')
			{
				if (connects)
				{
					return false;
				}

				continue;
			}

			if (nbor == '.')
			{
				var supported = Shapes.Any(other => connects == Connects(other, opposite));

				if (!supported)
				{
					return false;
				}
			}
			else if (connects != Connects(nbor, opposite))
			{
				return false;
			}
		}

		return true;
	}

	private static bool Connects(char trace, char dir) => trace switch
	{
		'|' => dir is 'N' or 'S',
		'-' => dir is 'E' or 'W',
		'F' => dir is 'S' or 'E',
		'7' => dir is 'S' or 'W',
		'L' => dir is 'N' or 'E',
		'J' => dir is 'N' or 'W',
		_ => false,
	};

	private static Graph CreateGraph(Context context, Dictionary<Vec, char> board)
	{
		var edges = new List<Edge>();
		var incident = board
			.Where(kv => kv.Value != '#')
			.ToDictionary(kv => kv.Key, _ => new List<Edge>());

		foreach (var a in incident.Keys)
		{
			foreach (var (dx, dy) in new[] { (1, 0), (0, 1) })
			{
				var b = new Vec(a.X + dx, a.Y + dy);

				if (!incident.ContainsKey(b))
				{
					continue;
				}

				var edge = new Edge(a, b, context.MkBoolConst($"edge_{a.X}_{a.Y}_{b.X}_{b.Y}"));
				edges.Add(edge);
				incident[a].Add(edge);
				incident[b].Add(edge);
			}
		}

		return new([.. edges], incident);
	}

	private static Dictionary<Vec, List<Vec>> Adjacency(IEnumerable<Vec> positions, Edge[] selected)
	{
		var adjacency = positions
			.ToDictionary(pos => pos, _ => new List<Vec>());

		foreach (var edge in selected)
		{
			adjacency[edge.A].Add(edge.B);
			adjacency[edge.B].Add(edge.A);
		}

		return adjacency;
	}

	private static List<HashSet<Vec>> Components(IEnumerable<Vec> positions, Dictionary<Vec, List<Vec>> adjacency)
	{
		var remaining = new HashSet<Vec>(positions);
		var components = new List<HashSet<Vec>>();

		while (remaining.Count > 0)
		{
			var component = new HashSet<Vec>();
			var work = new Stack<Vec>([remaining.First()]);

			while (work.TryPop(out var pos))
			{
				if (component.Add(pos))
				{
					remaining.Remove(pos);

					foreach (var neighbor in adjacency[pos])
					{
						work.Push(neighbor);
					}
				}
			}

			components.Add(component);
		}

		return components;
	}

	private static void Complete(Dictionary<Vec, char> board, Dictionary<Vec, List<Vec>> adjacency)
	{
		foreach (var (pos, _) in board.Where(kv => kv.Value == '.').ToArray())
		{
			var directions = adjacency[pos]
				.Select(other => Direction(pos, other))
				.ToHashSet();

			board[pos] = directions switch
			{
				var set when set.SetEquals("NS") => '|',
				var set when set.SetEquals("EW") => '-',
				var set when set.SetEquals("SE") => 'F',
				var set when set.SetEquals("SW") => '7',
				var set when set.SetEquals("NE") => 'L',
				var set when set.SetEquals("NW") => 'J',
				_ => throw new Exception("invalid shape"),
			};
		}
	}

	private static char Direction(Vec a, Vec b) => (b.X - a.X, b.Y - a.Y) switch
	{
		(0, -1) => 'N',
		(0, +1) => 'S',
		(+1, 0) => 'E',
		(-1, 0) => 'W',
		_ => throw new Exception("not adjacent"),
	};

	private readonly record struct Graph(Edge[] Edges, Dictionary<Vec, List<Edge>> Incident);

	private readonly record struct Edge(Vec A, Vec B, BoolExpr Used)
	{
		public bool Contains(Vec pos) => pos == A || pos == B;
		public Vec Other(Vec pos) => pos == A ? B : A;
	}

	private static long Time(Dictionary<Vec, char> grid) => grid
		.Sum(kv => (1 + (kv.Key.X * 1000) + kv.Key.Y) * kv.Value switch
		{
			'|' => 2,
			'-' => 3,
			'F' => 5,
			'7' => 7,
			'L' => 11,
			'J' => 13,
			_ => 0,
		});
}

namespace AdventOfCode.Year2026;

using Graph = Dictionary<int, HashSet<int>>;
using Coord = Vec2<int>;

public class Day6(string[] input)
{
	public int Part1()
	{
		var graph = Parse();
		var dists = graph
			.Where(kv => kv.Value.Count is 2)
			.Select(kv => Distances(graph, kv.Key))
			.ToArray();

		return graph.Keys
			.OrderBy(node => dists.Max(dist => dist[node]))
			.First();
	}

	public string Part2(bool test = false)
	{
		var graph = Parse();
		var known = new Dictionary<int, Coord>()
		{
			[1] = test ? (11, 20) : (47, 30),
			[2] = test ? (10, 22) : (29, 59),
			[3] = test ? (12, 20) : (56, 35),
		};

		var corners = graph
			.Where(node => node.Value.Count is 2)
			.Select(node => node.Key)
			.ToArray();

		var origin = corners.Min();
		var odists = Distances(graph, origin);
		var opposite = corners.MaxBy(corner => odists[corner]);
		var axis = corners.Except([origin, opposite]).ToArray();
		var xlen = odists[axis[0]];
		var ylen = odists[axis[1]];
		var xdists = Distances(graph, axis[0]);
		var ydists = Distances(graph, axis[1]);

		Coord Position(int node)
		{
			var odist = odists[node];
			var xdist = xdists[node];
			var ydist = ydists[node];
			var xnum = odist - xdist + xlen;
			var ynum = odist - ydist + ylen;

			return (xnum / 2, ynum / 2);
		}

		var target = Position(test ? 7 : 2026);
		var anchors = known
			.Select(anchor => (Position: Position(anchor.Key), Coord: anchor.Value))
			.ToArray();

		for (var swap = 0; swap <= 1; swap++)
		{
			for (var xsign = -1; xsign <= 1; xsign += 2)
			{
				for (var ysign = -1; ysign <= 1; ysign += 2)
				{
					Coord Transform(Coord pos) => swap is 1
						? (xsign * pos.Y, ysign * pos.X)
						: (xsign * pos.X, ysign * pos.Y);

					var offset = anchors[0].Coord - Transform(anchors[0].Position);

					if (anchors.All(anchor => offset + Transform(anchor.Position) == anchor.Coord))
					{
						var coord = offset + Transform(target);
						return $"{coord.X},{coord.Y}";
					}
				}
			}
		}

		throw new Exception("not found");
	}

	private static Dictionary<int, int> Distances(Graph graph, int from)
	{
		var dists = new Dictionary<int, int>() { [from] = 0 };
		var work = new Queue<int>();
		work.Enqueue(from);

		while (work.TryDequeue(out var curr))
		{
			foreach (var next in graph[curr])
			{
				if (dists.TryAdd(next, dists[curr] + 1))
				{
					work.Enqueue(next);
				}
			}
		}

		return dists;
	}

	private Graph Parse()
	{
		var graph = new Graph();

		foreach (var line in input)
		{
			var parts = line.Split('-');
			var node = parts[0].ToInt32();
			var edges = parts[1].Split(',').ToInt32();

			if (!graph.ContainsKey(node))
			{
				graph[node] = [];
			}

			foreach (var edge in edges)
			{
				if (!graph.ContainsKey(edge))
				{
					graph[edge] = [];
				}

				graph[node].Add(edge);
				graph[edge].Add(node);
			}
		}

		return graph;
	}
}

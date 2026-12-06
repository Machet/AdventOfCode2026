using Utils;

var connections = File.ReadAllLines("input.txt")
	.Select(l => l.Split("-").ToList())
	.Select(l => (id: int.Parse(l[0]), dest: l[1].Split(",").Select(int.Parse).ToList()))
	.ToList();

var connectionMap = BuildConnectionMap(connections);

var corners = connectionMap.Where(c => c.Value.Count == 2).Select(c => c.Key).ToList();
var diag1 = FindDiagonal(connectionMap, corners.First());
var diag2 = FindDiagonal(connectionMap, corners.Except(diag1).First());
var centre = diag1.Intersect(diag2).Single();
Console.WriteLine("1: " + centre);

var knownPoints = new List<PointCoord>
{
	new (1, new(47, 30)),
	new (2, new(29, 59)),
	new (3, new(56, 35))
};

var foundDiag1Coords = diag1.Select(d => (d, GetCoordinates(connectionMap, d, knownPoints))).ToList();
var foundDiag2Coords = diag2.Select(d => (d, GetCoordinates(connectionMap, d, knownPoints))).ToList();
var diag1Coords = FillDiagCords(foundDiag1Coords).ToList();
var diag2Coords = FillDiagCords(foundDiag2Coords).ToList();
var coords2026 = GetCoordinates(connectionMap, 2026, [diag1Coords.First(), diag1Coords.Last(), diag2Coords.First(), diag2Coords.Last()]);
Console.WriteLine($"2: {coords2026?.X},{coords2026?.Y}");

static List<int> FindDiagonal(Dictionary<int, HashSet<int>> connectionMap, int start)
{
	var visited = new HashSet<int>([start]);
	var diag = new List<int>([start]);

	while (true)
	{
		var outCon = connectionMap[start].Except(visited).ToList();
		if (outCon.Count == 0) return diag;
		if (outCon.Count != 2) throw new InvalidOperationException("WTF");
		var next = connectionMap[outCon[0]].Intersect(connectionMap[outCon[1]]).Except(visited).First();
		diag.Add(next);
		visited.AddRange(outCon).Add(next);
		start = next;
	}
}

static Coord? GetCoordinates(Dictionary<int, HashSet<int>> connectionMap, int point, List<PointCoord> knownPoints)
{
	var pointsInDistace = knownPoints
		.Select(p => FindPointsInDistance(p.Coord, FindDistance(p.Id, point, connectionMap)).ToList())
		.ToList();
	
	var intersection = pointsInDistace
		.Aggregate(pointsInDistace[0], (agg, x) => agg.Intersect(x).ToList())
		.ToList();

	return intersection.Count == 1 ? intersection[0] : null;
}

static int FindDistance(int from, int to, Dictionary<int, HashSet<int>> connectionMap)
{
	var visited = new HashSet<int>([from]);
	var toCheck = new HashSet<int>([from]);
	var distance = 0;
	while (true)
	{
		distance++;
		var next = toCheck.SelectMany(c => connectionMap[c]).Except(visited).ToHashSet();
		visited.AddRange(next);
		if (next.Contains(to))
		{
			return distance;
		}

		toCheck = next;
	}
}

static IEnumerable<Coord> FindPointsInDistance(Coord point, int dist)
{
	for (int i = 0; i < dist; i++)
	{
		var dx = dist - i;
		var dy = i;
		yield return new(point.X + dx, point.Y + dy);
		yield return new(point.X - dx, point.Y + dy);
		yield return new(point.X + dx, point.Y - dy);
		yield return new(point.X - dx, point.Y - dy);
	}
}

static List<PointCoord> FillDiagCords(List<(int id, Coord? coord)> knownDiagCords)
{
	var pair = knownDiagCords.Where(p => p.coord != null).Take(2).ToArray();
	var dx = pair[1].coord!.X - pair[0].coord!.X;
	var dy = pair[1].coord!.Y - pair[0].coord!.Y;
	var refPoint = pair[0].coord!;
	var refPointPos = knownDiagCords.IndexOf(pair[0]);
	return knownDiagCords
		.Select((c, i) => new PointCoord(c.id, new Coord(refPoint.X + (i - refPointPos) * dx, refPoint.Y + (i - refPointPos) * dy)))
		.ToList();
}

static Dictionary<int, HashSet<int>> BuildConnectionMap(List<(int id, List<int> dest)> connections)
{
	var result = new Dictionary<int, HashSet<int>>();

	foreach (var con in connections)
	{
		result.TryAdd(con.id, []);
		foreach (var dest in con.dest)
		{
			result.TryAdd(dest, []);
			result[con.id].Add(dest);
			result[dest].Add(con.id);
		}
	}

	return result;
}

record Coord(int X, int Y);
record PointCoord(int Id, Coord Coord);
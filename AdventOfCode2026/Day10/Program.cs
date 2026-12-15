using Utils;
using static Utils.StateSearch;

var maps = File.ReadAllLines("input.txt")
	.SplitByPredicate(l => string.IsNullOrEmpty(l))
	.Select(x => x.ToArray().ToCharArray())
	.ToList();

var mapPair = maps.Select(m => (map: m, distMap: GetDistMap(m)))
	.ToList();

var result1 = mapPair.Select(m => GetRobotDistances(m.map, m.distMap).Sum()).Multiply();
Console.WriteLine("1: " + result1);

var result2 = mapPair.Select(m => FindClosestPathToShelter(m.map, m.distMap)).Multiply();
Console.WriteLine("2: " + result2);

static int[,] GetDistMap(char[,] map)
{
	var distMap = new int[map.GetLength(0), map.GetLength(1)];
	distMap.FillWith(100000);

	var shelters = map.SelectItems()
		.Where(i => i.Item == 'S')
		.ToList();

	foreach (var shelter in shelters)
	{
		var steps = 0;
		var visited = new HashSet<Point>([shelter.Point]);
		var next = new HashSet<Point>([shelter.Point]);
		distMap.SetItems([shelter.Point], 0);

		while (next.Any())
		{
			next = next.SelectMany(x => x.GetNeighbours())
				.Select(x => map.GetItem(x))
				.Where(x => (x.Item == '.' || x.Item == '@') && !visited.Contains(x.Point))
				.Select(x => x.Point)
				.ToHashSet();

			steps++;

			distMap.SetItems(next, steps);
			visited.AddRange(next);
		}
	}

	return distMap;
}

static int FindClosestPathToShelter(char[,] map, int[,] distMap)
{
	var state = new MapState(map, distMap, GetRobotPositions(map).ToList(), 0);
	var result = StateSearch.FindBestPath<MapState, string>(state);
	Console.WriteLine(result?.Length);
	return (int)result!.Length;
}

static List<int> GetRobotDistances(char[,] map, int[,] distMap)
	=> GetRobotPositions(map).Select(rp => distMap.GetValue(rp)).ToList();

static IEnumerable<Point> GetRobotPositions(char[,] map)
	=> map.SelectItems().Where(i => i.Item == '@').Select(i => i.Point);

record MapState(char[,] Map, int[,] DistMap, List<Point> CurrentRobotPos, int MoveCount) : SearchState<string>
{
	private static readonly string[] Directions = ["N", "S", "E", "W"];

	private string _key = string.Join("|", CurrentRobotPos);

	public string Key => _key;

	public long Length => MoveCount;

	public bool IsFinal => CurrentRobotPos.All(p => Map.GetValue(p) == 'S');

	public long ScoreHeuristic => GetDistancesToTargets();

	public IEnumerable<SearchState<string>> GetNextStates()
		=> Directions.Select(GetStateInDirection).ToList();

	private int GetDistancesToTargets()
		=> CurrentRobotPos.Select(r => DistMap.GetValue(r)).Max();

	public MapState GetStateInDirection(string dir)
	{
		var newPos = CurrentRobotPos.Select(r => MoveRobotInDir(r, dir)).ToList();
		return new MapState(Map, DistMap, newPos, MoveCount + 1);
	}

	private Point MoveRobotInDir(Point robotPos, string dir)
	{
		var newPoint = robotPos.GetInDirection(new MapDirection(dir));
		var field = Map.GetValue(newPoint);
		return field != '#' ? newPoint : robotPos;
	}
}
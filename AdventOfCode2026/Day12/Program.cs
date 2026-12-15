using System.Collections.Immutable;
using Utils;
using static Utils.StateSearch;

var rooms = File.ReadAllLines("input.txt")
	.SplitByPredicate(x => string.IsNullOrEmpty(x))
	.Chunk(3)
	.Select(ParseRoom)
	.ToDictionary(x => x.Name, x => x);

var layouts = rooms
	.ToDictionary(r => r.Key.ToString(), r => r.Value.GetMundaneLayout());

for (int i = 0; i <= 8; i++)
{
	foreach (var room in rooms.Values)
	{
		var lvlLayout = GetRecursiveLayout(room, i, layouts);
		layouts.Add(lvlLayout.Name, lvlLayout);
	}
}

var resultLayot = layouts["T8"];
var totalDistance = resultLayot.AvailableDistances.First().Distance - 1;
Console.WriteLine("1: " + totalDistance);

static RoomLayout GetRecursiveLayout(Room room, int level, Dictionary<string, RoomLayout> rooms)
{
	var x = room.rTemplate;
	var items = x.GetColumnItems(0).Select(i => new Door(i.Point, MapDirection.West))
		.Union(x.GetColumnItems(x.GetLength(0) - 1).Select(i => new Door(i.Point, MapDirection.East)))
		.Union(x.GetRowItems(0).Select(i => new Door(i.Point, MapDirection.North)))
		.Union(x.GetRowItems(x.GetLength(0) - 1).Select(i => new Door(i.Point, MapDirection.South)))
		.ToList();

	var paths = items.GenerateAllCombinations()
		.Where(c => c.first.OutDirection != c.second.OutDirection)
		.Select(c => FindPath(x, rooms, level, c.first, c.second))
		.WhereNotNull();

	return new RoomLayout(room.Name + level, paths);
}

static RoomDistance? FindPath(char[,] map, Dictionary<string, RoomLayout> layouts, int level, Door start, Door end)
{
	var startPos = new MapPos(start.Pos, start.OutDirection, 0);
	var levelPrefix = level == 0 ? "" : (level - 1).ToString();
	var initialState = new PathSearch(startPos, start, end.Behind, map, layouts, levelPrefix, ImmutableList<MapPos>.Empty.Add(startPos));
	var best = StateSearch.FindBestPath<PathSearch, MapPos>(initialState);
	return best == null ? null : new RoomDistance(start, end, best.Length);
}

static Room ParseRoom(List<string>[] roomLines)
{
	var name = roomLines[0].Single().Split('"')[1][0];
	var t1 = roomLines[1].ToArray().ToCharArray();
	var t2 = roomLines[2].ToArray().ToCharArray();
	return new Room(name.ToString(), t1, t2);
}

record MapPos(Point Pos, MapDirection CameFrom, long Steps);
record PathSearch(MapPos State, Door Start, Door Target, char[,] Map, Dictionary<string, RoomLayout> Rooms, string Level, ImmutableList<MapPos> Path) : SearchState<MapPos>
{
	public MapPos Key => State;
	public long Length => State.Steps;
	public long ScoreHeuristic => State.Pos.ManhattanDistance(Target.Pos);
	public bool IsFinal
	{
		get
		{
			if (State.Pos == Target.Pos && State.CameFrom == Target.OutDirection)
			{
				return true;
			}
			return false;
		}
	}

	public IEnumerable<SearchState<MapPos>> GetNextStates()
	{
		var inRoom = Map.FindValue(State.Pos);
		if (inRoom == null) return [];

		var currentRoom = Rooms[inRoom.Value + Level];
		return currentRoom.AvailableDistances.Where(d => d.From.OutDirection == State.CameFrom)
			.Select(x => new MapPos(State.Pos.GetInDirection(x.To.OutDirection), x.To.OutDirection.Reverse(), x.Distance + State.Steps))
			.Select(s => new PathSearch(s, Start, Target, Map, Rooms, Level, Path.Add(s)));
	}
}

record Door(Point Pos, MapDirection OutDirection)
{
	public Door Behind => new Door(Pos.GetInDirection(OutDirection), OutDirection.Reverse());
	public override string ToString() => $"{Pos} {OutDirection}";
}

record RoomDistance(Door From, Door To, long Distance)
{
	public RoomDistance Reverse() => new RoomDistance(To, From, Distance);
	public IEnumerable<RoomDistance> BothDirections() => [this, Reverse()];
	public override string ToString() => $"{From} -> {To}: {Distance}";
}

record RoomLayout(string Name, HashSet<RoomDistance> AvailableDistances)
{
	public RoomLayout(string name, IEnumerable<RoomDistance> availableDistances)
		: this(name, availableDistances.SelectMany(d => d.BothDirections()).ToHashSet())
	{
	}
}

record Room(string Name, char[,] rTemplate, char[,] mTemplate)
{
	public RoomLayout GetMundaneLayout()
	{
		List<Door> doors = [
			GetNorthDoor(mTemplate),
			GetSouthDoor(mTemplate),
			GetWestDoor(mTemplate),
			GetEastDoor(mTemplate)];


		var distances = doors.GenerateAllCombinations()
			.Select(pair => GetDistBetween(pair.first, pair.second, mTemplate))
			.WhereNotNull()
			.ToList();

		return new RoomLayout(Name.ToString(), distances);
	}

	private static RoomDistance? GetDistBetween(Door start, Door end, char[,] map)
	{
		var steps = 0;
		var visited = new HashSet<Point>([start.Pos]);
		var next = new HashSet<Point>([start.Pos]);

		while (next.Any())
		{
			next = next.SelectMany(x => x.GetNeighbours())
				.Where(x => !visited.Contains(x) && map.FindValue(x) == '.')
				.ToHashSet();

			steps++;
			visited.AddRange(next);

			if (next.Contains(end.Pos))
			{
				return new RoomDistance(start, end, steps + 1);
			}
		}

		return null;
	}


	private static Door GetNorthDoor(char[,] mTemplate)
		=> new Door(mTemplate.GetRowItems(0).Where(i => i.Item == '.').Single().Point, MapDirection.North);

	private static Door GetSouthDoor(char[,] mTemplate)
		=> new Door(mTemplate.GetRowItems(mTemplate.GetLength(0) - 1).Where(i => i.Item == '.').Single().Point, MapDirection.South);

	private static Door GetWestDoor(char[,] mTemplate)
		=> new Door(mTemplate.GetColumnItems(0).Where(i => i.Item == '.').Single().Point, MapDirection.West);

	private static Door GetEastDoor(char[,] mTemplate)
		=> new Door(mTemplate.GetColumnItems(mTemplate.GetLength(1) - 1).Where(i => i.Item == '.').Single().Point, MapDirection.East);
}

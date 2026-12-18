using Utils;

var mainboard = File.ReadAllLines("input.txt")
	.Select(MakePretty)
	.ToArray()
	.ToCharArray()
	.Select((p, i) => new Tile(p, i));

FillSolvableTraces(mainboard);

long printTime = GetBoardPrintTime(mainboard);
Console.WriteLine("1: " + printTime);

var lines = GetLines(mainboard).ToList();
var emptyTiles = GetEmptyPoints(mainboard);
while (lines.Count > 1)
{
	var fixedItems = FillLineEnds(mainboard, lines);
	emptyTiles.ExceptWith(fixedItems);
	fixedItems.UnionWith(FillSolvableTraces(mainboard, emptyTiles));
	emptyTiles.ExceptWith(fixedItems);
	if (emptyTiles.Count == 0) break;
	RefreshLines(lines, fixedItems, mainboard);
}

long printTime2 = GetBoardPrintTime(mainboard);
Console.WriteLine("2: " + printTime2);

static List<Point> FillSolvableTraces(Tile[,] mainboard, HashSet<Point>? positionsToCheck = null)
{
	var foundTraces = new List<Point>();
	positionsToCheck??= GetEmptyPoints(mainboard);
	var hasChanceToFind = true;
	while (hasChanceToFind)
	{
		hasChanceToFind = false;
		foreach (var position in positionsToCheck)
		{
			var newTrace = TryDeduceTrace(position, mainboard);
			if (newTrace != null)
			{
				mainboard.SetItem(position, newTrace);
				foundTraces.Add(position);
				hasChanceToFind = true;
			}
		}

		positionsToCheck.ExceptWith(foundTraces);
	}

	return foundTraces;
}

static Tile? FillTracesAtLineEnd(TraceLine line, Tile toFill, Tile[,] mainboard)
{
	var validNeighbours = toFill.Connections
		.Where(i => i.IsWithin(mainboard) && !line.Points.Contains(i) && i != line.OpenStart.Pos && i != line.OpenEnd.Pos)
		.Where(i => mainboard.GetValue(i).ConnectsTo(toFill))
		.ToList();

	if (validNeighbours.Count == 1)
	{
		var trace = Tile.ConnectingAt(toFill.Pos, validNeighbours[0], line.OpenStart == toFill ? line.Start.Pos : line.End.Pos);
		mainboard.SetItem(toFill.Pos, trace);
		return trace;
	}

	return null;
}

static Tile? TryDeduceTrace(Point emptyPlace, Tile[,] mainboard)
{
	var neighbourPos = emptyPlace.GetNeighbours().Where(n => n.IsWithin(mainboard));

	var validCon = neighbourPos
		.Select(n => mainboard.GetValue(n))
		.Where(n => n.CanConnectTo(emptyPlace))
		.ToList();

	if (validCon.Count > 2)
	{
		validCon.RemoveAll(x => x.IsEmpty);
	}

	if (validCon.Count == 2)
	{
		return Tile.ConnectingAt(emptyPlace, validCon[0].Pos, validCon[1].Pos);
	}

	return null;
}

static IEnumerable<TraceLine> GetLines(Tile[,] mainboard)
{
	var toProcess = mainboard.SelectItems().Select(i => i.Item).Where(i => i.IsPipe).Select(i => i.Pos).ToHashSet();
	var next = toProcess.First();

	while (next != null)
	{
		TraceLine line = GetLineAt(mainboard.GetValue(next), mainboard);

		toProcess.ExceptWith(line.Points);
		yield return line;
		next = toProcess.FirstOrDefault();
	}
}

static TraceLine GetLineAt(Tile next, Tile[,] mainboard)
{
	var ends = next.Connections
		.Where(i => mainboard.GetValue(i).IsPipe)
		.Select(i => FollowLine(next, i, mainboard))
		.ToList();

	var line = ends.Count == 2
		? new TraceLine(ends[0].end, ends[1].end, ends[0].nextEmpty, ends[1].nextEmpty, ends.SelectMany(e => e.visited).ToHashSet())
		: ends.Count == 1
			? new TraceLine(next, ends[0].end, mainboard.GetValue(next.Connections.Difference(ends[0].visited).Single()), ends[0].nextEmpty, ends[0].visited)
			: new TraceLine(next, next, mainboard.GetValue(next.Connections.First()), mainboard.GetValue(next.Connections.Skip(1).First()), [next.Pos]);

	return line;
}

static void RefreshLines(List<TraceLine> lines, HashSet<Point> pointsToRefresh, Tile[,] mainboard)
{
	lines.RemoveAll(l => l.IsEndingAtAny(pointsToRefresh));
	while (pointsToRefresh.Count > 0)
	{
		var point = pointsToRefresh.First();
		var line = GetLineAt(mainboard.GetItem(point).Item, mainboard);
		lines.Add(line);
		pointsToRefresh.ExceptWith(line.Points);
	}
}

static (Tile end, Tile nextEmpty, HashSet<Point> visited) FollowLine(Tile start, Point next, Tile[,] mainboard)
{
	var toProcess = mainboard.GetValue(next);
	var visited = new HashSet<Point>() { start.Pos };
	var end = start;
	while (toProcess != null)
	{
		visited.Add(toProcess.Pos);
		end = toProcess;
		toProcess = toProcess.Connections.Difference(visited)
			.Select(p => mainboard.GetValue(p))
			.Where(i => i.IsPipe)
			.SingleOrDefault();
	}

	var nextEmpty = end.Connections.Difference(visited).Single();
	return (end, mainboard.GetValue(nextEmpty), visited.ToHashSet());
}

static HashSet<Point> FillLineEnds(Tile[,] mainboard, List<TraceLine> lines)
{
	var foundTraces = new HashSet<Point>();
	var toProcess = lines.Where(l => l.HasAdjacentEnds).ToList();
	foreach (var line in toProcess)
	{
		var newStart = FillTracesAtLineEnd(line, line.OpenStart, mainboard);
		var newEnd = FillTracesAtLineEnd(line, line.OpenEnd, mainboard);
		if (newStart != null) foundTraces.Add(newStart.Pos);
		if (newEnd != null) foundTraces.Add(newEnd.Pos);
	}

	return foundTraces;
}

static long GetBoardPrintTime(Tile[,] board)
	=> board.SelectItems().Select(x => GetPrintTime(x.Item) * (1 + x.Point.X + 1000 * x.Point.Y)).Sum();

static long GetPrintTime(Tile component)
	=> component.Type switch
	{
		'|' => 2,
		'-' => 3,
		'┌' => 5,
		'┐' => 7,
		'└' => 11,
		'┘' => 13,
		_ => 0
	};

static HashSet<Point> GetEmptyPoints(Tile[,] mainboard)
	=> mainboard.SelectItems().Where(i => i.Item.IsEmpty).Select(i => i.Point).ToHashSet();

static string MakePretty(string input)
	=> input.Replace("F", "┌").Replace("7", "┐").Replace("L", "└").Replace("J", "┘");

public record TraceLine(Tile Start, Tile End, Tile OpenStart, Tile OpenEnd, HashSet<Point> Points)
{
	public bool HasAdjacentEnds => OpenEnd.Pos.ManhattanDistance(OpenStart.Pos) == 1;

	internal bool IsEndingAtAny(HashSet<Point> pointsToCheck)
		=> pointsToCheck.Contains(OpenStart.Pos) || pointsToCheck.Contains(OpenEnd.Pos);
}

public record Tile(Point Pos, char Type)
{
	public static readonly HashSet<char> ConTypes = ['|', '-', '┌', '┐', '└', '┘'];

	public HashSet<Point> Connections = GetConnectingPoints(Pos, Type);
	public bool IsEmpty => Type == '.';
	public bool IsPipe => ConTypes.Contains(Type);

	public bool CanConnectTo(Point point)
		=> Connections.Contains(point);

	public bool ConnectsTo(Tile tile)
		=> CanConnectTo(tile.Pos) && tile.CanConnectTo(Pos);

	internal static Tile ConnectingAt(Point place, Point point1, Point point2)
	{
		var desired = new HashSet<Point>() { point1, point2 };
		return ConTypes
			.Where(ct => GetConnectingPoints(place, ct).SetEquals(desired))
			.Select(ct => new Tile(place, ct))
			.Single();
	}

	public static HashSet<Point> GetConnectingPoints(Point pos, char type)
	{
		return type switch
		{
			'|' => [pos.GetNorthOf(), pos.GetSouthOf()],
			'-' => [pos.GetEastOf(), pos.GetWestOf()],
			'┌' => [pos.GetEastOf(), pos.GetSouthOf()],
			'┐' => [pos.GetWestOf(), pos.GetSouthOf()],
			'└' => [pos.GetNorthOf(), pos.GetEastOf()],
			'┘' => [pos.GetNorthOf(), pos.GetWestOf()],
			'.' => pos.GetNeighbours().ToHashSet(),
			_ => []
		};
	}
}
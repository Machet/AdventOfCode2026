using Utils;

string[] statements = File.ReadAllLines("input.txt");
var knowledge = ParseKnowledgeBase(statements);
knowledge.SolvePositions();

Console.WriteLine("1: " + knowledge.GetCoords("SHOVEL"));
Console.WriteLine("2: " + knowledge.GetCoords("X"));

static Knowledge ParseKnowledgeBase(string[] statements)
{
	var knowledge = new Knowledge();

	foreach (var text in statements)
	{
		var textParts = text.Split(" is ");
		var point = textParts[0];
		var posText = textParts[1];

		if (posText.Contains("at"))
		{
			var coords = posText.Replace("at ", "");
			knowledge.PointAt(point, PointD.Parse(coords));
		}

		if (posText.Contains(" from "))
		{
			var parts = posText.Split(" from ");
			var coords = VectorD.Parse(parts[0]);
			knowledge.DistanceKnown(parts[1], point, coords);
		}

		if (posText.Contains("between "))
		{
			string[] parts = posText.Replace("between ", "").Split(" and ");
			knowledge.PointBetweenKnown(point, parts);
		}
	}

	return knowledge;
}

record Pair(string From, string To)
{
	public Pair Reverse() => new Pair(To, From);
}

record PointBetween(string One, string Between, string Two)
{
	internal bool HasPoint(string name) => One == name || Two == name || Between == name;
}

internal class Knowledge()
{
	internal HashSet<string> _points = new();
	internal Dictionary<Pair, VectorD> _knownDistances = new();
	internal Dictionary<string, PointD> _knownPoints = new();
	internal HashSet<PointBetween> _pointsBetween = new();

	public PointD? GetCoords(string name)
	{
		return _knownPoints.TryGetValue(name, out var coords) ? coords : null;
	}

	internal List<PointBetween> BetweensFor(string item)
	{
		return _pointsBetween.Where(p => p.One == item || p.Between == item).ToList();
	}

	public void PointAt(string name, PointD coord)
	{
		_points.Add(name);
		_knownPoints.TryAdd(name, coord);
	}

	internal void DistanceKnown(string from, string to, VectorD dist)
	{
		_points.AddRange([from, to]);
		_knownDistances.TryAdd(new Pair(from, to), dist);
	}

	internal void PointBetweenKnown(string one, string between, string two)
		=> PointBetweenKnown(between, [one, two]);

	internal void PointBetweenKnown(string point, string[] points)
	{
		_points.AddRange(points.Union([point]));
		RecordPointBetween(new PointBetween(points[0], point, points[1]));
	}

	internal Knowledge Deduplicate()
	{
		var duplicates = _pointsBetween.GroupBy(x => x.One.CompareTo(x.Two) < 0 ? (x.One, x.Two) : (x.Two, x.One))
			.Select(x => x.Select(xx => xx.Between).Distinct())
			.Where(x => x.Count() > 1)
			.Select(x => x.ToHashSet());

		var groups = new List<HashSet<string>>();

		foreach (var duplicateGroup in duplicates)
		{
			var matchingGroup = groups.Where(g => g.Overlaps(duplicateGroup)).SingleOrDefault();
			if (matchingGroup != null)
			{
				matchingGroup.AddRange(duplicateGroup);
			}
			else
			{
				groups.Add(duplicateGroup);
			}
		}

		var replacements = groups
			.SelectMany(g => g.Select(x => (from: x, to: g.First())))
			.ToDictionary(x => x.from, x => x.to);

		var knowledge = new Knowledge();
		var getItem = (string key) => replacements.TryGetValue(key, out var replacement) ? replacement : key;
		foreach (var x in _knownPoints)
		{
			knowledge.PointAt(getItem(x.Key), x.Value);
		}

		foreach (var y in _knownDistances)
		{
			knowledge.DistanceKnown(getItem(y.Key.From), getItem(y.Key.To), y.Value);
		}

		foreach (var z in _pointsBetween)
		{
			knowledge.PointBetweenKnown(getItem(z.One), getItem(z.Between), getItem(z.Two));
		}

		return knowledge;
	}

	public void SolvePositions()
	{
		var pointIndexes = _points.Select((p, i) => (p, i)).ToDictionary(x => x.p, x => x.i);
		var statementCount = _knownPoints.Count + _knownDistances.Count + _pointsBetween.Count;
		var inputx = new decimal[statementCount, _points.Count + 1];
		var inputy = new decimal[statementCount, _points.Count + 1];
		var statementNo = 0;
		var equalsIndex = _points.Count;
		foreach (var point in _knownPoints)
		{
			var index = pointIndexes[point.Key];
			inputx[statementNo, index] = 1;
			inputx[statementNo, equalsIndex] = point.Value.X;
			inputy[statementNo, index] = 1;
			inputy[statementNo, equalsIndex] = point.Value.Y;
			statementNo++;
		}

		foreach (var dist in _knownDistances)
		{
			var fromIndex = pointIndexes[dist.Key.From];
			var toIndex = pointIndexes[dist.Key.To];
			inputx[statementNo, fromIndex] = -1;
			inputx[statementNo, toIndex] = 1;
			inputx[statementNo, equalsIndex] = dist.Value.X;

			inputy[statementNo, fromIndex] = -1;
			inputy[statementNo, toIndex] = 1;
			inputy[statementNo, equalsIndex] = dist.Value.Y;
			statementNo++;
		}

		foreach (var pb in _pointsBetween)
		{
			// 2between - one - two = 0
			var oneIndex = pointIndexes[pb.One];
			var twoIndex = pointIndexes[pb.Two];
			var betweenIndex = pointIndexes[pb.Between];
			inputx[statementNo, oneIndex] = -1;
			inputx[statementNo, twoIndex] = -1;
			inputx[statementNo, betweenIndex] = 2;

			inputy[statementNo, oneIndex] = -1;
			inputy[statementNo, twoIndex] = -1;
			inputy[statementNo, betweenIndex] = 2;
			statementNo++;
		}

		var r = GaussJordan.Elimination(inputx);
		var rr = GaussJordan.Elimination(inputy);
		foreach (var point in _points)
		{
			var index = pointIndexes[point];
			var x = FindSolvedValue(r.Matrix, index, equalsIndex);
			var y = FindSolvedValue(rr.Matrix, index, equalsIndex);
			if (x != null && y != null)
			{
				_knownPoints.TryAdd(point, new PointD(x.Value, y.Value));
			}
		}
	}

	private static decimal? FindSolvedValue(decimal[,] matrix, int index, int equalsIndex)
	{
		var resultIndex = matrix.GetColumnItems(index).Where(v => v.Item != 0).FirstOrDefault();
		if (resultIndex == null) return null;

		var unknownsInRow = matrix.GetRowItems(resultIndex.Point.X).Where(v => v.Point.Y != equalsIndex && Math.Abs(v.Item) > 0.0000000001m).Count();
		if (unknownsInRow != 1) return null;

		return Math.Round(matrix[resultIndex.Point.X, equalsIndex], 10) / 1.0000000000000000000000000000m;
	}

	private void RecordPointBetween(PointBetween pointBetween)
	{
		_pointsBetween.Add(pointBetween);
	}
}

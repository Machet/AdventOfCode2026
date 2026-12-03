using Utils;

var map = File.ReadAllLines("input.txt")
	.ToCharArray();

var trees = map.SelectItems()
	.Where(i => i.Item == '#')
	.Select(i => i.Point)
	.ToHashSet();

int squares1 = GetSquareCount(map, trees);
int squares2 = GetAllSquareCount(map, trees);

Console.WriteLine("1: " + squares1);
Console.WriteLine("2: " + squares2);

static int GetSquareCount(char[,] map, HashSet<Point> trees)
{
	var squares = 0;
	var rowsToCheck = trees
		.GroupBy(p => p.X)
		.Where(g => g.Count() > 1)
		.ToList();

	foreach (var row in rowsToCheck)
	{
		foreach (var pair in row.GenerateAllCombinations())
		{
			var firstRow = row.Key;
			var secondRow = firstRow + Math.Abs(pair.first.Y - pair.second.Y);
			if (firstRow == secondRow || secondRow > map.GetLength(1))
			{
				continue;
			}

			var point3 = new Point(secondRow, pair.first.Y);
			var point4 = new Point(secondRow, pair.second.Y);
			squares += trees.Contains(point3) && trees.Contains(point4) ? 1 : 0;
		}
	}

	return squares;
}

static int GetAllSquareCount(char[,] map, HashSet<Point> trees)
{
	var squarePoints = new HashSet<HashSet<Point>>(HashSet<Point>.CreateSetComparer());

	foreach (var treePair in trees.GenerateAllCombinations())
	{
		var squareToCheck = GenerateSquare(treePair.first, treePair.second);
		if (squareToCheck.All(trees.Contains))
		{
			squarePoints.Add(squareToCheck);
		}
	}

	return squarePoints.Count;
}

static HashSet<Point> GenerateSquare(Point first, Point second)
{
	var vector = second - first;
	var third = second + vector.RotateClockwise90();
	var fourth = third + vector.RotateClockwise90().RotateClockwise90();
	return new HashSet<Point>([first, second, third, fourth]);
}
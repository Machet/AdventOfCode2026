namespace Utils;

public static class ArrayExtensions
{
	public static TR[,] ToSameSizeArray<TA, TR>(this TA[,] map, TR initialValue)
	{
		var newArray = new TR[map.GetLength(0), map.GetLength(1)];
		newArray.FillWith(initialValue);
		return newArray;
	}

	public static char[,] ToCharArray(this string[] strings)
	{
		var lenght = strings.First().Length;
		var result = new char[strings.Count(), lenght];
		for (int i = 0; i < strings.Count(); i++)
		{
			var s = strings.ElementAt(i);

			for (int j = 0; j < lenght; j++)
			{
				result[i, j] = s[j];
			}
		}

		return result;
	}

	public static int[,] ToIntArray(this string[] strings)
	{
		var lenght = strings.First().Length;
		var result = new int[strings.Count(), lenght];
		for (int i = 0; i < strings.Count(); i++)
		{
			var s = strings.ElementAt(i);

			for (int j = 0; j < lenght; j++)
			{
				result[i, j] = int.Parse(s[j].ToString());
			}
		}

		return result;
	}

	public static T[,] Repeat<T>(this T[,] array, int xTimes, int yTimes)
	{
		var xSize = array.GetLength(0);
		var ySize = array.GetLength(1);
		var output = new T[xSize * xTimes, ySize * yTimes];

		for (int i = 0; i < xTimes * xSize; i++)
		{
			for (int j = 0; j < yTimes * ySize; j++)
			{
				output[i, j] = array[i % xSize, j % ySize];
			}
		}

		return output;
	}

	public static T[,] FlipVertical<T>(this T[,] array)
	{
		var xSize = array.GetLength(0);
		var ySize = array.GetLength(1);
		var output = new T[xSize, ySize];

		for (int i = 0; i < xSize; i++)
		{
			for (int j = 0; j < ySize; j++)
			{
				output[xSize - 1 - i, j] = array[i, j];
			}
		}

		return output;
	}

	public static T[,] FlipHorizontal<T>(this T[,] array)
	{
		var xSize = array.GetLength(0);
		var ySize = array.GetLength(1);
		var output = new T[xSize, ySize];

		for (int i = 0; i < xSize; i++)
		{
			for (int j = 0; j < ySize; j++)
			{
				output[i, ySize - j - 1] = array[i, j];
			}
		}

		return output;
	}

	// 1 2 3 4
	// 4 5 6 8
	// a b c d
	//
	// a 4 1
	// b 5 2
	// c 6 3
	// d 8 4
	public static T[,] RotateRight<T>(this T[,] array)
	{
		var xSize = array.GetLength(0);
		var ySize = array.GetLength(1);
		var output = new T[ySize, xSize];

		for (int i = 0; i < xSize; i++)
		{
			for (int j = 0; j < ySize; j++)
			{
				output[ySize - j - 1, i] = array[i, j];
			}
		}

		return output;
	}

	// 1 2 3 4
	// 4 5 6 8
	// a b c d
	//
	// 4 8 d
	// 3 6 c
	// 2 5 b
	// 1 4 a
	public static T[,] RotateLeft<T>(this T[,] array)
	{
		var xSize = array.GetLength(0);
		var ySize = array.GetLength(1);
		var output = new T[ySize, xSize];

		for (int i = 0; i < xSize; i++)
		{
			for (int j = 0; j < ySize; j++)
			{
				output[j, xSize - i - 1] = array[i, j];
			}
		}

		return output;
	}

	public static void Print<T>(this T[,] array, string? separator = null, HashSet<Point>? highlight = null)
	{
		highlight ??= new HashSet<Point>();
		for (int i = 0; i < array.GetLength(0); i++)
		{
			for (int j = 0; j < array.GetLength(1); j++)
			{
				if (highlight.Contains(new Point(i, j)))
				{
					Console.ForegroundColor = ConsoleColor.Red;
					Console.Write(array[i, j]);
					Console.ResetColor();
				}
				else
				{
					Console.Write(array[i, j]);
				}

				if (separator != null) Console.Write(separator);
			}

			Console.WriteLine();
		}
	}

	public static T[,] FillWith<T>(this T[,] array, T item)
	{
		for (int i = 0; i < array.GetLength(0); i++)
		{
			for (int j = 0; j < array.GetLength(1); j++)
			{
				array[i, j] = item;
			}
		}

		return array;
	}

	public static T[,] SetItem<T>(this T[,] array, Point point, T value)
	{
		array[point.X, point.Y] = value;
		return array;
	}

	public static T[,] SetItems<T>(this T[,] array, IEnumerable<Point> points, T value)
	{
		foreach (var point in points)
		{
			array[point.X, point.Y] = value;
		}

		return array;
	}

	public static T[,] SetItems<T>(this T[,] array, IEnumerable<ArrayItem<T>> items)
	{
		foreach (var item in items)
		{
			var point = item.Point;
			array[point.X, point.Y] = item.Item;
		}

		return array;
	}

	public static bool HasEqualValues<T>(this T[,] array, T[,] other)
	{
		if (array.GetLength(0) != other.GetLength(0) || array.GetLength(1) != other.GetLength(1))
		{
			return false;
		}

		for (int i = 0; i < array.GetLength(0); i++)
		{
			for (int j = 0; j < array.GetLength(1); j++)
			{
				var first = array[i, j];
				var second = other[i, j];
				if ((first == null && second != null) || !first!.Equals(second))
				{
					return false;
				}
			}
		}

		return true;
	}

	public static R[,] Select<T, R>(this T[,] items, Func<T, R> f)
	{
		int d0 = items.GetLength(0);
		int d1 = items.GetLength(1);
		R[,] result = new R[d0, d1];

		for (int i = 0; i < d0; i++)
		{
			for (int j = 0; j < d1; j++)
			{
				result[i, j] = f(items[i, j]);
			}
		}

		return result;
	}

	public static R[,] Select<T, R>(this T[,] items, Func<Point, T, R> f)
	{
		int d0 = items.GetLength(0);
		int d1 = items.GetLength(1);
		R[,] result = new R[d0, d1];

		for (int i = 0; i < d0; i++)
		{
			for (int j = 0; j < d1; j++)
			{
				result[i, j] = f(new Point(i, j), items[i, j]);
			}
		}

		return result;
	}

	public static IEnumerable<T> Select<T>(this T[,] items, IEnumerable<Point> points)
	{
		foreach (var point in points)
		{
			if (point.IsWithin(items))
			{
				yield return items[point.X, point.Y];
			}
		}
	}

	public static IEnumerable<ArrayItem<T>> SelectItems<T>(this T[,] items)
	{
		for (int x = 0; x < items.GetLength(0); x++)
		{
			for (int y = 0; y < items.GetLength(1); y++)
			{
				yield return new ArrayItem<T>(new Point(x, y), items[x, y]);
			}
		}
	}

	public static IEnumerable<ArrayItem<T>> ItemsOnPosition<T>(this T[,] items, IEnumerable<Point> points)
	{
		foreach (var point in points)
		{
			if (point.IsWithin(items))
			{
				yield return new ArrayItem<T>(point, items[point.X, point.Y]);
			}
		}
	}

	public static ArrayItem<T> GetItem<T>(this T[,] array, int x, int y)
		=> GetItem(array, new Point(x, y));

	public static ArrayItem<T> GetItem<T>(this T[,] array, Point point)
	{
		if (!point.IsWithin(array)) throw new Exception();
		return new ArrayItem<T>(point, array[point.X, point.Y]);
	}

	public static ArrayItem<T>? FindItem<T>(this T[,] array, Point point)
	{
		return point.IsWithin(array)
		 ? new ArrayItem<T>(point, array[point.X, point.Y])
		 : null;
	}

	public static T GetValue<T>(this T[,] array, Point point)
	{
		if (!point.IsWithin(array)) throw new Exception();
		return array[point.X, point.Y];
	}

	public static T? FindValue<T>(this T[,] array, Point point) where T : struct
	{
		if (!point.IsWithin(array)) return null;
		return array[point.X, point.Y];
	}

	public static IEnumerable<T> GetColumn<T>(this T[,] array, int columnNumber)
	{
		return Enumerable.Range(0, array.GetLength(0)).Select(x => array[x, columnNumber]);
	}

	public static IEnumerable<T> GetRow<T>(this T[,] array, int rowNumber)
	{
		return Enumerable.Range(0, array.GetLength(1)).Select(x => array[rowNumber, x]);
	}

	public static IEnumerable<ArrayItem<T>> GetColumnItems<T>(this T[,] array, int columnNumber)
	{
		return Enumerable.Range(0, array.GetLength(0)).Select(x => new ArrayItem<T>(new Point(x, columnNumber), array[x, columnNumber]));
	}

	public static IEnumerable<ArrayItem<T>> GetRowItems<T>(this T[,] array, int rowNumber)
	{
		return Enumerable.Range(0, array.GetLength(1)).Select(x => new ArrayItem<T>(new Point(rowNumber, x), array[rowNumber, x]));
	}

	public static IEnumerable<T> Flatten<T>(this T[,] items)
	{
		int d0 = items.GetLength(0);
		int d1 = items.GetLength(1);

		for (int i = 0; i < d0; i++)
		{
			for (int j = 0; j < d1; j++)
			{
				yield return items[i, j];
			}
		}
	}

	public static IEnumerable<Point> GetNeighbours<T>(this T[,] array, Point point, bool includeDiagonal = false)
	{
		return GenerateNeighbours(point, includeDiagonal)
			.Where(p => p.IsWithin(array))
			.ToList();
	}

	public static IEnumerable<T> GetNeighbourValues<T>(this T[,] array, Point point, bool includeDiagonal)
	{
		return array.Select(GenerateNeighbours(point, includeDiagonal));
	}

	public static IEnumerable<ArrayItem<T>> GetNeighbourItems<T>(this T[,] array, Point point, bool includeDiagonal = false)
	{
		return array.ItemsOnPosition(GenerateNeighbours(point, includeDiagonal));
	}

	public static IEnumerable<ArrayItem<T>> FindArrayItem<T>(this T[,] array, T element)
	{
		for (int i = 0; i < array.GetLength(0); i++)
			for (int j = 0; j < array.GetLength(1); j++)
			{
				if (array[i, j].Equals(element)) yield return new ArrayItem<T>(new Point(i, j), element);
			}
	}

	public static IEnumerable<ArrayItem<T>> FindArrayItemInRow<T>(this T[,] array, T element, int row)
	{
		for (int j = 0; j < array.GetLength(1); j++)
		{
			if (array[row, j].Equals(element)) yield return new ArrayItem<T>(new Point(row, j), element);
		}
	}

	public static ArrayItem<T>? GetInDirection<T>(this T[,] array, Point point, string dir)
	{
		return dir switch
		{
			"N" => GetNorthOf(array, point),
			"S" => GetSouthOf(array, point),
			"W" => GetWestOf(array, point),
			"E" => GetEastOf(array, point),
			"SE" => GetSouthOf(array, GetEastOf(array, point)?.Point),
			"NE" => GetNorthOf(array, GetEastOf(array, point)?.Point),
			"SW" => GetSouthOf(array, GetWestOf(array, point)?.Point),
			"NW" => GetNorthOf(array, GetWestOf(array, point)?.Point),
			_ => throw new ArgumentException()
		};
	}

	public static ArrayItem<T>? GetNorthOf<T>(this T[,] array, Point? point)
	{
		if (point == null)
		{
			return null;
		}

		if (point.X <= 0)
		{
			return null;
		}

		return array.GetItem(point.X - 1, point.Y);
	}

	public static ArrayItem<T>? GetSouthOf<T>(this T[,] array, Point? point)
	{
		if (point == null)
		{
			return null;
		}

		if (point.X >= array.GetLength(0) - 1)
		{
			return null;
		}

		return array.GetItem(point.X + 1, point.Y);
	}

	public static ArrayItem<T>? GetWestOf<T>(this T[,] array, Point? point)
	{
		if (point == null)
		{
			return null;
		}

		if (point.Y <= 0)
		{
			return null;
		}

		return array.GetItem(point.X, point.Y - 1);
	}

	public static ArrayItem<T>? GetEastOf<T>(this T[,] array, Point? point)
	{
		if (point == null)
		{
			return null;
		}

		if (point.Y >= array.GetLength(1) - 1)
		{
			return null;
		}

		return array.GetItem(point.X, point.Y + 1);
	}

	private static IEnumerable<Point> GenerateNeighbours(Point point, bool includeDiagonal)
	{
		// 0 0 0
		// 0 p 0
		// 0 0 0
		yield return new Point(point.X - 1, point.Y);
		yield return new Point(point.X + 1, point.Y);
		yield return new Point(point.X, point.Y - 1);
		yield return new Point(point.X, point.Y + 1);

		if (includeDiagonal)
		{
			yield return new Point(point.X - 1, point.Y - 1);
			yield return new Point(point.X - 1, point.Y + 1);
			yield return new Point(point.X + 1, point.Y - 1);
			yield return new Point(point.X + 1, point.Y + 1);
		}
	}
}

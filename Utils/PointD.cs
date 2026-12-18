
namespace Utils;

public record PointD(decimal X, decimal Y)
{
	public static VectorD operator *(PointD a, int value) => new VectorD(a.X * value, a.Y * value);
	public static VectorD operator +(PointD a, PointD b) => new VectorD(a.X + b.X, a.Y + b.Y);
	public static VectorD operator -(PointD a, PointD b) => new VectorD(a.X - b.X, a.Y - b.Y);
	public static PointD operator +(PointD point, VectorD vec) => new PointD(point.X + vec.X, point.Y + vec.Y);
	public static PointD operator -(PointD point, VectorD vec) => new PointD(point.X - vec.X, point.Y - vec.Y);

	public static PointD Parse(string text)
	{
		var parts = text.Split(",");
		return new PointD(decimal.Parse(parts[0]), decimal.Parse(parts[1]));
	}

	public override string ToString()
	{
		return $"{X},{Y}";
	}
}
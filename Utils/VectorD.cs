namespace Utils;

public record VectorD(decimal X, decimal Y)
{
	public VectorD RotateClockwise90() => new VectorD(Y, -X);
	public VectorD RotateCounterClockwise90() => new VectorD(-Y, X);

	public static VectorD operator +(VectorD a, VectorD b) => new VectorD(a.X + b.X, a.Y + b.Y);
	public static VectorD operator -(VectorD a) => new VectorD(-a.X, -a.Y);
	public static VectorD operator *(VectorD a, decimal x) => new VectorD(a.X * x, a.Y * x);

	public static VectorD Parse(string text)
	{
		var parts = text.Split(",");
		return new VectorD(decimal.Parse(parts[0]), decimal.Parse(parts[1]));
	}
}

namespace Utils;

public record Vector(int X, int Y)
{
	public Vector RotateClockwise90() => new Vector(Y, -X);
	public Vector RotateCounterClockwise90() => new Vector(-Y, X);

	public static Vector operator +(Vector a, Vector b) => new Vector(a.X + b.X, a.Y + b.Y);
	public static Vector operator *(Vector a, int x) => new Vector(a.X * x, a.Y * x);
}

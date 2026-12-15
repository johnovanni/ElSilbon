namespace ElSilbon.Core;

/// <summary>
/// A place or direction on the ground, in meters. X is east, Y is north.
/// Headings are in radians: 0 is north and they grow clockwise.
/// </summary>
public readonly record struct Vec2(double X, double Y)
{
    public double Length => Math.Sqrt(X * X + Y * Y);

    public double DistanceTo(Vec2 other) => (other - this).Length;

    public double HeadingTo(Vec2 other) => Math.Atan2(other.X - X, other.Y - Y);

    public Vec2 Normalized() => Length is var l && l > 0 ? this * (1 / l) : this;

    public double Dot(Vec2 other) => X * other.X + Y * other.Y;

    public static Vec2 FromHeading(double radians) => new(Math.Sin(radians), Math.Cos(radians));

    /// <summary>The same angle, between minus half a turn and half a turn.</summary>
    public static double WrapAngle(double radians) => Math.IEEERemainder(radians, 2 * Math.PI);

    public static Vec2 operator +(Vec2 a, Vec2 b) => new(a.X + b.X, a.Y + b.Y);

    public static Vec2 operator -(Vec2 a, Vec2 b) => new(a.X - b.X, a.Y - b.Y);

    public static Vec2 operator *(Vec2 a, double k) => new(a.X * k, a.Y * k);
}

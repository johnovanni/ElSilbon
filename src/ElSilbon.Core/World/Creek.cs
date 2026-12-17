namespace ElSilbon.Core;

/// <summary>
/// A caño: a small creek of the llano that crosses the road and the trail of one stretch, and runs into the river. It is too deep to wade.
/// A fallen log crosses it on the trail, and a ford of stepping stones on the road.
/// </summary>
/// <param name="Water">Its middle, from its beginning beyond the road to its mouth in the river.</param>
/// <param name="Log">The middle of the log, where the trail crosses.</param>
/// <param name="LogHeading">Which way the log lies: along the trail.</param>
/// <param name="Ford">The middle of the ford, where the road crosses.</param>
public sealed record Creek(RoadPath Water, double HalfWidth, Vec2 Log, double LogHeading, Vec2 Ford)
{
    public const double LogHalfWidth = 0.6, FordHalfWidth = 2;

    private readonly (Vec2 Low, Vec2 High) _box = Box(Water, HalfWidth + 12);

    public double LogHalfLength => HalfWidth + 1.5;

    /// <summary>In the water, or this near to it, and not on the log or the ford.</summary>
    /// <param name="mounted">An animal won't walk a log.</param>
    public bool Holds(Vec2 p, double around = 0, bool mounted = false) =>
        p.X >= _box.Low.X && p.X <= _box.High.X && p.Y >= _box.Low.Y && p.Y <= _box.High.Y
        && Water.Nearest(p).Distance < HalfWidth + around && (mounted || !IsOnLog(p)) && !IsOnFord(p);

    public bool IsOnLog(Vec2 p)
    {
        Vec2 along = Vec2.FromHeading(LogHeading), from = p - Log;
        double on = from.Dot(along), aside = Math.Abs(from.Dot(new Vec2(along.Y, -along.X)));
        return Math.Abs(on) <= LogHalfLength && aside <= LogHalfWidth;
    }

    public bool IsOnFord(Vec2 p) => p.DistanceTo(Ford) <= HalfWidth + FordHalfWidth && IsOnFordLine(p);

    /// <summary>Which bank a place is on: 1 or -1. 0 in the water itself.</summary>
    public int SideOf(Vec2 p)
    {
        (double distance, double along) = Water.Nearest(p);
        if (distance < HalfWidth)
            return 0;
        Vec2 right = Vec2.FromHeading(Water.HeadingAt(along) + Math.PI / 2);
        return (p - Water.PointAt(along)).Dot(right) >= 0 ? 1 : -1;
    }

    /// <summary>The stones lie in a band across the water, as wide as the ford.</summary>
    private bool IsOnFordLine(Vec2 p)
    {
        (_, double along) = Water.Nearest(Ford);
        Vec2 down = Vec2.FromHeading(Water.HeadingAt(along));
        return Math.Abs((p - Ford).Dot(down)) <= FordHalfWidth;
    }

    private static (Vec2, Vec2) Box(RoadPath water, double room) =>
        (new Vec2(water.Points.Min(p => p.X) - room, water.Points.Min(p => p.Y) - room), new Vec2(water.Points.Max(p => p.X) + room, water.Points.Max(p => p.Y) + room));
}

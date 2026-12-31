namespace ElSilbon.Core;

/// <summary>A line of points to walk along. Distances along it are in meters from its start.</summary>
public sealed class RoadPath
{
    private const int PerChunk = 12;
    private readonly Vec2[] _points;
    private readonly double[] _along;
    private readonly (Vec2 Middle, double Radius)[] _chunks;

    public RoadPath(IReadOnlyList<Vec2> points)
    {
        _points = [.. points];
        _along = new double[_points.Length];
        for (int i = 1; i < _points.Length; i++)
            _along[i] = _along[i - 1] + _points[i].DistanceTo(_points[i - 1]);
        _chunks = new (Vec2, double)[(_points.Length - 2) / PerChunk + 1];
        for (int c = 0; c < _chunks.Length; c++)
        {
            Vec2[] part = _points[(c * PerChunk)..Math.Min(_points.Length, (c + 1) * PerChunk + 1)];
            Vec2 middle = part[part.Length / 2];
            _chunks[c] = (middle, part.Max(p => p.DistanceTo(middle)));
        }
    }

    public double Length => _along[^1];

    public IReadOnlyList<Vec2> Points => _points;

    public Vec2 PointAt(double along)
    {
        int i = SegmentAt(along);
        double length = _along[i + 1] - _along[i];
        double t = length > 0 ? Math.Clamp((along - _along[i]) / length, 0, 1) : 0;
        return _points[i] + (_points[i + 1] - _points[i]) * t;
    }

    public double HeadingAt(double along)
    {
        int i = SegmentAt(along);
        return _points[i].HeadingTo(_points[i + 1]);
    }

    /// <summary>
    /// A place on the path as something long and slow follows it: the middle of the piece from <paramref name="bend"/> meters before to as many after, and the way
    /// from one end of that piece to the other. The path has corners. This has none, and it always moves the way it points.
    /// </summary>
    public (Vec2 Place, double Heading) Smooth(double along, double bend)
    {
        double from = Math.Max(0, along - bend), to = Math.Min(Length, along + bend);
        Vec2 start = PointAt(from), at = start, sum = default;
        double done = from;
        for (int i = SegmentAt(from) + 1; done < to; i++)
        {
            double end = i < _points.Length ? Math.Min(_along[i], to) : to;
            Vec2 next = end < to ? _points[i] : PointAt(to);
            sum += (at + next) * ((end - done) / 2);
            (at, done) = (next, end);
        }

        return (sum * (1 / (to - from)), start.HeadingTo(at));
    }

    /// <summary>The nearest place on the path: how far away it is, and how far along.</summary>
    /// <param name="within">Nothing farther off than this is of interest, and then the distance is this. It saves most of the measuring.</param>
    public (double Distance, double Along) Nearest(Vec2 p, double within = double.MaxValue)
    {
        double best = within, along = 0;
        for (int c = 0; c < _chunks.Length; c++)
        {
            if (_chunks[c].Middle.DistanceTo(p) - _chunks[c].Radius >= best)
                continue;
            for (int i = c * PerChunk; i < Math.Min(_points.Length - 1, (c + 1) * PerChunk); i++)
            {
                Vec2 a = _points[i], ab = _points[i + 1] - a;
                double square = ab.Dot(ab), t = square > 0 ? Math.Clamp((p - a).Dot(ab) / square, 0, 1) : 0;
                double distance = p.DistanceTo(a + ab * t);
                if (distance < best)
                    (best, along) = (distance, _along[i] + t * (_along[i + 1] - _along[i]));
            }
        }

        return (best, along);
    }

    private int SegmentAt(double along)
    {
        int i = Array.BinarySearch(_along, along);
        if (i < 0)
            i = ~i - 1;
        return Math.Clamp(i, 0, _points.Length - 2);
    }
}

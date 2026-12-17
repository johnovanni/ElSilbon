namespace ElSilbon.Core;

/// <summary>A house in a village, or Juan's own. Nobody walks through its walls.</summary>
/// <param name="Door">The middle of its front wall.</param>
/// <param name="Facing">The heading in which the door looks.</param>
/// <param name="Look">How it is painted.</param>
/// <param name="Height">To the ridge, about.</param>
public sealed record House(Vec2 Door, double Facing, int Look, double Height)
{
    public const int Looks = 3;

    /// <summary>The look of Juan's own house.</summary>
    public const int HomeLook = 3;

    /// <summary>The look of a lone hut with nobody in it.</summary>
    public const int EmptyLook = 4;

    public double HalfWidth => Height * 0.523;

    public double Depth => Height * 0.733;

    public bool Contains(Vec2 p, double around = 0) => Outside(p, around) != p;

    /// <summary>The same place, or the nearest one that is not inside.</summary>
    /// <param name="around">How far from the walls it must be.</param>
    public Vec2 Outside(Vec2 p, double around)
    {
        Vec2 ahead = Vec2.FromHeading(Facing), right = Vec2.FromHeading(Facing + Math.PI / 2), from = p - Door;
        double before = around - from.Dot(ahead), behind = from.Dot(ahead) + Depth + around;
        double onRight = HalfWidth + around - from.Dot(right), onLeft = HalfWidth + around + from.Dot(right);
        double least = Math.Min(Math.Min(before, behind), Math.Min(onRight, onLeft));
        if (least <= 1e-9)
            return p;
        return p + (least == before ? ahead * before : least == behind ? ahead * -behind : least == onRight ? right * onRight : right * -onLeft);
    }

    /// <summary>The corners, this far out from the walls.</summary>
    public IEnumerable<Vec2> Corners(double around)
    {
        Vec2 ahead = Vec2.FromHeading(Facing), right = Vec2.FromHeading(Facing + Math.PI / 2);
        foreach (double along in new[] { around, -Depth - around })
            foreach (double aside in new[] { -HalfWidth - around, HalfWidth + around })
                yield return Door + ahead * along + right * aside;
    }

    /// <summary>Whether the house stands between these two places.</summary>
    public bool Blocks(Vec2 a, Vec2 b, double around)
    {
        Vec2 ahead = Vec2.FromHeading(Facing), right = Vec2.FromHeading(Facing + Math.PI / 2), from = a - Door, way = b - a;
        double enter = 0, leave = 1;
        foreach ((double at, double by, double least, double most) in new[]
                 {
                     (from.Dot(ahead), way.Dot(ahead), -Depth - around, around), (from.Dot(right), way.Dot(right), -HalfWidth - around, HalfWidth + around),
                 })
        {
            if (Math.Abs(by) < 1e-9)
            {
                if (at <= least || at >= most)
                    return false;
                continue;
            }

            (double first, double second) = ((least - at) / by, (most - at) / by);
            (enter, leave) = (Math.Max(enter, Math.Min(first, second)), Math.Min(leave, Math.Max(first, second)));
        }

        return leave - enter > 1e-6;
    }

    /// <summary>A ring of houses round each village, with gaps where the roads go, and one house at home.</summary>
    /// <param name="riverSide">1 if the river passes on the right of the way home, -1 on the left, 0 if there is none.</param>
    public static IReadOnlyList<House> Around(ulong seed, IReadOnlyList<Stretch> stretches, IReadOnlyList<Place> places, int riverSide = 0)
    {
        var houses = new List<House>();
        for (int index = 0; index < places.Count; index++)
        {
            Place place = places[index];
            double[] ways = WaysOut(stretches, index);
            if (place.IsHome)
            {
                houses.Add(new House(place.Position - Vec2.FromHeading(ways[0]) * 9, ways[0], HomeLook, 7.5));
                continue;
            }

            SeededRandom random = new SeededRandom(seed).Fork(place.Name);
            for (int i = 0; i < 12; i++)
            {
                double angle = i * Math.PI / 6 + 0.2;
                bool isInRiver = riverSide != 0 && ways.Any(w => Math.Abs(Vec2.WrapAngle(angle - ToRiver(w, w == ways[^1]))) < 1.05);
                if (!isInRiver && ways.Min(w => Math.Abs(Vec2.WrapAngle(angle - w))) > 0.5)
                    houses.Add(new House(place.Position + Vec2.FromHeading(angle) * random.Range(17, 22), angle + Math.PI, (int)random.Range(0, Looks), random.Range(5, 6.2)));
            }
        }

        return houses;

        // The way back looks the other way, and the river is on its other side.
        double ToRiver(double way, bool isOnward) => (isOnward ? way : way + Math.PI) + riverSide * Math.PI / 2;
    }

    /// <summary>The headings of the roads that leave this place: back first, and then onward.</summary>
    public static double[] WaysOut(IReadOnlyList<Stretch> stretches, int place)
    {
        var ways = new List<double>();
        if (place > 0)
            ways.Add(stretches[place - 1].Main.HeadingAt(1e9) + Math.PI);
        if (place < stretches.Count)
            ways.Add(stretches[place].Main.HeadingAt(0));
        return [.. ways];
    }
}

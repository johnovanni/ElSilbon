namespace ElSilbon.Core;

/// <summary>Makes the map of a night from a seed.</summary>
public static class WorldGenerator
{
    private const double Step = 4;
    private const double StraightLength = 200;
    private static readonly string[] Names = ["La Ceiba", "El Samán", "Las Garzas", "El Morrocoy", "El Merey"];

    public static World Create(ulong seed, int stretches, GameBalance? balance = null)
    {
        SeededRandom random = new SeededRandom(seed).Fork("roads");
        var made = new List<Stretch>();
        var places = new List<Place> { new(Names[0], new Vec2(0, 0), false) };
        double heading = 0;
        // The river keeps to one side of the whole way, and the roads swing to the other.
        int riverSide = new SeededRandom(seed).Fork("river").NextDouble() < 0.5 ? -1 : 1;
        bool straightFirst = random.NextDouble() < 0.5;
        EncounterKind[] deck = EncounterDeck.Deal(new SeededRandom(seed).Fork("deck"), stretches, straightFirst);
        for (int i = 0; i < stretches; i++)
        {
            heading = Math.Clamp(heading + random.Range(-0.5, 0.5), -0.6, 0.6);
            EncounterKind encounter = deck[i];
            Stretch stretch = MakeStretch(i, places[^1].Position, heading, encounter, -riverSide, random);
            made.Add(stretch);
            bool isHome = i == stretches - 1;
            places.Add(new Place(isHome ? "Home" : Names[(i + 1) % Names.Length], stretch.Main.PointAt(stretch.Main.Length), isHome));
        }

        balance ??= GameBalance.For(Difficulty.Normal);
        RoadPath river = River(made, places, riverSide, balance);
        for (int i = 0; i < made.Count; i++)
            if (made[i].Encounter == EncounterKind.Cano)
                // Where no caño fits, he stands in the road instead.
                made[i] = Creek(made[i], places, river, riverSide, balance, new SeededRandom(seed).Fork($"creek {i}")) is { } creek
                    ? made[i] with { Creek = creek } : made[i] with { Encounter = EncounterKind.StandingInRoad };
        var huts = new List<Hut>();
        for (int i = 0; i < made.Count; i++)
            if (made[i].Encounter == EncounterKind.EmptyHouse)
            {
                SeededRandom near = new SeededRandom(seed).Fork($"hut {i}");
                Hut? road = HutBeside(made[i], false, river, riverSide, places, balance, near), trail = HutBeside(made[i], true, river, riverSide, places, balance, near);
                if (road is null || trail is null)
                    made[i] = made[i] with { Encounter = EncounterKind.StandingInRoad };
                else
                    huts.AddRange([road, trail]);
            }

        return new World(seed, made, places, balance, river, riverSide, huts);
    }

    // Both ways start and end on the same line. Each is drawn as a list of headings whose second half mirrors the
    // first, so it always comes back to that line. The trail weaves gently; the road swings wide to one side.
    private static Stretch MakeStretch(int index, Vec2 from, double heading, EncounterKind encounter, double side, SeededRandom random)
    {
        double fork = random.Range(110, 150), between = random.Range(685, 730);
        double straight = encounter == EncounterKind.LongStraight ? StraightLength : 0;

        double weave = random.Range(0.35, 0.5);
        int bends = random.NextDouble() < 0.5 ? 1 : 2;
        double[] trailShape = Headings(400, x => -side * weave * Math.Sin(2 * Math.PI * bends * x), 0);
        double trailLength = between / MeanCosine(trailShape);

        double roadLength = random.Range(1340, 1460) - 2 * fork;
        double wobble = random.Range(0.08, 0.2);
        int wobbles = random.NextDouble() < 0.5 ? 1 : 2;
        double low = 0, high = 1.7;
        double[] RoadShape(double swing) => Headings(400, x => side * (swing * Plateau(x) + wobble * Math.Sin(2 * Math.PI * wobbles * x)), straight / roadLength);
        for (int i = 0; i < 40; i++)
        {
            double middle = (low + high) / 2;
            if (MeanCosine(RoadShape(middle)) * roadLength > between)
                low = middle;
            else
                high = middle;
        }

        var main = new RoadPath(Walk(from, heading, fork, RoadShape(low), roadLength));
        var trail = new RoadPath(Walk(from, heading, fork, trailShape, trailLength));
        (double, double)? where = straight > 0 ? (main.Length / 2 - straight / 2, main.Length / 2 + straight / 2) : null;
        return new Stretch(index, main, trail, fork, encounter, where);
    }

    /// <summary>
    /// The river passes each village at its edge, and between them keeps well away from road and trail. It comes from before the first village and goes on past the last.
    /// </summary>
    private static RoadPath River(List<Stretch> stretches, List<Place> places, int side, GameBalance balance)
    {
        const double step = 8, beyond = 400, room = 45, least = 100, level = 30, corner = 20;
        double near = balance.RiverFromVillage;
        var points = new List<Vec2>();
        Vec2 asideBefore = default;
        for (int i = 0; i < stretches.Count; i++)
        {
            Vec2 from = places[i].Position, to = places[i + 1].Position, ahead = (to - from).Normalized();
            Vec2 aside = new Vec2(ahead.Y, -ahead.X) * side;
            double length = from.DistanceTo(to);
            double far = Math.Max(least, stretches[i].Main.Points.Concat(stretches[i].Trail.Points).Max(p => (p - from).Dot(aside)) + room);
            // At a village the direction changes. There it passes one point between the two.
            if (i > 0)
                points.Add(from + (aside + asideBefore).Normalized() * near);
            asideBefore = aside;
            for (double s = i == 0 ? -beyond : corner; s < (i == stretches.Count - 1 ? length + beyond : length - corner + 0.1); s += step)
            {
                double fromVillage = Math.Min(Math.Abs(s), Math.Abs(length - s));
                points.Add(from + ahead * s + aside * (near + (far - near) * Smooth((fromVillage - level) / (0.2 * length))));
            }
        }

        // Water doesn't turn corners.
        for (int round = 0; round < 6; round++)
            points = [points[0], .. Enumerable.Range(1, points.Count - 2).Select(k => (points[k - 1] + points[k] * 2 + points[k + 1]) * 0.25), points[^1]];
        return new RoadPath(points);
    }

    /// <summary>
    /// A caño from beyond the road, across the road and the trail, to the river. It must cross each once, near their middles, and keep away from the villages.
    /// </summary>
    private static Creek? Creek(Stretch stretch, List<Place> places, RoadPath river, int riverSide, GameBalance b, SeededRandom random)
    {
        const double step = 4, beyond = 170;
        double half = b.CreekHalfWidth;
        for (int attempt = 0; attempt < 16; attempt++)
        {
            double a = stretch.Main.Length * random.Range(0.42, 0.58), t = stretch.Trail.Length * random.Range(0.42, 0.58);
            Vec2 road = stretch.Main.PointAt(a), trail = stretch.Trail.PointAt(t);
            Vec2 away = Vec2.FromHeading(stretch.Main.HeadingAt(a) - riverSide * Math.PI / 2);
            Vec2 mouth = river.PointAt(river.Nearest(trail).Along);
            var points = new List<Vec2>();
            Vec2[] corners = [road + away * beyond, road, trail, mouth];
            for (int k = 1; k < corners.Length; k++)
                for (double s = 0; s < corners[k - 1].DistanceTo(corners[k]); s += step)
                    points.Add(corners[k - 1] + (corners[k] - corners[k - 1]).Normalized() * s);
            points.Add(mouth);
            for (int round = 0; round < 3; round++)
                points = [points[0], .. Enumerable.Range(1, points.Count - 2).Select(k => (points[k - 1] + points[k] * 2 + points[k + 1]) * 0.25), points[^1]];
            var water = new RoadPath(points);
            if (Crossing(water, stretch.Main, half) is not { } ford || Crossing(water, stretch.Trail, half) is not { } log
                || places.Any(p => water.Nearest(p.Position).Distance < b.LampReach + 35) || stretch.Main.Nearest(points[0]).Distance < 150)
                continue;
            return new Creek(water, half, stretch.Trail.PointAt(log), stretch.Trail.HeadingAt(log), stretch.Main.PointAt(ford));
        }

        return null;
    }

    /// <summary>A dark hut 10 m beside the road or the trail, away from the river, its door toward the way.</summary>
    private static Hut? HutBeside(Stretch stretch, bool onTrail, RoadPath river, int riverSide, List<Place> places, GameBalance b, SeededRandom random)
    {
        RoadPath way = onTrail ? stretch.Trail : stretch.Main, other = onTrail ? stretch.Main : stretch.Trail;
        for (int attempt = 0; attempt < 20; attempt++)
        {
            double along = way.Length * random.Range(0.36, 0.64);
            Vec2 away = Vec2.FromHeading(way.HeadingAt(along) - riverSide * Math.PI / 2 * (attempt % 2 == 0 ? 1 : -1));
            Vec2 door = way.PointAt(along) + away * 10;
            var house = new House(door, Math.Atan2(-away.X, -away.Y), House.EmptyLook, 4.6);
            Vec2[] corners = [.. house.Corners(1)];
            if (corners.Append(door).Any(c => way.Nearest(c).Distance < b.RoadHalfWidth + 1.5 || other.Nearest(c).Distance < b.RoadHalfWidth + 4
                    || river.Nearest(c).Distance < b.RiverHalfWidth + 3 || (stretch.Creek is { } creek && creek.Water.Nearest(c).Distance < creek.HalfWidth + 4))
                || places.Any(p => p.Position.DistanceTo(door) < b.LampReach + 60))
                continue;
            Vec2 ahead = Vec2.FromHeading(house.Facing), aside = Vec2.FromHeading(house.Facing + Math.PI / 2);
            return new Hut(stretch.Index, onTrail, house, door + ahead * 1.6 + aside * 0.4, door + ahead * 0.8 - aside * 0.9);
        }

        return null;
    }

    /// <summary>Where along the way it crosses the water, if it does so once, near the way's middle.</summary>
    private static double? Crossing(RoadPath water, RoadPath way, double half)
    {
        (int times, double first, double last, bool was) = (0, -1, -1, false);
        for (double s = 0; s < way.Length; s += 0.5)
        {
            bool wet = water.Nearest(way.PointAt(s)).Distance < half;
            if (wet && !was)
                (times, first) = (times + 1, s);
            if (!wet && was)
                last = s;
            was = wet;
        }

        double middle = (first + last) / 2;
        return times == 1 && last > first && middle > way.Length * 0.3 && middle < way.Length * 0.7 ? middle : null;
    }

    /// <summary>Rises over the first quarter, stays, and falls over the last third.</summary>
    private static double Plateau(double x) => Smooth(x / 0.28) * Smooth((1 - x) / 0.36);

    private static double Smooth(double x) => Math.Clamp(x, 0, 1) is var c ? c * c * (3 - 2 * c) : 0;

    /// <param name="half">The heading over the first half, from 0 to 1. The second half is its mirror.</param>
    /// <param name="straight">The share of the way, in its middle, that goes straight on.</param>
    private static double[] Headings(int count, Func<double, double> half, double straight)
    {
        var result = new double[count];
        double bend = (1 - straight) / 2;
        for (int i = 0; i < count; i++)
        {
            double t = (i + 0.5) / count;
            result[i] = t < bend ? half(t / bend) : t > 1 - bend ? -half((1 - t) / bend) : 0;
        }

        return result;
    }

    private static double MeanCosine(double[] headings) => headings.Average(Math.Cos);

    private static List<Vec2> Walk(Vec2 from, double heading, double fork, double[] shape, double length)
    {
        Vec2 ahead = Vec2.FromHeading(heading);
        var points = new List<Vec2>();
        for (double s = 0; s < fork; s += Step)
            points.Add(from + ahead * s);
        Vec2 at = from + ahead * fork;
        points.Add(at);
        double step = length / shape.Length;
        foreach (double turn in shape)
            points.Add(at += Vec2.FromHeading(heading + turn) * step);
        for (double s = Step; s < fork; s += Step)
            points.Add(at + ahead * s);
        points.Add(at + ahead * fork);
        return points;
    }
}

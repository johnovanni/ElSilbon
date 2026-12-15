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
        bool straightFirst = random.NextDouble() < 0.5;
        for (int i = 0; i < stretches; i++)
        {
            heading = Math.Clamp(heading + random.Range(-0.5, 0.5), -0.6, 0.6);
            EncounterKind encounter = (i % 2 == 0) == straightFirst ? EncounterKind.LongStraight : EncounterKind.StandingInRoad;
            Stretch stretch = MakeStretch(i, places[^1].Position, heading, encounter, random);
            made.Add(stretch);
            bool isHome = i == stretches - 1;
            places.Add(new Place(isHome ? "Home" : Names[(i + 1) % Names.Length], stretch.Main.PointAt(stretch.Main.Length), isHome));
        }

        return new World(seed, made, places, balance ?? GameBalance.For(Difficulty.Normal));
    }

    // Both ways start and end on the same line. Each is drawn as a list of headings whose second half mirrors the
    // first, so it always comes back to that line. The trail weaves gently; the road swings wide to one side.
    private static Stretch MakeStretch(int index, Vec2 from, double heading, EncounterKind encounter, SeededRandom random)
    {
        double fork = random.Range(110, 150), between = random.Range(685, 730);
        double side = random.NextDouble() < 0.5 ? -1 : 1;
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

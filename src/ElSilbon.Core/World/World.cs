namespace ElSilbon.Core;

public enum Terrain { Road, Trail, Jungle, Village, ThickJungle, Water }

/// <summary>The map of one night: places joined by stretches of road and trail, with jungle everywhere else.</summary>
/// <param name="river">Beside the whole way. Null on a map without one.</param>
/// <param name="riverSide">1 if it is to the right of the way home, -1 if to the left.</param>
/// <param name="huts">The lone huts beside the ways.</param>
public sealed class World(ulong seed, IReadOnlyList<Stretch> stretches, IReadOnlyList<Place> places, GameBalance balance, RoadPath? river = null, int riverSide = 1, IReadOnlyList<Hut>? huts = null)
{
    private const double LookAhead = 60;
    private const double SquareSize = 24;
    private static readonly double s_reach = SquareSize / Math.Sqrt(2);

    // For each square of the map: the ways that can be the nearest from anywhere in it, and how near at best.
    // It saves measuring every road at every step.
    private readonly Dictionary<(int X, int Y), ((Stretch Stretch, bool IsMain)[] Ways, double AtLeast)> _squares = [];

    private readonly Dictionary<(int X, int Y), (bool IsBeyond, double AtLeast)> _wet = [];

    public ulong Seed => seed;

    public IReadOnlyList<Stretch> Stretches => stretches;

    public IReadOnlyList<Place> Places => places;

    public IReadOnlyList<House> Houses { get; } = [.. House.Around(seed, stretches, places, river is null ? 0 : riverSide), .. (huts ?? []).Select(h => h.House)];

    public IReadOnlyList<Hut> Huts => huts ?? [];

    /// <summary>Juan's own house.</summary>
    public House HomeHouse => Houses.First(h => h.Look == House.HomeLook);

    /// <summary>The stone before Juan's door, where El Silbón sits at the end.</summary>
    public Vec2 HomeSeat => HomeHouse.Door + Vec2.FromHeading(HomeHouse.Facing) * 1.6;

    /// <summary>Near a house that stands by itself, where walls must be looked for too.</summary>
    private bool IsNearHut(Vec2 p) => huts is { Count: > 0 } && huts.Any(h => h.House.Door.DistanceTo(p) < 16);

    public RoadPath? River => river;

    /// <summary>1 if the river is to the right of the way home, -1 to the left, 0 if there is none.</summary>
    public int RiverSide => river is null ? 0 : riverSide;

    /// <summary>How far along the river the boats land in this village.</summary>
    public double LandingAt(int place) => river!.Nearest(places[place].Position).Along;

    /// <summary>The same place, or the nearest one on the bank, on the side where the villages are.</summary>
    /// <param name="around">How far from the water it must be.</param>
    public Vec2 OnLand(Vec2 p, double around = 0.6)
    {
        if (river is null || !IsRiverNear(p, around))
            return p;
        (_, double along) = river.Nearest(p);
        Vec2 middle = river.PointAt(along), land = Vec2.FromHeading(river.HeadingAt(along) - riverSide * Math.PI / 2);
        double away = balance.RiverHalfWidth + around, off = p.DistanceTo(middle);
        // Beyond the middle of the river, it is the bank opposite.
        return (p - middle).Dot(land) < 0.1 ? middle + land * away : off >= away ? p : middle + (p - middle) * (away / off);
    }

    /// <summary>The heading of the river beside this place.</summary>
    internal double RiverHeading(Vec2 p) => river!.HeadingAt(river.Nearest(p).Along);

    /// <summary>The caños of this night.</summary>
    public IReadOnlyList<Creek> Creeks { get; } = [.. stretches.Where(s => s.Creek is not null).Select(s => s.Creek!)];

    /// <summary>In a caño, or this near to it, and not on its log or ford.</summary>
    /// <param name="mounted">An animal won't walk the log.</param>
    public bool IsInCreek(Vec2 p, double around = 0, bool mounted = false) => Creeks.Any(c => c.Holds(p, around, mounted));

    /// <summary>In the river, or this near to its edge.</summary>
    public bool IsInRiver(Vec2 p, double around = 0) =>
        river is not null && IsRiverNear(p, around, false) && river.Nearest(p).Distance < balance.RiverHalfWidth + around;

    /// <summary>Whether the river, or what lies beyond it, may be here. It saves measuring the river at every step.</summary>
    private bool IsRiverNear(Vec2 p, double around, bool orBeyond = true)
    {
        (bool isBeyond, double atLeast) = RiverFrom(p);
        return (orBeyond && isBeyond) || atLeast < balance.RiverHalfWidth + around;
    }

    /// <summary>For the square of the map that this place is in: whether its middle is beyond the river, and how near the river is at best.</summary>
    private (bool IsBeyond, double AtLeast) RiverFrom(Vec2 p)
    {
        (int, int) square = ((int)Math.Floor(p.X / SquareSize), (int)Math.Floor(p.Y / SquareSize));
        if (_wet.TryGetValue(square, out (bool, double) known))
            return known;
        var middle = new Vec2((square.Item1 + 0.5) * SquareSize, (square.Item2 + 0.5) * SquareSize);
        (double distance, double along) = river!.Nearest(middle);
        bool isBeyond = (middle - river.PointAt(along)).Dot(Vec2.FromHeading(river.HeadingAt(along) - riverSide * Math.PI / 2)) < 0;
        return _wet[square] = (isBeyond, distance - s_reach);
    }

    /// <summary>The same place, or the nearest one that is not inside a house.</summary>
    public Vec2 OutsideHouses(Vec2 p, double around)
    {
        // They all stand among the lamps, but for the huts.
        if (VillageAt(p) is null && !IsNearHut(p))
            return p;
        foreach (House house in Houses)
            p = house.Outside(p, around);
        return p;
    }

    /// <summary>Whether one can walk straight between these places, and stand at the second.</summary>
    public bool IsFree(Vec2 from, Vec2 to, double around) =>
        (VillageAt(from) is null && VillageAt(to) is null && !IsNearHut(from) && !IsNearHut(to)) || !Houses.Any(h => h.Contains(to, around) || h.Blocks(from, to, 0));

    /// <summary>Where to go first on the way from one place to another: there, or to the corner of a house that stands between.</summary>
    public Vec2 WayRoundHouses(Vec2 from, Vec2 to, double around)
    {
        if (VillageAt(from) is null && VillageAt(to) is null && !IsNearHut(from) && !IsNearHut(to))
            return to;
        House? between = Houses.Where(h => h.Blocks(from, to, around)).MinBy(h => h.Door.DistanceTo(from));
        if (between is null)
            return to;
        // A little farther out than it has to be, so that a corner once reached no longer stands in the way.
        double Length(Vec2 corner) => from.DistanceTo(corner) + corner.DistanceTo(to) + (between.Blocks(from, corner, around) ? 100 : 0) + (between.Blocks(corner, to, around) ? 10 : 0);
        return between.Corners(around + 0.25).MinBy(Length);
    }

    public Place? VillageAt(Vec2 p) => places.FirstOrDefault(v => v.Position.DistanceTo(p) <= balance.LampReach);

    public Terrain TerrainAt(Vec2 p)
    {
        if (IsInRiver(p) || IsInCreek(p))
            return Terrain.Water;
        foreach (Place place in places)
            if (place.Position.DistanceTo(p) <= balance.LampReach)
                return Terrain.Village;
        ((Stretch Stretch, bool IsMain)[] ways, double atLeast) = WaysNear(p);
        if (atLeast > balance.RoadHalfWidth && atLeast + 4 * s_reach < balance.WorldHalfWidth)
            return Terrain.Jungle;
        double nearest = double.MaxValue;
        bool onTrail = false;
        foreach ((Stretch stretch, bool isMain) in ways)
        {
            double distance = (isMain ? stretch.Main : stretch.Trail).Nearest(p).Distance;
            if (isMain && distance <= balance.RoadHalfWidth)
                return Terrain.Road;
            onTrail |= !isMain && distance <= balance.TrailHalfWidth;
            nearest = Math.Min(nearest, distance);
        }

        return onTrail ? Terrain.Trail : nearest > balance.WorldHalfWidth ? Terrain.ThickJungle : Terrain.Jungle;
    }

    /// <summary>The road or trail nearest to this place. Where they share the way, it is the road.</summary>
    public (Stretch Stretch, bool IsMain, double Distance, double Along) NearestWay(Vec2 p)
    {
        (Stretch Stretch, bool IsMain, double Distance, double Along) best = (stretches[0], true, double.MaxValue, 0);
        foreach ((Stretch stretch, bool isMain) in WaysNear(p).Ways)
        {
            (double distance, double along) = (isMain ? stretch.Main : stretch.Trail).Nearest(p);
            if (distance < best.Distance - (isMain ? 0 : 0.5))
                best = (stretch, isMain, distance, along);
        }

        return best;
    }

    /// <summary>Meters left to walk, by the way the player is on and then the main roads.</summary>
    public double DistanceHome(Vec2 p)
    {
        (Stretch stretch, bool isMain, _, double along) = NearestWay(p);
        return (isMain ? stretch.Main : stretch.Trail).Length - along + stretches.Skip(stretch.Index + 1).Sum(s => s.Main.Length);
    }

    /// <summary>The heading to follow: on along the way, or back to it when the player has left it.</summary>
    public double DirectionHome(Vec2 p)
    {
        (Stretch stretch, bool isMain, double distance, double along) = NearestWay(p);
        RoadPath way = isMain ? stretch.Main : stretch.Trail;
        if (distance > balance.RoadHalfWidth + 2)
            return p.HeadingTo(way.PointAt(along));
        return p.HeadingTo(Ahead(p, LookAhead).Place);
    }

    /// <summary>The place this many meters farther along the way home, and the heading of the way there.</summary>
    public (Vec2 Place, double Heading) Ahead(Vec2 p, double meters)
    {
        (Stretch stretch, bool isMain, _, double along) = NearestWay(p);
        RoadPath way = isMain ? stretch.Main : stretch.Trail;
        double at = along + meters;
        for (int next = stretch.Index + 1; at > way.Length && next < stretches.Count; next++)
        {
            at -= way.Length;
            way = stretches[next].Main;
        }

        return (way.PointAt(at), way.HeadingAt(at));
    }

    private ((Stretch Stretch, bool IsMain)[] Ways, double AtLeast) WaysNear(Vec2 p)
    {
        (int, int) square = ((int)Math.Floor(p.X / SquareSize), (int)Math.Floor(p.Y / SquareSize));
        if (_squares.TryGetValue(square, out var known))
            return known;
        var middle = new Vec2((square.Item1 + 0.5) * SquareSize, (square.Item2 + 0.5) * SquareSize);
        var all = stretches.SelectMany(s => new[] { (Stretch: s, IsMain: true), (Stretch: s, IsMain: false) })
            .Select(w => (Way: w, (w.IsMain ? w.Stretch.Main : w.Stretch.Trail).Nearest(middle).Distance)).ToArray();
        double nearest = all.Min(w => w.Distance);
        return _squares[square] =
            ([.. all.Where(w => w.Distance <= nearest + 2 * s_reach + 1).Select(w => w.Way)], nearest - s_reach);
    }
}

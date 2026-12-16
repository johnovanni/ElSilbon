namespace ElSilbon.Core;

public enum Terrain { Road, Trail, Jungle, Village, ThickJungle }

/// <summary>The map of one night: places joined by stretches of road and trail, with jungle everywhere else.</summary>
public sealed class World(ulong seed, IReadOnlyList<Stretch> stretches, IReadOnlyList<Place> places, GameBalance balance)
{
    private const double LookAhead = 60;
    private const double SquareSize = 24;
    private static readonly double s_reach = SquareSize / Math.Sqrt(2);

    // For each square of the map: the ways that can be the nearest from anywhere in it, and how near at best.
    // It saves measuring every road at every step.
    private readonly Dictionary<(int X, int Y), ((Stretch Stretch, bool IsMain)[] Ways, double AtLeast)> _squares = [];

    public ulong Seed => seed;

    public IReadOnlyList<Stretch> Stretches => stretches;

    public IReadOnlyList<Place> Places => places;

    public IReadOnlyList<House> Houses { get; } = House.Around(seed, stretches, places);

    /// <summary>The same place, or the nearest one that is not inside a house.</summary>
    public Vec2 OutsideHouses(Vec2 p, double around)
    {
        // They all stand among the lamps.
        if (VillageAt(p) is null)
            return p;
        foreach (House house in Houses)
            p = house.Outside(p, around);
        return p;
    }

    /// <summary>Whether one can walk straight between these places, and stand at the second.</summary>
    public bool IsFree(Vec2 from, Vec2 to, double around) =>
        (VillageAt(from) is null && VillageAt(to) is null) || !Houses.Any(h => h.Contains(to, around) || h.Blocks(from, to, 0));

    /// <summary>Where to go first on the way from one place to another: there, or to the corner of a house that stands between.</summary>
    public Vec2 WayRoundHouses(Vec2 from, Vec2 to, double around)
    {
        if (VillageAt(from) is null && VillageAt(to) is null)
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

    /// <summary>Keeps something with wheels on roads, trails and village ground. At the side of the road it slides along.</summary>
    /// <returns>Where it gets to, or null if it can't move that way.</returns>
    public Vec2? OnWays(Vec2 from, Vec2 to, double around)
    {
        to = OutsideHouses(to, around);
        if (TerrainAt(to) is Terrain.Road or Terrain.Trail or Terrain.Village)
            return to;
        Vec2 place = EdgeOfWay(to);
        return place.DistanceTo(from) <= from.DistanceTo(to) * 1.5 + 0.1 ? place : null;
    }

    /// <summary>The nearest place that is on a road or trail.</summary>
    public Vec2 EdgeOfWay(Vec2 p)
    {
        (Stretch stretch, bool isMain, double distance, double along) = NearestWay(p);
        double half = isMain ? balance.RoadHalfWidth : balance.TrailHalfWidth;
        if (distance <= half)
            return p;
        Vec2 middle = (isMain ? stretch.Main : stretch.Trail).PointAt(along);
        return middle + (p - middle).Normalized() * (half - 0.02);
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

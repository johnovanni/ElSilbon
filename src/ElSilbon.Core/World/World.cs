namespace ElSilbon.Core;

public enum Terrain { Road, Trail, Jungle, Village, ThickJungle }

/// <summary>The map of one night: places joined by stretches of road and trail, with jungle everywhere else.</summary>
public sealed class World(ulong seed, IReadOnlyList<Stretch> stretches, IReadOnlyList<Place> places, GameBalance balance)
{
    private const double LookAhead = 60;

    public ulong Seed => seed;

    public IReadOnlyList<Stretch> Stretches => stretches;

    public IReadOnlyList<Place> Places => places;

    public Place? VillageAt(Vec2 p) => places.FirstOrDefault(v => v.Position.DistanceTo(p) <= balance.LampReach);

    public Terrain TerrainAt(Vec2 p)
    {
        foreach (Place place in places)
            if (place.Position.DistanceTo(p) <= balance.LampReach)
                return Terrain.Village;
        double nearest = double.MaxValue;
        bool onTrail = false;
        foreach (Stretch stretch in stretches)
        {
            double main = stretch.Main.Nearest(p).Distance;
            if (main <= balance.RoadHalfWidth)
                return Terrain.Road;
            double trail = stretch.Trail.Nearest(p).Distance;
            onTrail |= trail <= balance.TrailHalfWidth;
            nearest = Math.Min(nearest, Math.Min(main, trail));
        }

        return onTrail ? Terrain.Trail : nearest > balance.WorldHalfWidth ? Terrain.ThickJungle : Terrain.Jungle;
    }

    /// <summary>The road or trail nearest to this place. Where they share the way, it is the road.</summary>
    public (Stretch Stretch, bool IsMain, double Distance, double Along) NearestWay(Vec2 p)
    {
        (Stretch Stretch, bool IsMain, double Distance, double Along) best = (stretches[0], true, double.MaxValue, 0);
        foreach (Stretch stretch in stretches)
        {
            (double distance, double along) = stretch.Main.Nearest(p);
            if (distance < best.Distance)
                best = (stretch, true, distance, along);
            (distance, along) = stretch.Trail.Nearest(p);
            if (distance < best.Distance - 0.5)
                best = (stretch, false, distance, along);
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
        double ahead = along + LookAhead;
        if (ahead > way.Length && stretch.Index + 1 < stretches.Count)
            return p.HeadingTo(stretches[stretch.Index + 1].Main.PointAt(ahead - way.Length));
        return p.HeadingTo(way.PointAt(ahead));
    }
}

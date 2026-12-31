namespace ElSilbon.Core;

/// <summary>A shape like his, that slips from plant to plant far off and is gone. It is never he, and it does nothing.</summary>
/// <param name="Strength">How much of it is to be seen, from 0 to 1.</param>
public readonly record struct Shadow(Vec2 Position, double Strength);

/// <summary>Something was seen moving fast, far ahead: he himself, or only a shadow. Nobody tells Juan which.</summary>
public sealed record Glimpsed(bool IsHim) : GameEvent
{
    public override bool HasPictureSign => true;
}

/// <summary>
/// Two or three times a night something moves very fast far ahead. The map says on which stretches, so that a night is the same each time.
/// His whistle goes with him, and never with a shadow.
/// </summary>
public sealed class Glimpses
{
    private const double LookEvery = 0.25;
    private readonly GameBalance _balance;
    private readonly Dictionary<int, (bool IsHim, double From, double Side)> _dealt = [];
    private readonly HashSet<int> _seen = [];
    private (Vec2 From, Vec2 To, double Gone, double Seconds)? _slip;
    private double _sinceLooked;
    private int? _running;

    public Glimpses(World world, GameBalance balance)
    {
        _balance = balance;
        SeededRandom random = new SeededRandom(world.Seed).Fork("glimpses");
        List<int> left = [.. Enumerable.Range(0, world.Stretches.Count)];
        int many = Math.Max(1, (int)Math.Round(left.Count * balance.GlimpsesPerStretch));
        bool first = random.NextDouble() < 0.5;
        for (int i = 0; i < many; i++)
        {
            int stretch = random.Pick(left);
            left.Remove(stretch);
            // Of the first two one is he and one a shadow.
            bool isHim = i == 0 ? first : i == 1 ? !first : random.NextDouble() < 0.5;
            _dealt[stretch] = (isHim, random.Range(balance.GlimpseFromLeast, balance.GlimpseFromMost), random.NextDouble() < 0.5 ? -1 : 1);
        }
    }

    /// <summary>The shadow, while there is one.</summary>
    public Shadow? Now => _slip is not { } slip ? null
        : new Shadow(slip.From + (slip.To - slip.From) * (slip.Gone / slip.Seconds), Math.Clamp(Math.Min(slip.Gone, slip.Seconds - slip.Gone) / _balance.ShadowFades, 0, 1));

    /// <summary>The stretches that have had theirs.</summary>
    internal IEnumerable<int> Seen => _seen.Order();

    internal void Restore(IEnumerable<int> seen) => _seen.UnionWith(seen);

    /// <param name="mayBegin">Nothing else is happening.</param>
    /// <returns>Whether it is time to look for a place for the next one.</returns>
    public bool Pass(bool mayBegin, double dt)
    {
        if (_slip is { } slip)
            _slip = slip.Gone + dt >= slip.Seconds ? null : slip with { Gone = slip.Gone + dt };
        _sinceLooked += dt;
        if (!mayBegin || _slip is not null || _sinceLooked < LookEvery)
            return false;
        _sinceLooked = 0;
        return true;
    }

    /// <summary>Looks for a place where something could be seen now.</summary>
    /// <returns>What begins to be seen, if it is a shadow.</returns>
    public Glimpsed? Look(EncounterScene scene, double viewDistance)
    {
        int index = scene.Stretch.Index;
        if (_seen.Contains(index) || !_dealt.TryGetValue(index, out (bool IsHim, double From, double Side) dealt))
            return null;
        (RoadPath way, bool isMain, double along) = scene.PlayerWay();
        // Not when he is about to hunt.
        double nearest = _balance.HuntDistance * (1 + scene.Drunk) + 10;
        if (along < way.Length * dealt.From || scene.Silbon.Position.DistanceTo(scene.Player.Position) < nearest)
            return null;
        // On the dark trail one can't see far enough to see him cross, and where he has had no chance for long, a shadow must do.
        if (dealt.IsHim && isMain && along < way.Length * (dealt.From + _balance.GlimpseWaits))
        {
            if (Dart(scene, viewDistance, way, along))
                _running = index;
            return null;
        }

        if (!Slip(scene, viewDistance, way, along, dealt.Side))
            return null;
        _seen.Add(index);
        return new Glimpsed(false);
    }

    /// <summary>He may be on his way to cross the road. It counts when he does.</summary>
    public Glimpsed? Notice(Silbon him)
    {
        if (_running is not { } index || (him.State == SilbonStateKind.Darting && !him.IsCrossing))
            return null;
        _running = null;
        if (!him.IsCrossing)
        {
            _sinceLooked = -_balance.DartAgain;
            return null;
        }

        _seen.Add(index);
        return new Glimpsed(true);
    }

    /// <summary>He runs from the plants on one side of the road to those on the other, as far ahead as Juan can well see.</summary>
    private bool Dart(EncounterScene scene, double viewDistance, RoadPath way, double along)
    {
        GameBalance b = _balance;
        Silbon him = scene.Silbon;
        Vec2 juan = scene.Player.Position;
        double heading = way.HeadingAt(along), bearing = Vec2.WrapAngle(juan.HeadingTo(him.Position) - heading), pace = scene.Pace;
        // Round Juan on the side where the land is, or else on his own. If he is ahead already, he stays on his side.
        double side = Math.Abs(bearing) > Math.PI / 2 && scene.World.RiverSide != 0 ? -scene.World.RiverSide : bearing < 0 ? -1 : 1;
        double round = Math.Abs(bearing) > Math.PI / 2 && Math.Sign(bearing) != side ? Math.Tau - Math.Abs(bearing) : Math.Abs(bearing);
        double distance = him.Position.DistanceTo(juan), near = b.HuntDistance + 15;
        // The seconds until he is there: round in a circle, and nearer meanwhile, and the last piece straight.
        double seconds = (Math.Max(round * (Math.Min(distance, b.MoveHimOnlyBeyond) + near) / 2, distance - near) / 1.2 + 40) / b.FleeSpeed;
        for (double away = Math.Min(b.DartFarthest, viewDistance * b.GlimpseWithin); away >= b.DartNearest; away -= 5)
        {
            // Until he is there, Juan goes on.
            double at = along + away + pace * seconds;
            Vec2 middle = way.PointAt(at);
            if (!IsSeen(scene, way, along, at, middle, b.RoadHalfWidth))
                continue;
            Vec2 aside = Vec2.FromHeading(way.HeadingAt(at) + side * Math.PI / 2) * b.DartAside;
            Vec2 start = middle + aside, end = middle - aside;
            if (Off(scene, start) > b.GlimpseBeside + 0.15 || Math.Min(start.DistanceTo(juan), end.DistanceTo(juan)) < b.DartNearest || !IsFree(scene, start) || !IsFree(scene, end))
                continue;
            him.Dart(start, end, -(int)side);
            return true;
        }

        return false;
    }

    /// <summary>A shadow leaves the edge of the way and is lost among the plants, or comes out of them.</summary>
    private bool Slip(EncounterScene scene, double viewDistance, RoadPath way, double along, double side)
    {
        GameBalance b = _balance;
        Vec2 juan = scene.Player.Position;
        // Two of him would give the shadow away.
        if (scene.Silbon.Position.DistanceTo(juan) <= viewDistance && Off(scene, scene.Silbon.Position) < b.InSight)
            return false;
        for (double away = Math.Min(b.ShadowFarthest, viewDistance * b.GlimpseWithin); away >= b.ShadowNearest; away -= 5)
        {
            double at = along + away;
            Vec2 middle = way.PointAt(at);
            if (!IsSeen(scene, way, along, at, middle, b.RoadHalfWidth))
                continue;
            foreach (double turn in new[] { side, -side })
            {
                Vec2 aside = Vec2.FromHeading(way.HeadingAt(at) + turn * Math.PI / 2);
                Vec2 near = middle + aside * b.ShadowAsideNear, far = middle + aside * b.ShadowAsideFar;
                double distance = near.DistanceTo(juan), farther = far.DistanceTo(juan);
                if (Math.Min(distance, farther) < b.ShadowNearest || Math.Max(distance, farther) > b.ShadowFarthest || !IsFree(scene, near) || !IsFree(scene, far)
                    || Math.Min(near.DistanceTo(scene.Silbon.Position), far.DistanceTo(scene.Silbon.Position)) < b.ShadowNotNearHim)
                    continue;
                _slip = (near, far, 0, near.DistanceTo(far) / b.ShadowSpeed);
                return true;
            }
        }

        return false;
    }

    private static double Off(EncounterScene scene, Vec2 place) =>
        Math.Abs(Vec2.WrapAngle(scene.Player.Position.HeadingTo(place) - scene.Player.Heading));

    /// <summary>Juan looks there, and the way lies open all along the line.</summary>
    private bool IsSeen(EncounterScene scene, RoadPath way, double along, double at, Vec2 place, double halfWidth)
    {
        if (at > way.Length || Off(scene, place) > _balance.GlimpseBeside)
            return false;
        Vec2 juan = scene.Player.Position, line = (place - juan).Normalized();
        for (double a = along; a < at; a += 6)
        {
            Vec2 to = way.PointAt(a) - juan;
            if (Math.Abs(to.X * line.Y - to.Y * line.X) > halfWidth)
                return false;
        }

        return true;
    }

    /// <summary>Neither in the water nor among a village's lamps or somebody's walls.</summary>
    private static bool IsFree(EncounterScene scene, Vec2 place) => scene.Silbon.IsAllowed(place) && scene.World.OutsideHouses(place, 1) == place;
}

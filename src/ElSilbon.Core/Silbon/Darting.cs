namespace ElSilbon.Core;

/// <summary>
/// Races round Juan through the trees, far off, then runs across the road ahead of him, faster than anybody can, and off into the dark. He hunts nobody meanwhile,
/// and once he is out of sight he goes back to where he came from, so that the night goes on as if nothing had been.
/// </summary>
/// <param name="start">Among the plants on one side of the road.</param>
/// <param name="end">Among those on the other.</param>
/// <param name="turn">Which way round he goes: 1 as the clock does, -1 the other way.</param>
/// <param name="from">Where he was before.</param>
internal sealed class Darting(Vec2 start, Vec2 end, int turn, Vec2 from) : SilbonState
{
    private double _held;
    private double? _runsOff;

    public override SilbonStateKind Kind => SilbonStateKind.Darting;

    /// <summary>He is running across now.</summary>
    public bool IsCrossing { get; private set; }

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        GameBalance b = him.Balance;
        if (_runsOff is { } since)
        {
            // Out of sight he is as fast as when he flees, and goes as far as he was before.
            him.Go(senses.Player, -(him.DistanceTo(senses) > senses.ViewDistance ? b.FleeSpeed : b.DartSpeed), dt);
            _runsOff = since + dt;
            if (him.DistanceTo(senses) < b.MoveHimOnlyBeyond && since < b.DartRunsOffAtMost)
                return this;
            if (him.DistanceTo(senses) >= b.MoveHimOnlyBeyond)
                GoBack(him, senses.Player);
            // Otherwise a river has kept him near.
            him.NoHuntFor(b.DartNoHunt);
            return new Stalking();
        }

        if (IsCrossing)
        {
            him.Go(end, b.DartSpeed, dt);
            if (him.Position.DistanceTo(end) < 0.5 || him.Speed < 1)
                (IsCrossing, _runsOff) = (false, 0);
            return this;
        }

        if (him.Position.DistanceTo(start) < 1)
        {
            // Only if it can be seen. Juan may have turned away, or hidden, or gone on too far.
            double distance = start.DistanceTo(senses.Player), off = Math.Abs(Vec2.WrapAngle(senses.Player.HeadingTo(start) - senses.PlayerHeading));
            IsCrossing = !senses.Hidden && off < b.GlimpseBeside + 0.15 && distance >= b.DartNearest - 6 && distance <= senses.ViewDistance * (b.GlimpseWithin + 0.05);
            return IsCrossing ? this : RunOff();
        }

        Vec2 juan = senses.Player;
        double at = juan.HeadingTo(him.Position), to = juan.HeadingTo(start), left = turn * (to - at) % Math.Tau;
        left = left < 0 ? left + Math.Tau : left;
        double radius = him.DistanceTo(senses), most = b.FleeSpeed * dt;
        // The last piece straight, and the rest in a circle that grows or shrinks to where he wants to be.
        if (left is < 0.12 or > Math.Tau - 0.3)
        {
            him.Go(start, b.FleeSpeed, dt);
        }
        else
        {
            // From where nobody can see him he comes nearer first.
            double wanted = b.HuntDistance + 15, change = radius > b.MoveHimOnlyBeyond ? most : most / 3;
            him.Go(juan + Vec2.FromHeading(at + turn * most / radius) * (radius + Math.Clamp(wanted - radius, -change, change)), b.FleeSpeed * 1.2, dt);
        }

        // The river or a village is in his way.
        _held = him.Speed < b.FleeSpeed * 0.3 ? _held + dt : 0;
        return _held > 0.4 ? RunOff() : this;
    }

    /// <summary>On the side he came from, and not nearer than where he may appear.</summary>
    private void GoBack(Silbon him, Vec2 juan)
    {
        Vec2 place = juan + Vec2.FromHeading(juan.HeadingTo(from)) * Math.Max(him.Balance.AppearNearest, from.DistanceTo(juan));
        if (him.IsAllowed(place))
            him.PlaceAt(place, juan);
    }

    /// <summary>Nothing comes of it. He is near now, but only for the sake of being seen, so he goes away again.</summary>
    private Darting RunOff()
    {
        _runsOff = 0;
        return this;
    }
}

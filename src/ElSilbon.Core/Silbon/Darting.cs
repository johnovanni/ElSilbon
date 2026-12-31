namespace ElSilbon.Core;

/// <summary>
/// Races round Juan through the trees, far off, then runs across the road ahead of him, faster than anybody can, and off into the dark. He hunts nobody meanwhile.
/// </summary>
/// <param name="start">Among the plants on one side of the road.</param>
/// <param name="end">Among those on the other.</param>
/// <param name="turn">Which way round he goes: 1 as the clock does, -1 the other way.</param>
internal sealed class Darting(Vec2 start, Vec2 end, int turn, bool isThere) : SilbonState
{
    private const double RunsOffAtMost = 8;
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
            him.Go(senses.Player, -b.DartSpeed, dt);
            _runsOff = since + dt;
            // Where he won't hunt at once.
            return him.DistanceTo(senses) > him.HuntDistance(senses) + 10 || since > RunsOffAtMost ? new Stalking() : this;
        }

        if (IsCrossing)
        {
            him.Go(end, b.DartSpeed, dt);
            if (him.Position.DistanceTo(end) < 0.5 || him.Speed < 1)
                (IsCrossing, _runsOff) = (false, 0);
            return this;
        }

        if (isThere || him.Position.DistanceTo(start) < 1)
        {
            // Only if it can be seen. Juan may have turned away, or hidden, or gone on too far.
            double distance = start.DistanceTo(senses.Player), off = Math.Abs(Vec2.WrapAngle(senses.Player.HeadingTo(start) - senses.PlayerHeading));
            IsCrossing = !senses.Hidden && off < b.GlimpseBeside + 0.15 && distance >= b.DartNearest - 10 && distance <= senses.ViewDistance * (b.GlimpseWithin + 0.05);
            return IsCrossing ? this : new Stalking();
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
            double wanted = b.HuntDistance + 15;
            him.Go(juan + Vec2.FromHeading(at + turn * most / radius) * (radius + Math.Clamp(wanted - radius, -most / 3, most / 3)), b.FleeSpeed * 1.2, dt);
        }

        // The river or a village is in his way.
        _held = him.Speed < b.FleeSpeed * 0.3 ? _held + dt : 0;
        return _held > 0.4 ? new Stalking() : this;
    }
}

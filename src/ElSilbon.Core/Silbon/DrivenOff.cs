namespace ElSilbon.Core;

/// <summary>His courage is gone. He rushes off like the wind, without a sound, and stays away for a good while.</summary>
/// <param name="gone">For how long already.</param>
internal sealed class DrivenOff(double gone = 0) : SilbonState
{
    private const double Farther = 60;
    private double _gone = gone;
    private Vec2? _goal;

    public double Gone => _gone;

    public override SilbonStateKind Kind => SilbonStateKind.DrivenOff;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        GameBalance b = him.Balance;
        _gone += dt;
        if (him.DistanceTo(senses) < b.GoneDistance || !him.IsAllowed(him.Position))
        {
            // The player may have come after him.
            if (_goal is not { } goal || him.Position.DistanceTo(goal) < 1)
                _goal = goal = him.FarFrom(senses.Player, b.GoneDistance + Farther);
            him.RushTo(goal, b.FleeSpeed, dt);
        }

        return _gone < b.GoneSeconds ? this : new Wandering();
    }
}

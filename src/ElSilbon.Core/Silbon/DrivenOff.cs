namespace ElSilbon.Core;

/// <summary>His courage is gone. He rushes off like the wind, without a sound, and stays away for a good while.</summary>
internal sealed class DrivenOff : SilbonState
{
    private double _gone;

    public override SilbonStateKind Kind => SilbonStateKind.DrivenOff;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        GameBalance b = him.Balance;
        _gone += dt;
        if (him.DistanceTo(senses) < b.GoneDistance || !him.IsOutsideVillages(him.Position))
            him.Flee(senses.Player, b.FleeSpeed, dt);
        return _gone < b.GoneSeconds ? this : new Wandering();
    }
}

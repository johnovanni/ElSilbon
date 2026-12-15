namespace ElSilbon.Core;

/// <summary>Stands in the road and waits.</summary>
internal sealed class Standing(double seconds) : SilbonState
{
    private double _left = seconds;

    public override SilbonStateKind Kind => SilbonStateKind.Standing;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        if (him.StartsHunt(senses))
            return new Hunting(0);
        _left -= dt;
        return _left <= 0 ? new Stalking() : this;
    }
}

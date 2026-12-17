namespace ElSilbon.Core;

/// <summary>Stands beyond a caño and waits. Juan on the other bank is safe from him, however near; once he has crossed, he hunts.</summary>
internal sealed class WaitingAcross(double seconds, Creek creek) : SilbonState
{
    private double _left = seconds;

    // Shown as standing: he doesn't move.
    public override SilbonStateKind Kind => SilbonStateKind.Standing;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        int juan = creek.SideOf(senses.Player);
        if (juan != 0 && juan == creek.SideOf(him.Position) && him.StartsHunt(senses))
            return new Hunting(0);
        _left -= dt;
        return _left <= 0 ? new Stalking() : this;
    }
}

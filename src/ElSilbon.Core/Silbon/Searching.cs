namespace ElSilbon.Core;

/// <summary>He has lost the player. He comes to look, stands close by for a while, and gives up.</summary>
internal sealed class Searching(double hunted) : SilbonState
{
    private double _searched;

    public override SilbonStateKind Kind => SilbonStateKind.Searching;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        GameBalance b = him.Balance;
        if (him.StartsHunt(senses))
            return new Hunting(hunted);
        _searched += dt;
        if (_searched >= b.SearchSeconds)
            return new Withdrawing(him);
        double left = him.DistanceTo(senses) - b.SearchNearest;
        if (left > 0)
            him.Go(senses.Player, Math.Min(b.SearchSpeed, left / dt), dt);
        return this;
    }
}

namespace ElSilbon.Core;

/// <summary>He has lost the player. He stands and looks around, then gives up.</summary>
internal sealed class Searching(double hunted) : SilbonState
{
    private double _searched;

    public override SilbonStateKind Kind => SilbonStateKind.Searching;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        if (him.StartsHunt(senses))
            return new Hunting(hunted);
        _searched += dt;
        return _searched >= him.Balance.SearchSeconds ? new Withdrawing(him) : this;
    }
}

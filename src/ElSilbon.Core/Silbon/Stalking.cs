namespace ElSilbon.Core;

/// <summary>Follows between the trees. While he may not hunt, he keeps his distance.</summary>
internal sealed class Stalking : SilbonState
{
    private const double KeepsAway = 10;

    public override SilbonStateKind Kind => SilbonStateKind.Stalking;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        if (him.DistanceTo(senses) > him.Balance.WanderDistance)
            return new Wandering();
        if (him.StartsHunt(senses))
            return new Hunting(0);
        if (him.MayHunt(senses) || him.DistanceTo(senses) > him.Balance.HuntDistance + KeepsAway)
            him.Go(senses.Player, him.Balance.StalkSpeed, dt);
        return this;
    }
}

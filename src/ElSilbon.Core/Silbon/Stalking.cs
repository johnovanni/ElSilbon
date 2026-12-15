namespace ElSilbon.Core;

/// <summary>Follows between the trees. While he may not hunt, he keeps his distance.</summary>
internal sealed class Stalking : SilbonState
{
    public override SilbonStateKind Kind => SilbonStateKind.Stalking;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        if (him.DistanceTo(senses) > him.Balance.WanderDistance)
            return new Wandering();
        if (him.StartsHunt(senses))
            return new Hunting(0);
        double distance = him.DistanceTo(senses);
        if (him.MayHunt(senses))
        {
            // He knows the player was about here, finds nobody, and gives up, just as after a hunt.
            if (senses.Hidden && distance <= him.Balance.HuntDistance)
                return new Searching(0);
            him.Go(senses.Player, him.StalkSpeed, dt);
        }
        else if (distance > him.Balance.KeepsAway + 1)
        {
            him.Go(senses.Player, him.StalkSpeed, dt);
        }
        else if (distance < him.Balance.KeepsAway)
        {
            him.Go(senses.Player, -him.Balance.WithdrawSpeed, dt);
        }

        return this;
    }
}

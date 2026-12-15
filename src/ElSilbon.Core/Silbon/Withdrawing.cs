namespace ElSilbon.Core;

/// <summary>Goes off again. For a while he can't hunt.</summary>
internal sealed class Withdrawing : SilbonState
{
    public Withdrawing(Silbon him) => him.NoHuntFor(him.Balance.NoHuntSeconds);

    public override SilbonStateKind Kind => SilbonStateKind.Withdrawing;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        if (him.DistanceTo(senses) >= him.Balance.WithdrawDistance)
            return new Stalking();
        him.Go(senses.Player, -him.Balance.WithdrawSpeed, dt);
        return this;
    }
}

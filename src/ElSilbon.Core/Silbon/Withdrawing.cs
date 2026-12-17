namespace ElSilbon.Core;

/// <summary>Goes off again. For a while he can't hunt.</summary>
internal sealed class Withdrawing : SilbonState
{
    private const double Farther = 40;
    private Vec2? _goal;

    public Withdrawing(Silbon him) => him.NoHuntFor(him.Balance.NoHuntSeconds);

    public override SilbonStateKind Kind => SilbonStateKind.Withdrawing;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        if (him.DistanceTo(senses) >= him.Balance.WithdrawDistance)
            return new Stalking();
        // Straight away would lead him into corners between the river and a village.
        if (_goal is not { } goal || him.Position.DistanceTo(goal) < 1)
            _goal = goal = him.FarFrom(senses.Player, him.Balance.WithdrawDistance + Farther);
        him.RushTo(goal, him.Balance.WithdrawSpeed, dt);
        return this;
    }
}

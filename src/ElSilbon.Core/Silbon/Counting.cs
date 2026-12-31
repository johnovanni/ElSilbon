namespace ElSilbon.Core;

/// <summary>
/// He sits at the door of an empty hut and counts the bones in his bag, one by one. He doesn't look up unless Juan comes too near, runs, or strikes him.
/// When he has counted them all, he gets up and goes.
/// </summary>
internal sealed class Counting(Silbon him) : SilbonState
{
    private readonly double _courage = him.Courage;
    private double _counted;

    public override SilbonStateKind Kind => SilbonStateKind.Counting;

    /// <summary>The bone he has come to.</summary>
    public int Bones => 1 + (int)(_counted / him.Balance.SecondsPerBone);

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        GameBalance b = him.Balance;
        double distance = him.DistanceTo(senses);
        bool hears = !senses.Hidden && (distance <= b.CountNoticesWalking || (senses.Running && distance <= b.CountNoticesRunning));
        if (hears || him.Courage < _courage - 1e-9 || him.IsBlinded || him.IsBitten)
            return new Hunting(0);
        _counted += dt;
        return _counted >= b.CountSeconds ? new Withdrawing(him) : this;
    }
}

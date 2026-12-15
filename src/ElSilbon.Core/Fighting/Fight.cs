namespace ElSilbon.Core;

/// <summary>He has taken hold of Juan. His grip tightens, and his sack swings to and fro.</summary>
public sealed class Fight(GameBalance balance)
{
    public const double GripMost = 100;
    private double _time;

    /// <summary>From 0 to 100. At 100 Juan is lost.</summary>
    public double Grip { get; private set; }

    /// <summary>Once his grip has reached 100, nothing can loosen it any more.</summary>
    public bool IsLost { get; private set; }

    /// <summary>From -1, at the left, to 1, at the right, like a pendulum: slowest at both ends.</summary>
    public double SackSwing => -Math.Cos(2 * Math.PI * _time / balance.SwingSeconds);

    /// <summary>The marked ring is at the right end of the swing. A whip that strikes now counts double.</summary>
    public bool IsInRing => SackSwing >= balance.RingFrom;

    public void Step(double dt)
    {
        _time += dt;
        Grip = Math.Min(GripMost, Grip + balance.GripPerSecond * dt);
        IsLost |= Grip >= GripMost;
    }

    public void Loosen(double by) => Grip = Math.Max(0, Grip - by);
}

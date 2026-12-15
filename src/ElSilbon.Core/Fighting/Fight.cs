namespace ElSilbon.Core;

/// <summary>As the player sees it.</summary>
public enum Side { Left, Right }

/// <summary>What came of a blow at his hands.</summary>
public enum Blow
{
    /// <summary>The arm is still out, or the key was meant for something else. It does nothing.</summary>
    Ignored,
    Hit,
    WrongSide,

    /// <summary>There was no hand to strike.</summary>
    TooSoon,
}

/// <summary>He has taken hold of Juan. His grip tightens, and his hands reach for him, one at a time, from the left or the right.</summary>
public sealed class Fight(GameBalance balance, SeededRandom random)
{
    public const double GripMost = 100;

    // A key pressed again in haste, or just too late, isn't counted as another blow.
    private const double AfterAHand = 0.35;
    private const int MostFromOneSide = 3;
    private double _wait = balance.FirstReachAfter, _armOut, _sinceHand = 99;
    private bool _hasBegun;
    private Side _last;
    private int _running;

    /// <summary>From 0 to 100. At 100 Juan is lost.</summary>
    public double Grip { get; private set; }

    /// <summary>Once his grip has reached 100, nothing can loosen it any more.</summary>
    public bool IsLost { get; private set; }

    /// <summary>Where a hand is reaching from now.</summary>
    public Side? Reaching { get; private set; }

    /// <summary>How far that hand has come, from 0 to 1. At 1 it closes.</summary>
    public double Reach { get; private set; }

    /// <param name="courage">His. The less he has, the faster he reaches.</param>
    /// <param name="held">The arm that a dog hangs on to.</param>
    /// <returns>The hand that has closed on Juan in this step, if one has.</returns>
    public Side? Step(double dt, double courage = Silbon.CourageMost, bool blinded = false, Side? held = null)
    {
        _armOut -= dt;
        _sinceHand += dt;
        Tighten(balance.GripPerSecond * dt);
        if (Reaching == held)
            Withdraw();
        if (Reaching is not { } side)
        {
            _wait -= dt;
            if (_wait <= 0)
                Begin(held);
            return null;
        }

        double seconds = balance.ReachSeconds * (balance.DesperateFactor + (1 - balance.DesperateFactor) * courage / Silbon.CourageMost);
        Reach += dt / (blinded ? seconds * balance.BlindFactor : seconds);
        if (Reach < 1)
            return null;
        Close();
        return side;
    }

    /// <summary>Juan strikes at this side.</summary>
    public Blow Strike(Side side)
    {
        if (!_hasBegun || _armOut > 0 || (Reaching is null && _sinceHand < AfterAHand))
            return Blow.Ignored;
        if (Reaching is null)
        {
            _armOut = balance.TooSoonSeconds;
            Tighten(balance.TooSoonGrip);
            return Blow.TooSoon;
        }

        if (Reaching != side)
        {
            Close();
            return Blow.WrongSide;
        }

        Withdraw();
        return Blow.Hit;
    }

    public void Loosen(double by) => Grip = Math.Max(0, Grip - by);

    private void Tighten(double by)
    {
        Grip = Math.Min(GripMost, Grip + by);
        IsLost |= Grip >= GripMost;
    }

    private void Begin(Side? held)
    {
        Side side = held is { } arm ? Opposite(arm)
            : _running >= MostFromOneSide ? Opposite(_last)
            : random.NextDouble() < 0.5 ? Side.Left : Side.Right;
        _running = side == _last ? _running + 1 : 1;
        // Whatever Juan's arm was doing, it is ready for this hand.
        (_last, Reaching, Reach, _hasBegun, _armOut) = (side, side, 0, true, 0);
    }

    private void Close()
    {
        Tighten(balance.ClosedGrip);
        Withdraw();
    }

    private void Withdraw()
    {
        if (Reaching is null)
            return;
        (Reaching, Reach, _sinceHand) = (null, 0, 0);
        _wait = random.Range(balance.BetweenHandsLeast, balance.BetweenHandsMost);
    }

    private static Side Opposite(Side side) => side == Side.Left ? Side.Right : Side.Left;
}

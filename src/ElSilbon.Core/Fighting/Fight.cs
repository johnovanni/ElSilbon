namespace ElSilbon.Core;

/// <summary>What came of something Juan did.</summary>
public enum Outcome
{
    /// <summary>The arm is still out, or the key was meant for something else. It does nothing.</summary>
    Ignored,
    Right,
    Wrong,

    /// <summary>There was nothing to strike at.</summary>
    TooSoon,

    /// <summary>It was only a dark hand.</summary>
    Fooled,
}

/// <summary>He has taken hold of Juan. His grip tightens, and he attacks, one thing at a time.</summary>
/// <param name="tricks">What he has tried before this night. Without it he starts anew.</param>
public sealed class Fight(GameBalance balance, SeededRandom random, Tricks? tricks = null)
{
    public const double GripMost = 100;

    // A key pressed again in haste, or just too late, isn't counted as another answer.
    private const double AfterAnAttack = 0.35;
    private readonly Tricks _tricks = tricks ?? new Tricks(balance, random);
    private double _wait = balance.FirstReachAfter, _armOut, _sinceAttack = 99;
    private bool _hasBegun;

    /// <summary>From 0 to 100. At 100 Juan is lost.</summary>
    public double Grip { get; private set; }

    /// <summary>Once his grip has reached 100, nothing can loosen it any more.</summary>
    public bool IsLost { get; private set; }

    /// <summary>How many times as much his attacks tighten it, because of what Juan has drunk.</summary>
    public double Strength { get; set; } = 1;

    /// <summary>At Juan's door every attack takes this long, whatever else is so. Null elsewhere.</summary>
    public double? FixedReach { get; internal set; }

    /// <summary>What he is doing now.</summary>
    public Attack? Now { get; private set; }

    /// <summary>How far it has come, from 0 to 1. At 1 it has reached Juan.</summary>
    public double Reach { get; private set; }

    /// <param name="courage">His. The less he has, the faster he is.</param>
    /// <param name="held">The arm that a dog hangs on to. Whatever he does with it is slow.</param>
    /// <returns>The attack that has reached Juan in this step, if one has.</returns>
    public Attack? Step(double dt, double courage = Silbon.CourageMost, bool blinded = false, Side? held = null)
    {
        _armOut -= dt;
        _sinceAttack += dt;
        Tighten(balance.GripPerSecond * dt);
        if (Now is not { } now)
        {
            _wait -= dt;
            // Whatever Juan's arm was doing, it is ready for what comes.
            if (_wait <= 0)
                (Now, Reach, _hasBegun, _armOut) = (_tricks.Next(), 0, true, 0);
            return null;
        }

        Reach += dt / SecondsFor(now, courage, blinded, held is { } arm && now.Uses(arm));
        if (Reach < 1)
            return null;
        if (now.Wanted is null)
        {
            End();
            return null;
        }

        Land();
        return now;
    }

    public Outcome Try(Answer answer)
    {
        if (!_hasBegun || _armOut > 0)
            return Outcome.Ignored;
        // Too late for the last attack, when the next has followed at once: it wasn't meant for this one.
        if (_sinceAttack < AfterAnAttack && answer != Now?.Wanted)
            return Outcome.Ignored;
        if (Now?.Wanted is not { } wanted)
        {
            bool fooled = Now is not null;
            End();
            _armOut = balance.TooSoonSeconds;
            Tighten(balance.TooSoonGrip);
            return fooled ? Outcome.Fooled : Outcome.TooSoon;
        }

        if (answer != wanted)
        {
            Land();
            return Outcome.Wrong;
        }

        End();
        return Outcome.Right;
    }

    public void Loosen(double by) => Grip = Math.Max(0, Grip - by);

    /// <summary>How long this attack takes to reach Juan.</summary>
    private double SecondsFor(Attack attack, double courage, bool blinded, bool isHeld)
    {
        double share = attack.Kind switch { AttackKind.Hand => 1, AttackKind.Trick => balance.TrickTime, _ => balance.LargeAttackTime };
        double seconds = FixedReach is { } fixedReach ? fixedReach * share
            : balance.ReachSeconds * share * _tricks.Pace * (balance.DesperateFactor + (1 - balance.DesperateFactor) * courage / Silbon.CourageMost);
        return Math.Max(balance.ReachLeast, seconds) * (attack.IsFirst ? balance.FirstTimeFactor : 1) * (blinded ? balance.BlindFactor : 1) * (isHeld ? balance.HeldFactor : 1);
    }

    private void Tighten(double by)
    {
        Grip = Math.Min(GripMost, Grip + by);
        IsLost |= Grip >= GripMost;
    }

    private void Land()
    {
        Tighten(balance.ClosedGrip * Strength);
        End();
    }

    private void End()
    {
        if (Now is null)
            return;
        (Now, Reach, _sinceAttack) = (null, 0, 0);
        _wait = random.NextDouble() < balance.AtOnceChance ? balance.AtOnceWait : random.Range(balance.BetweenHandsLeast, balance.BetweenHandsMost);
    }
}

namespace ElSilbon.Core;

public enum DanceMark { Great, Good, Missed }

/// <param name="At">When its arrow reaches the ring, in seconds from the beginning.</param>
/// <param name="Key">The arrow: the same four as in a fight.</param>
public sealed class DanceStep(double at, Answer key)
{
    public double At => at;

    public Answer Key => key;

    /// <summary>How it went, or null while it is still to come.</summary>
    public DanceMark? Mark { get; internal set; }
}

/// <summary>
/// The joropo, danced by eye: arrows come toward a ring in groups of three, as the music goes. Each is pressed when it is there.
/// </summary>
public sealed class Dance
{
    private const double RestAfterThree = 1.7;
    private const double EndsAfter = 0.9;
    private readonly GameBalance _balance;
    private readonly double _great, _good;

    /// <param name="isClumsy">Juan has drunk too much to step just in time.</param>
    internal Dance(GameBalance balance, SeededRandom random, bool isClumsy = false)
    {
        (_balance, IsClumsy) = (balance, isClumsy);
        (_great, _good) = isClumsy ? (balance.DanceGreat * balance.ClumsyStepFactor, balance.DanceGood * balance.ClumsyStepFactor) : (balance.DanceGreat, balance.DanceGood);
        var steps = new List<DanceStep>();
        double at = balance.DanceLead;
        Answer[] keys = balance.DanceTurns ? [Answer.StrikeLeft, Answer.StrikeRight, Answer.Duck, Answer.Push] : [Answer.StrikeLeft, Answer.StrikeRight, Answer.Duck];
        for (int i = 0; i < balance.DanceSteps; i++)
        {
            // Never three times the same.
            Answer[] allowed = [.. keys.Where(k => i < 2 || steps[i - 1].Key != k || steps[i - 2].Key != k)];
            steps.Add(new DanceStep(at, allowed[(int)(random.NextDouble() * allowed.Length)]));
            at += balance.DanceBeat * (i % 3 == 2 ? RestAfterThree : 1);
        }

        Steps = steps;
    }

    public IReadOnlyList<DanceStep> Steps { get; }

    /// <summary>The ring is smaller for somebody who can't walk straight.</summary>
    public bool IsClumsy { get; }

    /// <summary>Seconds since the beginning.</summary>
    public double Time { get; private set; }

    public int Points => Steps.Sum(s => s.Mark switch { DanceMark.Great => _balance.DancePoints, DanceMark.Good => _balance.DanceGoodPoints, _ => 0 });

    public bool IsOver => Time >= Steps[^1].At + EndsAfter;

    /// <returns>How the steps went that were decided now.</returns>
    public IReadOnlyList<DanceMark> Step(double dt, PlayerActions pressed)
    {
        Time += dt;
        var marks = new List<DanceMark>();
        Answer[] given = [.. Answers.In(pressed)];
        DanceStep? near = Steps.FirstOrDefault(s => s.Mark is null && Math.Abs(s.At - Time) <= _good);
        if (given.Length > 0 && near is not null)
        {
            // Several at once are never right.
            near.Mark = given.Length > 1 || given[0] != near.Key ? DanceMark.Missed
                : Math.Abs(near.At - Time) <= _great ? DanceMark.Great : DanceMark.Good;
            marks.Add(near.Mark.Value);
        }

        foreach (DanceStep late in Steps.Where(s => s.Mark is null && Time - s.At > _good))
        {
            late.Mark = DanceMark.Missed;
            marks.Add(DanceMark.Missed);
        }

        return marks;
    }
}

namespace ElSilbon.Core;

/// <summary>He counts the bones in his bag at Juan's door, one each second. If he has counted them all, half the home bonus is lost.</summary>
public sealed class HomeCount(double seconds)
{
    /// <summary>How many bones there are to count.</summary>
    public int Total { get; } = (int)Math.Round(seconds);

    public double SecondsLeft { get; private set; } = seconds;

    /// <summary>The bones he has counted.</summary>
    public int Counted => Math.Min(Total, (int)Math.Floor(Total - SecondsLeft + 1e-9));

    public bool IsFinished => SecondsLeft <= 0;

    public bool IsCounting => !IsFinished;

    /// <returns>True in the step in which he finishes.</returns>
    internal bool Step(double dt)
    {
        if (IsFinished)
            return false;
        SecondsLeft = Math.Max(0, SecondsLeft - dt);
        return IsFinished;
    }
}

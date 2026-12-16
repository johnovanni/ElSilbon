namespace ElSilbon.Core;

/// <summary>How drunk Juan is, from 0 to 100. Drink draws El Silbón, takes the breath, and blurs what Juan sees.</summary>
public sealed class Drunkenness(GameBalance balance)
{
    public const double Most = 100;

    public double Level { get; private set; }

    /// <summary>It was one too many.</summary>
    public bool IsAsleep => Level >= Most;

    /// <summary>How many times as far away he notices Juan.</summary>
    public double Lure => 1 + Level / Most;

    public double RunSeconds => Level > balance.DrunkBreathFrom ? balance.DrunkRunSeconds : balance.RunSeconds;

    public void Add(double by) => Level = Math.Clamp(Level + by, 0, Most);

    public void Wake() => Level = balance.DrunkAfterSleep;

    public void WearOff(double seconds) => Add(-seconds / balance.SecondsPerDrunkPoint);
}

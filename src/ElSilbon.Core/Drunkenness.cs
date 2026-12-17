namespace ElSilbon.Core;

/// <summary>
/// How drunk Juan is, from 0 to 100. It comes quickly and wears off slowly, by the clock of the night. It takes Juan's breath, his balance and his time,
/// and the drunker he is, the faster, stronger and taller El Silbón becomes, or seems.
/// </summary>
public sealed class Drunkenness(GameBalance balance)
{
    public const double Most = 100;

    public double Level { get; private set; }

    /// <summary>From 0, sober, to 1.</summary>
    public double Share => Level / Most;

    /// <summary>It was one too many.</summary>
    public bool IsAsleep => Level >= Most;

    /// <summary>The cup comes round again, and distant things are soft.</summary>
    public bool IsTipsy => Level >= balance.TipsyFrom;

    /// <summary>Juan doesn't walk straight, finds words slowly, and forgets the time.</summary>
    public bool IsClumsy => Level >= balance.ClumsyFrom;

    /// <summary>Juan sees double, and may fall when he runs.</summary>
    public bool MayFall => Level >= balance.FallsFrom;

    /// <summary>The host pours no more.</summary>
    public bool IsTooMuch => Level >= balance.HostStopsAt;

    public double RunSeconds => IsTipsy ? balance.DrunkRunSeconds : balance.RunSeconds;

    /// <summary>How many times as long everything in a village takes.</summary>
    public double TimeFactor => IsClumsy ? balance.ClumsyTimeFactor : 1;

    /// <summary>El Silbón's height in meters.</summary>
    public double HisHeight => balance.HisHeight + (balance.HisHeightMost - balance.HisHeight) * Share;

    /// <summary>How many times as fast he hunts.</summary>
    public double HisSpeed => 1 + balance.HisSpeedMore * Share;

    /// <summary>How many times as much each attack tightens his grip.</summary>
    public double HisStrength => 1 + balance.HisStrengthMore * Share;

    public void Add(double by) => Level = Math.Clamp(Level + by, 0, Most);

    /// <summary>Only time helps.</summary>
    public void WearOff(double nightMinutes) => Add(-nightMinutes / balance.MinutesPerDrunkPoint);
}

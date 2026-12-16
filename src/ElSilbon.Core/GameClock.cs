namespace ElSilbon.Core;

/// <summary>The night, from 7:00 PM to 5:30 AM.</summary>
public sealed class GameClock(GameBalance balance, int startMinute)
{
    private const int SevenPm = 19 * 60;

    /// <summary>Night minutes since 7:00 PM.</summary>
    public double Minutes { get; private set; } = startMinute;

    public bool IsDawn => Minutes >= balance.NightMinutes;

    public string Text => TextAt(Minutes);

    public void Advance(double seconds) =>
        Minutes = Math.Min(balance.NightMinutes, Minutes + seconds / 60 * balance.NightMinutes / balance.NightRealMinutes);

    /// <summary>Something in a village took this long.</summary>
    public void Spend(double minutes) => Minutes = Math.Min(balance.NightMinutes, Minutes + minutes);

    /// <summary>Before dawn.</summary>
    public double MinutesLeft => balance.NightMinutes - Minutes;

    public static string TextAt(double minutes)
    {
        int ofDay = (SevenPm + (int)(minutes + 1e-6)) % (24 * 60);
        int hour = ofDay / 60 % 12;
        return $"{(hour == 0 ? 12 : hour)}:{ofDay % 60:00} {(ofDay < 12 * 60 ? "AM" : "PM")}";
    }
}

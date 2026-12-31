namespace ElSilbon.Core;

/// <summary>Counts points. Those from drinking and dancing are only carried, and can be lost, until Juan has brought them to the next village.</summary>
public sealed class ScoreKeeper(GameBalance balance)
{
    /// <summary>Party points that are not safe yet.</summary>
    public int Carried { get; private set; }

    /// <summary>Party points that were carried safely to the next village, or home.</summary>
    public int Kept { get; private set; }

    /// <summary>Party points that were still carried when the night ended badly.</summary>
    public int Lost { get; private set; }

    public int Villages { get; private set; }

    public int TimesDrivenOff { get; private set; }

    public int ForVillages => Villages * balance.VillagePoints;

    /// <summary>Only the first few times count.</summary>
    public int ForDrivingOff => Math.Min(TimesDrivenOff, balance.DrivenOffCounts) * balance.DrivenOffPoints;

    public int ForHome { get; private set; }

    /// <summary>For the time left before dawn.</summary>
    public int ForTime { get; private set; }

    /// <summary>How often the player went back to a village after a bad end.</summary>
    public int TimesBack { get; private set; }

    /// <summary>What that has cost.</summary>
    public int ForGoingBack { get; private set; }

    /// <summary>He never reached home.</summary>
    public bool IsHalved { get; private set; }

    public int Total => Math.Max(0, Kept + ForVillages + ForDrivingOff + ForHome + ForTime - ForGoingBack) / (IsHalved ? 2 : 1);

    public void Carry(int points) => Carried += points;

    /// <summary>Points for something that he has brought to a village already.</summary>
    public void KeepNow(int points) => Kept += points;

    /// <returns>The party points that are safe from now on.</returns>
    public int ReachVillage()
    {
        Villages++;
        return Keep();
    }

    /// <returns>The points it was worth.</returns>
    public int DriveOff()
    {
        int before = ForDrivingOff;
        TimesDrivenOff++;
        return ForDrivingOff - before;
    }

    /// <param name="minutesLeft">Before dawn. Only whole minutes count.</param>
    /// <param name="countFinished">He had counted all the bones before he was driven off: half the home bonus.</param>
    public void ReachHome(double minutesLeft, bool countFinished = false)
    {
        Keep();
        (ForHome, ForTime) = (balance.HomePoints / (countFinished ? 2 : 1), (int)Math.Max(0, minutesLeft) * balance.MinutePoints);
    }

    /// <summary>He was captured, or dawn came first.</summary>
    public void Fail() => (Lost, Carried, IsHalved) = (Carried, 0, true);

    internal void Restore(NightSave save) =>
        (Carried, Kept, Villages, TimesDrivenOff, TimesBack, ForGoingBack) = (save.Carried, save.Kept, save.Villages, save.TimesDrivenOff, save.TimesBack, save.ForGoingBack);

    private int Keep()
    {
        int carried = Carried;
        (Kept, Carried) = (Kept + carried, 0);
        return carried;
    }
}

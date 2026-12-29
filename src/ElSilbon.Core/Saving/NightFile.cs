namespace ElSilbon.Core;

/// <summary>
/// The one night that can be gone on with. Whoever simply stops goes on where the last village was left, free of charge. After a bad end one can go back to a village:
/// a thousand points each time.
/// </summary>
public sealed class NightFile
{
    public const int CostEach = 1000;

    /// <summary>Which night this is, for the list of scores.</summary>
    public required string Id { get; init; }

    /// <summary>As Juan came to each village, by its number.</summary>
    public Dictionary<int, NightSave> Arrivals { get; init; } = [];

    /// <summary>As Juan last left a village.</summary>
    public NightSave? Departure { get; set; }

    /// <summary>He was caught, or dawn came.</summary>
    public bool IsOver { get; set; }

    public int TimesBack { get; set; }

    /// <summary>What all the times together have cost.</summary>
    public int Paid { get; set; }

    /// <summary>Where the night goes on.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public NightSave? Newest => Arrivals.Values.Append(Departure).OfType<NightSave>().OrderBy(s => s.Minutes).ThenBy(s => s.Departure is null ? 0 : 1).LastOrDefault();

    /// <summary>All of it belongs to the map as it is made today, and could have been written by a game.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool CanBeRead => Arrivals.All(a => a.Value is { Departure: null } save && save.Farthest == a.Key) && !(IsOver && Departure is not null)
        && Arrivals.Values.Append(Departure).OfType<NightSave>().All(s => s.Version == NightSave.CurrentVersion);

    /// <summary>What it costs to go on from <see cref="Newest"/>.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public int CostOfGoingOn => IsOver ? CostEach : 0;

    public void Add(NightSave save)
    {
        if (save.Departure is null)
            Arrivals[save.Farthest] = save;
        else
            Departure = save;
    }

    /// <summary>The night has ended badly. What Juan did after he came to the last village is lost.</summary>
    public void End() => (Departure, IsOver) = (null, true);

    /// <summary>Goes on where the night was. After a bad end it costs the same as going back.</summary>
    public NightSave? GoOn() => IsOver && Newest is { } newest ? GoBackTo(newest.Farthest) : Newest;

    /// <summary>Goes back to when Juan came to this village. All that came later is forgotten.</summary>
    public NightSave GoBackTo(int village)
    {
        (TimesBack, IsOver, Departure) = (TimesBack + 1, false, null);
        foreach (int later in Arrivals.Keys.Where(v => v > village).ToArray())
            Arrivals.Remove(later);
        NightSave then = Arrivals[village];
        int cost = CostOf(then);
        // An earlier village may not have had as much. What couldn't be paid there isn't owed later.
        Paid = cost;
        return Arrivals[village] = then with { TimesBack = TimesBack, ForGoingBack = cost };
    }

    /// <summary>The points that are left after going back there.</summary>
    public int PointsAfterGoingBack(int village) => Arrivals[village] is var then ? (then with { ForGoingBack = CostOf(then) }).Points : 0;

    /// <summary>A thousand more than was paid before, and never more than there was.</summary>
    private int CostOf(NightSave then) => Math.Min((then with { ForGoingBack = 0 }).Points, Paid + CostEach);
}

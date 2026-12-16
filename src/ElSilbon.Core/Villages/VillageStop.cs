namespace ElSilbon.Core;

/// <param name="IsDone">False if it can't be had. Then the words say why.</param>
public sealed record VillageAnswer(bool IsDone, string Words);

/// <summary>How things would stand after a choice.</summary>
/// <param name="Carried">Party points at risk.</param>
/// <param name="FallsAsleep">It would be one drink too many.</param>
/// <param name="IsDawn">The night would be over.</param>
public sealed record Outlook(int Carried, double Drunk, string Time, int Money, bool FallsAsleep, bool IsDawn);

/// <summary>Juan has stopped in a village. The night waits, and each choice takes its own time.</summary>
public sealed class VillageStop
{
    private readonly Dictionary<VillageChoice, VillageActivity> _choices;
    private readonly SeededRandom _random;

    internal VillageStop(Game game, int index, VillagePast past, SeededRandom random)
    {
        (Game, Index, Past, _random) = (game, index, past, random);
        _choices = new VillageActivity[]
        {
            new Drink(this), new DanceJoropo(this), new Eat(this), new BuyChili(this), new BuyWhip(this), new BuyArepa(this),
            new WalkOn(this), new RideOn(this), new TakeHorse(this), new RentMotorcycle(this), new TakeBus(this),
        }.ToDictionary(a => a.Kind);
    }

    internal Game Game { get; }

    /// <summary>Which place it is, counted from the first village.</summary>
    public int Index { get; }

    public VillagePast Past { get; }

    public Place Place => Game.World.Places[Index];

    /// <summary>The place that the road leads to.</summary>
    public Place Next => Game.World.Places[Index + 1];

    public bool IsLastStretch => Next.IsHome;

    /// <summary>The first village, where the night begins.</summary>
    public bool IsStart => Index == 0;

    /// <summary>About how many minutes of the night it takes to go home from here on foot, hiding now and then.</summary>
    public double MinutesHomeOnFoot =>
        Game.World.DistanceHome(Place.Position) / Game.Balance.UsualPace / 60 * Game.Balance.NightMinutes / Game.Balance.NightRealMinutes;

    /// <summary>Before dawn.</summary>
    public double MinutesLeft => Game.Clock.MinutesLeft;

    /// <summary>Not null while Juan dances.</summary>
    public Dance? Dance { get; private set; }

    public VillageActivity this[VillageChoice choice] => _choices[choice];

    public VillageAnswer Choose(VillageChoice choice)
    {
        if (Dance is not null || Game.Village != this)
            return new VillageAnswer(false, "");
        VillageActivity activity = _choices[choice];
        if (activity.WhyNot is { } why)
            return new VillageAnswer(false, why);
        Game.Belongings.Pay(activity.Price);
        Game.PassInVillage(activity.Minutes);
        return new VillageAnswer(true, Game.Status == GameStatus.Playing ? activity.Do() : "");
    }

    public Outlook After(VillageChoice choice)
    {
        VillageActivity activity = _choices[choice];
        double drunk = Math.Clamp(Game.Drink.Level + activity.Drunk, 0, Drunkenness.Most);
        bool sleeps = activity.Drunk > 0 && drunk >= Drunkenness.Most;
        double minutes = Game.Clock.Minutes + activity.Minutes + (sleeps ? Game.Balance.SleepMinutes : 0);
        return new Outlook(Game.Score.Carried + activity.Points, sleeps ? Game.Balance.DrunkAfterSleep : drunk, GameClock.TextAt(Math.Min(minutes, Game.Balance.NightMinutes)),
            Game.Belongings.Money - activity.Price, sleeps, minutes >= Game.Balance.NightMinutes);
    }

    /// <summary>Dances on, if Juan is dancing.</summary>
    /// <returns>How the steps went that were decided now.</returns>
    public IReadOnlyList<DanceMark> StepDance(double dt, PlayerActions pressed)
    {
        if (Dance is null)
            return [];
        IReadOnlyList<DanceMark> marks = Dance.Step(dt, pressed);
        if (!Dance.IsOver)
            return marks;
        Game.Score.Carry(Dance.Points);
        Dance = null;
        return marks;
    }

    internal void StartDance() => Dance = new Dance(Game.Balance, _random.Fork($"dance {Index}"));

    internal void Leave() => Game.LeaveVillage();
}

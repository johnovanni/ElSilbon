namespace ElSilbon.Core;

/// <param name="IsDone">False if it can't be had. Then the words say why.</param>
public sealed record VillageAnswer(bool IsDone, string Words);

/// <summary>How things would stand after a choice.</summary>
/// <param name="Carried">Points at risk.</param>
/// <param name="PassesOut">It would be one cup too many.</param>
/// <param name="IsDawn">The night would be over.</param>
public sealed record Outlook(int Carried, double Drunk, string Time, int Money, bool PassesOut, bool IsDawn);

/// <summary>What Juan does with the cup in front of him.</summary>
public enum CupAnswer { Drink, EatFirst, Decline }

/// <summary>
/// Juan has stopped in a village. The night waits, and each choice takes its own time. The host offers a cup, as a good host does. What Juan makes of it is his own affair.
/// </summary>
public sealed class VillageStop
{
    private readonly Dictionary<VillageChoice, VillageActivity> _choices;
    private readonly SeededRandom _random;
    private readonly VerseDeck _verses;

    internal VillageStop(Game game, int index, VillagePast past, SeededRandom random, VerseDeck verses)
    {
        (Game, Index, Past, _random, _verses) = (game, index, past, random, verses);
        _choices = new VillageActivity[]
        {
            new DanceJoropo(this), new SingVerses(this), new AnotherCup(this), new RestInHammock(this), new Eat(this), new BuyChili(this), new BuyWhip(this), new BuyArepa(this),
            new WalkOn(this), new RideOn(this), new TakeHorse(this), new HireMule(this), new TakeBoat(this),
        }.ToDictionary(a => a.Kind);
        IsCupOffered = !past.WasWelcomed && !game.Drink.IsTooMuch;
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

    /// <summary>The host holds out a cup, and nothing else happens before Juan has answered.</summary>
    public bool IsCupOffered { get; private set; }

    /// <summary>Not null while Juan dances.</summary>
    public Dance? Dance { get; private set; }

    /// <summary>Not null while verses are sung to Juan.</summary>
    public VerseContest? Verses { get; private set; }

    public VillageActivity this[VillageChoice choice] => _choices[choice];

    /// <summary>Juan is still here, and the night isn't over.</summary>
    public bool IsOpen => Game.Village == this;

    private bool IsBusy => !IsOpen || IsCupOffered || Dance is not null || Verses is not null;

    /// <summary>Why Juan can't eat before he drinks, or null.</summary>
    public string? WhyNotEatFirst => _choices[VillageChoice.Eat].WhyNot;

    /// <summary>Answers the host who holds out the cup.</summary>
    public VillageAnswer AnswerCup(CupAnswer answer)
    {
        if (!IsCupOffered || Game.Village != this || (answer == CupAnswer.EatFirst && WhyNotEatFirst is not null))
            return new VillageAnswer(false, "");
        (IsCupOffered, Past.WasWelcomed) = (false, true);
        if (answer == CupAnswer.Decline)
        {
            StartVerses(true);
            return new VillageAnswer(true, "");
        }

        (string ate, string seen) = answer == CupAnswer.EatFirst && Do(VillageChoice.Eat) is var meal ? (meal.Answer.Words, meal.Seen) : ("", "");
        if (Game.Village != this)
            return new VillageAnswer(true, "");
        VillageAnswer drank = Choose(VillageChoice.Cup);
        return drank with { IsDone = true, Words = ate == "" ? drank.Words : $"YOU EAT FIRST. {drank.Words}{(seen == "" ? "" : $"\n{seen}")}" };
    }

    public VillageAnswer Choose(VillageChoice choice)
    {
        (VillageAnswer answer, string seen) = Do(choice);
        return seen == "" ? answer : answer with { Words = answer.Words == "" ? seen : $"{answer.Words}\n{seen}" };
    }

    /// <returns>What comes of it, and what somebody has said about the treasure in Juan's bag.</returns>
    private (VillageAnswer Answer, string Seen) Do(VillageChoice choice)
    {
        if (IsBusy)
            return (new VillageAnswer(false, ""), "");
        VillageActivity activity = _choices[choice];
        if (activity.WhyNot is { } why)
            return (new VillageAnswer(false, why), "");
        // Whoever is paid, or says goodbye, sees what Juan has in his bag.
        string seen = activity.Price > 0 || activity.IsLeaving ? Game.ShowTreasures() : "";
        if (activity.IsLeaving)
            Game.SaveNight(Index, choice);
        Game.Belongings.Pay(activity.Price);
        Game.PassInVillage(activity.Minutes);
        if (Game.Status != GameStatus.Playing)
        {
            if (seen != "")
                Game.TellAtTheEnd(seen);
            return (new VillageAnswer(true, ""), "");
        }

        string words = activity.Do();
        // On the road again, the night's own message line tells it.
        if (activity.IsLeaving && seen != "")
            Game.Say(seen);
        return (new VillageAnswer(true, words), seen);
    }

    public Outlook After(VillageChoice choice)
    {
        VillageActivity activity = _choices[choice];
        double drunk = Math.Max(0, Game.Drink.Level - activity.Minutes / Game.Balance.MinutesPerDrunkPoint) + activity.Drunk;
        bool falls = activity.Drunk > 0 && drunk >= Drunkenness.Most;
        double minutes = Game.Clock.Minutes + activity.Minutes + (falls ? Game.Balance.PassedOutMinutes : 0);
        return new Outlook(Game.Score.Carried + activity.Points, falls ? Drunkenness.Most - Game.Balance.PassedOutMinutes / Game.Balance.MinutesPerDrunkPoint : drunk,
            GameClock.TextAt(Math.Min(minutes, Game.Balance.NightMinutes)), Game.Belongings.Money - activity.Price, falls, minutes >= Game.Balance.NightMinutes);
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
        OfferAgain();
        return marks;
    }

    /// <summary>Juan answers the singer.</summary>
    /// <returns>Whether it was a good answer, and what is said about it.</returns>
    public VillageAnswer AnswerVerse(int choice)
    {
        if (Verses is not { } contest || Game.Village != this)
            return new VillageAnswer(false, "");
        Verse good = contest.Now.Choices[contest.Now.RightOne];
        bool isRight = contest.Answer(choice);
        if (contest.IsDecline)
        {
            Verses = null;
            Game.PassInVillage(Game.Balance.DeclineMinutes);
            if (Game.Status != GameStatus.Playing)
                return new VillageAnswer(isRight, "");
            if (isRight)
                return new VillageAnswer(true, "WELL SAID! THEY LAUGH, AND BRING YOU COFFEE INSTEAD");
            Game.PassInVillage(_choices[VillageChoice.Cup].Minutes);
            return new VillageAnswer(false, Game.Status != GameStatus.Playing ? "" : $"THEY LAUGH KINDLY, AND HAND YOU THE CUP. {DrinkCup()}\n{ShouldBe(good)}");
        }

        if (isRight)
            Game.Score.Carry(Game.Balance.VersePoints);
        string words = isRight ? $"¡BIEN DICHO! (Well said!)  +{Game.Balance.VersePoints}" : ShouldBe(good);
        if (!contest.IsOver)
            return new VillageAnswer(isRight, words);
        Verses = null;
        OfferAgain();
        return new VillageAnswer(isRight, $"{words}\n{contest.Right} OF {contest.Rounds} ANSWERED WELL");
    }

    private static string ShouldBe(Verse good) => $"IT SHOULD BE: \"{good.First} {good.Second}\" ({good.English})";

    /// <summary>It goes down, and the time for it has passed.</summary>
    internal string DrinkCup()
    {
        Past.Cups++;
        Game.Drink.Add(_choices[VillageChoice.Cup].Drunk);
        if (!Game.Drink.IsAsleep)
            return Game.Drink.IsClumsy ? "YOUR HEAD SPINS" : Game.Drink.IsTipsy ? "IT GOES TO YOUR HEAD" : "IT BURNS, AND WARMS YOU";
        Game.PassInVillage(Game.Balance.PassedOutMinutes);
        return $"YOU PASS OUT. THEY PUT YOU IN A HAMMOCK, AND YOU WAKE AT {Game.Clock.Text}";
    }

    internal void StartDance() => Dance = new Dance(Game.Balance, _random.Fork($"dance {Index}"), Game.Drink.IsClumsy);

    internal void StartVerses(bool isDecline) =>
        Verses = new VerseContest(isDecline, isDecline ? 1 : Game.Balance.VerseRounds, () => _verses.Deal(isDecline, Game.Drink, Past.Cups > 0));

    /// <summary>Juan had already chosen how to go on when the night was saved.</summary>
    internal void LeaveAgain(VillageChoice how)
    {
        IsCupOffered = false;
        if (!_choices[how].IsLeaving || !Choose(how).IsDone)
            throw new InvalidDataException($"Juan can't leave by {how}.");
    }

    internal void Leave() => Game.LeaveVillage();

    /// <summary>To somebody who has had a few, the cup comes round again after every dance and song.</summary>
    private void OfferAgain() => IsCupOffered = Game.Drink is { IsTipsy: true, IsTooMuch: false };
}

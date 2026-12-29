namespace ElSilbon.Core;

/// <summary>What the animals know of one moment.</summary>
/// <param name="Minute">Of the night, after 7:00 PM.</param>
/// <param name="His">How far away he is. Null when he is gone.</param>
public sealed record AnimalMoment(double Minute, Vec2 Player, double Heading, double? His)
{
    /// <summary>One of his seven notes is still to come. Nothing covers his whistle.</summary>
    public bool IsWhistling { get; init; }

    /// <summary>In the rain nothing calls.</summary>
    public bool IsRaining { get; init; }

    /// <summary>It has rained, and the toads are busy.</summary>
    public bool IsWet { get; init; }

    /// <summary>A clearing or a long bare stretch is near. Asked only when an animal is about to call.</summary>
    public Func<bool> IsOpenGround { get; init; } = () => false;
}

/// <summary>The voices of the night. They fall silent when he comes near, and that is a warning too.</summary>
public sealed class AnimalChorus(SeededRandom random, GameBalance balance)
{
    private double _wait = random.Range(3, 12), _sinceCall = double.MaxValue;
    private (AnimalKind Kind, Vec2 From)? _last;

    /// <summary>He is near, and nothing calls.</summary>
    public bool IsQuiet { get; private set; }

    /// <summary>Who called in the last few seconds, and from where.</summary>
    public (AnimalKind Kind, Vec2 From)? Last => _sinceCall < balance.AnimalShownSeconds ? _last : null;

    internal SeededRandom Luck => random;

    /// <summary>Seconds until the next one calls.</summary>
    internal double Wait { get => _wait; set => _wait = value; }

    /// <summary>One has called that isn't one of these. They let it finish.</summary>
    internal void Hear(AnimalCalls call)
    {
        (_last, _sinceCall) = ((call.Kind, call.From), 0);
        _wait = Math.Max(_wait, balance.WrongWhistleEvery + 2);
    }

    public IReadOnlyList<GameEvent> Step(double dt, AnimalMoment now)
    {
        _sinceCall += dt;
        _wait -= dt;
        bool wasQuiet = IsQuiet;
        IsQuiet = now.His <= (wasQuiet ? balance.AnimalsCallAgain : balance.AnimalsHearHim);
        // When he has gone, it takes them a moment to begin again.
        if (IsQuiet || now.IsRaining)
            _wait = Math.Max(_wait, balance.AnimalsBeginAfter);
        if (IsQuiet)
            return !wasQuiet && !now.IsRaining && _sinceCall <= balance.AnimalsMissedFor ? [new AnimalsFallSilent()] : [];
        if (_wait > 0 || now.IsWhistling)
            return [];
        (AnimalKind kind, double busier) = Pick(now);
        // More toads after rain are heard besides the others, not in their place.
        _wait = random.Range(balance.AnimalsWaitLeast, balance.AnimalsWaitMost) / busier;
        Vec2 from = now.Player + Vec2.FromHeading(random.Range(-Math.PI, Math.PI)) * random.Range(balance.AnimalsNearest, balance.AnimalsFarthest);
        (_last, _sinceCall) = ((kind, from), 0);
        return [new AnimalCalls(kind, from, WhistleModel.DirectionOf(Vec2.WrapAngle(now.Player.HeadingTo(from) - now.Heading)))];
    }

    /// <returns>Who calls, and how many times as much is to be heard now as on a dry night.</returns>
    private (AnimalKind Kind, double Busier) Pick(AnimalMoment now)
    {
        bool isOpen = now.IsOpenGround();
        double Often(Animal a) => now.Minute < a.From || now.Minute > a.To || (a.Kind == AnimalKind.ThickKnee && !isOpen) ? 0
            : a.Often * (a.Kind == AnimalKind.Pauraque && (now.Minute < balance.PauraqueBusyUntil || now.Minute > balance.PauraqueBusyFrom) ? balance.PauraqueBusy : 1);
        double Now(Animal a) => Often(a) * (a.Kind == AnimalKind.Toad && now.IsWet ? balance.ToadsWhenWet : 1);
        double all = Animal.All.Sum(Now), busier = all / Animal.All.Sum(Often), left = random.NextDouble() * all;
        foreach (Animal animal in Animal.All)
            if ((left -= Now(animal)) < 0)
                return (animal.Kind, busier);
        return (AnimalKind.Toad, busier);
    }
}

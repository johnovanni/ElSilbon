namespace ElSilbon.Core;

/// <summary>What has happened in one village.</summary>
public sealed record PastSave(bool WasWelcomed, int Cups, bool HasDanced, bool HasSung, bool HasEaten);

/// <summary>One dog, in the order in which the map lists them.</summary>
public sealed record DogSave(DogState State, Vec2 Position, double Heading, bool IsTired, double Rested, double TimeLeft);

/// <summary>One horse or mule, in the order in which the map lists them.</summary>
public sealed record MountSave(Vec2 Position, double Heading, int Village, bool IsAtVillage, double RunsFor);

/// <summary>What he has tried on Juan.</summary>
public sealed record TricksSave(IReadOnlyList<AttackKind> Met, AttackKind? LastKind, Side LastSide, bool LastWasFirst, int Made, int SameSide, int SameKind, int TimesDrivenOff);

/// <summary>
/// A night, as it is in a village. The map isn't saved: its word makes the same one again. What only lasts a moment isn't saved either:
/// in a village nobody hunts, runs, falls or fights.
/// </summary>
public sealed record NightSave
{
    /// <summary>Another number for another map: the places in an older save wouldn't fit.</summary>
    public const int CurrentVersion = 1;

    public int Version { get; init; } = CurrentVersion;

    public required GameOptions Options { get; init; }

    /// <summary>The village where Juan is.</summary>
    public required int At { get; init; }

    /// <summary>Its name.</summary>
    public string Where { get; init; } = "";

    /// <summary>What the clock says there.</summary>
    public string Time => GameClock.TextAt(Minutes);

    /// <summary>The farthest village he has reached.</summary>
    public required int Farthest { get; init; }

    /// <summary>How he was leaving, if he was. It is done again when the night goes on.</summary>
    public VillageChoice? Departure { get; init; }

    public double Minutes { get; init; }

    public double Drunk { get; init; }

    // Points
    public int Carried { get; init; }
    public int Kept { get; init; }
    public int Villages { get; init; }
    public int TimesDrivenOff { get; init; }
    public int TimesBack { get; init; }
    public int ForGoingBack { get; init; }

    // Juan
    public Vec2 Player { get; init; }
    public double Heading { get; init; }
    public double Breath { get; init; }
    public bool IsOutOfBreath { get; init; }
    public bool HasWhip { get; init; }
    public int GarrochaStrikes { get; init; }
    public int Chili { get; init; }
    public int Arepas { get; init; }
    public int Money { get; init; }
    public DefenseKind InHand { get; init; }

    // El Silbón
    public Vec2 Him { get; init; }
    public double Courage { get; init; }

    /// <summary>How long he has been gone, if he was driven off.</summary>
    public double? GoneFor { get; init; }
    public required TricksSave Tricks { get; init; }

    // The night
    public required IReadOnlyDictionary<int, PastSave> Pasts { get; init; }
    public required IReadOnlyList<int> EncountersMet { get; init; }
    public required IReadOnlyList<int> TrailsStarted { get; init; }

    /// <summary>The stretches where something was seen moving far ahead. Not in saves of before there was such a thing.</summary>
    public IReadOnlyList<int> GlimpsesSeen { get; init; } = [];
    public bool WasRescued { get; init; }
    public double Played { get; init; }
    public double SinceRain { get; init; }
    public required IReadOnlyList<Vec2> Route { get; init; }
    public required IReadOnlyList<int> FindsTaken { get; init; }

    /// <summary>The finds that Juan took while he was too drunk to know what they were, by their numbers.</summary>
    public IReadOnlyList<int> InDoubt { get; init; } = [];

    /// <summary>Those of them that he has already brought to a village.</summary>
    public IReadOnlyList<int> InDoubtButSafe { get; init; } = [];

    /// <summary>The bluish light has been explained.</summary>
    public bool KnowsTheLight { get; init; }
    public required IReadOnlyList<DogSave> Dogs { get; init; }

    /// <summary>Those that follow, by their numbers in <see cref="Dogs"/>, the first one first.</summary>
    public required IReadOnlyList<int> Friends { get; init; }
    public required IReadOnlyList<MountSave> Mounts { get; init; }

    /// <summary>The number of the animal under Juan.</summary>
    public int? Riding { get; init; }

    /// <summary>The verses that are still to be heard: the contest's, and those that decline a cup.</summary>
    public required IReadOnlyList<int> VersesLeft { get; init; }
    public required IReadOnlyList<int> DeclinesLeft { get; init; }

    /// <summary>When the next animal calls.</summary>
    public double AnimalsWait { get; init; }

    /// <summary>Where each stream of chance has come to, so that the night goes on by the same luck.</summary>
    public required IReadOnlyList<ulong> Luck { get; init; }

    /// <summary>What it would be worth now.</summary>
    public int Points => Math.Max(0, Kept + Villages * Balance.VillagePoints + Math.Min(TimesDrivenOff, Balance.DrivenOffCounts) * Balance.DrivenOffPoints - ForGoingBack);

    private GameBalance Balance => GameBalance.For(Options.Difficulty);
}

/// <summary>Juan has come to a village or leaves one, and the night can be gone on with from here.</summary>
public sealed record NightSaved(NightSave Save) : GameEvent
{
    public override string? Caption => "YOUR NIGHT IS SAVED";
}

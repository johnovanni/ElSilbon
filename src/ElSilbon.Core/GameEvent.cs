namespace ElSilbon.Core;

public enum GameStatus { Playing, Captured, Home, Dawn }

/// <summary>Something that happened, for the screen and the speakers. Each can be seen as well as heard.</summary>
public abstract record GameEvent
{
    /// <summary>Words that say the same, where words are needed.</summary>
    public virtual string? Caption => null;

    /// <summary>Whether the screen shows it in a picture.</summary>
    public virtual bool HasPictureSign => false;
}

/// <param name="Note">From 0, do, to 6, si.</param>
/// <param name="Seconds">Until the next note.</param>
public sealed record WhistleNote(int Note, WhistleLevel Level, double Loudness, double Bearing, double Seconds = 0.45) : GameEvent
{
    public override bool HasPictureSign => true;
}

public sealed record WhistleChanged(WhistleLevel Level, CaptionText Text) : GameEvent
{
    public override string? Caption => Text.Main;

    public override bool HasPictureSign => true;
}

/// <summary>The view dips with every step.</summary>
public sealed record Footstep(Terrain On, bool IsHoof = false) : GameEvent
{
    public override bool HasPictureSign => true;
}

public sealed record HiddenChanged(bool IsHidden) : GameEvent
{
    public override string? Caption => IsHidden ? "HIDDEN" : null;

    public override bool HasPictureSign => true;
}

/// <param name="Points">For reaching it.</param>
/// <param name="Kept">Party points that were carried, and are safe now.</param>
public sealed record VillageReached(Place Place, int Points = 0, int Kept = 0) : GameEvent
{
    public override string? Caption => $"{Place.Name}. You are safe among the torches."
        + (Points > 0 ? $"\n+{Points} POINTS" + (Kept > 0 ? $", AND THE {Kept} YOU CARRIED ARE SAFE NOW" : "") : "");
}

public enum DogDeed { Joined, Attacked, Tired, RanOff, CameBack, Rested, FellBehind }

public sealed record DogDid(Dog Dog, DogDeed Deed) : GameEvent
{
    public override string? Caption => Deed switch
    {
        DogDeed.Joined => $"{Dog.Name} ({Dog.Meaning}) IS YOUR FRIEND NOW",
        DogDeed.Attacked => $"{Dog.Name} ATTACKS HIM!",
        DogDeed.Tired => $"{Dog.Name} IS TIRED NOW",
        DogDeed.RanOff => $"{Dog.Name} RAN OFF! It will come back.",
        DogDeed.Rested => $"{Dog.Name} IS RESTED",
        DogDeed.FellBehind => $"{Dog.Name} STAYS BEHIND",
        _ => $"{Dog.Name} IS BACK",
    };

    public override bool HasPictureSign => true;
}

public enum DogNews { Tired, Rested, LeftBehind }

/// <summary>All the dogs that are tired now, or that have just rested or stayed behind, in one message.</summary>
/// <param name="CanRest">He is far enough away to stay in one place.</param>
public sealed record DogsChanged(IReadOnlyList<string> Names, DogNews News, bool CanRest = true) : GameEvent
{
    public override string? Caption
    {
        get
        {
            bool one = Names.Count == 1;
            string all = one ? Names[0] : $"{string.Join(", ", Names.SkipLast(1))} AND {Names[^1]}", are = one ? "IS" : "ARE";
            return News switch
            {
                DogNews.Rested => $"{all} {are} RESTED AND READY",
                DogNews.LeftBehind => $"{all} {are} TOO TIRED TO RUN, AND {(one ? "STAYS" : "STAY")} BEHIND.\n{(one ? "It" : "They")} will find you again.",
                _ => $"{all} {are} TIRED." + (CanRest ? $"\nStay in one place to let {(one ? "it" : "them")} rest. Don't run." : ""),
            };
        }
    }

    public override bool HasPictureSign => true;
}

/// <summary>They have noticed him and point at him. Where he is changes as the player turns, so the list of dogs says that.</summary>
public sealed record DogsGrowl(int Dogs) : GameEvent
{
    public override string? Caption => Dogs == 1 ? "YOUR DOG GROWLS AND POINTS AT HIM!" : "YOUR DOGS GROWL AND POINT AT HIM!";

    public override bool HasPictureSign => true;
}

/// <summary>The player has come to where the jungle closes, or to the river.</summary>
public sealed record EdgeReached(bool IsRiver = false, bool IsCreek = false) : GameEvent
{
    public override string? Caption => IsCreek ? "The caño (creek) is too deep to wade. Cross on the log, or by the stones on the road."
        : IsRiver ? "The river is wide and deep. Nobody swims it at night." : "The jungle is too thick to go on here.";
}

/// <summary>Juan is near his house, and El Silbón hurries ahead of him to the door.</summary>
public sealed record HeRushesToTheDoor : GameEvent
{
    public override string? Caption => "HE RUSHES AHEAD OF YOU, TO YOUR DOOR!\nHe will sit there and count your bones.";

    public override bool HasPictureSign => true;
}

/// <param name="Total">The bones in his bag, one a second.</param>
public sealed record CountStarted(int Total) : GameEvent
{
    public override string? Caption => $"HE COUNTS YOUR BONES AT YOUR DOOR. Drive him off before he reaches {Total}!";

    public override bool HasPictureSign => true;
}

/// <summary>At Juan's door one more bone has gone from his hand into his bag.</summary>
public sealed record BoneCounted(int Number, int Total) : GameEvent
{
    public override string? Caption => $"{NumberWords.Spanish(Number).ToUpperInvariant()}: {NumberWords.English(Number)}";

    public override bool HasPictureSign => true;
}

public sealed record CountFinished : GameEvent
{
    public override string? Caption => "HE HAS COUNTED THEM ALL. Drive him off anyway: half the home bonus is still yours.";

    public override bool HasPictureSign => true;
}

/// <summary>Musicians found Juan in his hands, and he fled from their music. It happens once a night, to somebody who has danced.</summary>
public sealed record Rescued : GameEvent
{
    public override string? Caption => "MUSICIANS COMING HOME FROM A JOROPO (a country dance) FIND YOU. HE FLEES FROM THEIR MUSIC.";

    public override bool HasPictureSign => true;
}

/// <summary>The dog that cries among the trees. Where it is changes as Juan turns, so it is told again.</summary>
public sealed record DogWhimpers(Direction Where) : GameEvent
{
    public override string? Caption => $"A DOG WHIMPERS, {Captions.Words(Where).ToUpperInvariant()}. It is lost among the trees.";

    public override bool HasPictureSign => true;
}

/// <summary>An animal of the llano calls, somewhere out in the dark.</summary>
public sealed record AnimalCalls(AnimalKind Kind, Vec2 From, Direction Where) : GameEvent
{
    public override string? Caption => Animal.Of(Kind) is var a ? $"{a.Spanish} ({a.English}) {a.Does}, {Captions.Words(Where)}" : null;

    public override bool HasPictureSign => true;
}

/// <summary>He has come near, and nothing calls any more.</summary>
public sealed record AnimalsFallSilent : GameEvent
{
    public override string? Caption => "THE FROGS HAVE GONE QUIET.";

    public override bool HasPictureSign => true;
}

/// <summary>A bolt, far off over the llano. The whole sky lights up behind the trees at once, and then the light only sinks: nothing flickers.</summary>
/// <param name="Heading">Where it strikes, as a heading on the map.</param>
/// <param name="Shape">Each number is another bolt.</param>
public sealed record Lightning(double Heading, int Shape) : GameEvent
{
    private const double Rises = 0.06, Halves = 0.3, FadesFrom = 0.9, Lasts = 1.4, BoltFrom = 0.22, BoltLasts = 0.45;

    public override bool HasPictureSign => true;

    /// <summary>How bright it is so many seconds after it began, from 0 to 1.</summary>
    public static double Brightness(double seconds)
    {
        if (seconds <= Rises)
            return Math.Max(0, seconds / Rises);
        return Math.Pow(0.5, (seconds - Rises) / Halves) * Math.Clamp((Lasts - seconds) / (Lasts - FadesFrom), 0, 1);
    }

    /// <summary>How much of the bolt itself is still to be seen, from 0 to 1.</summary>
    public static double BoltLight(double seconds) => seconds < 0 ? 0 : Math.Clamp((BoltLasts - seconds) / (BoltLasts - BoltFrom), 0, 1);
}

public sealed record Thunder : GameEvent
{
    public override string? Caption => "TRUENO (thunder) rolls over the llano";

    public override bool HasPictureSign => true;
}

/// <summary>What the musicians say, in Spanish and in English.</summary>
public sealed record MusiciansSay(string Spanish, string English) : GameEvent
{
    public override string? Caption => $"THE MUSICIANS: \"{Spanish}\"\n({English})";

    public override bool HasPictureSign => true;
}

/// <summary>Juan has drunk too much to stand still among the bushes.</summary>
public sealed record Rustled : GameEvent
{
    public override string? Caption => "YOU SWAY, AND THE LEAVES RUSTLE! Stand still again.";

    public override bool HasPictureSign => true;
}

/// <summary>Juan has run when he could hardly walk.</summary>
public sealed record Stumbled : GameEvent
{
    public override string? Caption => "YOU STUMBLE AND FALL!";

    public override bool HasPictureSign => true;
}

/// <summary>He has taken hold. The view fills with him.</summary>
public sealed record Grabbed : GameEvent
{
    public override string? Caption => "HE HAS HOLD OF YOU!";

    public override bool HasPictureSign => true;
}

/// <param name="CourageLeft">His, after the blow.</param>
/// <param name="Side">Which of his hands was struck. Null in the open, and for chili.</param>
/// <param name="IsFight">He holds Juan.</param>
/// <param name="IsPushedBack">He gives way before the pole.</param>
public sealed record Struck(DefenseKind Kind, double CourageLeft = 0, Side? Side = null, bool IsFight = true, bool IsPushedBack = false) : GameEvent
{
    public override string? Caption => Kind switch
    {
        DefenseKind.Chili when !IsFight => "CHILI IN HIS EYES! HE CAN'T SEE. RUN OR HIDE!",
        DefenseKind.Chili => "CHILI IN HIS EYES! HIS HANDS ARE SLOW",
        DefenseKind.Struggle => $"YOU PUSH HIS HAND AWAY! HIS COURAGE IS {Math.Ceiling(CourageLeft):0}",
        _ when IsPushedBack => "YOU HIT HIM, AND HE FALLS BACK! RUN OR HIDE!",
        _ => $"YOU HIT HIM! HIS COURAGE IS {Math.Ceiling(CourageLeft):0}",
    };

    public override bool HasPictureSign => true;
}

/// <summary>Juan ducked or pushed in time.</summary>
/// <param name="CourageLeft">His, after it.</param>
public sealed record Escaped(Attack Attack, double CourageLeft) : GameEvent
{
    public override string? Caption => Attack.Kind == AttackKind.Sack ? "YOU DUCK UNDER HIS BAG OF BONES!" : "YOU PUSH HIM BACK!";

    public override bool HasPictureSign => true;
}

/// <summary>One of his attacks has reached Juan.</summary>
/// <param name="Given">What Juan did instead. Null: nothing, and then it was too late.</param>
/// <param name="With">What was in his hand then.</param>
public sealed record AttackLanded(Attack Attack, Answer? Given = null, DefenseKind With = DefenseKind.Struggle) : GameEvent
{
    public override string? Caption => Attack.Kind switch
    {
        AttackKind.Sack => "HIS BAG HITS YOU! DUCK WITH ↓",
        AttackKind.BothHands => "BOTH HANDS CLOSE! PUSH WITH ↑",
        _ => Given switch
        {
            null => "TOO LATE! HIS GRIP TIGHTENS",
            Answer.StrikeLeft or Answer.StrikeRight => "WRONG SIDE! HIS GRIP TIGHTENS",
            _ => "WRONG KEY! HIS GRIP TIGHTENS",
        },
    };

    public override bool HasPictureSign => true;
}

/// <summary>Juan did something, and there was no attack.</summary>
/// <param name="WasFooled">There was a dark hand, which is only a trick.</param>
/// <param name="With">What was in Juan's hand.</param>
public sealed record StruckTooSoon(Answer Answer, bool WasFooled = false, DefenseKind With = DefenseKind.Struggle) : GameEvent
{
    public override string? Caption => WasFooled ? "A TRICK! A DARK HAND DOES NOTHING" : "TOO SOON! WAIT FOR HIM";

    public override bool HasPictureSign => true;
}

/// <param name="Points">What it was worth.</param>
public sealed record DrivenAway(int Points = 0) : GameEvent
{
    public override string? Caption => $"YOU DROVE HIM OFF!{(Points > 0 ? $"  +{Points} POINTS" : "")}\nHe will be gone for two minutes, and quicker next time.";
}

/// <summary>Why nothing came of a key press.</summary>
public sealed record Refused(string Why) : GameEvent
{
    public override string? Caption => Why;
}

/// <summary>Something worth knowing.</summary>
public sealed record Told(string What) : GameEvent
{
    /// <summary>He is in danger, and must know it at once.</summary>
    public bool Matters { get; init; }

    public override string? Caption => What;
}

public sealed record EncounterStarted(EncounterKind Kind) : GameEvent
{
    public override bool HasPictureSign => true;
}

public sealed record Ended(GameStatus Status) : GameEvent
{
    public override string? Caption => Status switch
    {
        GameStatus.Captured => "EL SILBÓN HAS YOUR BONES",
        GameStatus.Dawn => "He reached your house first.",
        _ => "YOU ARE HOME",
    };
}

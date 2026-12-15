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
public sealed record Footstep(Terrain On) : GameEvent
{
    public override bool HasPictureSign => true;
}

public sealed record HiddenChanged(bool IsHidden) : GameEvent
{
    public override string? Caption => IsHidden ? "HIDDEN" : null;

    public override bool HasPictureSign => true;
}

/// <param name="Arepas">How many the people give Juan.</param>
public sealed record VillageReached(Place Place, int Arepas = 0) : GameEvent
{
    public override string? Caption => $"{Place.Name}. You are safe among the lamps."
        + (Arepas > 0 ? $"\nYou are given {Arepas} arepas (corn cakes). Tired dogs rest here." : "");
}

public enum DogDeed { Joined, Attacked, Tired, RanOff, CameBack }

public sealed record DogDid(Dog Dog, DogDeed Deed) : GameEvent
{
    public override string? Caption => Deed switch
    {
        DogDeed.Joined => $"{Dog.Name} ({Dog.Meaning}) IS YOUR FRIEND NOW",
        DogDeed.Attacked => $"{Dog.Name} ATTACKS HIM!",
        DogDeed.Tired => $"{Dog.Name} IS TIRED NOW",
        DogDeed.RanOff => $"{Dog.Name} RAN OFF! It will come back.",
        _ => $"{Dog.Name} IS BACK",
    };

    public override bool HasPictureSign => true;
}

/// <summary>They have noticed him and point at him. Where he is changes as the player turns, so the list of dogs says that.</summary>
public sealed record DogsGrowl(int Dogs) : GameEvent
{
    public override string? Caption => Dogs == 1 ? "YOUR DOG GROWLS AND POINTS AT HIM!" : "YOUR DOGS GROWL AND POINT AT HIM!";

    public override bool HasPictureSign => true;
}

/// <summary>The player has come to where the jungle closes.</summary>
public sealed record EdgeReached : GameEvent
{
    public override string? Caption => "The jungle is too thick to go on here.";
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
public sealed record Struck(DefenseKind Kind, double CourageLeft = 0, Side? Side = null, bool IsFight = true) : GameEvent
{
    public override string? Caption => Kind switch
    {
        DefenseKind.Chili when !IsFight => "CHILI IN HIS EYES! HE CAN'T SEE. RUN OR HIDE!",
        DefenseKind.Chili => "CHILI IN HIS EYES! HIS HANDS ARE SLOW",
        DefenseKind.Struggle => $"YOU PUSH HIS HAND AWAY! HIS COURAGE IS {Math.Ceiling(CourageLeft):0}",
        _ => $"YOU HIT HIM! HIS COURAGE IS {Math.Ceiling(CourageLeft):0}",
    };

    public override bool HasPictureSign => true;
}

/// <summary>One of his hands has closed on Juan.</summary>
/// <param name="WrongSide">Juan struck at the other side. Otherwise he was too late.</param>
public sealed record HandClosed(Side Side, bool WrongSide) : GameEvent
{
    public override string? Caption => WrongSide ? "WRONG SIDE!" : "TOO LATE!";

    public override bool HasPictureSign => true;
}

/// <summary>Juan struck, and no hand was there.</summary>
public sealed record StruckTooSoon(Side Side) : GameEvent
{
    public override string? Caption => "TOO SOON! WAIT FOR HIS HAND";

    public override bool HasPictureSign => true;
}

public sealed record DrivenAway : GameEvent
{
    public override string? Caption => "YOU DROVE HIM OFF!\nHe will be gone for two minutes.";
}

/// <summary>Why nothing came of a key press.</summary>
public sealed record Refused(string Why) : GameEvent
{
    public override string? Caption => Why;
}

/// <summary>Something worth knowing.</summary>
public sealed record Told(string What) : GameEvent
{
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

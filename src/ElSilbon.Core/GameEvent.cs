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

public sealed record VillageReached(Place Place) : GameEvent
{
    public override string? Caption => $"{Place.Name}. You are safe among the lamps.";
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

/// <param name="IsTimed">Struck in the ring, and so twice as hard.</param>
public sealed record Struck(DefenseKind Kind, bool IsTimed) : GameEvent
{
    public override bool HasPictureSign => true;
}

public sealed record DrivenAway : GameEvent
{
    public override string? Caption => "YOU DROVE HIM OFF! He will be gone for two minutes.";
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

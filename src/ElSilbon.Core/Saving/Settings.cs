namespace ElSilbon.Core;

public enum CaptionSize { Normal, Large, Larger }

/// <summary>What each player sets once. Loudness goes from 0, which is off, to 10, and 5 is as it was made.</summary>
public sealed record Settings
{
    public const int Loudest = 10, AsMade = 5;

    /// <summary>Each step sounds a little louder than the one before.</summary>
    public const double DecibelsPerStep = 3;

    public int Whistle { get; init; } = AsMade;

    /// <summary>Animals and music.</summary>
    public int Animals { get; init; } = AsMade;

    /// <summary>Footsteps, blows and dogs.</summary>
    public int Steps { get; init; } = AsMade;

    /// <summary>River, rain and thunder.</summary>
    public int Water { get; init; } = AsMade;

    /// <summary>For ears that don't hear alike: every sound is as loud in both. Where it comes from is on screen.</summary>
    public bool SameInBothEars { get; init; }

    /// <summary>His notes an octave lower, for ears that have lost the high ones.</summary>
    public bool LowWhistle { get; init; }

    public bool LessSway { get; init; }

    public bool LessBlur { get; init; }

    public bool NoLightning { get; init; }

    public CaptionSize Captions { get; init; }

    /// <summary>How much larger the words about sounds are.</summary>
    public double CaptionScale => Captions switch { CaptionSize.Large => 1.25, CaptionSize.Larger => 1.5, _ => 1 };

    /// <summary>In decibels, compared with how it was made. Null is off.</summary>
    public static double? Louder(int steps) => steps <= 0 ? null : (steps - AsMade) * DecibelsPerStep;

    /// <summary>Whatever a file says, the numbers are possible ones.</summary>
    public Settings PutRight()
    {
        static int Possible(int steps) => Math.Clamp(steps, 0, Loudest);
        return this with { Whistle = Possible(Whistle), Animals = Possible(Animals), Steps = Possible(Steps), Water = Possible(Water), Captions = Enum.IsDefined(Captions) ? Captions : CaptionSize.Normal };
    }
}

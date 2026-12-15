namespace ElSilbon.Core;

public enum DogState
{
    /// <summary>Alone by the way, waiting for a friend.</summary>
    Lost,
    Following,
    Attacking,

    /// <summary>It has lost its nerve and runs. Nothing happens to it.</summary>
    RunningOff,

    /// <summary>Out of sight. It will come back.</summary>
    Away,
}

/// <param name="name">In Spanish, as a Venezuelan farm dog might be called.</param>
/// <param name="meaning">The same in English.</param>
/// <param name="bravery">How likely it is to attack when it should, from 0 to 1.</param>
/// <param name="look">Which of the painted dogs it is.</param>
public sealed class Dog(string name, string meaning, Vec2 position, double bravery, bool isTureco, int look)
{
    /// <summary>The look kept for Tureco. The others have those below it.</summary>
    public const int TurecoLook = 5;

    public string Name => name;

    public string Meaning => meaning;

    public double Bravery => bravery;

    /// <summary>The rare black dog that never runs off and counts double.</summary>
    public bool IsTureco => isTureco;

    public int Look => look;

    public DogState State { get; internal set; } = DogState.Lost;

    /// <summary>It has attacked, and won't again before the next village.</summary>
    public bool IsTired { get; internal set; }

    public bool IsReady => State == DogState.Following && !IsTired;

    /// <summary>It stands and points at him with its nose.</summary>
    public bool IsPointing { get; internal set; }

    /// <summary>It has reached him and holds on.</summary>
    public bool IsBiting { get; internal set; }

    public Vec2 Position { get; internal set; } = position;

    public double Heading { get; internal set; }

    /// <summary>How fast it moved in the last step.</summary>
    public double Speed { get; internal set; }

    internal double TimeLeft { get; set; }
}

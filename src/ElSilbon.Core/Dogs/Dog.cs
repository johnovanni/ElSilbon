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

    /// <summary>Too tired to keep up with a runner, it has sat down on the way. It finds the player again when it is rested.</summary>
    LeftBehind,

    /// <summary>In the boat with Juan.</summary>
    Riding,

    /// <summary>One of Juan's own dogs, at his house.</summary>
    AtHome,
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

    /// <summary>One of Juan's own two dogs. They never run off, stop or tire.</summary>
    public bool IsHomeDog { get; init; }

    /// <summary>The stretch where it cries among the trees, if it is that dog.</summary>
    public int? CriesOnStretch { get; init; }

    /// <summary>Beside the trail, or beside the road.</summary>
    public bool CriesOnTrail { get; init; }

    /// <summary>It has attacked, and won't again until it has rested.</summary>
    public bool IsTired { get; private set; }

    /// <summary>How far a tired dog has rested, from 0 to 1.</summary>
    public double Rested { get; private set; } = 1;

    /// <summary>It is tired, and the player runs. Soon it can't go on.</summary>
    public bool IsFallingBehind => IsTired && State == DogState.Following && RanTired > 0.5;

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

    /// <summary>For how long it has run while tired.</summary>
    internal double RanTired { get; set; }

    /// <summary>The player has gone well away from where it sat down, so that coming near again means coming back.</summary>
    internal bool IsAlone { get; set; }

    internal DogSave Save() => new(State, Position, Heading, IsTired, Rested, TimeLeft);

    internal void Restore(DogSave save) => (State, Position, Heading, IsTired, Rested, TimeLeft) = (save.State, save.Position, save.Heading, save.IsTired, save.Rested, save.TimeLeft);

    internal void Tire() => (IsTired, Rested, RanTired) = (true, 0, 0);

    /// <returns>True when it is fresh again.</returns>
    internal bool Rest(double share)
    {
        Rested = Math.Min(1, Rested + share);
        if (!IsTired || Rested < 1 - 1e-9)
            return false;
        IsTired = false;
        return true;
    }
}

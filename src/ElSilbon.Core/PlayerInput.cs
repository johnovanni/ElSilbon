namespace ElSilbon.Core;

/// <summary>Keys that were pressed, each counted once however long it is held.</summary>
[Flags]
public enum PlayerActions
{
    None = 0,

    /// <summary>Strike at him in the open.</summary>
    Strike = 1,

    /// <summary>Take the whip in hand.</summary>
    Whip = 2,

    /// <summary>Take the cat-o'-nine-tails in hand.</summary>
    CatONineTails = 4,
    Chili = 8,
    SendDogs = 16,

    /// <summary>Do what the screen names: pick something up, or feed a dog.</summary>
    Use = 32,

    /// <summary>Strike at his hand on the left. Outside a fight these four do nothing: the same keys walk and turn.</summary>
    StrikeLeft = 64,
    StrikeRight = 128,
    Duck = 256,
    Push = 512,
}

/// <param name="Forward">From -1, backward, to 1.</param>
/// <param name="Turn">From -1, left, to 1, by keys.</param>
/// <param name="MouseTurn">Radians turned by the mouse since the last step.</param>
public readonly record struct PlayerInput(double Forward, double Turn, double MouseTurn, bool Run, PlayerActions Pressed = PlayerActions.None);

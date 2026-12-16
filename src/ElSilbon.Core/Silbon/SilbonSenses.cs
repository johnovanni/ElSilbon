namespace ElSilbon.Core;

/// <summary>What El Silbón can tell about the player.</summary>
/// <param name="Lure">How many times as far away he notices the player, because of drink or noise.</param>
/// <param name="OnMovingBus">Nobody can be taken out of one.</param>
public readonly record struct SilbonSenses(
    Vec2 Player, double PlayerHeading, bool InJungle, bool Hidden, bool InVillage, double SecondsSinceVillage, double ViewDistance,
    double Lure = 1, bool OnMovingBus = false);

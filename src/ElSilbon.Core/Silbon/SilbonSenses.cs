namespace ElSilbon.Core;

/// <summary>What El Silbón can tell about the player.</summary>
public readonly record struct SilbonSenses(
    Vec2 Player, double PlayerHeading, bool InJungle, bool Hidden, bool InVillage, double SecondsSinceVillage, double ViewDistance);

namespace ElSilbon.Core;

/// <summary>What El Silbón can tell about the player.</summary>
/// <param name="Drunk">How drunk the player is, from 0 to 1. It draws him, and makes him faster.</param>
/// <param name="OnWater">In a boat, where he can't follow.</param>
/// <param name="Running">On foot, or at a trot or gallop: anything that can be heard far.</param>
/// <param name="Escorted">Walking with the musicians, whose lantern and music he keeps away from.</param>
public readonly record struct SilbonSenses(
    Vec2 Player, double PlayerHeading, bool InJungle, bool Hidden, bool InVillage, double SecondsSinceVillage, double ViewDistance,
    double Drunk = 0, bool OnWater = false, bool Running = false, bool Escorted = false);

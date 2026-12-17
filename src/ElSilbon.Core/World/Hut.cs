namespace ElSilbon.Core;

/// <summary>A lone hut beside the road or the trail, with nobody in it and no light. El Silbón may sit at its door.</summary>
/// <param name="Stretch">Which stretch it stands on.</param>
/// <param name="IsOnTrail">Beside the dark trail, or beside the road.</param>
/// <param name="Seat">The stone before its door where he sits.</param>
/// <param name="Loot">Where what is inside can be reached from: just inside the door.</param>
public sealed record Hut(int Stretch, bool IsOnTrail, House House, Vec2 Seat, Vec2 Loot);

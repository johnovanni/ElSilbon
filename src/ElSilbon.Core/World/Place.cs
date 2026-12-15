namespace ElSilbon.Core;

/// <summary>A village, or home. Its lamps keep El Silbón away.</summary>
public sealed record Place(string Name, Vec2 Position, bool IsHome);

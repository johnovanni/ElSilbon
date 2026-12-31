namespace ElSilbon.Core;

public enum FindKind { Chili, Garrocha, Coins, Arepas, Treasure }

/// <summary>Something useful beside the way.</summary>
public sealed class Find(FindKind kind, Vec2 position, int count)
{
    public FindKind Kind => kind;

    public Vec2 Position => position;

    /// <summary>How many there are.</summary>
    public int Count => count;

    public bool IsTaken { get; internal set; }

    /// <summary>Inside a hut, out of sight until somebody looks in.</summary>
    public bool IsInHut { get; init; }

    /// <summary>What it is, if it is a treasure.</summary>
    public Treasure? Treasure { get; init; }

    /// <summary>What else lies in the hut, for somebody whose bag has no room for the chili.</summary>
    public (FindKind Kind, int Count)? Instead { get; init; }
}

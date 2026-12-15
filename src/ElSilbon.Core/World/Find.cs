namespace ElSilbon.Core;

public enum FindKind { Chili, CatONineTails }

/// <summary>Something useful beside the way.</summary>
public sealed class Find(FindKind kind, Vec2 position, int count)
{
    public FindKind Kind => kind;

    public Vec2 Position => position;

    /// <summary>How many there are to pick.</summary>
    public int Count => count;

    public bool IsTaken { get; internal set; }
}

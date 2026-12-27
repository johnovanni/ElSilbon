namespace ElSilbon.Core;

/// <summary>Three musicians going home from another joropo, with a harp, a cuatro, maracas and a lantern on a pole.</summary>
public sealed class MusiciansWalk
{
    public Vec2 Position { get; internal set; }

    /// <summary>Where they walk.</summary>
    public double Heading { get; internal set; }

    /// <summary>They walk beside Juan now.</summary>
    public bool IsWithJuan { get; internal set; }

    /// <summary>How far they have walked with him.</summary>
    public double WalkedWith { get; internal set; }

    /// <summary>They have said goodbye and go back the way they came.</summary>
    public bool IsLeaving { get; internal set; }

    /// <summary>Juan has been told that he leaves them. It isn't said again unless he comes back to their side.</summary>
    internal bool IsLeftBehind { get; set; }

    /// <summary>Juan is so near them that he walks with them.</summary>
    public bool Escorts(Vec2 juan, GameBalance b) => IsWithJuan && !IsLeaving && Position.DistanceTo(juan) <= b.MusiciansEscort;
}

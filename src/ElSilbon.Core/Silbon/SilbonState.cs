namespace ElSilbon.Core;

public enum SilbonStateKind { Wandering, Stalking, Hunting, Searching, Withdrawing, Standing, Holding, DrivenOff, Counting, AtTheDoor, Darting }

/// <summary>One way El Silbón behaves. Each step returns the state to be in next.</summary>
internal abstract class SilbonState
{
    public abstract SilbonStateKind Kind { get; }

    public abstract SilbonState Step(Silbon him, SilbonSenses senses, double dt);
}

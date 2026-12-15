namespace ElSilbon.Core;

/// <summary>He has taken hold of the player and doesn't let go until he is driven off.</summary>
internal sealed class Holding : SilbonState
{
    public override SilbonStateKind Kind => SilbonStateKind.Holding;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt) => this;
}

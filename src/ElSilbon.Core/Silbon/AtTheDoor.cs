namespace ElSilbon.Core;

/// <summary>He hurries to Juan's door and sits there, counting. He doesn't leave it. Whoever comes to the door, he takes hold of.</summary>
internal sealed class AtTheDoor(Vec2 seat) : SilbonState
{
    public override SilbonStateKind Kind => SilbonStateKind.AtTheDoor;

    public Vec2 Seat => seat;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        if (him.Position.DistanceTo(seat) > 0.01)
        {
            him.RushTo(seat, him.Balance.FleeSpeed, dt);
            return this;
        }

        return him.DistanceTo(senses) <= him.Balance.GrabDistance && !senses.Hidden ? new Holding() : this;
    }
}

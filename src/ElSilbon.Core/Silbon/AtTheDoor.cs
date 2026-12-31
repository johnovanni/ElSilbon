namespace ElSilbon.Core;

/// <summary>
/// He hurries to Juan's door and sits there, counting. He doesn't go away. Whoever comes near the door, or hurts him from afar, he gets up and takes hold of.
/// </summary>
internal sealed class AtTheDoor(Vec2 seat) : SilbonState
{
    private double? _courage;
    private bool _isRoused;

    public override SilbonStateKind Kind => SilbonStateKind.AtTheDoor;

    public Vec2 Seat => seat;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        bool seated = him.Position.DistanceTo(seat) <= 0.01;
        _isRoused |= him.Courage < (_courage ?? him.Courage) - 1e-9 || (seated && !senses.Hidden && him.DistanceTo(senses) <= him.Balance.DoorRouses);
        _courage = him.Courage;
        if (_isRoused)
        {
            if (him.DistanceTo(senses) <= him.Balance.GrabDistance)
                return new Holding();
            him.RushTo(senses.Player, him.Balance.FleeSpeed, dt);
            return this;
        }

        if (!seated)
        {
            him.RushTo(seat, him.Balance.FleeSpeed, dt);
            return this;
        }

        return him.DistanceTo(senses) <= him.Balance.GrabDistance && !senses.Hidden ? new Holding() : this;
    }
}

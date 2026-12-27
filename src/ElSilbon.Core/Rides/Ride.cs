namespace ElSilbon.Core;

public enum RideKind { Horse, Mule, Boat }

/// <summary>Something that carries Juan.</summary>
public abstract class Ride(Vec2 position, double heading)
{
    public abstract RideKind Kind { get; }

    public Vec2 Position { get; internal set; } = position;

    public double Heading { get; internal set; } = heading;

    /// <summary>How fast it moved in the last step.</summary>
    public double Speed { get; internal set; }

    /// <summary>Juan is on it.</summary>
    public bool IsRidden { get; internal set; }

    /// <summary>It can be seen in the world, with or without Juan.</summary>
    public virtual bool IsThere => true;
}

/// <summary>A horse or a mule. It belongs to a village, and goes home when it has gone far enough. Nothing ever happens to it.</summary>
public abstract class Mount(Vec2 position, double heading, int village) : Ride(position, heading)
{
    /// <summary>The place it belongs to now, counted from the first village.</summary>
    public int Village { get; internal set; } = village;

    /// <summary>It stands in its village, where anybody can ask for it.</summary>
    public bool IsAtVillage { get; internal set; } = true;

    /// <summary>How many stretches it goes from its village.</summary>
    public abstract int Stretches { get; }

    /// <summary>It runs away, or home. For this many seconds it is still seen.</summary>
    internal double RunsFor { get; set; }

    public bool IsRunning => RunsFor > 0;

    /// <summary>It stands there, and Juan may get on it without asking anyone.</summary>
    public bool IsWaiting => !IsRidden && !IsAtVillage && !IsRunning;

    internal abstract double RoadSpeed(GameBalance balance);

    internal abstract double JungleSpeed(GameBalance balance);
}

/// <summary>Lent by a neighbor, for one stretch. It feels El Silbón, and is afraid of him.</summary>
public sealed class Horse(Vec2 position, double heading, int village) : Mount(position, heading, village)
{
    public override RideKind Kind => RideKind.Horse;

    public override int Stretches => 1;

    internal override double RoadSpeed(GameBalance balance) => balance.HorseSpeed;

    internal override double JungleSpeed(GameBalance balance) => balance.HorseJungle;
}

/// <summary>Hired, and slower than a horse, but it goes farther. It throws nobody. When he is near, it stands like a rock.</summary>
public sealed class Mule(Vec2 position, double heading, int village, int stretches) : Mount(position, heading, village)
{
    public override RideKind Kind => RideKind.Mule;

    public override int Stretches => stretches;

    internal override double RoadSpeed(GameBalance balance) => balance.MuleSpeed;

    internal override double JungleSpeed(GameBalance balance) => balance.MuleJungle;
}

/// <summary>
/// A bongo, the long dugout of the plains rivers, pushed with a pole. It goes down the river to the next village, whether Juan is in it or not.
/// He can't reach anybody on the water.
/// </summary>
/// <param name="stretch">Which stretch of the way it goes along.</param>
/// <param name="from">Where on the river it starts.</param>
/// <param name="to">Where it lands.</param>
/// <param name="groundsAt">Where it runs onto a sandbank, or null.</param>
public sealed class Boat(int stretch, RoadPath river, double from, double to, double? groundsAt, GameBalance balance)
    : Ride(river.Smooth(from, balance.BoatBend).Place, river.Smooth(from, balance.BoatBend).Heading)
{
    private bool _hasGrounded;

    public override RideKind Kind => RideKind.Boat;

    public int Stretch => stretch;

    public double Along { get; private set; } = from;

    /// <summary>Meters left to the landing.</summary>
    public double MetersLeft => to - Along;

    public bool HasArrived => MetersLeft <= 0;

    /// <summary>Seconds until the boatman has pushed it free, or 0.</summary>
    public double StuckFor { get; private set; }

    public bool IsStuck => StuckFor > 0;

    public override bool IsThere => !HasArrived;

    /// <returns>What has happened, if anything.</returns>
    internal RideDeed? Drift(double dt)
    {
        Speed = 0;
        if (HasArrived)
            return null;
        if (IsStuck)
        {
            StuckFor = Math.Max(0, StuckFor - dt);
            return IsStuck ? null : RideDeed.Floats;
        }

        if (!_hasGrounded && Along >= groundsAt)
        {
            (_hasGrounded, StuckFor) = (true, balance.BoatGroundedSeconds);
            return RideDeed.Grounded;
        }

        Along = Math.Min(Along + balance.BoatSpeed * dt, to);
        ((Position, Heading), Speed) = (river.Smooth(Along, balance.BoatBend), balance.BoatSpeed);
        return HasArrived ? RideDeed.Arrived : null;
    }
}

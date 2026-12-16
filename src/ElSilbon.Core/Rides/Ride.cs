namespace ElSilbon.Core;

public enum RideKind { Horse, Motorcycle, Bus }

/// <summary>Something faster than Juan's feet.</summary>
public abstract class Ride(Vec2 position, double heading)
{
    public abstract RideKind Kind { get; }

    public Vec2 Position { get; internal set; } = position;

    public double Heading { get; internal set; } = heading;

    /// <summary>How fast it moved in the last step.</summary>
    public double Speed { get; internal set; }

    /// <summary>Juan is on it.</summary>
    public bool IsRidden { get; internal set; }

    /// <summary>It stands there, and Juan may get on it without asking anyone.</summary>
    public abstract bool IsWaiting { get; }

    /// <summary>It can be seen in the world, with or without Juan.</summary>
    public virtual bool IsThere => true;
}

/// <summary>Free, for one stretch. It feels El Silbón, and is afraid of him. Nothing ever happens to it.</summary>
public sealed class Horse(Vec2 position, double heading, int village) : Ride(position, heading)
{
    public override RideKind Kind => RideKind.Horse;

    /// <summary>The place it belongs to now, counted from the first village.</summary>
    public int Village { get; internal set; } = village;

    /// <summary>It stands in its village, where anybody can ask for it.</summary>
    public bool IsAtVillage { get; internal set; } = true;

    /// <summary>It runs away, or home. For this many seconds it is still seen.</summary>
    internal double RunsFor { get; set; }

    public bool IsRunning => RunsFor > 0;

    public override bool IsWaiting => !IsRidden && !IsAtVillage && !IsRunning;
}

/// <summary>Rented, and Juan's as long as there is fuel. Its engine is louder than any whistle.</summary>
public sealed class Motorcycle(Vec2 position, double heading, int village, double fuel) : Ride(position, heading)
{
    public override RideKind Kind => RideKind.Motorcycle;

    public int Village => village;

    public bool IsRented { get; internal set; }

    /// <summary>How long it has stood still with Juan on it.</summary>
    internal double StoodFor { get; set; }

    /// <summary>In meters.</summary>
    public double Fuel { get; internal set; } = fuel;

    public override bool IsWaiting => !IsRidden && IsRented && Fuel > 0;
}

/// <summary>It drives by itself along the main road to the next village, whether Juan is on it or not.</summary>
/// <param name="breaksAt">How far along it breaks down, or null.</param>
public sealed class Bus(Stretch stretch, double start, double? breaksAt, GameBalance balance) : Ride(stretch.Main.PointAt(start), stretch.Main.HeadingAt(start))
{
    private double _brokenFor;
    private bool _hasBroken;

    public override RideKind Kind => RideKind.Bus;

    public Stretch Stretch => stretch;

    public double Along { get; private set; } = start;

    /// <summary>Meters left to its last stop.</summary>
    public double MetersLeft => stretch.Main.Length - balance.BusStop - Along;

    public bool HasArrived => MetersLeft <= 0;

    /// <summary>Seconds until the driver has mended it, or 0.</summary>
    public double BrokenFor => _brokenFor;

    public bool IsBroken => _brokenFor > 0;

    /// <summary>Juan has got off it while it stood.</summary>
    public bool IsLeft { get; internal set; }

    /// <summary>Only while it stands.</summary>
    public override bool IsWaiting => !IsRidden && IsBroken;

    public override bool IsThere => !HasArrived;

    /// <returns>What has happened, if anything.</returns>
    internal RideDeed? Drive(double dt)
    {
        Speed = 0;
        if (HasArrived)
            return null;
        if (IsBroken)
        {
            _brokenFor = Math.Max(0, _brokenFor - dt);
            return IsBroken ? null : RideDeed.Mended;
        }

        if (!_hasBroken && Along >= breaksAt)
        {
            (_hasBroken, _brokenFor) = (true, balance.BusBrokenSeconds);
            return RideDeed.BrokeDown;
        }

        Along = Math.Min(Along + balance.BusSpeed * dt, stretch.Main.Length - balance.BusStop);
        (Position, Heading, Speed) = (stretch.Main.PointAt(Along), stretch.Main.HeadingAt(Along), balance.BusSpeed);
        return HasArrived ? RideDeed.Arrived : null;
    }
}

namespace ElSilbon.Core;

/// <summary>How well the place hides Juan: None is the open road, Bare is jungle with no bushes near. On a horse nobody can hide.</summary>
public enum Cover { None, Bare, Bushes, Hidden, OnHorse }

/// <summary>Juan Hilario.</summary>
public sealed class Player(Vec2 position, double heading)
{
    private const double BodyRadius = 0.3;
    private const double SteerAhead = 12;
    private double _sinceTurn = 99;
    private double _still;

    // Which way the bus went a moment ago.
    private double? _seat;

    public Vec2 Position { get; private set; } = position;

    public double Heading { get; private set; } = heading;

    /// <summary>1 is rested, 0 is out of breath.</summary>
    public double Breath { get; private set; } = 1;

    public bool IsRunning { get; private set; }

    /// <summary>Once out of breath, Juan can't run until he is fully rested.</summary>
    public bool IsOutOfBreath { get; private set; }

    public bool IsMoving => _still == 0;

    public Cover Cover { get; private set; }

    public bool IsHidden => Cover == Cover.Hidden;

    /// <summary>The player is pushing against jungle too thick to enter.</summary>
    public bool IsAtEdge { get; private set; }

    /// <param name="runSeconds">How long Juan can run now, if not as long as usual.</param>
    public void Step(PlayerInput input, World world, JungleGenerator jungle, GameBalance balance, double dt, double? runSeconds = null)
    {
        double forward = Math.Clamp(input.Forward, -1, 1);
        Terrain terrain = world.TerrainAt(Position);
        Turn(input, forward, terrain, world, balance, dt, balance.TurnSpeed, balance.RoadHelpTurnSpeed, SteerAhead);
        UpdateBreath(input.Run && forward > 0, balance, dt, runSeconds);

        bool slow = terrain is Terrain.Jungle or Terrain.ThickJungle;
        double speed = IsRunning ? (slow ? balance.RunJungle : balance.RunSpeed) : slow ? balance.WalkJungle : balance.WalkSpeed;
        if (forward < 0)
            speed *= balance.BackwardFactor;
        IsAtEdge &= forward != 0;
        if (forward != 0)
            Move(Vec2.FromHeading(Heading) * (forward * speed * dt), world, jungle);

        _still = forward == 0 ? _still + dt : 0;
        Cover = world.TerrainAt(Position) != Terrain.Jungle ? Cover.None
            : !jungle.IsAmongBushes(Position) ? Cover.Bare
            : _still >= balance.StandStillSecondsToHide ? Cover.Hidden : Cover.Bushes;
    }

    /// <summary>Goes by horse or motorcycle. It gains speed and brakes, and the road leads it.</summary>
    /// <param name="fears">Where he stands, if it is so near that a horse goes no nearer.</param>
    /// <returns>False if it was steered where it can't go.</returns>
    internal bool Ride(PlayerInput input, Ride ride, World world, JungleGenerator jungle, GameBalance balance, double dt, Vec2? fears = null)
    {
        bool keepsToWays = ride is Motorcycle;
        double forward = Math.Clamp(input.Forward, -1, 1);
        Terrain terrain = world.TerrainAt(Position);
        if (fears is { } him && Math.Abs(Vec2.WrapAngle(Position.HeadingTo(him) - Heading)) < balance.HorseWontGoWithin)
            forward = Math.Min(forward, 0);
        // Standing, it turns on the spot.
        Turn(input, ride.Speed > 0.5 ? 1 : forward, terrain, world, balance, dt, Math.Abs(ride.Speed) < 3 ? balance.TurnSpeed : balance.RideTurnSpeed, balance.RideHelpTurnSpeed, Math.Max(SteerAhead, ride.Speed));
        UpdateBreath(false, balance, dt);

        double most = keepsToWays ? balance.MotorcycleSpeed : terrain is Terrain.Jungle or Terrain.ThickJungle ? balance.HorseJungle : balance.HorseSpeed;
        double wanted = forward > 0 ? most : forward < 0 ? -balance.RideBackward : 0;
        double change = (Math.Abs(wanted) > Math.Abs(ride.Speed) ? balance.RideGains : balance.RideBrakes) * dt;
        ride.Speed += Math.Clamp(wanted - ride.Speed, -change, change);
        IsAtEdge &= ride.Speed != 0;
        Vec2 before = Position;
        bool isFree = true;
        if (ride.Speed != 0)
        {
            Vec2 step = Vec2.FromHeading(Heading) * (ride.Speed * dt);
            if (keepsToWays)
            {
                Vec2? to = world.OnWays(Position, Position + step, BodyRadius);
                isFree = to is { } place && place.DistanceTo(Position + step) < step.Length * 0.6;
                Position = to ?? Position;
            }
            else
            {
                Move(step, world, jungle);
            }
        }

        // Against a wall or a trunk it goes no faster than it gets on.
        ride.Speed = Math.Sign(ride.Speed) * Math.Min(Math.Abs(ride.Speed), Position.DistanceTo(before) / dt + change);
        (ride.Position, ride.Heading) = (Position, Heading);
        _still = ride.Speed == 0 ? _still + dt : 0;
        Cover = !keepsToWays && world.TerrainAt(Position) == Terrain.Jungle ? Cover.OnHorse : Cover.None;
        return isFree;
    }

    /// <summary>Sits in the bus and looks about.</summary>
    internal void Sit(PlayerInput input, Ride ride, GameBalance balance, double dt)
    {
        // What turns the bus turns Juan with it.
        Heading = Vec2.WrapAngle(Heading + Vec2.WrapAngle(ride.Heading - (_seat ?? ride.Heading)) + Math.Clamp(input.Turn, -1, 1) * balance.TurnSpeed * dt + input.MouseTurn);
        _seat = ride.Heading;
        Position = ride.Position;
        UpdateBreath(false, balance, dt);
        (_still, Cover, IsAtEdge) = (ride.Speed == 0 ? _still + dt : 0, Cover.None, false);
    }

    /// <summary>Gets on a ride, or off one, at this place.</summary>
    internal void StepTo(Vec2 place, double? heading = null) => (Position, Heading, _seat, _still, Cover) = (place, heading ?? Heading, null, 0, Cover.None);

    /// <summary>He holds Juan, who can't go anywhere and looks him in the face.</summary>
    public void BeHeld(double toHim, GameBalance balance, double dt)
    {
        double off = Vec2.WrapAngle(toHim - Heading), most = balance.HeldTurnSpeed * dt;
        Heading = Vec2.WrapAngle(Heading + Math.Clamp(off, -most, most));
        UpdateBreath(false, balance, dt);
        (_still, Cover) = (0, Cover.None);
    }

    /// <summary>He has done something that shows where he is, and must be still again to hide.</summary>
    public void GiveAway() => (_still, Cover) = (0, Cover == Cover.Hidden ? Cover.Bushes : Cover);

    private void Turn(PlayerInput input, double forward, Terrain terrain, World world, GameBalance balance, double dt, double turnSpeed, double helpSpeed, double ahead)
    {
        Heading = Vec2.WrapAngle(Heading + Math.Clamp(input.Turn, -1, 1) * turnSpeed * dt + input.MouseTurn);
        _sinceTurn = input.Turn != 0 || input.MouseTurn != 0 ? 0 : _sinceTurn + dt;
        if (forward <= 0 || _sinceTurn < balance.RoadHelpWait || terrain is not (Terrain.Road or Terrain.Trail))
            return;

        // Help with following the road, in whichever direction the player is going along it.
        (Stretch stretch, bool isMain, _, double along) = world.NearestWay(Position);
        RoadPath way = isMain ? stretch.Main : stretch.Trail;
        double off = Vec2.WrapAngle(way.HeadingAt(along) - Heading);
        bool onward = Math.Abs(off) < Math.PI / 2;
        if (Math.Abs(onward ? off : Vec2.WrapAngle(off + Math.PI)) > Math.PI / 4)
            return;
        double target = along + (onward ? ahead : -ahead);
        if (target < 0 || target > way.Length)
            return;
        double wanted = Vec2.WrapAngle(Position.HeadingTo(way.PointAt(target)) - Heading), most = helpSpeed * dt;
        Heading = Vec2.WrapAngle(Heading + Math.Clamp(wanted, -most, most));
    }

    private void UpdateBreath(bool wantsToRun, GameBalance balance, double dt, double? runSeconds = null)
    {
        IsRunning = wantsToRun && !IsOutOfBreath;
        Breath = Math.Clamp(Breath + (IsRunning ? -dt / (runSeconds ?? balance.RunSeconds) : dt / balance.RecoverSeconds), 0, 1);
        if (Breath <= 0)
            IsOutOfBreath = true;
        else if (Breath >= 1)
            IsOutOfBreath = false;
    }

    private void Move(Vec2 step, World world, JungleGenerator jungle)
    {
        Vec2 to = Position + step;
        foreach (Plant plant in jungle.Near(to, 1))
        {
            double room = plant.Radius + BodyRadius;
            Vec2 away = to - plant.Position;
            if (plant.Radius == 0 || away.Length >= room)
                continue;

            // Slide round the trunk, to the side the player is already on.
            Vec2 outward = away.Length > 0 ? away.Normalized() : step.Normalized() * -1;
            var along = new Vec2(-outward.Y, outward.X);
            to = plant.Position + outward * room + along * ((along.Dot(step) < 0 ? -1 : 1) * step.Length * 0.8);
        }

        to = world.OutsideHouses(to, BodyRadius);
        IsAtEdge = world.TerrainAt(to) == Terrain.ThickJungle;
        foreach (Vec2 choice in new[] { to, new Vec2(to.X, Position.Y), new Vec2(Position.X, to.Y) })
            if (world.TerrainAt(choice) != Terrain.ThickJungle)
            {
                Position = choice;
                return;
            }
    }
}

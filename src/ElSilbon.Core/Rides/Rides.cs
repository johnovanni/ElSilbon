namespace ElSilbon.Core;

/// <summary>All the horses, motorcycles and buses of the night, and the one that Juan is on.</summary>
public sealed class Rides
{
    private const double BesideRoad = 6;
    private readonly World _world;
    private readonly GameBalance _balance;
    private readonly SeededRandom _random;
    private readonly List<Ride> _all = [];
    private readonly int[] _busMinute;
    private bool _busHasBroken;

    public Rides(World world, GameBalance balance)
    {
        (_world, _balance) = (world, balance);
        _random = new SeededRandom(world.Seed).Fork("rides");
        _busMinute = new int[world.Stretches.Count];
        for (int i = 0; i < world.Stretches.Count; i++)
        {
            (Vec2 left, Vec2 right) = Standing(i);
            double heading = world.Stretches[i].Main.HeadingAt(0);
            if (_random.NextDouble() < balance.HorseChance)
                _all.Add(new Horse(left, heading, i));
            if (_random.NextDouble() < balance.MotorcycleChance)
                _all.Add(new Motorcycle(right, heading, i, balance.FuelMeters));
            _busMinute[i] = (int)_random.Range(0, 4) * (balance.BusEvery / 4);
        }
    }

    public IReadOnlyList<Ride> All => _all;

    /// <summary>The one Juan is on.</summary>
    public Ride? Current { get; private set; }

    /// <summary>The broken bus that Juan has got off and that still stands there.</summary>
    public Bus? LeftBus => _all.OfType<Bus>().FirstOrDefault(b => b.IsLeft);

    /// <summary>The horse that can be asked for in this village.</summary>
    public Horse? HorseAt(int village) => _all.OfType<Horse>().FirstOrDefault(h => h.IsAtVillage && h.Village == village);

    public Motorcycle? MotorcycleAt(int village) => _all.OfType<Motorcycle>().FirstOrDefault(m => !m.IsRented && m.Village == village);

    /// <summary>The nearest one that Juan may get on without asking.</summary>
    public Ride? WaitingNear(Vec2 player) => Current is not null ? null
        : _all.Where(r => r.IsWaiting && r.Position.DistanceTo(player) <= _balance.GetOnDistance + (r is Bus ? 2 : 0)).MinBy(r => r.Position.DistanceTo(player));

    /// <summary>Whole minutes until the next bus leaves.</summary>
    public int MinutesToBus(int village, double now)
    {
        double since = (now - _busMinute[village]) % _balance.BusEvery;
        return (int)Math.Ceiling((_balance.BusEvery - since) % _balance.BusEvery - 1e-9);
    }

    /// <summary>The bus that leaves this village now.</summary>
    internal Bus BusFrom(int village)
    {
        Stretch stretch = _world.Stretches[village];
        // At most once in a night, and late enough that he may hunt again.
        double? breaksAt = !_busHasBroken && _random.NextDouble() < _balance.BusBreaksChance ? stretch.Main.Length * _random.Range(0.62, 0.8) : null;
        _busHasBroken |= breaksAt is not null;
        var bus = new Bus(stretch, _balance.BusStop, breaksAt, _balance);
        _all.RemoveAll(r => r is Bus { HasArrived: true });
        _all.Add(bus);
        return bus;
    }

    internal void GetOn(Ride ride)
    {
        (Current, ride.IsRidden, ride.Speed) = (ride, true, 0);
        if (ride is Horse horse)
            horse.IsAtVillage = false;
        else if (ride is Motorcycle motorcycle)
            (motorcycle.IsRented, motorcycle.StoodFor) = (true, 0);
        else if (ride is Bus bus)
            bus.IsLeft = false;
    }

    /// <summary>Juan stands beside it now.</summary>
    internal void GetOff()
    {
        if (Current is null)
            return;
        if (Current is Bus { IsBroken: true } bus)
            bus.IsLeft = true;
        (Current.IsRidden, Current.Speed, Current) = (false, 0, null);
    }

    /// <summary>The horse runs off, to wait in a place where it is safe.</summary>
    internal static void RunOff(Horse horse, double heading, int to, double seconds) =>
        (horse.Heading, horse.Village, horse.RunsFor, horse.Speed) = (heading, to, seconds, 0);

    /// <summary>Moves what moves by itself.</summary>
    /// <returns>What the bus did, if Juan is on it or has just got off it.</returns>
    internal (Bus Bus, RideDeed Deed)? Step(double dt)
    {
        (Bus, RideDeed)? news = null;
        foreach (Ride ride in _all)
            switch (ride)
            {
                case Bus bus:
                    if (bus.Drive(dt) is { } deed && (bus.IsRidden || bus.IsLeft))
                        news = (bus, deed);
                    bus.IsLeft &= bus.IsBroken;
                    break;
                case Horse { IsRunning: true } horse:
                    horse.Position += Vec2.FromHeading(horse.Heading) * (_balance.HorseRunSpeed * dt);
                    horse.Speed = _balance.HorseRunSpeed;
                    horse.RunsFor -= dt;
                    if (horse.IsRunning)
                        break;
                    // It knows the way.
                    (horse.Speed, horse.IsAtVillage) = (0, true);
                    if (horse.Village < _world.Stretches.Count)
                        (horse.Position, horse.Heading) = (Standing(horse.Village).Left, _world.Stretches[horse.Village].Main.HeadingAt(0));
                    else
                        horse.Position = _world.Places[^1].Position;
                    break;
            }

        return news;
    }

    /// <summary>Where a horse and a motorcycle stand in a village: on either side of the way in.</summary>
    private (Vec2 Left, Vec2 Right) Standing(int village)
    {
        Vec2 middle = _world.Places[village].Position;
        double heading = _world.Stretches[village].Main.HeadingAt(0);
        Vec2 aside = Vec2.FromHeading(heading + Math.PI / 2) * BesideRoad, ahead = Vec2.FromHeading(heading) * 4;
        return (_world.OutsideHouses(middle + ahead - aside, 1), _world.OutsideHouses(middle + ahead + aside, 1));
    }
}

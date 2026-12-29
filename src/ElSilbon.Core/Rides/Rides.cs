namespace ElSilbon.Core;

/// <summary>All the horses, mules and boats of the night, and the one that Juan is on.</summary>
public sealed class Rides
{
    private const double BesideRoad = 6;
    private readonly World _world;
    private readonly GameBalance _balance;
    private readonly SeededRandom _random;
    private readonly List<Ride> _all = [];
    private readonly int[] _boatMinute;

    public Rides(World world, GameBalance balance)
    {
        (_world, _balance) = (world, balance);
        _random = new SeededRandom(world.Seed).Fork("rides");
        _boatMinute = new int[world.Stretches.Count];
        for (int i = 0; i < world.Stretches.Count; i++)
        {
            double heading = world.Stretches[i].Main.HeadingAt(0);
            if (_random.NextDouble() < balance.HorseChance)
                _all.Add(new Horse(Standing(i, -1), heading, i));
            if (_random.NextDouble() < balance.MuleChance)
                _all.Add(new Mule(Standing(i, 1), heading, i, balance.MuleStretches));
            _boatMinute[i] = (int)_random.Range(0, 4) * (balance.BoatEvery / 4);
        }
    }

    public IReadOnlyList<Ride> All => _all;

    /// <summary>The one Juan is on.</summary>
    public Ride? Current { get; private set; }

    /// <summary>The horse that can be asked for in this village.</summary>
    public Horse? HorseAt(int village) => _all.OfType<Horse>().FirstOrDefault(h => h.IsAtVillage && h.Village == village);

    public Mule? MuleAt(int village) => _all.OfType<Mule>().FirstOrDefault(m => m.IsAtVillage && m.Village == village);

    /// <summary>The nearest animal that Juan may get on without asking.</summary>
    public Mount? WaitingNear(Vec2 player) => Current is not null ? null
        : _all.OfType<Mount>().Where(m => m.IsWaiting && m.Position.DistanceTo(player) <= _balance.GetOnDistance).MinBy(m => m.Position.DistanceTo(player));

    /// <summary>Whole minutes until the next boat leaves.</summary>
    public int MinutesToBoat(int village, double now)
    {
        double since = (now - _boatMinute[village]) % _balance.BoatEvery;
        return (int)Math.Ceiling((_balance.BoatEvery - since) % _balance.BoatEvery - 1e-9);
    }

    /// <summary>The boat that leaves this village now.</summary>
    internal Boat BoatFrom(int village)
    {
        (double from, double to) = (_world.LandingAt(village), _world.LandingAt(village + 1));
        double? groundsAt = _random.NextDouble() < _balance.BoatGroundsChance ? from + (to - from) * _random.Range(0.3, 0.75) : null;
        var boat = new Boat(village, _world.River!, from, to, groundsAt, _balance);
        _all.RemoveAll(r => r is Boat { HasArrived: true });
        _all.Add(boat);
        return boat;
    }

    internal SeededRandom Luck => _random;

    internal IReadOnlyList<MountSave> Save() => [.. _all.OfType<Mount>().Select(m => new MountSave(m.Position, m.Heading, m.Village, m.IsAtVillage, m.RunsFor))];

    /// <summary>The number of the animal under Juan.</summary>
    internal int? Riding => Current is Mount mount ? _all.OfType<Mount>().TakeWhile(m => m != mount).Count() : null;

    internal void Restore(NightSave save)
    {
        Mount[] mounts = [.. _all.OfType<Mount>()];
        for (int i = 0; i < mounts.Length; i++)
        {
            MountSave was = save.Mounts[i];
            (mounts[i].Position, mounts[i].Heading, mounts[i].Village, mounts[i].IsAtVillage, mounts[i].RunsFor) = (was.Position, was.Heading, was.Village, was.IsAtVillage, was.RunsFor);
        }

        if (save.Riding is { } riding)
            GetOn(mounts[riding]);
    }

    internal void GetOn(Ride ride)
    {
        (Current, ride.IsRidden, ride.Speed) = (ride, true, 0);
        if (ride is Mount mount)
            mount.IsAtVillage = false;
    }

    /// <summary>Juan stands beside it now.</summary>
    internal void GetOff()
    {
        if (Current is null)
            return;
        (Current.IsRidden, Current.Speed, Current) = (false, 0, null);
    }

    /// <summary>The animal runs off, to wait in a place where it is safe.</summary>
    internal static void RunOff(Mount mount, double heading, int to, double seconds) =>
        (mount.Heading, mount.Village, mount.RunsFor, mount.Speed) = (heading, to, seconds, 0);

    /// <summary>Moves what moves by itself.</summary>
    /// <returns>What happened to the boat that Juan is in, if anything.</returns>
    internal RideDeed? Step(double dt)
    {
        RideDeed? news = null;
        foreach (Ride ride in _all)
            switch (ride)
            {
                case Boat boat:
                    RideDeed? deed = boat.Drift(dt);
                    news = boat.IsRidden ? deed : news;
                    break;
                case Mount { IsRunning: true } mount:
                    mount.Position = _world.OnLand(mount.Position + Vec2.FromHeading(mount.Heading) * (_balance.HorseRunSpeed * dt));
                    mount.Speed = _balance.HorseRunSpeed;
                    mount.RunsFor -= dt;
                    if (mount.IsRunning)
                        break;
                    // It knows the way.
                    (mount.Speed, mount.IsAtVillage) = (0, true);
                    if (mount.Village < _world.Stretches.Count)
                        (mount.Position, mount.Heading) = (Standing(mount.Village, mount is Horse ? -1 : 1), _world.Stretches[mount.Village].Main.HeadingAt(0));
                    else
                        mount.Position = _world.Places[^1].Position;
                    break;
            }

        return news;
    }

    /// <summary>Where an animal stands in a village: on one side or the other of the way in.</summary>
    private Vec2 Standing(int village, int side)
    {
        double heading = _world.Stretches[village].Main.HeadingAt(0);
        return _world.OutsideHouses(_world.Places[village].Position + Vec2.FromHeading(heading) * 4 + Vec2.FromHeading(heading + Math.PI / 2) * (side * BesideRoad), 1);
    }
}

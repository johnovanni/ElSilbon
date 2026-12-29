namespace ElSilbon.Core;

/// <summary>All the dogs of the night: those still lost, and the friends that follow.</summary>
public sealed class DogPack(IEnumerable<Dog> dogs, GameBalance balance, SeededRandom random, World? world = null)
{
    private const double BiteDistance = 1.4;
    private const double RunsOffSeconds = 4;
    private const double ComesBackFrom = 30;

    // While the player walks, a dog that points must first be far enough ahead, and runs on before it is passed.
    private const double RunsAheadBy = 6;
    private const double EnoughInFront = 4;
    private const double PassedAt = 3;

    // How far a dog stays from the walls of houses.
    private const double WallRoom = 0.6;

    // A player who stops for a moment isn't resting.
    private const double RestsAfter = 1;
    private const double NearEnough = 6, WellAway = 15;

    // Where each runs, meters ahead of the player and to the right. In front, so that the player sees what they do.
    private static readonly (double Ahead, double Right)[] Places = [(5, -2.3), (5.6, 2.4), (8, -0.6)];
    private readonly List<Dog> _all = [.. dogs];
    private readonly List<Dog> _friends = [];
    private Vec2 _playerBefore;
    private bool _isPlayerMoving;
    private double _pace;
    private bool _wasGrowling;
    private double _atRest;

    // The player is in a boat, and they are in it too.
    private bool _isAfloat;

    public IReadOnlyList<Dog> All => _all;

    /// <summary>In the order they joined.</summary>
    public IReadOnlyList<Dog> Friends => _friends;

    /// <summary>He is near, and they point at him.</summary>
    public bool IsGrowling { get; private set; }

    /// <summary>The dog that hangs on to one of his arms: the first to bite, until it lets go.</summary>
    public Dog? Holder { get; private set; }

    /// <summary>The arm that it hangs on to.</summary>
    public Side? HeldArm => Holder is null ? null : SideOf(Holder);

    /// <summary>On which side of him this dog attacks, as the player sees it.</summary>
    public Side SideOf(Dog dog) => dog.IsHomeDog ? (_all.First(d => d.IsHomeDog) == dog ? Side.Left : Side.Right)
        : Places[Math.Max(0, _friends.IndexOf(dog)) % Places.Length].Right < 0 ? Side.Left : Side.Right;

    internal SeededRandom Luck => random;

    internal void Restore(NightSave save)
    {
        for (int i = 0; i < _all.Count; i++)
            _all[i].Restore(save.Dogs[i]);
        _friends.Clear();
        _friends.AddRange(save.Friends.Select(i => _all[i]));
        _playerBefore = save.Player;
    }

    public GameEvent Befriend(Dog dog)
    {
        if (_friends.Count >= balance.DogsMost)
            return new Refused("THREE DOGS ALREADY FOLLOW YOU");
        _friends.Add(dog);
        dog.State = DogState.Following;
        return new DogDid(dog, DogDeed.Joined);
    }

    /// <summary>The player gets into a boat. Those that are there jump in too.</summary>
    public void GetOn()
    {
        _isAfloat = true;
        Holder = null;
        foreach (Dog dog in _friends.Where(d => d.State is DogState.Following or DogState.Attacking))
            (dog.State, dog.IsBiting, dog.IsPointing, dog.Speed) = (DogState.Riding, false, false, 0);
    }

    /// <summary>The player goes ashore.</summary>
    public void GetOff(Vec2 player, double heading)
    {
        _isAfloat = false;
        int i = 0;
        foreach (Dog dog in _friends.Where(d => d.State == DogState.Riding))
        {
            (double ahead, double right) = Places[i++ % Places.Length];
            (dog.State, dog.Position) = (DogState.Following, Dry(player + Vec2.FromHeading(heading) * (ahead * 0.4) + Vec2.FromHeading(heading + Math.PI / 2) * right));
        }
    }

    /// <summary>The same place, or the nearest where a dog can stand.</summary>
    private Vec2 Dry(Vec2 place) => world is null ? place : world.OnLand(world.OutsideHouses(place, WallRoom), WallRoom);

    /// <summary>The night's end at Juan's door has begun: his own dogs fight there.</summary>
    public bool IsAtHome { get; internal set; }

    /// <summary>Juan's own two dogs, by the door of his house.</summary>
    public void AddHomeDogs(House home)
    {
        Vec2 ahead = Vec2.FromHeading(home.Facing), aside = Vec2.FromHeading(home.Facing + Math.PI / 2);
        foreach ((string name, string meaning, int side, int look) in new[] { ("NEGRO", "Blackie", -1, 3), ("CANELA", "Cinnamon", 1, 0) })
            _all.Add(new Dog(name, meaning, home.Door + ahead * 2.5 + aside * (side * 3.2), 1, false, look)
            {
                IsHomeDog = true, State = DogState.AtHome, Heading = home.Facing,
            });
    }

    /// <summary>Juan's own dogs: by the door, and at him when he holds Juan there.</summary>
    private void StepHomeDogs(Vec2 player, Silbon? him, Fight? fight, double dt)
    {
        int i = 0;
        foreach (Dog dog in _all.Where(d => d.IsHomeDog))
        {
            Side side = i++ == 0 ? Side.Left : Side.Right;
            if (fight is null || him is null || !IsAtHome)
            {
                (dog.State, dog.IsBiting) = (DogState.AtHome, false);
                continue;
            }

            Vec2 beside = him.Position + Vec2.FromHeading(player.HeadingTo(him.Position) + Math.PI / 2) * ((side == Side.Left ? -1 : 1) * (BiteDistance - 0.4));
            dog.State = DogState.Attacking;
            Run(dog, beside, balance.DogAttackSpeed, dt);
            dog.Heading = dog.Position.HeadingTo(him.Position);
            dog.IsBiting |= dog.Position.DistanceTo(him.Position) <= BiteDistance;
            if (!dog.IsBiting)
                continue;
            him.Frighten(balance.HomeDogCourage * dt);
            fight.Loosen(balance.HomeDogGrip * dt);
        }
    }

    /// <summary>The player sends them at him.</summary>
    public IReadOnlyList<GameEvent> Send(Silbon him, double distance)
    {
        if (_friends.Count == 0)
            return [new Refused("NO DOG FOLLOWS YOU")];
        if (!_friends.Any(d => d.IsReady))
            return [new Refused("NO DOG IS READY")];
        if (distance > balance.DogSendDistance || him.State == SilbonStateKind.DrivenOff)
            return [new Refused("HE IS TOO FAR AWAY FOR THE DOGS")];
        return Order(him);
    }

    /// <summary>In a village the tired ones rest, and those that ran off are waiting.</summary>
    public IReadOnlyList<GameEvent> Rest(Vec2 player)
    {
        var events = new List<GameEvent>();
        foreach (Dog dog in _friends)
        {
            // One that is still at him is called off, or it would come back tired after all.
            dog.Rest(1);
            dog.IsBiting = false;
            if (dog.State == DogState.Attacking)
                dog.State = DogState.Following;
            if (dog.State is not (DogState.Away or DogState.RunningOff or DogState.LeftBehind))
                continue;
            (dog.State, dog.Position) = (DogState.Following, Dry(player + Vec2.FromHeading(dog.Heading) * 8));
            events.Add(new DogDid(dog, DogDeed.CameBack));
        }

        Holder = null;
        return events;
    }

    /// <param name="him">Null on a night without him.</param>
    /// <param name="fight">Not null while he holds the player.</param>
    public IReadOnlyList<GameEvent> Step(Vec2 player, double heading, Silbon? him, Fight? fight, double dt)
    {
        var events = new List<GameEvent>();
        double pace = player.DistanceTo(_playerBefore) / dt;
        _isPlayerMoving = pace > 0.5;
        _playerBefore = player;
        _atRest = _isPlayerMoving ? 0 : _atRest + dt;
        _pace = pace;
        Warn(player, him, events);
        // Nobody rests while he holds the player.
        if (fight is null)
            TireOrRest(pace > (balance.WalkSpeed + balance.RunJungle) / 2, events, dt);
        StepHomeDogs(player, him, fight, dt);
        for (int i = 0; i < _friends.Count; i++)
            if (StepOne(_friends[i], Places[i % Places.Length], player, heading, him, fight, dt) is { } deed)
                events.Add(new DogDid(_friends[i], deed));
        if (Holder is not { IsBiting: true })
            Holder = _friends.FirstOrDefault(d => d.IsBiting);
        return events;
    }

    /// <summary>A tired dog rests while the player stays in one place, and can't keep up for long when the player runs.</summary>
    private void TireOrRest(bool runs, List<GameEvent> events, double dt)
    {
        foreach (Dog dog in _friends.Where(d => d is { IsTired: true, State: DogState.Riding }))
            if (dog.Rest(dt / balance.DogRestSeconds))
                events.Add(new DogDid(dog, DogDeed.Rested));
        foreach (Dog dog in _friends.Where(d => d is { IsTired: true, State: DogState.Following }))
        {
            if (_atRest > RestsAfter && dog.Rest(dt / balance.DogRestSeconds))
                events.Add(new DogDid(dog, DogDeed.Rested));
            dog.RanTired = runs ? dog.RanTired + dt : Math.Max(0, dog.RanTired - dt);
            if (dog.RanTired < balance.DogKeepsUpSeconds)
                continue;
            (dog.State, dog.IsPointing, dog.IsAlone, dog.RanTired) = (DogState.LeftBehind, false, false, 0);
            dog.TimeLeft = random.Range(balance.DogAwayShortest, balance.DogAwayLongest);
            events.Add(new DogDid(dog, DogDeed.FellBehind));
        }
    }

    /// <summary>Each that is ready finds its courage, or doesn't. Every other dog that is there helps.</summary>
    private List<GameEvent> Order(Silbon him)
    {
        int present = _friends.Count(d => d.State is DogState.Following or DogState.Attacking);
        var events = new List<GameEvent>();
        foreach (Dog dog in _friends.Where(d => d.IsReady).ToArray())
        {
            bool attacks = random.NextDouble() < dog.Bravery + balance.DogBraveryPerFriend * (present - 1) || dog.IsTureco;
            dog.IsPointing = false;
            dog.State = attacks ? DogState.Attacking : DogState.RunningOff;
            dog.TimeLeft = attacks ? random.Range(balance.DogBiteShortest, balance.DogBiteLongest) : RunsOffSeconds;
            if (!attacks)
                dog.Heading = him.Position.HeadingTo(dog.Position);
            events.Add(new DogDid(dog, attacks ? DogDeed.Attacked : DogDeed.RanOff));
        }

        return events;
    }

    private DogDeed? StepOne(Dog dog, (double Ahead, double Right) place, Vec2 player, double heading, Silbon? him, Fight? fight, double dt)
    {
        dog.Speed = 0;
        switch (dog.State)
        {
            case DogState.Following:
                Follow(dog, place, player, heading, him, dt);
                return null;
            case DogState.Attacking:
                return Attack(dog, place, player, him!, fight, dt);
            case DogState.RunningOff:
                dog.Position = Dry(dog.Position + Vec2.FromHeading(dog.Heading) * (balance.DogSpeed * dt));
                dog.Speed = balance.DogSpeed;
                dog.TimeLeft -= dt;
                if (dog.TimeLeft <= 0)
                    (dog.State, dog.TimeLeft) = (DogState.Away, random.Range(balance.DogAwayShortest, balance.DogAwayLongest));
                return null;
            case DogState.Riding:
                (dog.Position, dog.Heading) = (player, heading);
                return null;
            case DogState.LeftBehind when !_isAfloat:
                return Wait(dog, player, heading, dt);
            case DogState.Away or DogState.LeftBehind:
                dog.TimeLeft -= dt;
                // It runs along the bank, and finds the player when the boat has landed.
                if (dog.TimeLeft > 0 || _isAfloat)
                    return null;
                (dog.State, dog.Position) = (DogState.Following, Dry(player - Vec2.FromHeading(heading) * ComesBackFrom));
                return DogDeed.CameBack;
            default:
                return null;
        }
    }

    /// <summary>It sits where it was left, and gets its breath back.</summary>
    private DogDeed? Wait(Dog dog, Vec2 player, double heading, double dt)
    {
        double away = dog.Position.DistanceTo(player);
        dog.IsAlone |= away > WellAway;
        dog.TimeLeft -= dt;
        // Rested when its time is up.
        dog.Rest(dt / Math.Max(dt, dog.TimeLeft + dt) * (1 - dog.Rested));
        // The player has come back for it, or has stopped beside it.
        bool isFound = away < NearEnough && (dog.IsAlone || _atRest > RestsAfter);
        if (dog.TimeLeft > 0 && !isFound)
            return null;
        if (!isFound)
        {
            dog.Rest(1);
            // From behind, unless it can be seen where it sits.
            if (away > ComesBackFrom)
                dog.Position = Dry(player - Vec2.FromHeading(heading) * ComesBackFrom);
        }

        dog.State = DogState.Following;
        return DogDeed.CameBack;
    }

    /// <summary>In front of the player. When he is near it stops there and points at him, and runs on before the player has passed it.</summary>
    private void Follow(Dog dog, (double Ahead, double Right) place, Vec2 player, double heading, Silbon? him, double dt)
    {
        Vec2 ahead = Vec2.FromHeading(heading), from = dog.Position - player;
        double inFront = from.X * ahead.X + from.Y * ahead.Y;
        double onward = IsGrowling && _isPlayerMoving ? RunsAheadBy : 0;
        Vec2 aside = Vec2.FromHeading(heading + Math.PI / 2) * place.Right, to = player + ahead * (place.Ahead + onward) + aside;
        if (world?.IsFree(player, to, WallRoom) == false)
        {
            // The player stands before a house. The dogs stay on this side of it, or behind him if there is no room.
            double room = place.Ahead + onward;
            while (room > 2 && !world.IsFree(player, player + ahead * room + aside, WallRoom))
                room -= 0.5;
            to = player + ahead * (room > 2 ? room : -2) + aside;
        }

        // It starts where it is when it notices him, and later when it has reached its place. Between starting and stopping there is some room, so that it doesn't dither.
        bool mayStart = inFront > EnoughInFront && (!_wasGrowling || dog.Position.DistanceTo(to) < (_isPlayerMoving ? 3 : 0.8));
        dog.IsPointing = IsGrowling && inFront > PassedAt && from.Length < 18 && (dog.IsPointing || mayStart);
        if (dog.IsPointing)
            dog.Heading = dog.Position.HeadingTo(him!.Position);
        else
            Run(dog, to, Math.Max(balance.DogSpeed, _pace > balance.DogSpeed - 1 ? _pace + 3 : 0), dt);
    }

    private DogDeed? Attack(Dog dog, (double Ahead, double Right) place, Vec2 player, Silbon him, Fight? fight, double dt)
    {
        bool gone = him.State == SilbonStateKind.DrivenOff;
        if (gone || (!dog.IsBiting && dog.Position.DistanceTo(him.Position) > balance.DogLetsGoDistance))
            return LetGo();
        // Each has its own side of him.
        Vec2 beside = him.Position + Vec2.FromHeading(player.HeadingTo(him.Position) + Math.PI / 2) * (Math.Sign(place.Right) * (BiteDistance - 0.4));
        Run(dog, beside, balance.DogAttackSpeed, dt);
        dog.Heading = dog.Position.HeadingTo(him.Position);
        dog.IsBiting |= dog.Position.DistanceTo(him.Position) <= BiteDistance;
        if (!dog.IsBiting)
            return null;
        double times = (dog.IsTureco ? balance.TurecoTimes : 1) * dt;
        him.Frighten((fight is null ? balance.DogCourage : balance.DogFightCourage) * times);
        him.BeBitten();
        fight?.Loosen(balance.DogGrip * times);
        dog.TimeLeft -= dt;
        return dog.TimeLeft <= 0 ? LetGo() : null;

        DogDeed? LetGo()
        {
            bool bit = dog.IsBiting;
            (dog.State, dog.IsBiting) = (DogState.Following, false);
            if (bit)
                dog.Tire();
            return bit ? DogDeed.Tired : null;
        }
    }

    private void Run(Dog dog, Vec2 to, double speed, double dt)
    {
        to = Dry(to);
        double left = dog.Position.DistanceTo(to);
        if (left < 0.05)
            return;
        // It trots the last bit, and sprints when it is far behind.
        double wanted = Math.Min(left > 15 ? Math.Max(speed, left) : speed, left * 3);
        Vec2 before = dog.Position, way = (world?.WayRoundHouses(before, to, WallRoom) ?? to) - before;
        Vec2 after = before + way.Normalized() * Math.Min(wanted * dt, way.Length);
        dog.Position = Dry(after);
        // Against a wall it isn't running, whatever it wants.
        dog.Speed = before.DistanceTo(dog.Position) / dt;
        if (dog.Speed > 0.5)
            dog.Heading = before.HeadingTo(dog.Position);
    }

    private void Warn(Vec2 player, Silbon? him, List<GameEvent> events)
    {
        Dog[] here = [.. _friends.Where(d => d.State is DogState.Following or DogState.Riding)];
        bool before = IsGrowling;
        IsGrowling = him is not null && him.State != SilbonStateKind.DrivenOff && here.Length > 0
            && him.Position.DistanceTo(player) <= balance.DogWarnDistance + (before ? 10 : 0);
        _wasGrowling = before;
        if (IsGrowling && !before)
            events.Add(new DogsGrowl(here.Length));
    }
}

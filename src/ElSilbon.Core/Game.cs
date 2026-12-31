namespace ElSilbon.Core;

/// <param name="SeedText">Any text. The same text always makes the same map.</param>
/// <param name="StartMinute">Night minutes after 7:00 PM.</param>
/// <param name="StartsAtParty">Juan is still in the first village, with money and no weapon.</param>
public sealed record GameOptions(
    string SeedText, Difficulty Difficulty, int Stretches = 5, int StartMinute = 0, bool SilbonOn = true, bool StartsAtParty = true)
{
    /// <summary>Two stretches from 1:00 AM, already on the road with a whip and three arepas. For trying things out.</summary>
    public static GameOptions Short(string seedText, Difficulty difficulty, int startMinute = 360, bool silbonOn = true) =>
        new(seedText, difficulty, 2, startMinute, silbonOn, false);
}

/// <summary>One night. It moves in steps of a sixtieth of a second and tells what happened in events.</summary>
public sealed partial class Game
{
    public const double StepSeconds = 1 / 60.0;
    private const double MostSecondsAtOnce = 0.1;
    private const double RouteEvery = 5;
    private const double LeastBetweenTunes = 7;
    private const int NotesInTune = 7;

    private GameOptions _options;
    private readonly SeededRandom _random;
    private readonly List<GameEvent> _events = [];
    private readonly List<Vec2> _route = [];
    private readonly HashSet<int> _encountersMet = [];
    private Encounter? _encounter;
    private int _village;
    private bool _wasInVillage = true;
    private bool _isSaveDue;
    private readonly Dictionary<int, VillagePast> _pasts = [];
    private Ride? _rideHere;
    private bool _isHorseAfraid;
    private bool _isMuleStanding;
    private readonly VerseDeck _verses;
    private readonly AnimalChorus _animals;
    private readonly SeededRandom _falls;
    private readonly HashSet<int> _trailsStarted = [];
    private Stretch _stretch;
    private double _owed, _mouse, _played, _sinceVillage, _sinceStep, _sinceRain = 1e6;
    private double _rest = 1, _sinceTune = 99, _toNextNote;
    private int _note = NotesInTune;
    private bool _cameNearer;
    private PlayerActions _pressed;
    private readonly Defending _defending;
    private readonly SeededRandom _hands;
    private readonly Tricks _tricks;
    private Find? _findHere;
    private Dog? _dogHere;
    private (bool Hidden, bool Reaching, int Biting, bool Blinded) _lastMoment;
    private ((DefenseKind, bool), Direction, bool, (bool, bool, int, bool))? _hadAtTheDoor;
    private double _distanceBefore, _sinceCompared, _sinceLooked;
    private bool _movingAway;
    private bool _isDrivenOff;
    private bool _wasRescued, _isHomeBegun;
    private MusiciansWalk? _rescuers;
    private double _rescuersLeft;
    private bool _areDogsTired;
    private double _lastHeardHeading;
    private Direction _lastHeard = Direction.Behind;

    public Game(GameOptions options)
    {
        _options = options;
        Balance = GameBalance.For(options.Difficulty);
        ulong seed = SeededRandom.SeedFrom(options.SeedText);
        _random = new SeededRandom(seed).Fork("night");
        World = WorldGenerator.Create(seed, options.Stretches, Balance);
        Jungle = new JungleGenerator(World, Balance);
        Player = new Player(World.Places[0].Position, World.Stretches[0].Main.HeadingAt(0));
        _stretch = World.Stretches[0];
        Clock = new GameClock(Balance, options.StartMinute);
        // He starts off to one side, so his whistle is first heard within half a minute.
        double side = (World.RiverSide == 0 ? _random.NextDouble() < 0.5 ? -1 : 1 : -World.RiverSide) * _random.Range(1.2, 1.8);
        Vec2 start = Player.Position + Vec2.FromHeading(Player.Heading + side) * Balance.StartDistanceRoad;
        Silbon = new Silbon(start, World, Balance, _random.Fork("him"));
        _distanceBefore = Balance.StartDistanceRoad;
        Belongings = new Belongings(Balance, !options.StartsAtParty);
        (Score, Drink, Rides) = (new ScoreKeeper(Balance), new Drunkenness(Balance), new Rides(World, Balance));
        _defending = new Defending(Belongings, Balance);
        (_hands, _falls, _verses) = (_random.Fork("hands"), _random.Fork("falls"), new VerseDeck(_random.Fork("verses")));
        _tricks = new Tricks(Balance, _hands);
        _animals = new AnimalChorus(_random.Fork("animals"), Balance);
        (IReadOnlyList<Find> finds, IReadOnlyList<Dog> dogs) = FindGenerator.Create(World, Balance);
        // At the end, so that the numbers of the others in a save stay the same.
        Finds = [.. finds, .. TreasureGenerator.Create(World, Jungle, dogs, Balance)];
        Glimpses = new Glimpses(World, Balance);
        Dogs = new DogPack(dogs, Balance, _random.Fork("dogs"), World);
        if (options.SilbonOn)
            Dogs.AddHomeDogs(World.HomeHouse);
        _route.Add(Player.Position);
        Listen();
        if (options.StartsAtParty)
            StopAt(0);
    }

    public GameBalance Balance { get; }

    public World World { get; }

    public JungleGenerator Jungle { get; }

    public Player Player { get; }

    public Silbon Silbon { get; }

    public GameClock Clock { get; }

    public Belongings Belongings { get; }

    public DogPack Dogs { get; }

    public IReadOnlyList<Find> Finds { get; }

    public ScoreKeeper Score { get; }

    /// <summary>What moves fast, far ahead.</summary>
    public Glimpses Glimpses { get; }

    public Drunkenness Drink { get; }

    public Rides Rides { get; }

    /// <summary>Not null while Juan has stopped in a village. The night waits then.</summary>
    public VillageStop? Village { get; private set; }

    /// <summary>Where the horse's ears point, if Juan rides one and it feels him.</summary>
    public Direction? HorseEars => Rides.Current is Horse && IsHeNear(Balance.HorseEarsDistance) ? TowardHim : null;

    /// <summary>The mule under Juan has felt him, and takes no step.</summary>
    public bool IsMuleStanding => _isMuleStanding && Rides.Current is Mule;

    private Direction TowardHim => WhistleModel.DirectionOf(Vec2.WrapAngle(Player.Position.HeadingTo(Silbon.Position) - Player.Heading));

    /// <summary>The musicians on the road, if any are there.</summary>
    public MusiciansWalk? Musicians => (_encounter as Musicians)?.Walk ?? _rescuers;

    /// <summary>The musicians walk beside Juan now, and he can't be taken.</summary>
    public bool IsEscorted => Musicians?.Escorts(Player.Position, Balance) == true;

    /// <summary>Once a night, the musicians may find a dancer in his hands. Never at his own door.</summary>
    private bool CanBeRescued => !_wasRescued && !_isHomeBegun && _pasts.Values.Any(p => p.HasDanced);

    /// <summary>His count at Juan's door, once it has begun.</summary>
    public HomeCount? HomeCount { get; private set; }

    /// <summary>Near home he hurries to the door, and when Juan comes through the gate he begins to count.</summary>
    private void StepHome(double dt)
    {
        double distance = Player.Position.DistanceTo(World.HomeSeat);
        if (!_isHomeBegun && distance <= Balance.HomeNear && !Silbon.HasCaught)
        {
            _isHomeBegun = true;
            Dogs.IsAtHome = true;
            _encounter = null;
            Silbon.GoToDoor(World.HomeSeat, Balance.HomeCourage);
            _isDrivenOff = false;
            _events.Add(new HeRushesToTheDoor());
        }

        if (_isHomeBegun && HomeCount is null && distance <= Balance.HomeGate && Silbon.IsSitting)
        {
            HomeCount = new HomeCount(Balance.HomeCountSeconds);
            _events.Add(new CountStarted(HomeCount.Total));
        }

        int before = HomeCount?.Counted ?? 0;
        bool isDone = HomeCount?.Step(dt) == true;
        for (int bone = before + 1; bone <= HomeCount?.Counted; bone++)
            _events.Add(new BoneCounted(bone, HomeCount.Total));
        if (isDone)
            _events.Add(new CountFinished());
    }

    /// <summary>He lets go and flees from their music. Juan keeps his points, but not his weapons.</summary>
    private void Rescue()
    {
        (_wasRescued, Fight) = (true, null);
        Belongings.LoseWeapons();
        Silbon.FleeNow();
        _isDrivenOff = true;
        _rescuers = new MusiciansWalk { Position = Player.Position + Vec2.FromHeading(Player.Heading + Math.PI / 2) * 4, Heading = Player.Heading + Math.PI, IsWithJuan = true, IsLeaving = true };
        _rescuersLeft = 40;
        _events.Add(new Rescued());
    }

    /// <summary>What the E key does here, if it does anything.</summary>
    public string? Prompt { get; private set; }

    /// <summary>Not null while he holds Juan, and after he has won.</summary>
    public Fight? Fight { get; private set; }

    /// <summary>A dog is ready, and he is near enough to send it at him.</summary>
    public bool CanSendDogs => _options.SilbonOn && Fight is null && !_isDrivenOff && Dogs.Friends.Any(d => d.IsReady)
        && Silbon.Position.DistanceTo(Player.Position) <= Balance.DogSendDistance;

    public GameStatus Status { get; private set; }

    public WhistleReading Whistle { get; private set; }

    public CaptionText Caption { get; private set; } = CaptionText.None;

    /// <summary>The animal that called in the last few seconds, on the side where it is now.</summary>
    public AnimalHeard? Heard => _animals.Last is { } last && Vec2.WrapAngle(Player.Position.HeadingTo(last.From) - Player.Heading) is var bearing
        ? new AnimalHeard(last.Kind, WhistleModel.DirectionOf(bearing), bearing) : null;

    /// <summary>He is near, and no animal calls.</summary>
    public bool AreAnimalsQuiet => _animals.IsQuiet;

    /// <summary>How hard it rains, from 0 to 1.</summary>
    public double Rain { get; private set; }

    /// <summary>It rains, or has rained in the last few minutes.</summary>
    public bool IsWet => _sinceRain < Balance.WetSeconds;

    public bool IsHunted => _options.SilbonOn && Silbon.State == SilbonStateKind.Hunting;

    /// <summary>How far one can see: less under the trees.</summary>
    public double ViewDistance { get; private set; } = 250;

    /// <summary>Where Juan has been, every five seconds.</summary>
    public IReadOnlyList<Vec2> Route => _route;

    public bool Paused { get; set; }

    public IReadOnlyList<GameEvent> TakeEvents()
    {
        GameEvent[] taken = [.. _events];
        _events.Clear();
        return taken;
    }

    /// <summary>Plays on. After a freeze, or the PC sleeping, the lost time is dropped.</summary>
    public void Advance(double realSeconds, PlayerInput input)
    {
        if (Paused || Status != GameStatus.Playing || Village is not null)
            return;
        _owed = Math.Min(_owed + realSeconds, MostSecondsAtOnce);
        _mouse += input.MouseTurn;
        _pressed |= input.Pressed;
        while (_owed >= StepSeconds - 1e-9 && Status == GameStatus.Playing && Village is null)
        {
            _owed -= StepSeconds;
            PlayerActions pressed = _pressed;
            _pressed = PlayerActions.None;
            Step(input with { MouseTurn = _mouse, Pressed = pressed });
            _mouse = 0;
        }
    }

    private void Step(PlayerInput input)
    {
        const double dt = StepSeconds;
        _played += dt;
        LetItRain(dt);
        double minutes = Clock.Minutes;
        Clock.Advance(dt);
        Drink.WearOff(Clock.Minutes - minutes);
        if (Rides.Step(dt) is { } deed)
            TellOfBoat(deed);
        if (Fight is null)
            MovePlayer(input, dt);
        else
            Player.BeHeld(Player.Position.HeadingTo(Silbon.Position), Balance, dt);
        Terrain on = World.TerrainAt(Player.Position);
        Notice(on);
        Place? village = on == Terrain.Village ? World.VillageAt(Player.Position) : null;
        // Home is no shelter while he is out: the night ends at the door.
        if (village is { IsHome: true } && _options.SilbonOn)
            village = null;
        _sinceVillage = village is null ? _sinceVillage + dt : 0;
        if (village is not null)
            Visit(village);
        _wasInVillage = village is not null;
        if (Status != GameStatus.Playing)
            return;

        if (_options.SilbonOn)
        {
            StepHome(dt);
            StartTrail(on);
            StepEncounter(dt);
            StepGlimpses(dt);
            Silbon.Step(
                new SilbonSenses(Player.Position, Player.Heading, on == Terrain.Jungle,
                    Player.IsHidden, village is not null, _sinceVillage, ViewDistance,
                    Drink.Share, Rides.Current is Boat, Player.IsRunning || Rides.Current is Mount { Speed: > 4.5 }, IsEscorted), dt);
            if (Glimpses.Notice(Silbon) is { } crossing)
                _events.Add(crossing);
            FrightenHorses();
            HoldMule();
        }

        Defend(input.Pressed, dt);
        TellOfDogs(Dogs.Step(Player.Position, Player.Heading, _options.SilbonOn ? Silbon : null, Fight, dt));
        StepTreasures(dt);
        LookAround(input.Pressed);
        Listen();
        Sing(dt);
        HearAnimals(dt);
        if (Fight is { IsLost: true } && CanBeRescued)
            Rescue();
        else if (Fight is { IsLost: true })
            End(GameStatus.Captured);
        else if (Clock.IsDawn)
            End(GameStatus.Dawn);
        else if (_isSaveDue && Village is null && Rides.Current is not Boat && World.VillageAt(Player.Position) is { IsHome: false } here)
            SaveNight(IndexOf(here));
    }

    private void MovePlayer(PlayerInput input, double dt)
    {
        (bool wasHidden, bool wasAtEdge) = (Player.IsHidden, Player.IsAtEdge);
        Vec2 before = Player.Position;
        // With the musicians he keeps their pace, on foot and in the saddle. With Shift he goes on ahead.
        bool escorted = IsEscorted;
        double? pace = escorted && !input.Run ? Balance.MusiciansSpeed : null;
        switch (Rides.Current)
        {
            case Boat boat:
                Player.Sit(input, boat, Balance, dt);
                break;
            case Mount mount:
                Player.Ride(mount is Mule && _isMuleStanding ? input with { Forward = 0 } : input, mount, World, Jungle, Balance, dt,
                    mount is Horse && IsHeNear(Balance.HorseShiesDistance) ? Silbon.Position : null, pace);
                if (IsPastItsStretch(mount))
                    SendHome(mount);
                break;
            default:
                Player.Step(input, World, Jungle, Balance, dt, Drink.RunSeconds, Drift, pace);
                if (Player.IsRunning && Drink.MayFall && _falls.NextDouble() < Balance.FallsPerSecond * dt)
                {
                    Player.Fall(Balance.FallSeconds);
                    _events.Add(new Stumbled());
                }

                break;
        }

        if (escorted && !IsEscorted && Musicians is { IsLeftBehind: false } them)
        {
            them.IsLeftBehind = true;
            _events.Add(new Told("YOU LEAVE THE MUSICIANS AND THEIR LANTERN.\nHe may come for you now."));
        }

        if (Player.IsHidden && Drink.IsClumsy && _falls.NextDouble() < Balance.RustlesPerSecond * Drink.Share * dt)
        {
            Player.GiveAway();
            _events.Add(new Rustled());
        }

        if (Player.IsHidden != wasHidden)
            _events.Add(new HiddenChanged(Player.IsHidden));
        if (Player.IsAtEdge && !wasAtEdge)
            _events.Add(new EdgeReached(World.IsInRiver(Player.Position, 2), World.IsInCreek(Player.Position, 2, Rides.Current is not null)));
        _sinceStep += Player.Position.DistanceTo(before);
        if (_played >= _route.Count * RouteEvery)
            _route.Add(Player.Position);
    }

    /// <summary>Which way a man who has drunk too much is leaning now, in radians a second. The drunker, the more.</summary>
    private double Drift => !Drink.IsClumsy ? 0
        : Balance.ClumsyDrift * Drink.Share * (0.6 * Math.Sin(_played * 1.1) + 0.4 * Math.Sin(_played * 0.47 + 1));

    private void Defend(PlayerActions pressed, double dt)
    {
        _defending.Step(dt);
        if (_rescuers is not null)
        {
            _rescuers.Position += Vec2.FromHeading(_rescuers.Heading) * (Balance.MusiciansSpeed * dt);
            if ((_rescuersLeft -= dt) <= 0)
                _rescuers = null;
        }

        if (!_options.SilbonOn)
            return;
        bool wasGone = _isDrivenOff;
        _isDrivenOff = Silbon.State == SilbonStateKind.DrivenOff;
        if (_isDrivenOff && !wasGone && _isHomeBegun)
        {
            // Driven off from his own door: the door opens.
            Fight = null;
            SettleTreasures();
            Score.ReachHome(Clock.MinutesLeft, HomeCount?.IsFinished == true);
            End(GameStatus.Home);
            return;
        }

        if (_isDrivenOff && !wasGone)
        {
            _tricks.DrivenOff();
            int points = Score.DriveOff();
            // Now there is time to let them rest.
            _areDogsTired = true;
            _events.Add(new DrivenAway(points));
        }

        if (Fight is null && Silbon.HasCaught)
        {
            if (Rides.Current is { } ride)
            {
                GetOff(false);
                Tell(ride.Kind, RideDeed.Fell);
            }

            Fight = new Fight(Balance, _hands, _tricks) { FixedReach = _isHomeBegun ? Balance.HomeReachSeconds : null };
            _defending.IsAtHome = _isHomeBegun;
            _events.Add(new Grabbed());
        }
        else if (Fight is not null && !Silbon.HasCaught)
        {
            Fight = null;
        }

        if (Fight is not null)
            Fight.Strength = Drink.HisStrength;
        if (Fight?.Step(dt, Silbon.Courage, Silbon.IsBlinded, Dogs.HeldArm) is { } landed)
        {
            Silbon.TakeHeart(Balance.ClosedCourage);
            _events.Add(new AttackLanded(landed));
        }

        double distance = _isDrivenOff ? double.MaxValue : Silbon.Position.DistanceTo(Player.Position);
        if (pressed.HasFlag(PlayerActions.SendDogs))
            _events.AddRange(Dogs.Send(Silbon, distance));
        if (pressed == PlayerActions.None)
            return;
        IReadOnlyList<GameEvent> did = _defending.Press(pressed, Silbon, Fight, distance, Player.Position);
        // Chili may come out of the dark (D25), but a whip or a pole leads back to the hand that holds it.
        Struck? seen = Player.IsHidden ? did.OfType<Struck>().FirstOrDefault(s => s is { Kind: not DefenseKind.Chili, IsFight: false }) : null;
        _events.AddRange(did);
        if (seen is null)
            return;
        Player.GiveAway();
        _events.Add(new HiddenChanged(false));
        _events.Add(new Told($"HE HAS SEEN YOUR {(seen.Kind == DefenseKind.Whip ? "WHIP" : "POLE")}. HE KNOWS WHERE YOU ARE!") { Matters = true });
    }

    /// <summary>Tired dogs are named all together, and not in the middle of a fight, where nobody has time to read.</summary>
    private void TellOfDogs(IReadOnlyList<GameEvent> news)
    {
        _areDogsTired |= news.Any(e => e is DogDid { Deed: DogDeed.Tired });
        _events.AddRange(news.Where(e => e is not DogDid { Deed: DogDeed.Tired or DogDeed.Rested or DogDeed.FellBehind }));
        foreach ((DogDeed deed, DogNews what) in new[] { (DogDeed.Rested, DogNews.Rested), (DogDeed.FellBehind, DogNews.LeftBehind) })
        {
            string[] names = [.. news.OfType<DogDid>().Where(d => d.Deed == deed).Select(d => d.Dog.Name)];
            if (names.Length > 0)
                _events.Add(new DogsChanged(names, what));
        }

        if (!_areDogsTired || Fight is not null)
            return;
        _areDogsTired = false;
        string[] tired = [.. Dogs.Friends.Where(d => d is { IsTired: true, State: DogState.Following }).Select(d => d.Name)];
        // Nobody should be told to stand still while he is after the player.
        if (tired.Length > 0)
            _events.Add(new DogsChanged(tired, DogNews.Tired, _isDrivenOff || Silbon.Position.DistanceTo(Player.Position) > Balance.DogWarnDistance));
    }

    /// <summary>When the way home begins, a storm that is still there ends as gently as any other.</summary>
    private void LetItRain(double dt)
    {
        double wanted = (_encounter as Rainstorm)?.Rain ?? 0, most = dt / Balance.StormChanges;
        Rain = Math.Abs(wanted - Rain) <= most + 1e-9 ? wanted : Rain + Math.Sign(wanted - Rain) * most;
        _sinceRain = Rain > 0 ? 0 : _sinceRain + dt;
    }

    private void Notice(Terrain on)
    {
        bool isTrail = on == Terrain.Trail || (on == Terrain.Jungle && !World.NearestWay(Player.Position).IsMain);
        double dry = isTrail ? Balance.ViewTrail : Balance.ViewRoad;
        ViewDistance = dry + ((isTrail ? Balance.ViewTrailInRain : Balance.ViewRoadInRain) - dry) * Rain;
        if (_sinceStep > (Rides.Current is Horse ? Balance.HorseStride : Rides.Current is Mule ? Balance.MuleStride : Player.IsRunning ? Balance.RunningStride : Balance.WalkingStride))
        {
            _sinceStep = 0;
            if (Rides.Current is not Boat)
                _events.Add(new Footstep(on, Rides.Current is not null));
        }
    }

    private void Visit(Place village)
    {
        // The player may have gone round a village, so any later one counts.
        int index = IndexOf(village);
        if (index > _village)
        {
            _village = index;
            if (village.IsHome)
            {
                SettleTreasures();
                Score.ReachHome(Clock.MinutesLeft);
                End(GameStatus.Home);
                return;
            }

            int kept = Score.ReachVillage();
            _events.Add(new VillageReached(village, Balance.VillagePoints, kept));
            _isSaveDue = true;
            // What he has with him is safe from now on, even if he doesn't know what it is.
            _safeInDoubt.UnionWith(_inDoubt);
        }

        if (_wasInVillage)
            return;
        _events.AddRange(Dogs.Rest(Player.Position));
        // One stretch is as far as a horse goes, and a mule goes two.
        if (Rides.Current is Mount mount && Math.Abs(index - mount.Village) >= mount.Stretches)
            SendHome(mount);
    }

    private void SendHome(Mount mount)
    {
        GetOff(false);
        Tell(mount.Kind, RideDeed.WentHome);
        Rides.RunOff(mount, Player.Heading + Math.PI, mount.Village, Balance.HorseRunsSeconds);
    }

    /// <summary>Juan has ridden round the village where it would have turned back.</summary>
    private bool IsPastItsStretch(Mount mount)
    {
        // Looking now and then is enough.
        if (_played % 0.5 >= StepSeconds)
            return false;
        (Stretch stretch, bool isMain, _, double along) = World.NearestWay(Player.Position);
        double length = (isMain ? stretch.Main : stretch.Trail).Length;
        int beyond = stretch.Index - (mount.Village + mount.Stretches - 1), before = mount.Village - mount.Stretches - stretch.Index;
        return beyond > 0 ? beyond > 1 || along > Balance.GoesPastBy : before > 0 && (before > 1 || along < length - Balance.GoesPastBy);
    }

    private int IndexOf(Place place) => World.Places.TakeWhile(p => p != place).Count();

    /// <summary>Opens the village. The night waits until Juan goes on.</summary>
    private void StopAt(int index)
    {
        // Whoever stops in the very moment of arriving has arrived all the same.
        if (_isSaveDue && Rides.Current is not Boat)
            SaveNight(index);
        if (!_pasts.TryGetValue(index, out VillagePast? past))
            _pasts[index] = past = new VillagePast();
        Village = new VillageStop(this, index, past, _random.Fork("party"), _verses);
        _owed = 0;
    }

    internal void LeaveVillage()
    {
        Village = null;
        (_pressed, _mouse) = (PlayerActions.None, 0);
    }

    /// <summary>Something in a village takes its time. Dawn may come.</summary>
    internal void PassInVillage(double minutes)
    {
        Clock.Spend(minutes);
        Drink.WearOff(minutes);
        if (Clock.IsDawn && Status == GameStatus.Playing)
            End(GameStatus.Dawn);
    }

    internal void GetOn(Ride ride)
    {
        Rides.GetOn(ride);
        (_isHorseAfraid, _isMuleStanding) = (false, false);
        if (ride is Boat boat)
        {
            // Musicians don't walk on water: they say goodbye on the bank.
            (_encounter as Musicians)?.SayGoodbye(Player.Position, Balance);
            Player.StepTo(boat.Position, boat.Heading);
            Dogs.GetOn();
            Tell(RideKind.Boat, RideDeed.GotOn, World.Places[boat.Stretch + 1].Name.ToUpperInvariant());
            return;
        }

        Player.StepTo(Player.Position);
        Tell(ride.Kind, RideDeed.GotOn);
    }

    /// <summary>The animal stays beside Juan. The boat goes on.</summary>
    internal void GetOff(bool tell = true)
    {
        if (Rides.Current is not { } ride)
            return;
        Rides.GetOff();
        if (ride is Boat)
        {
            // Juan goes ashore with his back to the water.
            Vec2 land = World.OutsideHouses(World.OnLand(Player.Position, 2), 0.5);
            Player.StepTo(land, Player.Position.HeadingTo(land));
            Dogs.GetOff(Player.Position, Player.Heading);
        }

        Place? village = World.VillageAt(Player.Position);
        if (village is not null)
            _events.AddRange(Dogs.Rest(Player.Position));
        if (ride is Mount mount)
        {
            mount.Position = World.OnLand(World.OutsideHouses(Player.Position + Vec2.FromHeading(Player.Heading + Math.PI / 2) * 1.8, 0.8));
            // In its own village it goes back to where it stood.
            if (village is not null && IndexOf(village) == mount.Village)
            {
                Rides.RunOff(mount, mount.Heading, mount.Village, 0.01);
                return;
            }
        }

        if (tell)
            Tell(ride.Kind, RideDeed.GotOff);
    }

    private void TellOfBoat(RideDeed deed)
    {
        var boat = (Boat)Rides.Current!;
        if (deed == RideDeed.Arrived)
        {
            Player.StepTo(boat.Position);
            GetOff(false);
        }

        Tell(RideKind.Boat, deed, World.Places[boat.Stretch + 1].Name, (int)Math.Ceiling(boat.StuckFor), boat.Stretch + 2 >= World.Places.Count - 1);
    }

    /// <summary>When he is near, a mule takes no step, whatever its rider wants.</summary>
    private void HoldMule()
    {
        if (Rides.Current is not Mule)
            return;
        bool stands = IsHeNear(_isMuleStanding ? Balance.MuleWalksOnDistance : Balance.MuleStandsDistance);
        if (stands != _isMuleStanding)
            Tell(RideKind.Mule, stands ? RideDeed.WontMove : RideDeed.MovesAgain);
        _isMuleStanding = stands;
    }

    /// <summary>A horse warns first. When he is much too near, it runs to the next village, with or without its rider.</summary>
    private void FrightenHorses()
    {
        if (Silbon.State == SilbonStateKind.DrivenOff)
            return;
        foreach (Horse horse in Rides.All.OfType<Horse>().Where(h => h.IsRidden || h.IsWaiting).ToArray())
        {
            double away = horse.Position.DistanceTo(Silbon.Position);
            if (horse.IsRidden && away <= Balance.HorseShiesDistance && !_isHorseAfraid)
                Tell(RideKind.Horse, RideDeed.Afraid);
            if (horse.IsRidden)
                _isHorseAfraid = away <= Balance.HorseShiesDistance + (_isHorseAfraid ? 20 : 0);
            if (away > Balance.HorseThrowsDistance)
                continue;
            bool isThrown = horse.IsRidden;
            if (isThrown)
                GetOff(false);
            int next = World.NearestWay(horse.Position).Stretch.Index + 1;
            Rides.RunOff(horse, Silbon.Position.HeadingTo(horse.Position), next, Balance.HorseRunsSeconds);
            Tell(RideKind.Horse, isThrown ? RideDeed.Threw : RideDeed.RanOff, World.Places[next] is { IsHome: false } place ? place.Name : "");
        }
    }

    private void Tell(RideKind kind, RideDeed deed, string where = "", int seconds = 0, bool isLast = false) => _events.Add(new RideDid(kind, deed, where, seconds, isLast));

    private bool IsHeNear(double meters) =>
        _options.SilbonOn && Silbon.State != SilbonStateKind.DrivenOff && Silbon.Position.DistanceTo(Player.Position) <= meters;

    /// <summary>Finds what is within reach, and takes it if the player asks.</summary>
    private void LookAround(PlayerActions pressed)
    {
        double Away(Vec2 place) => place.DistanceTo(Player.Position);
        // Nobody picks things up at a gallop, or from a boat.
        bool passes = Fight is not null || Rides.Current is Boat || Rides.Current?.Speed > Balance.SlowEnough;
        Place? village = Fight is null && Rides.Current is not Boat ? World.VillageAt(Player.Position) : null;
        Find[] finds = passes ? [] : [.. Finds.Where(f => IsThere(f) && Away(f.Position) <= Balance.UseDistance).OrderBy(f => Away(f.Position))];
        // In a village, a dog that can't be won now doesn't stand between Juan and the shop.
        bool canFeed = Belongings.Arepas > 0 && Dogs.Friends.Count < Balance.DogsMost;
        Dog? dog = passes ? null : Dogs.All.Where(d => d.State == DogState.Lost && Away(d.Position) <= Balance.UseDistance).MinBy(d => Away(d.Position));
        // Who is too drunk for the saddle can still go in and sleep.
        _rideHere = passes || (village is not null && Drink.MayFall) ? null : Rides.WaitingNear(Player.Position);
        // What Juan has no room for, or nothing to feed with, never stands before what he can do: get on, get off, or take something else (ES-022).
        _findHere = finds.FirstOrDefault(HasRoomFor);
        _dogHere = canFeed ? dog : null;
        Find? noRoom = _findHere is null && village is null ? finds.FirstOrDefault() : null;
        Dog? noFood = _dogHere is null && village is null ? dog : null;
        if (pressed.HasFlag(PlayerActions.Use))
        {
            if (_dogHere is not null)
                Feed(_dogHere);
            else if (_findHere is not null)
                Take(_findHere);
            else if (_rideHere is not null && Drink.MayFall)
                _events.Add(new Refused("YOU CAN'T GET UP INTO THE SADDLE. YOU ARE TOO DRUNK"));
            else if (_rideHere is not null)
                GetOn(_rideHere);
            else if (village is { IsHome: false })
                StopAt(IndexOf(village));
            else if (passes && Fight is null && Rides.Current is not Boat && IsSomethingHere(canFeed))
                _events.Add(new Refused("TOO FAST. SLOW DOWN FIRST"));
            else if (Rides.Current is null && noFood is not null)
                Feed(noFood);
            else if (Rides.Current is null && noRoom is not null)
                Take(noRoom);
            else if (Fight is null)
                GetOff();
            (_dogHere, _findHere) = (_dogHere is { State: DogState.Lost } ? _dogHere : null, _findHere is { IsTaken: false } ? _findHere : null);
            _rideHere = village is not null && Drink.MayFall ? null : Rides.WaitingNear(Player.Position);
        }

        string? why = noFood is not null ? Belongings.Arepas == 0 ? "NO AREPA FOR THE DOG HERE" : "THREE DOGS ALREADY FOLLOW YOU"
            : noRoom is not null ? $"NO ROOM FOR THE CHILI: YOU HAVE {Belongings.Chili} OF {Balance.ChiliMost}" : null;
        Prompt = _dogHere is not null ? $"E   GIVE THE DOG AN AREPA (YOU HAVE {Belongings.Arepas})"
            : _findHere is not null ? _findHere.Kind switch
            {
                _ when _findHere.IsInHut => "E   LOOK INSIDE THE HUT",
                FindKind.Treasure => _findHere.Treasure!.Prompt,
                FindKind.Chili => $"E   PICK THE CHILI (YOU HAVE {Belongings.Chili} OF {Balance.ChiliMost})",
                FindKind.Coins => $"E   PICK UP THE {_findHere.Count} COINS",
                _ => "E   TAKE THE GARROCHA (CATTLE POLE)",
            }
            : _rideHere is not null ? $"E   GET ON THE {_rideHere.Kind.ToString().ToUpperInvariant()}{(why is null ? "" : $"          {why}")}"
            : why is not null ? why + (Rides.Current is null ? "" : "          E   GET OFF")
            : village is { IsHome: false } ? $"E   STOP IN {village.Name.ToUpperInvariant()}: MUSIC, FOOD AND RIDES"
            : Rides.Current is Boat boat ? boat.IsStuck ? $"STUCK: {Math.Ceiling(boat.StuckFor):0} SECONDS.   E   GO ASHORE HERE" : "E   GO ASHORE HERE" : null;
    }

    /// <summary>A bush gives nothing to a full bag. In a hut there is always something else as well.</summary>
    private bool HasRoomFor(Find find) => find.Kind != FindKind.Chili || find.IsInHut || Belongings.Chili < Balance.ChiliMost;

    /// <summary>The rider passes something to pick up, or a lost dog, that would be worth slowing down for.</summary>
    private bool IsSomethingHere(bool canFeed) =>
        Finds.Any(f => IsThere(f) && HasRoomFor(f) && f.Position.DistanceTo(Player.Position) <= Balance.UseDistance)
        || canFeed && Dogs.All.Any(d => d.State == DogState.Lost && d.Position.DistanceTo(Player.Position) <= Balance.UseDistance);

    private void Feed(Dog dog)
    {
        if (Belongings.Arepas == 0)
        {
            _events.Add(new Refused("YOU HAVE NO AREPA TO GIVE"));
            return;
        }

        GameEvent answer = Dogs.Befriend(dog);
        if (answer is DogDid)
            Belongings.SpendArepa();
        _events.Add(answer);
    }

    private void Take(Find find)
    {
        if (find.IsInHut)
        {
            (FindKind kind, int count) = find.Instead is { } other && Belongings.Chili >= Balance.ChiliMost ? other : (find.Kind, find.Count);
            string what = kind switch
            {
                FindKind.Chili => $"{Belongings.AddChili(count)} CHILI",
                FindKind.Arepas => $"{count} AREPAS (corn cakes)",
                _ => $"{count} REALES",
            };
            if (kind == FindKind.Arepas)
                Belongings.AddArepas(count);
            else if (kind == FindKind.Coins)
                Belongings.AddMoney(count);
            _events.Add(new Told($"INSIDE THE HUT: {what}. Somebody left them here."));
        }
        else if (find.Kind == FindKind.Treasure)
        {
            TakeTreasure(find);
        }
        else if (find.Kind == FindKind.Garrocha)
        {
            Belongings.TakeGarrocha();
            _events.Add(new Told($"A GARROCHA, the plainsman's cattle pole!\nIt reaches {Balance.GarrochaReach:0} meters and hits hard, but splinters after {Balance.GarrochaStrikes} blows."));
        }
        else if (find.Kind == FindKind.Coins)
        {
            Belongings.AddMoney(find.Count);
            _events.Add(new Told($"{find.Count} REALES! Spend them in a village."));
        }
        else if (Belongings.AddChili(find.Count) is var taken && taken > 0)
        {
            _events.Add(new Told($"{taken} CHILI! Throw it at him with 3, when he is near."));
        }
        else
        {
            _events.Add(new Refused($"YOU CAN'T CARRY MORE THAN {Balance.ChiliMost} CHILI"));
            return;
        }

        find.IsTaken = true;
    }

    /// <summary>On the dark trail he begins nearer.</summary>
    private void StartTrail(Terrain on)
    {
        if (on != Terrain.Trail || !_trailsStarted.Add(World.NearestWay(Player.Position).Stretch.Index))
            return;
        double distance = Balance.StartDistanceTrail;
        if (Silbon.State == SilbonStateKind.DrivenOff || Silbon.Position.DistanceTo(Player.Position) < Balance.MoveHimOnlyBeyond)
            return;
        double aside = _random.Range(-0.6, 0.6);
        // On the side where there is land.
        foreach (double turn in new[] { aside, -aside })
        {
            Vec2 place = Player.Position + Vec2.FromHeading(Player.Heading + turn) * (distance + 0.01);
            if (!Silbon.IsAllowed(place))
                continue;
            Silbon.PlaceAt(place, Player.Position);
            return;
        }
    }

    private void StepEncounter(double dt)
    {
        // Looking for a beginning four times a second is enough.
        _sinceLooked += dt;
        if (_isHomeBegun || (_encounter is null && (_sinceLooked < 0.25 || Rides.Current is Boat)))
            return;
        _sinceLooked = 0;
        if (_encounter is null)
            _stretch = World.NearestWay(Player.Position).Stretch;
        Stretch stretch = _stretch;
        var scene = new EncounterScene(World, stretch, Player, Silbon, Balance, _random, _sinceVillage) { IsWhistling = _note < NotesInTune };
        if (_encounter is not null)
        {
            bool goesOn = _encounter.Step(scene, dt);
            foreach (GameEvent e in _encounter.TakeEvents())
            {
                _events.Add(e);
                if (e is AnimalCalls call)
                    _animals.Hear(call);
            }

            if (!goesOn)
                _encounter = null;
            return;
        }

        if (_encountersMet.Contains(stretch.Index))
            return;

        // The long straight is on the main road only. On the trail he stands in the way instead.
        Encounter next = stretch.Encounter == EncounterKind.LostDog ? new LostDogCrying(Dogs) : Encounter.For(stretch.Encounter, scene.PlayerWay().IsMain);
        if (!next.TryStart(scene))
            return;
        _encounter = next;
        _encountersMet.Add(stretch.Index);
        _events.Add(new EncounterStarted(next.Kind));
    }

    /// <summary>Only while nothing else happens, and Juan has his eyes free for it.</summary>
    private void StepGlimpses(double dt)
    {
        bool mayBegin = _encounter is null && !_isHomeBegun && Fight is null && Rain <= 0 && Musicians is null && Rides.Current is not Boat && !Player.IsHidden && !Player.IsDown
            && _sinceVillage >= Balance.VillageGraceSeconds && World.HomeSeat.DistanceTo(Player.Position) > Balance.HomeNear + Balance.DartFarthest
            && Silbon.State is SilbonStateKind.Stalking or SilbonStateKind.Wandering;
        if (!Glimpses.Pass(mayBegin, dt))
            return;
        var scene = new EncounterScene(World, World.NearestWay(Player.Position).Stretch, Player, Silbon, Balance, _random, _sinceVillage)
        {
            Drunk = Drink.Share, Pace = Rides.Current is Mount mount ? mount.Speed : Player.IsMoving ? Balance.UsualPace : 0,
        };
        if (Glimpses.Look(scene, ViewDistance) is { } seen)
            _events.Add(seen);
    }

    private void Listen()
    {
        if (!_options.SilbonOn)
            return;
        (WhistleReading before, bool awayBefore) = (Whistle, _movingAway);
        // Driven off, he is too frightened to whistle.
        Whistle = Silbon.State == SilbonStateKind.DrivenOff ? default : WhistleModel.Read(Silbon.Position, Player.Position, Player.Heading, Balance);
        if (Whistle.Level is not (WhistleLevel.None or WhistleLevel.Silent))
            _lastHeardHeading = Player.Heading + Whistle.Bearing;
        // It stays where it was when the player turns.
        Direction lastBefore = _lastHeard;
        _lastHeard = WhistleModel.DirectionOf(Vec2.WrapAngle(_lastHeardHeading - Player.Heading));
        double distance = Silbon.Position.DistanceTo(Player.Position);
        _sinceCompared += StepSeconds;
        if (_sinceCompared >= 1)
        {
            if (Math.Abs(distance - _distanceBefore) > 1)
                _movingAway = distance > _distanceBefore;
            (_distanceBefore, _sinceCompared) = (distance, 0);
        }

        _cameNearer |= Whistle.Level > before.Level;
        (bool, bool, int, bool) momentBefore = _lastMoment;
        _lastMoment = (Player.IsHidden, IsHunted && distance <= Balance.ReachingDistance, Fight is null && Silbon.IsBitten ? Dogs.Friends.Count(d => d.IsBiting) : 0,
            Fight is null && Silbon.IsBlinded && Silbon.State != SilbonStateKind.DrivenOff);
        if (HomeCount is not null && Silbon.State != SilbonStateKind.DrivenOff)
        {
            // He counts here, and doesn't whistle.
            (DefenseKind InHand, bool HasChili) have = (Belongings.InHand, Belongings.Chili > 0);
            if (Caption.Main == "" || _hadAtTheDoor != (have, Whistle.Direction, Silbon.IsSitting, _lastMoment))
                Caption = Captions.AtTheDoor(Whistle.Direction, Silbon.IsSitting, _lastMoment.Hidden, _lastMoment.Biting, _lastMoment.Blinded, Belongings, Balance);
            _hadAtTheDoor = (have, Whistle.Direction, Silbon.IsSitting, _lastMoment);
        }
        else if (Whistle.Level != before.Level || Whistle.Direction != before.Direction || _movingAway != awayBefore || _lastHeard != lastBefore
            || _lastMoment != momentBefore)
            Caption = Captions.Whistle(Whistle, _lastHeard, _movingAway, _options.Difficulty, _lastMoment.Hidden, _lastMoment.Reaching, _lastMoment.Biting, _lastMoment.Blinded);
        if (Whistle.Level != before.Level)
            _events.Add(new WhistleChanged(Whistle.Level, Caption));
    }

    /// <summary>
    /// Seven notes and a rest. The nearer he is, the shorter both are. When he has come a step nearer, the next tune doesn't wait.
    /// </summary>
    private void Sing(double dt)
    {
        _sinceTune += dt;
        // While he counts at the door he has no mouth to whistle with.
        if (Whistle.Loudness <= 0 || HomeCount is { IsCounting: true })
        {
            // The next time he can be heard, the tune starts from its first note.
            _note = NotesInTune;
            return;
        }

        double distance = Silbon.Position.DistanceTo(Player.Position);
        _rest += dt / WhistleModel.SecondsBetween(distance);
        if (_note >= NotesInTune && (_rest >= 1 || (_cameNearer && _sinceTune >= LeastBetweenTunes)))
            (_note, _toNextNote, _rest, _sinceTune, _cameNearer) = (0, 0, 0, 0, false);
        if (_note >= NotesInTune)
            return;
        _toNextNote -= dt;
        if (_toNextNote > 0)
            return;
        double seconds = WhistleModel.SecondsPerNote(distance);
        _events.Add(new WhistleNote(_note++, Whistle.Level, Whistle.Loudness, Whistle.Bearing, seconds));
        _toNextNote += seconds;
    }

    /// <summary>They call between his tunes, never over them.</summary>
    private void HearAnimals(double dt) => _events.AddRange(_animals.Step(dt, new AnimalMoment(Clock.Minutes, Player.Position, Player.Heading,
        !_options.SilbonOn || Silbon.State == SilbonStateKind.DrivenOff ? null : Silbon.Position.DistanceTo(Player.Position))
    {
        IsWhistling = _note < NotesInTune, IsOpenGround = IsOpenGround, IsRaining = Rain > 0, IsWet = IsWet,
    }));

    /// <summary>A village's clearing is near, or Juan is on the long straight.</summary>
    private bool IsOpenGround()
    {
        if (World.Places.Any(p => p.Position.DistanceTo(Player.Position) <= Balance.OpenGroundNear))
            return true;
        (Stretch stretch, bool isMain, _, double along) = World.NearestWay(Player.Position);
        return isMain && stretch.Straight is { } straight && along >= straight.From && along <= straight.To;
    }

    private void End(GameStatus status)
    {
        // Once is enough: driven off at the door in the very step that dawn comes, he is still driven off.
        if (Status != GameStatus.Playing)
            return;
        SettleTreasures();
        Status = status;
        Village = null;
        if (status != GameStatus.Home)
            Score.Fail();
        _route.Add(Player.Position);
        _events.Add(new Ended(status));
    }
}

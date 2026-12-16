namespace ElSilbon.Core;

/// <param name="SeedText">Any text. The same text always makes the same map.</param>
/// <param name="StartMinute">Night minutes after 7:00 PM. Stage 1's short map starts at 1:00 AM.</param>
public sealed record GameOptions(
    string SeedText, Difficulty Difficulty, int Stretches = 2, int StartMinute = 360, bool SilbonOn = true);

/// <summary>One night. It moves in steps of a sixtieth of a second and tells what happened in events.</summary>
public sealed class Game
{
    public const double StepSeconds = 1 / 60.0;
    private const double MostSecondsAtOnce = 0.1;
    private const double RouteEvery = 5;
    private const double LeastBetweenTunes = 7;
    private const int NotesInTune = 7;

    private readonly GameOptions _options;
    private readonly SeededRandom _random;
    private readonly List<GameEvent> _events = [];
    private readonly List<Vec2> _route = [];
    private readonly HashSet<int> _encountersMet = [];
    private Encounter? _encounter;
    private int _village;
    private readonly HashSet<int> _trailsStarted = [];
    private Stretch _stretch;
    private double _owed, _mouse, _played, _sinceVillage, _sinceStep;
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
    private double _distanceBefore, _sinceCompared, _sinceLooked;
    private bool _movingAway;
    private bool _isDrivenOff;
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
        double side = (_random.NextDouble() < 0.5 ? -1 : 1) * _random.Range(1.2, 1.8);
        Vec2 start = Player.Position + Vec2.FromHeading(Player.Heading + side) * Balance.StartDistanceRoad;
        Silbon = new Silbon(start, World, Balance, _random.Fork("him"));
        _distanceBefore = Balance.StartDistanceRoad;
        Belongings = new Belongings(Balance);
        _defending = new Defending(Belongings, Balance);
        _hands = _random.Fork("hands");
        _tricks = new Tricks(Balance, _hands);
        (Finds, IReadOnlyList<Dog> dogs) = FindGenerator.Create(World, Balance);
        Dogs = new DogPack(dogs, Balance, _random.Fork("dogs"), World);
        _events.Add(new Told($"A friend gave you a whip,\nand {Belongings.Arepas} arepas (corn cakes) to make friends with dogs."));
        _route.Add(Player.Position);
        Listen();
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
        if (Paused || Status != GameStatus.Playing)
            return;
        _owed = Math.Min(_owed + realSeconds, MostSecondsAtOnce);
        _mouse += input.MouseTurn;
        _pressed |= input.Pressed;
        while (_owed >= StepSeconds - 1e-9 && Status == GameStatus.Playing)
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
        Clock.Advance(dt);
        if (Fight is null)
            MovePlayer(input, dt);
        else
            Player.BeHeld(Player.Position.HeadingTo(Silbon.Position), Balance, dt);
        Terrain on = World.TerrainAt(Player.Position);
        Notice(on);
        Place? village = on == Terrain.Village ? World.VillageAt(Player.Position) : null;
        _sinceVillage = village is null ? _sinceVillage + dt : 0;
        if (village is not null)
            Visit(village);
        if (Status != GameStatus.Playing)
            return;

        if (_options.SilbonOn)
        {
            StartTrail(on);
            StepEncounter(dt);
            Silbon.Step(
                new SilbonSenses(Player.Position, Player.Heading, on == Terrain.Jungle,
                    Player.IsHidden, village is not null, _sinceVillage, ViewDistance), dt);
        }

        Defend(input.Pressed, dt);
        TellOfDogs(Dogs.Step(Player.Position, Player.Heading, _options.SilbonOn ? Silbon : null, Fight, dt));
        LookAround(input.Pressed);
        Listen();
        Sing(dt);
        if (Fight is { IsLost: true })
            End(GameStatus.Captured);
        else if (Clock.IsDawn)
            End(GameStatus.Dawn);
    }

    private void MovePlayer(PlayerInput input, double dt)
    {
        (bool wasHidden, bool wasAtEdge) = (Player.IsHidden, Player.IsAtEdge);
        Vec2 before = Player.Position;
        Player.Step(input, World, Jungle, Balance, dt);
        if (Player.IsHidden != wasHidden)
            _events.Add(new HiddenChanged(Player.IsHidden));
        if (Player.IsAtEdge && !wasAtEdge)
            _events.Add(new EdgeReached());
        _sinceStep += Player.Position.DistanceTo(before);
        if (_played >= _route.Count * RouteEvery)
            _route.Add(Player.Position);
    }

    private void Defend(PlayerActions pressed, double dt)
    {
        _defending.Step(dt);
        if (!_options.SilbonOn)
            return;
        bool wasGone = _isDrivenOff;
        _isDrivenOff = Silbon.State == SilbonStateKind.DrivenOff;
        if (_isDrivenOff && !wasGone)
        {
            _tricks.DrivenOff();
            // Now there is time to let them rest.
            _areDogsTired = true;
            _events.Add(new DrivenAway());
        }

        if (Fight is null && Silbon.HasCaught)
        {
            Fight = new Fight(Balance, _hands, _tricks);
            _events.Add(new Grabbed());
        }
        else if (Fight is not null && !Silbon.HasCaught)
        {
            Fight = null;
        }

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
        IReadOnlyList<GameEvent> did = _defending.Press(pressed, Silbon, Fight, distance);
        // Chili may come out of the dark (D25), but a whip leads back to the hand that holds it.
        bool seen = Player.IsHidden && did.Any(e => e is Struck { Kind: DefenseKind.Whip, IsFight: false });
        _events.AddRange(did);
        if (!seen)
            return;
        Player.GiveAway();
        _events.Add(new HiddenChanged(false));
        _events.Add(new Told("HE HAS SEEN YOUR WHIP. HE KNOWS WHERE YOU ARE!"));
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

    private void Notice(Terrain on)
    {
        ViewDistance = on switch
        {
            Terrain.Trail => Balance.ViewTrail,
            Terrain.Jungle when !World.NearestWay(Player.Position).IsMain => Balance.ViewTrail,
            _ => Balance.ViewRoad,
        };
        if (_sinceStep > (Player.IsRunning ? Balance.RunningStride : Balance.WalkingStride))
        {
            _sinceStep = 0;
            _events.Add(new Footstep(on));
        }
    }

    private void Visit(Place village)
    {
        // The player may have gone round a village, so any later one counts.
        int index = World.Places.TakeWhile(p => p != village).Count();
        if (index <= _village)
            return;
        _village = index;
        if (village.IsHome)
            End(GameStatus.Home);
        else
            Welcome(village);
    }

    private void Welcome(Place village)
    {
        // Until there are shops, the people give some.
        Belongings.AddArepas(Balance.VillageArepas);
        _events.AddRange(Dogs.Rest(Player.Position));
        _events.Add(new VillageReached(village, Balance.VillageArepas));
    }

    /// <summary>Finds what is within reach, and takes it if the player asks.</summary>
    private void LookAround(PlayerActions pressed)
    {
        double Away(Vec2 place) => place.DistanceTo(Player.Position);
        _findHere = Fight is not null ? null : Finds.Where(f => !f.IsTaken && Away(f.Position) <= Balance.UseDistance).MinBy(f => Away(f.Position));
        _dogHere = Fight is not null ? null : Dogs.All.Where(d => d.State == DogState.Lost && Away(d.Position) <= Balance.UseDistance).MinBy(d => Away(d.Position));
        if (pressed.HasFlag(PlayerActions.Use))
        {
            if (_dogHere is not null)
                Feed(_dogHere);
            else if (_findHere is not null)
                Take(_findHere);
            (_dogHere, _findHere) = (_dogHere is { State: DogState.Lost } ? _dogHere : null, _findHere is { IsTaken: false } ? _findHere : null);
        }

        Prompt = _dogHere is not null ? $"E   GIVE THE DOG AN AREPA (YOU HAVE {Belongings.Arepas})"
            : _findHere is null ? null
            : _findHere.Kind == FindKind.Chili ? $"E   PICK THE CHILI (YOU HAVE {Belongings.Chili} OF {Balance.ChiliMost})" : "E   TAKE THE CAT-O'-NINE-TAILS";
    }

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
        if (find.Kind == FindKind.CatONineTails)
        {
            Belongings.TakeCatONineTails();
            _events.Add(new Told($"A CAT-O'-NINE-TAILS! It hits hard, but only {Balance.CatStrikes} times."));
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
        Vec2 place = Player.Position + Vec2.FromHeading(Player.Heading + _random.Range(-0.6, 0.6)) * distance;
        Silbon.PlaceAt(place + (place - Player.Position).Normalized() * 0.01, Player.Position);
    }

    private void StepEncounter(double dt)
    {
        // Looking for a beginning four times a second is enough.
        _sinceLooked += dt;
        if (_encounter is null && _sinceLooked < 0.25)
            return;
        _sinceLooked = 0;
        if (_encounter is null)
            _stretch = World.NearestWay(Player.Position).Stretch;
        Stretch stretch = _stretch;
        var scene = new EncounterScene(World, stretch, Player, Silbon, Balance, _random, _sinceVillage);
        if (_encounter is not null)
        {
            if (!_encounter.Step(scene, dt))
                _encounter = null;
            return;
        }

        if (_encountersMet.Contains(stretch.Index))
            return;

        // The long straight is on the main road only. On the trail he stands in the way instead.
        Encounter next = stretch.Encounter == EncounterKind.LongStraight && scene.PlayerWay().IsMain
            ? new LongStraight() : new StandingInRoad();
        if (!next.TryStart(scene))
            return;
        _encounter = next;
        _encountersMet.Add(stretch.Index);
        _events.Add(new EncounterStarted(next.Kind));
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
        if (Whistle.Level != before.Level || Whistle.Direction != before.Direction || _movingAway != awayBefore || _lastHeard != lastBefore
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
        if (Whistle.Loudness <= 0)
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

    private void End(GameStatus status)
    {
        Status = status;
        _route.Add(Player.Position);
        _events.Add(new Ended(status));
    }
}

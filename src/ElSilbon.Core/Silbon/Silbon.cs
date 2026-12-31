namespace ElSilbon.Core;

/// <summary>El Silbón, the Whistler. His behavior is in his states; what they share is here.</summary>
public sealed class Silbon
{
    public const double CourageMost = 100;
    private double _calm;
    private bool _bitten;
    private SilbonState _state = new Stalking();
    private double _noHuntFor;
    private double _fasterFor;
    private double _blindFor;
    private Vec2 _pushedFrom;
    private double _pushSpeed;
    private double _pushedFor;

    public Silbon(Vec2 position, World world, GameBalance balance, SeededRandom random)
    {
        (Position, World, Balance, Random) = (position, world, balance, random);
    }

    public Vec2 Position { get; private set; }

    public SilbonStateKind State => _state.Kind;

    /// <summary>How fast he moved in the last step.</summary>
    public double Speed { get; private set; }

    /// <summary>He has taken hold of the player.</summary>
    public bool HasCaught => State == SilbonStateKind.Holding;

    /// <summary>From 100 to 0. At 0 he is driven off.</summary>
    public double Courage { get; private set; } = CourageMost;

    /// <summary>The most courage he has. At Juan's door he has more.</summary>
    public double CourageCap { get; private set; } = CourageMost;

    /// <summary>He sits at a door, at a hut or at Juan's own.</summary>
    public bool IsSitting => State == SilbonStateKind.Counting || (_state is AtTheDoor door && Position.DistanceTo(door.Seat) <= 0.01);

    internal World World { get; }

    internal GameBalance Balance { get; }

    internal SeededRandom Random { get; }

    public void Step(SilbonSenses senses, double dt)
    {
        Speed = 0;
        _noHuntFor -= dt;
        _fasterFor -= dt;
        Recover(dt);
        bool blind = IsBlinded;
        SeeAgain(dt);
        if (Courage <= 0 && State != SilbonStateKind.DrivenOff)
            (_state, _pushedFor) = (new DrivenOff(), 0);
        if (IsFallingBack && State != SilbonStateKind.DrivenOff)
        {
            Go(_pushedFrom, -_pushSpeed, dt);
            _pushedFor -= dt;
            _bitten = false;
            // Whatever speed he had gathered in a hunt is gone, and his count is over.
            if (State is SilbonStateKind.Hunting or SilbonStateKind.Counting)
                _state = new Hunting(0);
            return;
        }

        bool stays = (_bitten || blind) && State is not (SilbonStateKind.Holding or SilbonStateKind.DrivenOff);
        _bitten = false;
        // With a dog at his legs, or chili in his eyes, he goes nowhere.
        if (stays)
            return;
        _state = _state.Step(this, senses, dt);
        if (!senses.InVillage && !senses.OnWater && !senses.Escorted && State == SilbonStateKind.Hunting && DistanceTo(senses) <= Balance.GrabDistance)
            _state = new Holding();
    }

    /// <summary>A dog holds on to him, and he can't go anywhere.</summary>
    public bool IsBitten => _bitten;

    /// <summary>Something hurts him, or frightens him.</summary>
    public void Frighten(double by) => (Courage, _calm) = (Math.Max(0, Courage - by), 0);

    /// <summary>Something went well for him.</summary>
    public void TakeHeart(double by) => Courage = Math.Min(CourageCap, Courage + by);

    /// <summary>Something pushes him away from this place. It does nothing while he holds Juan, flees, or guards Juan's door.</summary>
    /// <returns>Whether he gives way.</returns>
    public bool FallBack(Vec2 from, double meters, double seconds)
    {
        if (State is SilbonStateKind.Holding or SilbonStateKind.DrivenOff or SilbonStateKind.AtTheDoor || Courage <= 0)
            return false;
        (_pushedFrom, _pushSpeed, _pushedFor) = (from, meters / seconds, seconds);
        return true;
    }

    /// <summary>He is still falling back from a push.</summary>
    public bool IsFallingBack => _pushedFor > 1e-9;

    /// <summary>A dog holds on to him during this step.</summary>
    internal void BeBitten() => _bitten = true;

    /// <summary>He has chili in his eyes.</summary>
    public bool IsBlinded => _blindFor > 1e-9;

    public void BlindFor(double seconds) => _blindFor = Math.Max(_blindFor, seconds);

    /// <summary>His eyes get better with time.</summary>
    public void SeeAgain(double dt) => _blindFor = Math.Max(0, _blindFor - dt);

    /// <summary>When nothing has hurt him for a moment, his courage comes back.</summary>
    public void Recover(double dt)
    {
        _calm += dt;
        if (_calm > Balance.CalmAfterSeconds)
            Courage = Math.Min(CourageCap, Courage + Balance.CourageBackPerSecond * dt);
    }

    /// <summary>Moves him out of the player's sight to another place out of sight.</summary>
    /// <param name="nearest">How near Juan he may be put. Under the trees, where little can be seen, nearer than on the road.</param>
    public void PlaceAt(Vec2 place, Vec2 player, double? nearest = null)
    {
        if (place.DistanceTo(player) < (nearest ?? Balance.AppearNearest) - 1e-9 || Position.DistanceTo(player) < Balance.MoveHimOnlyBeyond)
            throw new InvalidOperationException("He may only be moved where the player can't see it.");
        Position = place;
    }

    /// <summary>He goes to the plants beside the road, far ahead, and runs across it. From where nobody can see him he is there at once.</summary>
    internal void Dart(Vec2 start, Vec2 end, int turn, Vec2 player)
    {
        bool isUnseen = Position.DistanceTo(player) >= Balance.MoveHimOnlyBeyond;
        if (isUnseen)
            PlaceAt(start, player, Balance.DartNearest - 1);
        _state = new Darting(start, end, turn, isUnseen);
    }

    /// <summary>He runs across the road, far ahead.</summary>
    public bool IsCrossing => _state is Darting { IsCrossing: true };

    /// <summary>Makes him stand where he is, until the player comes near or the time is up.</summary>
    public void StandStill(double seconds) => _state = new Standing(seconds);

    /// <summary>He hurries ahead to Juan's door, whatever he was doing, and waits there with all his courage.</summary>
    internal void GoToDoor(Vec2 seat, double courage)
    {
        (CourageCap, Courage, _blindFor, _state) = (courage, courage, 0, new AtTheDoor(seat));
        _pushedFor = 0;
    }

    /// <summary>He lets go and flees, as if he had been driven off.</summary>
    internal void FleeNow()
    {
        Courage = 0;
        _state = new DrivenOff();
    }

    /// <summary>For how long he has been gone, if he was driven off.</summary>
    internal double? GoneFor => (_state as DrivenOff)?.Gone;

    internal void Restore(NightSave save) =>
        (Position, Courage, _calm, _state) = (save.Him, save.Courage, Balance.CalmAfterSeconds, save.GoneFor is { } gone ? new DrivenOff(gone) : new Stalking());

    /// <summary>A lost dog cries, and he comes nearer than usual while it does.</summary>
    public bool IsDrawn { get; internal set; }

    /// <summary>How far he keeps away while he may not hunt.</summary>
    internal double KeepsAway => Balance.KeepsAway * (IsDrawn ? Balance.LostDogDrawsHim : 1);

    /// <summary>The bone he is counting, at a hut. 0 when he isn't.</summary>
    public int BonesCounted => _state is Counting counting ? counting.Bones : 0;

    /// <summary>Sits him down at a hut's door to count his bones. He must be out of sight.</summary>
    internal void CountAt(Vec2 seat, Vec2 player, double nearest)
    {
        PlaceAt(seat, player, nearest);
        _state = new Counting(this);
    }

    /// <summary>Makes him wait beyond a caño until Juan has crossed, or the time is up.</summary>
    internal void WaitAcross(double seconds, Creek creek) => _state = new WaitingAcross(seconds, creek);

    /// <summary>Lets him go on as usual after standing.</summary>
    public void StopStanding()
    {
        if (State == SilbonStateKind.Standing)
            _state = new Stalking();
    }

    /// <summary>Makes him gain on the player for a while, until he hunts.</summary>
    public void StalkFasterFor(double seconds) => _fasterFor = seconds;

    internal double StalkSpeed => _fasterFor > 0 ? Balance.StraightStalkSpeed : Balance.StalkSpeed;

    internal double DistanceTo(SilbonSenses senses) => Position.DistanceTo(senses.Player);

    /// <summary>How near the player must be for a hunt to start.</summary>
    public double HuntDistance(SilbonSenses senses) =>
        Math.Min(Balance.HuntDistanceMost, Balance.HuntDistance * (1 + senses.Drunk)) * (senses.InJungle ? Balance.JungleHuntFactor : 1);

    /// <summary>Whether the rules allow a hunt now, at any distance.</summary>
    internal bool MayHunt(SilbonSenses senses) =>
        !senses.InVillage && !senses.OnWater && !senses.Escorted && senses.SecondsSinceVillage >= Balance.VillageGraceSeconds && _noHuntFor <= 0;

    /// <summary>A hidden player is never found, however near he is.</summary>
    internal bool StartsHunt(SilbonSenses senses) => !senses.Hidden && MayHunt(senses) && DistanceTo(senses) <= HuntDistance(senses);

    internal void NoHuntFor(double seconds) => _noHuntFor = seconds;

    internal void Appear(Vec2 place) => Position = place;

    /// <summary>Goes toward a place, or away from it with a negative speed, but never in among a village's lamps.</summary>
    internal void Go(Vec2 place, double speed, double dt)
    {
        Vec2 way = place - Position;
        double step = speed > 0 ? Math.Min(speed * dt, way.Length) : speed * dt;
        Vec2 to = Along(place, way.Normalized() * step, speed > 0);
        (Position, Speed) = (to, to.DistanceTo(Position) / dt);
    }

    /// <summary>One step. Where the river or the lamps stop him, he goes along them, whichever way leads nearer to this place, or farther from it.</summary>
    private Vec2 Along(Vec2 place, Vec2 step, bool nearer)
    {
        Vec2 to = Allowed(Position + step);
        if (to.DistanceTo(Position) >= step.Length * 0.5)
            return to;
        var aside = new Vec2(-step.Y, step.X);
        return new[] { to, Allowed(Position + aside), Allowed(Position - aside) }.MinBy(p => p.DistanceTo(place) * (nearer ? 1 : -1));
    }

    /// <summary>He goes neither among the lamps of a village nor into the river.</summary>
    internal Vec2 Allowed(Vec2 p) => World.OnLand(OutsideVillages(World.OnLand(p)));

    // Which way round a village he has begun to go, and for how long he still keeps to it.
    private int _round;
    private double _roundFor;

    /// <summary>A place this far from the player that he can stand on: straight away if there is land, or else as nearly so as possible.</summary>
    internal Vec2 FarFrom(Vec2 player, double meters)
    {
        double away = Position == player ? 0 : player.HeadingTo(Position);
        for (int i = 0; i < 24; i++)
        {
            Vec2 place = player + Vec2.FromHeading(away + (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * Math.PI / 12) * meters;
            if (IsAllowed(place))
                return place;
        }

        return Position;
    }

    /// <summary>Straight to a place, through trees, but round the villages and along the river.</summary>
    internal void RushTo(Vec2 goal, double speed, double dt)
    {
        _roundFor -= dt;
        Vec2 way = (goal - Position).Normalized(), to = Position + way * Math.Min(speed * dt, Position.DistanceTo(goal));
        Speed = speed;
        double limit = Balance.LampReach + Balance.VillageLimit;
        if (World.Places.FirstOrDefault(p => !p.IsHome && p.Position.DistanceTo(to) < limit) is { } village)
        {
            Vec2 middle = village.Position;
            double at = middle.HeadingTo(Position);
            Vec2 Round(int side) => middle + Vec2.FromHeading(at + side * speed * dt / limit) * limit;
            // The shorter way round to where he is going, if the river doesn't stop him there.
            if (_roundFor <= 0)
                _round = Vec2.WrapAngle(middle.HeadingTo(goal) - at) < 0 ? -1 : 1;
            if (World.OnLand(Round(_round)) != Round(_round))
                _round = -_round;
            _roundFor = 1;
            to = Round(_round);
        }

        if (World.OnLand(to) != to)
        {
            double along = World.RiverHeading(Position);
            to = World.OnLand(Position + Vec2.FromHeading(along) * (Math.Sign(Vec2.FromHeading(along).Dot(way)) * speed * dt));
        }

        Position = to;
    }

    internal bool IsAllowed(Vec2 p) => Allowed(p) == p;

    private Vec2 OutsideVillages(Vec2 p)
    {
        double limit = Balance.LampReach + Balance.VillageLimit;
        // Juan's home is no shelter: the night ends at its door.
        foreach (Place place in World.Places.Where(p => !p.IsHome))
            if (place.Position.DistanceTo(p) < limit)
                return place.Position + (p - place.Position).Normalized() * limit;
        return p;
    }
}

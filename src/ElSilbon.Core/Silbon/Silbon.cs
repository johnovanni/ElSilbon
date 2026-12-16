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
            _state = new DrivenOff();
        bool stays = (_bitten || blind) && State is not (SilbonStateKind.Holding or SilbonStateKind.DrivenOff);
        _bitten = false;
        // With a dog at his legs, or chili in his eyes, he goes nowhere.
        if (stays)
            return;
        _state = _state.Step(this, senses, dt);
        if (!senses.InVillage && !senses.OnMovingBus && State == SilbonStateKind.Hunting && DistanceTo(senses) <= Balance.GrabDistance)
            _state = new Holding();
    }

    /// <summary>A dog holds on to him, and he can't go anywhere.</summary>
    public bool IsBitten => _bitten;

    /// <summary>Something hurts him, or frightens him.</summary>
    public void Frighten(double by) => (Courage, _calm) = (Math.Max(0, Courage - by), 0);

    /// <summary>Something went well for him.</summary>
    public void TakeHeart(double by) => Courage = Math.Min(CourageMost, Courage + by);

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
            Courage = Math.Min(CourageMost, Courage + Balance.CourageBackPerSecond * dt);
    }

    /// <summary>Moves him out of the player's sight to another place out of sight.</summary>
    public void PlaceAt(Vec2 place, Vec2 player)
    {
        if (place.DistanceTo(player) < Balance.AppearNearest || Position.DistanceTo(player) < Balance.MoveHimOnlyBeyond)
            throw new InvalidOperationException("He may only be moved where the player can't see it.");
        Position = place;
    }

    /// <summary>Makes him stand where he is, until the player comes near or the time is up.</summary>
    public void StandStill(double seconds) => _state = new Standing(seconds);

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
        Math.Min(Balance.HuntDistanceMost, Balance.HuntDistance * senses.Lure) * (senses.InJungle ? Balance.JungleHuntFactor : 1);

    /// <summary>Whether the rules allow a hunt now, at any distance.</summary>
    internal bool MayHunt(SilbonSenses senses) =>
        !senses.InVillage && !senses.OnMovingBus && senses.SecondsSinceVillage >= Balance.VillageGraceSeconds && _noHuntFor <= 0;

    /// <summary>A hidden player is never found, however near he is.</summary>
    internal bool StartsHunt(SilbonSenses senses) => !senses.Hidden && MayHunt(senses) && DistanceTo(senses) <= HuntDistance(senses);

    internal void NoHuntFor(double seconds) => _noHuntFor = seconds;

    internal void Appear(Vec2 place) => Position = place;

    /// <summary>Goes toward a place, or away from it with a negative speed, but never in among a village's lamps.</summary>
    internal void Go(Vec2 place, double speed, double dt)
    {
        Vec2 way = place - Position;
        double step = speed > 0 ? Math.Min(speed * dt, way.Length) : speed * dt;
        Position += way.Normalized() * step;
        Speed = Math.Abs(step) / dt;
        Position = OutsideVillages(Position);
    }

    /// <summary>Away from the player, through trees, but round the villages.</summary>
    internal void Flee(Vec2 player, double speed, double dt)
    {
        Vec2 away = Position == player ? new Vec2(0, 1) : (Position - player).Normalized();
        Vec2 to = Position + away * (speed * dt);
        Speed = speed;
        double limit = Balance.LampReach + Balance.VillageLimit;
        if (World.Places.FirstOrDefault(p => p.Position.DistanceTo(to) < limit) is { } village)
        {
            Vec2 middle = village.Position;
            double at = middle.HeadingTo(Position);
            // Whichever way round is the shorter to where he is going.
            double onward = Vec2.WrapAngle(Math.Atan2(away.X, away.Y) - at);
            to = middle + Vec2.FromHeading(at + (onward < 0 ? -1 : 1) * speed * dt / limit) * limit;
        }

        Position = to;
    }

    internal bool IsOutsideVillages(Vec2 p) => OutsideVillages(p) == p;

    private Vec2 OutsideVillages(Vec2 p)
    {
        double limit = Balance.LampReach + Balance.VillageLimit;
        foreach (Place place in World.Places)
            if (place.Position.DistanceTo(p) < limit)
                return place.Position + (p - place.Position).Normalized() * limit;
        return p;
    }
}

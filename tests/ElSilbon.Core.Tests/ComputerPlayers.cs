namespace ElSilbon.Core.Tests;

/// <summary>Plays a whole game, knowing only what the screen shows.</summary>
internal abstract class ComputerPlayer
{
    public const double Frame = 1 / 30.0;

    protected abstract PlayerInput Decide(Game game);

    public GameStatus Play(Game game, Action<Game>? watch = null, bool untilPaused = false)
    {
        for (int i = 0; i < 60 * 60 * 30 && game.Status == GameStatus.Playing && !(untilPaused && game.Paused); i++)
        {
            game.Advance(Frame, Decide(game));
            watch?.Invoke(game);
        }

        return game.Status;
    }

    /// <summary>Follows the road it can see, a little way ahead.</summary>
    protected static double OnAlong(Game game) => game.Player.Position.HeadingTo(game.World.Ahead(game.Player.Position, 14).Place);

    protected static PlayerInput Toward(Game game, double heading, bool run)
    {
        double off = Vec2.WrapAngle(heading - game.Player.Heading);
        return new PlayerInput(Math.Abs(off) < 1 ? 1 : 0, 0, Math.Clamp(off, -0.1, 0.1), run);
    }
}

/// <summary>
/// Strikes once for every swing of the sack, as a person would: aims at the ring, and hits it this often. A miss is a little early or late.
/// </summary>
internal sealed class Aim(double hits, SeededRandom random, GameBalance balance)
{
    private double _time, _next = -1;

    /// <returns>True when it is time to strike.</returns>
    public bool Step(double dt, bool ready)
    {
        _time += dt;
        if (_next < 0)
            _next = balance.SwingSeconds / 2 + Off();
        if (!ready || _time < _next)
            return false;
        // The swing after this one.
        double swings = Math.Round((_time - balance.SwingSeconds / 2) / balance.SwingSeconds) + 1;
        _next = balance.SwingSeconds * (swings + 0.5) + Off();
        return true;
    }

    private double Off() => random.NextDouble() < hits ? random.Range(-0.2, 0.2) : (random.NextDouble() < 0.5 ? -1 : 1) * random.Range(0.28, 0.4);
}

/// <summary>Walks home by the road, takes what is there, and never hides: he fights with all he has.</summary>
/// <param name="timed">The share of strikes that hit the ring.</param>
internal sealed class Fighter(double timed, bool helped = true, int seed = 77) : ComputerPlayer
{
    private readonly SeededRandom _random = new((ulong)seed);
    private Aim? _aim;

    protected override PlayerInput Decide(Game game)
    {
        PlayerActions pressed = PlayerActions.None;
        double near = game.Silbon.Position.DistanceTo(game.Player.Position);
        if (helped && game.Prompt is not null)
            pressed |= PlayerActions.Use;
        if (helped && game.Whistle.Level == WhistleLevel.Silent && game.Dogs.Friends.Any(d => d.IsReady) && near < 35)
            pressed |= PlayerActions.SendDogs;
        _aim = game.Fight is null ? null : _aim ?? new Aim(timed, _random, game.Balance);
        bool strikes = _aim?.Step(Frame, game.Readiness == 1) ?? false;
        if (helped && game.Belongings.Chili > 0 && (near < 11 || game.Fight is not null))
            pressed |= PlayerActions.Chili;
        else if (strikes)
            pressed |= PlayerActions.Strike;
        return Toward(game, OnAlong(game), false) with { Pressed = pressed };
    }
}

/// <summary>Walks straight to a place, through the jungle if need be.</summary>
internal sealed class Goer(Vec2 goal) : ComputerPlayer
{
    public static void Go(Game game, Vec2 goal)
    {
        new Goer(goal).Play(game, g => g.Paused = g.Player.Position.DistanceTo(goal) < 1.5, untilPaused: true);
        game.Paused = false;
        Assert.True(game.Player.Position.DistanceTo(goal) < 1.5);
    }

    protected override PlayerInput Decide(Game game) => Toward(game, game.Player.Position.HeadingTo(goal), true);
}

/// <summary>Follows the road and never reacts.</summary>
internal sealed class Walker : ComputerPlayer
{
    protected override PlayerInput Decide(Game game) => Toward(game, OnAlong(game), false);
}

/// <summary>Jogs home, and hides in the bushes whenever the whistle is faint or stops.</summary>
/// <param name="slowness">Seconds it takes to notice.</param>
internal sealed class Hider(double slowness = 0, Route route = Route.Road) : ComputerPlayer
{
    private double _alarm;
    private Vec2? _bush;
    private double _calm;

    protected override PlayerInput Decide(Game game)
    {
        Vec2 here = game.Player.Position;
        _alarm = game.Whistle.Level is WhistleLevel.Faint or WhistleLevel.Silent ? _alarm + Frame : 0;
        if (_bush is null && _alarm > slowness && game.World.VillageAt(here) is null)
        {
            _bush = game.Jungle.Near(here, 60)
                .Where(p => p.Kind == PlantKind.Bush && game.World.TerrainAt(p.Position) == Terrain.Jungle)
                .Select(p => (Vec2?)p.Position).MinBy(p => p!.Value.DistanceTo(here));
            _calm = 0;
        }

        if (_bush is { } bush)
        {
            _calm = game.Whistle.Level is WhistleLevel.Faint or WhistleLevel.Silent ? 0 : _calm + Frame;
            if (_calm > 5)
                _bush = null;
            return bush.DistanceTo(here) > 1.2 ? Toward(game, here.HeadingTo(bush), true) : default;
        }

        return Toward(game, Onward(game), true);
    }

    private double Onward(Game game)
    {
        Vec2 here = game.Player.Position;
        if (route == Route.Road)
            return OnAlong(game);
        Stretch stretch = game.World.NearestWay(here).Stretch;
        RoadPath way = route == Route.Trail ? stretch.Trail : stretch.Main;
        double ahead = way.Nearest(here).Along + 14;
        if (ahead > way.Length)
            return OnAlong(game);
        Vec2 aside = route == Route.Jungle ? Vec2.FromHeading(way.HeadingAt(ahead) + Math.PI / 2) * 25 : default;
        return here.HeadingTo(way.PointAt(ahead) + aside);
    }
}

internal enum Route { Road, Trail, Jungle }

/// <summary>Walks on until the screen says that the whistle has stopped, and only then runs for the bushes.</summary>
internal sealed class LateHider : ComputerPlayer
{
    private Vec2? _bush;
    private double _calm;

    protected override PlayerInput Decide(Game game)
    {
        Vec2 here = game.Player.Position;
        if (_bush is null && game.Whistle.Level == WhistleLevel.Silent && game.World.VillageAt(here) is null)
            (_bush, _calm) = (game.Jungle.Near(here, 60)
                .Where(p => p.Kind == PlantKind.Bush && game.World.TerrainAt(p.Position) == Terrain.Jungle)
                .Select(p => (Vec2?)p.Position).MinBy(p => p!.Value.DistanceTo(here)), 0);
        if (_bush is not { } bush)
            return Toward(game, OnAlong(game), false);
        _calm = game.Whistle.Level is WhistleLevel.Faint or WhistleLevel.Silent ? 0 : _calm + Frame;
        if (_calm > 5)
            _bush = null;
        return bush.DistanceTo(here) > 1.2 ? Toward(game, here.HeadingTo(bush), true) : default;
    }
}

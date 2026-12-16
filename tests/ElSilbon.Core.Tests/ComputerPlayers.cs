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

/// <summary>How somebody answers his hands.</summary>
internal interface IHands
{
    PlayerActions Decide(Fight fight, double dt);
}

internal static class Keys
{
    public static PlayerActions For(Answer answer) => answer switch
    {
        Answer.StrikeLeft => PlayerActions.StrikeLeft,
        Answer.StrikeRight => PlayerActions.StrikeRight,
        Answer.Duck => PlayerActions.Duck,
        _ => PlayerActions.Push,
    };

    /// <summary>Any answer but the right one.</summary>
    public static PlayerActions NotFor(Attack attack, SeededRandom random)
    {
        Answer[] others = [.. Enum.GetValues<Answer>().Where(a => a != attack.Wanted)];
        return For(others[(int)(random.NextDouble() * others.Length)]);
    }
}

/// <summary>Answers this share of his attacks rightly. Of the others, half are answered wrongly and half too late.</summary>
internal sealed class Hands(double right, SeededRandom random) : IHands
{
    private bool _decided;

    public PlayerActions Decide(Fight fight, double dt)
    {
        if (fight.Now is not { } attack)
        {
            _decided = false;
            return PlayerActions.None;
        }

        if (_decided || fight.Reach < 0.55)
            return PlayerActions.None;
        _decided = true;
        double luck = random.NextDouble();
        if (luck < right)
            return attack.Wanted is { } wanted ? Keys.For(wanted) : PlayerActions.None;
        return luck < right + (1 - right) / 2 ? Keys.NotFor(attack, random) : PlayerActions.None;
    }
}

/// <summary>Sees an attack, needs some time for it, and is sometimes wrong.</summary>
/// <param name="seconds">How long it takes on average, from the light to the key.</param>
internal sealed class Person(double seconds, double wrong, SeededRandom random) : IHands
{
    private double _left = -1;
    private bool _done;

    public PlayerActions Decide(Fight fight, double dt)
    {
        if (fight.Now is not { } attack)
        {
            (_left, _done) = (-1, false);
            return PlayerActions.None;
        }

        if (_done)
            return PlayerActions.None;
        // Three numbers added up are spread about like people's times. What is seldom takes a little longer.
        if (_left < 0)
            _left = seconds * (attack.Kind == AttackKind.Hand ? 1 : 1.1) * (1 + 0.25 * (random.Range(-1, 1) + random.Range(-1, 1) + random.Range(-1, 1)));
        _left -= dt;
        if (_left > 0)
            return PlayerActions.None;
        _done = true;
        // A dark hand tempts more often than the others are mistaken.
        bool errs = random.NextDouble() < (attack.Wanted is null ? 3 * wrong : wrong);
        return errs ? Keys.NotFor(attack, random) : attack.Wanted is { } wanted ? Keys.For(wanted) : PlayerActions.None;
    }
}

/// <summary>Presses without looking, one key after the other.</summary>
internal sealed class Hammering(double every, params PlayerActions[] keys) : IHands
{
    private double _wait;
    private int _next;

    public PlayerActions Decide(Fight fight, double dt)
    {
        _wait -= dt;
        if (_wait > 0)
            return PlayerActions.None;
        _wait = every;
        return keys[_next++ % keys.Length];
    }
}

internal sealed class Idle : IHands
{
    public PlayerActions Decide(Fight fight, double dt) => PlayerActions.None;
}

/// <summary>Walks home by the road, takes what is there, and never hides: he fights with all he has.</summary>
internal sealed class Fighter(IHands hands, bool helped = true) : ComputerPlayer
{
    /// <param name="right">The share of his attacks that are answered rightly.</param>
    public Fighter(double right, bool helped = true, int seed = 77) : this(new Hands(right, new SeededRandom((ulong)seed)), helped)
    {
    }

    protected override PlayerInput Decide(Game game)
    {
        PlayerActions pressed = PlayerActions.None;
        double near = game.Silbon.Position.DistanceTo(game.Player.Position);
        if (helped && game.Prompt is not null)
            pressed |= PlayerActions.Use;
        if (helped && game.Whistle.Level == WhistleLevel.Silent && game.Dogs.Friends.Any(d => d.IsReady) && near < 35)
            pressed |= PlayerActions.SendDogs;
        if (game.Fight is { } fight)
            pressed |= hands.Decide(fight, Frame) | (helped && game.Dogs.Friends.Any(d => d.IsReady) ? PlayerActions.SendDogs : PlayerActions.None);
        // Kept for the fight: one when he is fresh, and more when his grip is tight.
        if (helped && game.Belongings.Chili > 0 && game.Fight is { Grip: > 35 } && !game.Silbon.IsBlinded)
            pressed |= PlayerActions.Chili;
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
        // Among houses one goes to the road, round whatever stands in the way.
        if (game.World.VillageAt(here) is not null)
            return here.HeadingTo(game.World.WayRoundHouses(here, game.World.Ahead(here, 14).Place, 0.5));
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

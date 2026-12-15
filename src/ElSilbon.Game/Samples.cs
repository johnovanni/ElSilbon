using ElSilbon.Core;
using ElSilbon.Game.Screens;
using ElSilbon.Game.Views;

namespace ElSilbon.Game;

/// <summary>Made-up moments for sample pictures. They use the real map and the real rules for words.</summary>
public static class Samples
{
    public const string Seed = "jungle";

    public static Shown? Make(string scene)
    {
        Core.Game game = new(new GameOptions(Seed, Difficulty.Normal));
        World world = game.World;
        Stretch first = world.Stretches[0], last = world.Stretches[^1];
        Stretch stretch = world.Stretches.First(s => s.Encounter == EncounterKind.StandingInRoad);
        Stretch bare = world.Stretches.First(s => s.Straight is not null);
        RoadPath main = stretch.Main, trail = stretch.Trail;
        double onRoad = StraightestPiece(main, 110);

        Shown At(RoadPath way, double along, double turn = 0, double? his = null, double hisBearing = 0, double view = 250, double side = 0)
        {
            double heading = way.HeadingAt(along) + turn;
            Vec2 player = way.PointAt(along) + Vec2.FromHeading(way.HeadingAt(along) + Math.PI / 2) * side;
            Vec2? silbon = his is { } distance ? player + Vec2.FromHeading(heading + hisBearing) * distance : null;
            WhistleReading whistle = silbon is { } s ? WhistleModel.Read(s, player, heading, game.Balance) : default;
            return Shown.From(game) with
            {
                Player = player, Heading = heading, Silbon = silbon, ViewDistance = view, Whistle = whistle,
                Caption = Captions.Whistle(whistle, whistle.Direction, false, Difficulty.Normal), Time = "2:40 AM", Breath = 0.8,
            };
        }

        Shown AheadOnRoad(double meters)
        {
            Vec2 from = main.PointAt(onRoad), to = main.PointAt(onRoad + meters);
            return At(main, onRoad, his: from.DistanceTo(to), hisBearing: Vec2.WrapAngle(from.HeadingTo(to) - main.HeadingAt(onRoad)));
        }

        return scene switch
        {
            "title" => At(main, onRoad, his: 10, hisBearing: 0.42) with { Whistle = default, Caption = CaptionText.None },
            "road" => At(main, onRoad),
            "trail" => At(trail, trail.Length / 2, view: 120),
            "jungle" => At(main, 500, turn: 0.4, side: 45),
            "fork" => At(first.Main, first.Fork + 16),
            "village" => At(first.Main, first.Main.Length - 48),
            "edge" => At(first.Main, 0, turn: Math.PI, side: 0) with { Player = world.Places[0].Position - Vec2.FromHeading(first.Main.HeadingAt(0)) * 298 },
            "home" => At(last.Main, last.Main.Length - 34),
            "straight" => At(bare.Main, bare.Straight!.Value.From),
            "silbon" => At(main, onRoad, his: 9, hisBearing: 0.06),
            "whistle-loud" => At(main, onRoad, his: 320, hisBearing: 0.5),
            "whistle-medium" => At(main, onRoad, his: 190, hisBearing: -0.9),
            "whistle-faint" => AheadOnRoad(75),
            "whistle-silent" => AheadOnRoad(22),
            "whistle-behind" => At(main, onRoad, his: 90, hisBearing: 3.0),
            "hidden" => At(main, 500, turn: -1.4, side: 9, his: 60, hisBearing: 0.4) with { Cover = Cover.Hidden },
            "hide-help" => At(main, 500, turn: -1.4, side: 9, his: 60, hisBearing: 0.4) with { Cover = Cover.Bushes },
            "hide-bare" => At(main, 500, turn: -1.4, side: 9, his: 60, hisBearing: 0.4) with { Cover = Cover.Bare },
            "searching" => At(main, onRoad, side: 5.5, turn: 2.9, his: 10, hisBearing: 0.2) with
            {
                Cover = Cover.Hidden, Caption = Captions.Whistle(new(WhistleLevel.Silent, Direction.Ahead, 0.2, 0), Direction.Behind, false, Difficulty.Normal, hidden: true),
            },
            "map" => Shown.From(Halfway()),
            "map-near" => AheadOnRoad(14),
            _ => null,
        };
    }

    /// <summary>A night that has come to this end, by playing it.</summary>
    public static Core.Game Ended(GameStatus status)
    {
        Core.Game game = new(new GameOptions(Seed, Difficulty.Normal, StartMinute: status == GameStatus.Dawn ? 600 : 360, SilbonOn: status != GameStatus.Home));
        while (game.Status == GameStatus.Playing)
        {
            Vec2 here = game.Player.Position;
            double off = Vec2.WrapAngle(here.HeadingTo(game.World.Ahead(here, 14).Place) - game.Player.Heading);
            game.Advance(0.05, new PlayerInput(Math.Abs(off) < 1 ? 1 : 0, 0, Math.Clamp(off, -0.1, 0.1), false));
        }

        return game;
    }

    /// <summary>The menus, filled with sample contents.</summary>
    public static Menu? MakeMenu(string name)
    {
        static void Nothing()
        {
        }

        return name switch
        {
            "title" => new TitleScreen("", _ => { }, _ => { }, Nothing),
            "difficulty" => new DifficultyScreen(_ => { }) { Back = Nothing },
            "howto" => new HowToPlayScreen(Nothing) { Back = Nothing },
            "pause" => new PauseScreen(Seed, "", Nothing, Nothing, Nothing, Nothing) { Back = Nothing },
            "end-home" => new EndScreen(Ended(GameStatus.Home), Seed, Nothing, Nothing, Nothing),
            "end-captured" => new EndScreen(Ended(GameStatus.Captured), Seed, Nothing, Nothing, Nothing),
            "end-dawn" => new EndScreen(Ended(GameStatus.Dawn), Seed, Nothing, Nothing, Nothing),
            _ => null,
        };
    }

    private static Core.Game Halfway()
    {
        Core.Game game = new(new GameOptions(Seed, Difficulty.Normal, SilbonOn: false));
        for (int i = 0; i < 20 * 300; i++)
        {
            Vec2 here = game.Player.Position;
            double off = Vec2.WrapAngle(here.HeadingTo(game.World.Ahead(here, 14).Place) - game.Player.Heading);
            game.Advance(0.05, new PlayerInput(1, 0, Math.Clamp(off, -0.1, 0.1), false));
        }

        return game;
    }

    private static double StraightestPiece(RoadPath way, double length) =>
        Enumerable.Range(20, 100).Select(i => i * 10.0).Where(s => s + length < way.Length - 150)
            .MinBy(s => length - way.PointAt(s + length).DistanceTo(way.PointAt(s)));
}

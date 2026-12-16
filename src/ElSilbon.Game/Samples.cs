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
        Core.Game game = new(GameOptions.Short(Seed, Difficulty.Normal));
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

        // He holds Juan.
        Shown Held(double grip, double courage, Attack? attack, double reach, Belongings have, params DogShown[] dogs) =>
            At(main, onRoad, his: 2.5) with { Fight = new FightShown(grip, courage, attack, reach, have.Chili == 4), Belongings = have, Dogs = dogs };

        Belongings Carrying(int chili, bool cat)
        {
            var have = new Belongings(game.Balance);
            have.AddChili(chili);
            if (cat)
                have.TakeCatONineTails();
            return have;
        }

        // Three friends in front of the player.
        Shown WithDogs(Shown now, bool pointing)
        {
            Vec2 Near(double ahead, double right) => now.Player + Vec2.FromHeading(now.Heading) * ahead + Vec2.FromHeading(now.Heading + Math.PI / 2) * right;
            (string, int, Vec2, bool)[] three = [("CANELO", 0, Near(5, -2.3), false), ("CAPITÁN", 2, Near(5.6, 2.4), false), ("TURECO", 5, Near(8, -0.6), true)];
            return now with
            {
                Dogs = [.. three.Select(d => new DogShown(d.Item1, d.Item2, DogState.Following, d.Item3, d.Item3.HeadingTo(now.Silbon ?? default), 0, d.Item4, false, pointing) { Rested = 0.4 })],
                GrowlToward = pointing ? now.Whistle.Direction : null, CanSendDogs = pointing, Belongings = Carrying(3, true),
            };
        }

        // Standing a little before something that lies beside the way.
        Shown Before(Vec2 thing, string prompt)
        {
            (Stretch on, bool isMain, _, double along) = world.NearestWay(thing);
            RoadPath way = isMain ? on.Main : on.Trail;
            return At(way, along - 5, view: isMain ? 250 : 120) with { Prompt = prompt, Whistle = default, Caption = CaptionText.None };
        }

        // Among the houses, looking along the ring of them.
        Shown Beside(RoadPath way, Vec2 village)
        {
            double back = way.HeadingAt(way.Length) + Math.PI;
            Vec2 player = village + Vec2.FromHeading(back) * 6;
            return At(way, way.Length - 6) with { Player = player, Heading = back + 1.15 };
        }

        return scene switch
        {
            "fight" => Held(31, 79, null, 0, Carrying(2, false)),
            "fight-left" => Held(40, 64, new Attack(AttackKind.Hand, Side.Left), 0.35, Carrying(0, false)),
            "fight-right" => Held(57, 44, new Attack(AttackKind.Hand, Side.Right), 0.9, Carrying(1, false), new DogShown("CANELO", 0, DogState.Attacking, default, 0, 0, false, true) { HoldsArm = true }, new DogShown("CAPITÁN", 2, DogState.Attacking, default, 0) { Side = Side.Right }),
            "fight-sack" => Held(44, 70, new Attack(AttackKind.Sack, Side.Right, true), 0.55, Carrying(1, false)),
            "fight-sack-near" => Held(44, 70, new Attack(AttackKind.Sack, Side.Left), 0.85, Carrying(1, false)),
            "fight-both" => Held(35, 60, new Attack(AttackKind.BothHands, Side.Left, true), 0.5, Carrying(0, false), new DogShown("CANELO", 0, DogState.Following, default, 0)),
            "fight-trick" => Held(35, 60, new Attack(AttackKind.Trick, Side.Right, true), 0.5, Carrying(0, false)),
            "fight-held" => Held(52, 48, new Attack(AttackKind.Hand, Side.Left), 0.7, Carrying(1, false), new DogShown("CANELO", 0, DogState.Attacking, default, 0, 0, false, true) { HoldsArm = true }, new DogShown("RAYO", 3, DogState.Following, default, 0)),
            "fight-sack-held" => Held(52, 48, new Attack(AttackKind.Sack, Side.Right), 0.6, Carrying(1, false), new DogShown("CAPITÁN", 2, DogState.Attacking, default, 0, 0, false, true) { HoldsArm = true, Side = Side.Right }),
            "fight-cat" => Held(72, 30, new Attack(AttackKind.Hand, Side.Left), 0.6, Carrying(4, true), [.. new[] { 3, 1, 5 }.Select((look, i) => new DogShown(look == 5 ? "TURECO" : "PIMIENTA", look, DogState.Attacking, default, 0, 0, false, true) { Side = i == 1 ? Side.Right : Side.Left, HoldsArm = i == 1 })]),
            "dogs" => WithDogs(At(main, onRoad, his: 30, hisBearing: 0.5), true),
            "dogs-behind" => WithDogs(At(main, onRoad, his: 60, hisBearing: 2.9), true),
            "dogs-left" => WithDogs(At(main, onRoad, his: 60, hisBearing: -1.6), true),
            "dogs-walk" => WithDogs(At(main, onRoad, his: 500), false),
            "lost-dog" => Before(game.Dogs.All[0].Position, "E   GIVE THE DOG AN AREPA (YOU HAVE 3)"),
            "chili" => Before(game.Finds.First(f => world.NearestWay(f.Position).IsMain).Position, "E   PICK THE CHILI (YOU HAVE 0 OF 5)"),
            "cat" => WithCat(Before(trail.PointAt(trail.Length / 2), "E   TAKE THE CAT-O'-NINE-TAILS")),
            "title" => At(main, onRoad, his: 10, hisBearing: 0.42) with { Whistle = default, Caption = CaptionText.None },
            "road" => At(main, onRoad),
            "trail" => At(trail, trail.Length / 2, view: 120),
            "jungle" => At(main, 500, turn: 0.4, side: 45),
            "fork" => At(first.Main, first.Fork + 16),
            "village" => At(first.Main, first.Main.Length - 48),
            "village-side" => Beside(first.Main, world.Places[1].Position),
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

    private static Shown WithCat(Shown now) => now with
    {
        Finds = [.. now.Finds, new Find(FindKind.CatONineTails, now.Player + Vec2.FromHeading(now.Heading + 0.45) * 5, 1)],
    };

    /// <summary>A night that has come to this end, by playing it.</summary>
    public static Core.Game Ended(GameStatus status)
    {
        Core.Game game = new(GameOptions.Short(Seed, Difficulty.Normal, startMinute: status == GameStatus.Dawn ? 600 : 360, silbonOn: status != GameStatus.Home));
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
            "howto" => new HowToPlayScreen(Nothing, Nothing) { Back = Nothing },
            "howto-fight" => new HowToFightScreen(Nothing) { Back = Nothing },
            "pause" => new PauseScreen(Seed, "", Nothing, Nothing, Nothing, Nothing) { Back = Nothing },
            "end-home" => new EndScreen(Ended(GameStatus.Home), Seed, Nothing, Nothing, Nothing),
            "end-captured" => new EndScreen(Ended(GameStatus.Captured), Seed, Nothing, Nothing, Nothing),
            "end-dawn" => new EndScreen(Ended(GameStatus.Dawn), Seed, Nothing, Nothing, Nothing),
            _ => null,
        };
    }

    private static Core.Game Halfway()
    {
        Core.Game game = new(GameOptions.Short(Seed, Difficulty.Normal, silbonOn: false));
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

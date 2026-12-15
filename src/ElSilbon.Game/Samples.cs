using ElSilbon.Core;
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
            "road" => At(main, onRoad),
            "trail" => At(trail, trail.Length / 2, view: 120),
            "jungle" => At(main, 500, turn: 0.4, side: 45),
            "fork" => At(first.Main, first.Fork + 16),
            "village" => At(first.Main, first.Main.Length - 48),
            "home" => At(last.Main, last.Main.Length - 34),
            "straight" => At(bare.Main, bare.Straight!.Value.From),
            "silbon" => At(main, onRoad, his: 9, hisBearing: 0.06),
            "whistle-loud" => At(main, onRoad, his: 320, hisBearing: 0.5),
            "whistle-medium" => At(main, onRoad, his: 190, hisBearing: -0.9),
            "whistle-faint" => AheadOnRoad(75),
            "whistle-silent" => AheadOnRoad(22),
            "whistle-behind" => At(main, onRoad, his: 90, hisBearing: 3.0),
            "hidden" => At(main, 500, turn: -1.4, side: 9, his: 60, hisBearing: 0.4) with { IsHidden = true },
            _ => null,
        };
    }

    private static double StraightestPiece(RoadPath way, double length) =>
        Enumerable.Range(20, 100).Select(i => i * 10.0).Where(s => s + length < way.Length - 150)
            .MinBy(s => length - way.PointAt(s + length).DistanceTo(way.PointAt(s)));
}

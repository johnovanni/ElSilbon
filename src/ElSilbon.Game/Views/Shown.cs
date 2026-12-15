using ElSilbon.Core;

namespace ElSilbon.Game.Views;

/// <summary>
/// Everything the screen needs to know about one moment. It comes from the running game, or is made up for a sample picture.
/// </summary>
public sealed record Shown(
    World World, JungleGenerator Jungle, Vec2 Player, double Heading, Vec2? Silbon, double ViewDistance,
    WhistleReading Whistle, CaptionText Caption, Cover Cover, bool IsStill, double Breath, bool IsOutOfBreath, string Time)
{
    /// <summary>How far the eyes are raised, in radians.</summary>
    public double Lift { get; init; } = 0.02;

    /// <summary>Where the player has been, for the map.</summary>
    public IReadOnlyList<Vec2> Route { get; init; } = [];

    public double MetersHome => World.DistanceHome(Player);

    public double ArrowHome => Vec2.WrapAngle(World.DirectionHome(Player) - Heading);

    /// <summary>Help with hiding, when it matters: he is near, or the player has stopped.</summary>
    public string Hiding =>
        Cover == Cover.Hidden || IsStill || Whistle.Level is WhistleLevel.Faint or WhistleLevel.Silent ? Captions.Hiding(Cover) : "";

    public static Shown From(Core.Game game) => new(
        game.World, game.Jungle, game.Player.Position, game.Player.Heading, game.Silbon.Position, game.ViewDistance,
        game.Whistle, game.Caption, game.Player.Cover, !game.Player.IsMoving, game.Player.Breath, game.Player.IsOutOfBreath, game.Clock.Text)
    {
        Route = game.Route,
    };
}

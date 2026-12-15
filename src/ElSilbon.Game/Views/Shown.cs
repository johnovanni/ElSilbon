using ElSilbon.Core;

namespace ElSilbon.Game.Views;

/// <summary>
/// Everything the screen needs to know about one moment. It comes from the running game, or is made up for a sample picture.
/// </summary>
public sealed record Shown(
    World World, JungleGenerator Jungle, Vec2 Player, double Heading, Vec2? Silbon, double ViewDistance,
    WhistleReading Whistle, CaptionText Caption, bool IsHidden, double Breath, bool IsOutOfBreath, string Time)
{
    public double MetersHome => World.DistanceHome(Player);

    public double ArrowHome => Vec2.WrapAngle(World.DirectionHome(Player) - Heading);

    public static Shown From(Core.Game game) => new(
        game.World, game.Jungle, game.Player.Position, game.Player.Heading, game.Silbon.Position, game.ViewDistance,
        game.Whistle, game.Caption, game.Player.IsHidden, game.Player.Breath, game.Player.IsOutOfBreath, game.Clock.Text);
}

namespace ElSilbon.Core;

public enum WhistleLevel { None, Loud, Medium, Faint, Silent }

public enum Direction { Ahead, Right, Behind, Left }

/// <param name="Bearing">Where he is, from where the player looks: 0 is ahead, positive is to the right.</param>
/// <param name="Loudness">From 0 to 1.</param>
public readonly record struct WhistleReading(WhistleLevel Level, Direction Direction, double Bearing, double Loudness);

/// <summary>The backwards whistle: the closer he is, the quieter it gets.</summary>
public static class WhistleModel
{
    private const double Quietest = 0.12;

    public static WhistleReading Read(Vec2 silbon, Vec2 player, double heading, GameBalance balance)
    {
        double distance = player.DistanceTo(silbon), bearing = Vec2.WrapAngle(player.HeadingTo(silbon) - heading);
        WhistleLevel level = distance > balance.LoudFrom ? WhistleLevel.None
            : distance > balance.MediumFrom ? WhistleLevel.Loud
            : distance > balance.FaintFrom ? WhistleLevel.Medium
            : distance >= balance.SilentFrom ? WhistleLevel.Faint : WhistleLevel.Silent;
        double loudness = level is WhistleLevel.None or WhistleLevel.Silent ? 0
            : Quietest + (1 - Quietest) * (distance - balance.SilentFrom) / (balance.LoudFrom - balance.SilentFrom);
        return new WhistleReading(level, DirectionOf(bearing), bearing, loudness);
    }

    /// <summary>Each direction covers a quarter turn.</summary>
    public static Direction DirectionOf(double bearing) =>
        Math.Abs(bearing) <= Math.PI / 4 ? Direction.Ahead
        : Math.Abs(bearing) >= 3 * Math.PI / 4 ? Direction.Behind
        : bearing > 0 ? Direction.Right : Direction.Left;
}

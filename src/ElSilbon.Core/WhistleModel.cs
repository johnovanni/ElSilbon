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

    /// <summary>From the start of one tune to the start of the next: rarely when he is far away, and more and more often as he comes.</summary>
    public static double SecondsBetween(double distance) => Along(distance, 3, 10, 30, 45);

    /// <summary>He whistles faster too.</summary>
    public static double SecondsPerNote(double distance) => Along(distance, 0.16, 0.3, 0.42, 0.45);

    /// <summary>Goes evenly between values at 40, 120, 250 and 400 meters.</summary>
    private static double Along(double distance, params double[] values)
    {
        double[] at = [40, 120, 250, 400];
        distance = Math.Clamp(distance, at[0], at[^1]);
        int i = Math.Min(Array.FindLastIndex(at, d => d <= distance), at.Length - 2);
        return values[i] + (values[i + 1] - values[i]) * (distance - at[i]) / (at[i + 1] - at[i]);
    }

    /// <summary>Each direction covers a quarter turn.</summary>
    public static Direction DirectionOf(double bearing) =>
        Math.Abs(bearing) <= Math.PI / 4 ? Direction.Ahead
        : Math.Abs(bearing) >= 3 * Math.PI / 4 ? Direction.Behind
        : bearing > 0 ? Direction.Right : Direction.Left;
}

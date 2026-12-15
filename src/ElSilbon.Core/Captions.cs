namespace ElSilbon.Core;

/// <param name="Main">The large line. Empty when there is nothing to say.</param>
/// <param name="Detail">The smaller line under it.</param>
public sealed record CaptionText(string Main, string Detail)
{
    public static readonly CaptionText None = new("", "");
}

/// <summary>Puts what can be heard into words.</summary>
public static class Captions
{
    public static CaptionText Whistle(WhistleReading now, Direction lastHeard, bool movingAway, Difficulty difficulty)
    {
        (string loudness, string meaning) = now.Level switch
        {
            WhistleLevel.Loud => ("loud", "He is far away."),
            WhistleLevel.Medium when movingAway => ("medium", "He is moving off."),
            WhistleLevel.Medium => ("softer", "He is coming closer."),
            WhistleLevel.Faint => ("faint", "He is NEAR."),
            _ => ("", ""),
        };
        return now.Level switch
        {
            WhistleLevel.None => CaptionText.None,
            WhistleLevel.Silent => new("THE WHISTLE HAS STOPPED. RUN OR HIDE!", $"Last heard: {Words(lastHeard)}."),
            _ => new($"WHISTLE: {loudness}, {Words(now.Direction)}", difficulty == Difficulty.Easy ? meaning : ""),
        };
    }

    public static string Words(Direction direction) => direction switch
    {
        Direction.Ahead => "straight ahead",
        Direction.Right => "to your right",
        Direction.Behind => "behind you",
        _ => "to your left",
    };
}

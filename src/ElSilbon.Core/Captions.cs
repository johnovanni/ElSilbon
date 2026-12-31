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
    public static CaptionText Whistle(WhistleReading now, Direction lastHeard, bool movingAway, Difficulty difficulty,
        bool hidden = false, bool reaching = false, int biting = 0, bool blinded = false)
    {
        (string loudness, string meaning) = now.Level switch
        {
            WhistleLevel.Loud => ("loud", "He is far away."),
            WhistleLevel.Medium when movingAway => ("medium", "He is moving off."),
            WhistleLevel.Medium => ("softer", "He is coming closer."),
            WhistleLevel.Faint => ("faint", "He is NEAR."),
            _ => ("", ""),
        };
        if (biting > 0)
            return new(biting == 1 ? "A DOG HOLDS HIM! RUN OR HIDE!" : "THE DOGS HOLD HIM! RUN OR HIDE!", $"He is {Words(now.Direction)}.");
        if (blinded)
            return new("HE CAN'T SEE! RUN OR HIDE!", $"He is {Words(now.Direction)}.");
        return now.Level switch
        {
            WhistleLevel.None => CaptionText.None,
            WhistleLevel.Silent when hidden => new("HE IS LOOKING FOR YOU. DON'T MOVE!", $"He is {Words(now.Direction)}. You may turn and look."),
            WhistleLevel.Silent when reaching => new("HE IS REACHING FOR YOU!", $"He is right {Words(now.Direction).Replace("straight ", "").Replace("ahead", "in front of you")}."),
            WhistleLevel.Silent => new("THE WHISTLE HAS STOPPED. RUN, HIDE OR FIGHT!", $"Last heard: {Words(lastHeard)}."),
            _ => new($"WHISTLE: {loudness}, {Words(now.Direction)}", difficulty == Difficulty.Easy ? meaning : ""),
        };
    }

    /// <summary>He guards Juan's own door and counts. There is nowhere to hide from him here, so the words say what helps (ES-027).</summary>
    public static CaptionText AtTheDoor(Direction where, bool isSitting, bool isHidden, int biting, bool isBlinded, Belongings have, GameBalance b)
    {
        string main = isBlinded ? "HE CAN'T SEE! STRIKE HIM NOW!"
            : biting > 0 ? "YOUR DOGS HOLD HIM! STRIKE HIM NOW!"
            : !isSitting ? "HE COMES AT YOU! FIGHT!"
            : isHidden ? "HIDDEN. HE SITS AT YOUR DOOR" : "HE SITS AT YOUR DOOR. DRIVE HIM OFF!";
        string? strikes = have.InHand switch
        {
            DefenseKind.Garrocha => $"Space strikes, up to {b.GarrochaReach:0} meters.",
            DefenseKind.Whip => $"Space strikes, up to {b.WhipReach:0} meters.",
            _ => null,
        };
        string ways = string.Join(" ", new[] { have.Chili > 0 ? "3 throws chili." : null, strikes }.OfType<string>());
        return new(main, $"He is {Words(where)}. {(ways == "" ? "Go up to him and fight with your hands." : ways)}");
    }

    /// <summary>Helps the player to hide. Empty when there is nothing to say.</summary>
    public static string Hiding(Cover cover) => cover switch
    {
        Cover.Hidden => "HIDDEN",
        Cover.Bushes => "IN THE BUSHES: STAND STILL TO HIDE",
        Cover.Bare => "NO BUSHES HERE: GO FARTHER IN",
        Cover.Mounted => "NOBODY CAN HIDE UP HERE: E GETS OFF",
        _ => "",
    };

    public static string Words(Direction direction) => direction switch
    {
        Direction.Ahead => "straight ahead",
        Direction.Right => "to your right",
        Direction.Behind => "behind you",
        _ => "to your left",
    };
}

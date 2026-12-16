namespace ElSilbon.Core;

/// <summary>As the player sees it.</summary>
public enum Side { Left, Right }

public enum AttackKind
{
    /// <summary>One hand reaches for Juan.</summary>
    Hand,

    /// <summary>His sack swings round at head height.</summary>
    Sack,

    /// <summary>Both hands close at once.</summary>
    BothHands,

    /// <summary>A dark hand that goes back by itself. Whoever strikes at it is fooled.</summary>
    Trick,
}

/// <summary>What Juan can do against an attack.</summary>
public enum Answer { StrikeLeft, StrikeRight, Duck, Push }

public static class Answers
{
    private static readonly (PlayerActions Key, Answer Answer)[] Keys =
    [
        (PlayerActions.StrikeLeft, Answer.StrikeLeft), (PlayerActions.StrikeRight, Answer.StrikeRight), (PlayerActions.Duck, Answer.Duck), (PlayerActions.Push, Answer.Push),
    ];

    /// <summary>Those that were given by these keys.</summary>
    public static IEnumerable<Answer> In(PlayerActions pressed) => Keys.Where(k => pressed.HasFlag(k.Key)).Select(k => k.Answer);
}

/// <param name="Side">The hand that reaches, or the one that swings the sack.</param>
/// <param name="IsFirst">The player has not met this kind before, and gets more time for it.</param>
public sealed record Attack(AttackKind Kind, Side Side, bool IsFirst = false)
{
    /// <summary>What helps against it. Null: nothing has to be done.</summary>
    public Answer? Wanted => Kind switch
    {
        AttackKind.Hand => Side == Side.Left ? Answer.StrikeLeft : Answer.StrikeRight,
        AttackKind.Sack => Answer.Duck,
        AttackKind.BothHands => Answer.Push,
        _ => null,
    };

    /// <summary>Whether it needs this arm of his.</summary>
    public bool Uses(Side arm) => Side == arm || Kind == AttackKind.BothHands;
}

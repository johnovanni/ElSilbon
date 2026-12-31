namespace ElSilbon.Core;

/// <summary>What is sung, and what Juan could answer.</summary>
public sealed record Riddle(Verse Sung, IReadOnlyList<Verse> Choices, int RightOne);

/// <summary>Deals the verses of one night. None comes twice before all have been heard.</summary>
internal sealed class VerseDeck(SeededRandom random)
{
    private readonly List<Exchange> _contest = [], _decline = [];

    internal SeededRandom Luck => random;

    internal IReadOnlyList<int> ContestLeft => [.. _contest.Select(e => VerseBook.Contest.TakeWhile(o => o != e).Count())];

    internal IReadOnlyList<int> DeclinesLeft => [.. _decline.Select(e => VerseBook.Decline.TakeWhile(o => o != e).Count())];

    internal void Restore(NightSave save)
    {
        _contest.Clear();
        _contest.AddRange(save.VersesLeft.Select(i => VerseBook.Contest[i]));
        _decline.Clear();
        _decline.AddRange(save.DeclinesLeft.Select(i => VerseBook.Decline[i]));
    }

    /// <param name="isAnother">Juan has had a cup here already.</param>
    public Riddle Deal(bool isDecline, Drunkenness drink, bool isAnother = false)
    {
        (List<Exchange> left, IReadOnlyList<Exchange> all) = isDecline ? (_decline, VerseBook.Decline) : (_contest, VerseBook.Contest);
        if (left.Count == 0)
            left.AddRange(all);
        Exchange[] fit = [.. left.Where(e => isAnother || !e.IsForAnother)];
        if (fit.Length == 0)
            fit = [.. all.Where(e => isAnother || !e.IsForAnother)];
        Exchange one = fit[(int)(random.NextDouble() * fit.Length)];
        left.Remove(one);
        Exchange[] others = [.. all.Where(e => e.Vowels != one.Vowels)];
        Exchange other = others[(int)(random.NextDouble() * others.Length)];
        // A clear head hears at once what doesn't rhyme. The drunker Juan is, the nearer the wrong ones come, and the more there are.
        List<Verse> wrong = drink.IsTipsy ? [one.OnlyRhymes, one.OnlyFits] : [one.OnlyRhymes, other.Answer];
        if (drink.IsClumsy)
            wrong.Add(other.Answer);
        int right = (int)(random.NextDouble() * (wrong.Count + 1));
        wrong.Insert(right, one.Answer);
        return new Riddle(one.Sung, wrong, right);
    }
}

/// <summary>The singer sings to Juan, and Juan answers: in a contest of several rounds, or once, to decline a cup.</summary>
public sealed class VerseContest
{
    private readonly Func<Riddle> _deal;

    internal VerseContest(bool isDecline, int rounds, Func<Riddle> deal) => (IsDecline, Rounds, _deal, Now) = (isDecline, rounds, deal, deal());

    /// <summary>It is about a cup that Juan doesn't want.</summary>
    public bool IsDecline { get; }

    public int Rounds { get; }

    /// <summary>From 1.</summary>
    public int Round { get; private set; } = 1;

    /// <summary>How many were answered well.</summary>
    public int Right { get; private set; }

    public bool IsOver { get; private set; }

    public Riddle Now { get; private set; }

    /// <summary>There is no hurry: the night waits while Juan thinks.</summary>
    /// <returns>Whether it rhymed and made sense.</returns>
    public bool Answer(int choice)
    {
        if (IsOver)
            return false;
        bool isRight = choice == Now.RightOne;
        Right += isRight ? 1 : 0;
        IsOver = Round >= Rounds;
        if (!IsOver)
            (Round, Now) = (Round + 1, _deal());
        return isRight;
    }
}

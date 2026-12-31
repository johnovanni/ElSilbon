namespace ElSilbon.Core;

/// <param name="Night">Which night it was. However often somebody goes back in it, it is there once.</param>
/// <param name="Word">The map word.</param>
/// <param name="Date">As year, month and day.</param>
public sealed record ScoreLine(string Night, int Points, Difficulty Difficulty, string Word, string Date, bool IsHome);

/// <summary>The ten best nights of each difficulty.</summary>
public sealed class ScoreTable
{
    public const int Most = 10;

    public List<ScoreLine> Lines { get; init; } = [];

    public IReadOnlyList<ScoreLine> Best(Difficulty difficulty) => [.. Lines.Where(l => l.Difficulty == difficulty).OrderByDescending(l => l.Points)];

    /// <summary>Without lines that no game has written.</summary>
    public ScoreTable PutRight() => new() { Lines = [.. Lines.Where(l => l is not null)] };

    /// <returns>Whether it is among the ten best now, and better than that night was before.</returns>
    public bool Add(ScoreLine line)
    {
        if (Lines.Any(l => l.Night == line.Night && l.Points >= line.Points))
            return false;
        Lines.RemoveAll(l => l.Night == line.Night);
        Lines.Add(line);
        ScoreLine[] over = [.. Best(line.Difficulty).Skip(Most)];
        Lines.RemoveAll(over.Contains);
        return !over.Contains(line);
    }
}

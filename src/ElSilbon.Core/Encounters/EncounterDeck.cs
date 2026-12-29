namespace ElSilbon.Core;

/// <summary>Deals one encounter to each stretch of a night: none twice, a gentle one first and a hard one last.</summary>
public static class EncounterDeck
{
    /// <summary>A whole night has this many stretches. Shorter ones are for tests and samples, and keep the first two encounters.</summary>
    public const int WholeNight = 5;

    private static readonly EncounterKind[] Gentle = [EncounterKind.LostDog, EncounterKind.Musicians];
    private static readonly EncounterKind[] Hard = [EncounterKind.LongStraight, EncounterKind.Cano, EncounterKind.Rainstorm];

    public static bool IsGentle(EncounterKind kind) => Gentle.Contains(kind);

    public static bool IsHard(EncounterKind kind) => Hard.Contains(kind);

    /// <param name="straightFirst">For a short night: whether the long straight comes first.</param>
    public static EncounterKind[] Deal(SeededRandom random, int stretches, bool straightFirst)
    {
        if (stretches < WholeNight)
            return [.. Enumerable.Range(0, stretches).Select(i => (i % 2 == 0) == straightFirst ? EncounterKind.LongStraight : EncounterKind.StandingInRoad)];
        EncounterKind first = Gentle[(int)(random.NextDouble() * Gentle.Length)], last = Hard[(int)(random.NextDouble() * Hard.Length)];
        List<EncounterKind> rest = [.. Enum.GetValues<EncounterKind>().Where(k => k != first && k != last)];
        var middle = new List<EncounterKind>();
        while (middle.Count < stretches - 2)
        {
            EncounterKind next = rest[(int)(random.NextDouble() * rest.Count)];
            rest.Remove(next);
            middle.Add(next);
        }

        return [first, .. middle, last];
    }
}

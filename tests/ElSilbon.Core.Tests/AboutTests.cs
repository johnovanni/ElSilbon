using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace ElSilbon.Core.Tests;

public class AboutTests
{
    private static string Read(string name, [CallerFilePath] string here = "") => File.ReadAllText(Path.Combine(Path.GetDirectoryName(here)!, "../../docs", name));

    /// <summary>The page names every witness of docs/culture.md, with the year, and says plainly what is ours.</summary>
    [Fact]
    public void T_ART_2_AboutTheLegendAndTheArt()
    {
        string culture = Read("culture.md"), sources = string.Join("\n", About.Pages.Single(p => p.Title == "Our sources").Lines), all = string.Join("\n", About.Pages.SelectMany(p => p.Lines));
        string witnesses = culture[culture.IndexOf("## The witnesses", StringComparison.Ordinal)..culture.IndexOf("## Clothes", StringComparison.Ordinal)];
        string[] rows = [.. witnesses.Split('\n').Where(l => l.StartsWith("| ", StringComparison.Ordinal) && !l.StartsWith("| Who", StringComparison.Ordinal))];
        Assert.True(rows.Length >= 7);
        foreach (string row in rows)
        {
            // The names in the first column: words with a capital, longer than a particle.
            string who = row.Split('|')[1];
            string[] names = [.. Regex.Matches(who, @"\b(Páez|Sachs|Aretz|Pérez Vila|Avril|Peraza|Goering|Tovar|Palacios)\b").Select(m => m.Value)];
            Assert.NotEmpty(names);
            Assert.All(names, n => Assert.Contains(n, sources));
        }

        // Each witness with its year, as culture.md gives it.
        string[] years = [.. rows.Select(r => Regex.Match(r, @"\b1[89]\d\ds?\b")).Where(m => m.Success).Select(m => m.Value)];
        Assert.True(years.Length >= 6);
        Assert.All(years, year => Assert.Contains(year, sources));
        foreach (string artist in new[] { "Feliciano Carvallo", "Armando Reverón", "Carlos Cruz-Diez", "Jesús Soto" })
            Assert.Contains(artist, all);
        Assert.Contains("Nobody from Venezuela has read the verses", all);
        Assert.Contains("No Venezuelan has read them yet", culture);
        foreach (string word in new[] { "DOCUMENTED", "GUESSED", "INVENTED", "Claude, an AI made by Anthropic", "Godot", "MIT license", "1948 and 1950" })
            Assert.Contains(word, all);
        // What culture.md calls a guess or an invention is called the same here.
        foreach ((string here, string there, string mark) in new[]
                 {
                     ("the lone hut", "| A lone hut", "Guess"), ("the log across the caño", "| A caño", "Guess"), ("Juan's mother", "| Juan's mother", "Guess"), ("his dogs", "| Juan's two dogs", "Guess"),
                     ("the road signs", "| TROCHA OSCURA", "Guess"), ("colors and patterns", "| Clothes and patterns", "guess"), ("all the verses", "| All the verses", "Invented"), ("the harp's tune", "| The tune of the harp", "Invented"),
                     ("the villages' names", "| The names of the villages", "Invented"), ("the prices", "| Reales", "invented"), ("a boat that leaves every hour", "| A river boat", "Invented"), ("cross a river", "| Nobody swims", "Invented"),
                 })
        {
            Assert.StartsWith(mark, About.Pages.SelectMany(p => p.Lines).Single(l => l.Contains(here, StringComparison.Ordinal) && char.IsUpper(l[1])), StringComparison.OrdinalIgnoreCase);
            Assert.Contains($"**{mark}**", culture.Split('\n').Single(l => l.StartsWith(there, StringComparison.Ordinal)));
        }

        Assert.DoesNotContain("sack", all, StringComparison.OrdinalIgnoreCase);
        Assert.All(About.Pages, p => Assert.InRange(p.Lines.Count, 4, 8));
    }
}

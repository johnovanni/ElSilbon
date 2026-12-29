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

        foreach (string year in new[] { "1862", "1879", "1896", "1870s", "1900" })
            Assert.Contains(year, sources);
        Assert.Contains("Nobody from Venezuela has read the verses", all);
        Assert.Contains("No Venezuelan has read them yet", culture);
        foreach (string word in new[] { "DOCUMENTED", "GUESSED", "INVENTED", "Claude, an AI made by Anthropic", "Godot", "MIT license", "1948 and 1950" })
            Assert.Contains(word, all);
        // Said of something in the game as a guess or an invention there, it isn't called documented here.
        Assert.Contains("**Invented**: trees, birds and a tortoise of the region", culture);
        Assert.DoesNotContain("sack", all, StringComparison.OrdinalIgnoreCase);
        Assert.All(About.Pages, p => Assert.InRange(p.Lines.Count, 4, 8));
    }
}

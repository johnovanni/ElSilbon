using System.Globalization;
using System.Text;

namespace ElSilbon.Core.Tests;

public class VerseTests
{
    private static IEnumerable<Exchange> All => VerseBook.Contest.Concat(VerseBook.Decline);

    private static string Plain(string text) =>
        new([.. text.ToLowerInvariant().Normalize(NormalizationForm.FormD).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && (char.IsLetter(c) || c == ' '))]);

    private static bool IsVowel(char c) => "aeiou".Contains(c);

    /// <summary>The last word from its stressed vowel on, without accents: what has to be the same for a full rhyme.</summary>
    private static string Ending(string line)
    {
        string word = new([.. line.ToLowerInvariant().Where(c => char.IsLetter(c) || c == ' ')]);
        word = word.Trim().Split(' ')[^1];
        int accent = word.IndexOfAny(['á', 'é', 'í', 'ó', 'ú']);
        string plain = Plain(word);
        if (accent >= 0)
            return plain[accent..];
        // Without an accent: the last syllable but one after a vowel, n or s, and otherwise the last.
        var starts = new List<int>();
        for (int i = 0; i < plain.Length; i++)
        {
            if (!IsVowel(plain[i]))
                continue;
            bool isWeak = plain[i] is 'i' or 'u';
            // A weak vowel before or after another belongs to it.
            if (isWeak && i + 1 < plain.Length && IsVowel(plain[i + 1]))
                continue;
            if (isWeak && i > 0 && IsVowel(plain[i - 1]))
                continue;
            starts.Add(i);
        }

        bool isNextToLast = IsVowel(plain[^1]) || plain[^1] is 'n' or 's';
        return plain[starts[isNextToLast && starts.Count > 1 ? ^2 : ^1]..];
    }

    private static string Vowels(string ending) => new([.. ending.Where(IsVowel)]);

    /// <summary>b and v sound the same, and so do s, z and c before e or i in Venezuela.</summary>
    private static string Sound(string ending) => ending.Replace('v', 'b').Replace('z', 's').Replace("ce", "se").Replace("ci", "si").Replace("ll", "y");

    [Fact]
    public void T_VRS_1_TheRightAnswerRhymesAndTheSensibleWrongOneDoesNot()
    {
        foreach (Exchange e in All)
        {
            string sung = Ending(e.Sung.Second);
            Assert.True(Sound(sung) == Sound(Ending(e.Answer.Second)), $"Value: {e.Sung.Second} / {e.Answer.Second}: {sung}, {Ending(e.Answer.Second)}");
            Assert.True(Sound(sung) == Sound(Ending(e.OnlyRhymes.Second)), $"Value: {e.Sung.Second} / {e.OnlyRhymes.Second}");
            Assert.True(Vowels(sung) is var v && e.Vowels == (v.Length == 3 ? v.Remove(1, 1) : v), $"Value: {e.Sung.Second}: {v}");
            // Not even its vowels, which would be a rhyme too.
            Assert.True(Vowels(sung) != Vowels(Ending(e.OnlyFits.Second)), $"Value: {e.Sung.Second} / {e.OnlyFits.Second} nearly rhymes");
        }
    }

    [Fact]
    public void T_VRS_1b_EveryLineHasEightSyllables()
    {
        foreach (string line in All.SelectMany(e => new[] { e.Sung, e.Answer, e.OnlyRhymes, e.OnlyFits }).SelectMany(v => new[] { v.First, v.Second }))
            Assert.True(CanBeSungInEight(line), $"Value: {line}");
    }

    /// <summary>Counts as singers do: vowels that meet may be joined or kept apart, and a last stressed syllable counts as two.</summary>
    private static bool CanBeSungInEight(string line)
    {
        string accents = new([.. line.ToLowerInvariant().Where(c => char.IsLetter(c) || c == ' ')]);
        string text = Plain(line).Replace("que", "ke").Replace("qui", "ki").Replace("gue", "ge").Replace("gui", "gi").Replace("h", "");
        // A y that stands alone or ends a word is a vowel.
        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        text = string.Join(' ', words.Select(w => w.EndsWith('y') ? w[..^1] + "i" : w));
        int apart = 0, groups = 0;
        bool inGroup = false;
        foreach (char c in text)
        {
            if (c == ' ')
                continue;
            if (IsVowel(c))
            {
                apart++;
                groups += inGroup ? 0 : 1;
            }

            inGroup = IsVowel(c);
        }

        string last = accents.Trim().Split(' ')[^1];
        bool endsStressed = last.Length > 1 && (last[^1] is 'á' or 'é' or 'í' or 'ó' or 'ú' || (!IsVowel(Plain(last)[^1]) && last[^1] is not ('n' or 's') && last.IndexOfAny(['á', 'é', 'í', 'ó', 'ú']) < 0));
        int more = endsStressed ? 1 : 0;
        return groups + more <= 8 && apart + more >= 8;
    }

    [Fact]
    public void T_VRS_2_EveryVerseHasItsEnglishAndIsThereOnce()
    {
        Verse[] all = [.. All.SelectMany(e => new[] { e.Sung, e.Answer, e.OnlyRhymes, e.OnlyFits })];
        Assert.All(all, v => Assert.False(string.IsNullOrWhiteSpace(v.English)));
        Assert.Equal(all.Length, all.Select(v => v.First + v.Second).Distinct().Count());
        Assert.True(VerseBook.Contest.Count >= 10 && VerseBook.Decline.Count >= 6);
    }

    [Fact]
    public void T_VRS_3_TheContest()
    {
        Game game = VillageTests.New();
        VillageStop village = game.Village!;
        Assert.True(village.Choose(VillageChoice.Verses).IsDone);
        Assert.Equal((25, 3), (game.Clock.Minutes, village.Verses!.Rounds));
        var sung = new HashSet<Verse>();
        for (int round = 1; round <= 3; round++)
        {
            VerseContest verses = village.Verses!;
            Assert.Equal((round, false), (verses.Round, verses.IsDecline));
            Assert.True(sung.Add(verses.Now.Sung));
            bool isRight = round != 2;
            VillageAnswer said = village.AnswerVerse(isRight ? verses.Now.RightOne : (verses.Now.RightOne + 1) % verses.Now.Choices.Count);
            Assert.Equal(isRight, said.IsDone);
            Assert.Contains(isRight ? "BIEN DICHO" : "IT SHOULD END", said.Words);
            Assert.Equal(round == 1 ? 100 : round == 2 ? 100 : 200, game.Score.Carried);
        }

        Assert.Null(village.Verses);
        // There was no hurry, and it costs nothing more.
        Assert.Equal(25, game.Clock.Minutes);
        Assert.Equal("THE SINGER HAS HEARD YOU ALREADY", village.Choose(VillageChoice.Verses).Words);
    }

    [Fact]
    public void T_VRS_4_HarderForADrunkMan()
    {
        foreach ((double drunk, int choices, bool near) in new[] { (0.0, 3, false), (40, 3, true), (60, 4, true) })
            for (int i = 0; i < 20; i++)
            {
                var drink = new Drunkenness(GameBalance.For(Difficulty.Normal));
                drink.Add(drunk);
                Riddle riddle = new VerseDeckReader((ulong)i).Deal(i % 2 == 0, drink);
                Exchange from = All.Single(e => e.Sung == riddle.Sung);
                Assert.Equal(choices, riddle.Choices.Count);
                Assert.Equal(choices, riddle.Choices.Distinct().Count());
                Assert.Equal(from.Answer, riddle.Choices[riddle.RightOne]);
                Assert.Equal(near, riddle.Choices.Contains(from.OnlyFits));
                // No other answer rhymes and makes sense too.
                foreach (Verse other in riddle.Choices.Where(c => c != from.Answer && c != from.OnlyRhymes && c != from.OnlyFits))
                    Assert.NotEqual(from.Vowels, All.Single(e => e.Answer == other).Vowels);
            }
    }

    [Fact]
    public void T_VRS_5_TheRightOneIsNotAlwaysInTheSamePlace()
    {
        var places = new int[3];
        for (int i = 0; i < 300; i++)
            places[new VerseDeckReader((ulong)i).Deal(false, new Drunkenness(GameBalance.For(Difficulty.Normal))).RightOne]++;
        Assert.All(places, n => Assert.InRange(n, 70, 130));
    }

    /// <summary>Deals as a night with this number does.</summary>
    private sealed class VerseDeckReader(ulong seed)
    {
        private readonly object _deck = Activator.CreateInstance(typeof(Game).Assembly.GetType("ElSilbon.Core.VerseDeck")!, new SeededRandom(seed))!;

        public Riddle Deal(bool isDecline, Drunkenness drink) => (Riddle)_deck.GetType().GetMethod("Deal")!.Invoke(_deck, [isDecline, drink])!;
    }
}

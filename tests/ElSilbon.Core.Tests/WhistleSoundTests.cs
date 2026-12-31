using System.Runtime.CompilerServices;

namespace ElSilbon.Core.Tests;

public class WhistleSoundTests
{
    private static readonly double[] Scale = [523.25, 587.33, 659.25, 698.46, 783.99, 880, 987.77];

    [Fact]
    public void T_WHI_7_SevenRisingNotes()
    {
        for (int i = 0; i < 7; i++)
        {
            (int rate, double[] sound) = Read($"whistle-{i + 1}.wav");
            Assert.InRange(sound.Length / (double)rate, 0.4, 0.5);
            Assert.InRange(sound.Max(Math.Abs), 0.3, 0.95);
            // The middle, where the note is steady.
            double pitch = Pitch(sound[(sound.Length / 4)..(sound.Length * 3 / 4)], rate);
            Assert.InRange(pitch, Scale[i] * 0.99, Scale[i] * 1.01);
        }
    }

    [Fact]
    public void FootstepsAreThere()
    {
        foreach (string ground in new[] { "road", "leaves" })
            for (int i = 1; i <= 4; i++)
            {
                (int rate, double[] sound) = Read($"step-{ground}-{i}.wav");
                Assert.InRange(sound.Length / (double)rate, 0.08, 0.4);
                Assert.InRange(sound.Max(Math.Abs), 0.1, 0.95);
            }
    }

    /// <summary>For ears that have lost the high notes: the same seven, an octave lower.</summary>
    [Fact]
    public void T_WHI_7b_TheLowWhistle()
    {
        for (int i = 0; i < 7; i++)
        {
            (int rate, double[] sound) = Read($"whistle-low-{i + 1}.wav");
            Assert.InRange(sound.Length / (double)rate, 0.4, 0.5);
            double pitch = Pitch(sound[(sound.Length / 4)..(sound.Length * 3 / 4)], rate, 2);
            Assert.InRange(pitch, Scale[i] / 2 * 0.99, Scale[i] / 2 * 1.01);
        }
    }

    /// <summary>He counts to himself: whispered and grunted, on the seven notes of his whistle, two octaves lower.</summary>
    [Fact]
    public void T_SND_9_HeCountsOnTheNotesOfHisWhistle()
    {
        var clear = new Dictionary<string, double>();
        foreach (string way in new[] { "whisper", "grunt" })
            for (int i = 0; i < 7; i++)
            {
                (int rate, double[] sound) = Read($"count-{way}-{i + 1}.wav");
                // At Juan's door there is one a second, and in his hands they come faster.
                Assert.InRange(sound.Length / (double)rate, 0.3, 0.55);
                Assert.InRange(sound.Max(Math.Abs), 0.3, 0.95);
                Assert.True(Math.Abs(sound[0]) < 0.02 && Math.Abs(sound[^1]) < 0.02, $"Value: {way} {i + 1} begins or ends with a click");
                double[] middle = sound[(sound.Length / 4)..(sound.Length * 3 / 4)];
                double pitch = Pitch(middle, rate, 4);
                Assert.True(Math.Abs(pitch / (Scale[i] / 4) - 1) < 0.03, $"Value: {way} {i + 1} is at {pitch:0} Hz, not at {Scale[i] / 4:0}");
                int lag = (int)Math.Round(rate / pitch);
                double same = Enumerable.Range(0, middle.Length - lag).Sum(k => middle[k] * middle[k + lag]), all = Enumerable.Range(0, middle.Length - lag).Sum(k => middle[k] * middle[k]);
                clear[$"{way}{i}"] = same / all;
            }

        for (int i = 0; i < 7; i++)
            Assert.True(clear[$"whisper{i}"] < clear[$"grunt{i}"] - 0.15, $"Value: note {i + 1}: the whisper is {clear[$"whisper{i}"]:0.00} clear and the grunt {clear[$"grunt{i}"]:0.00}");
    }

    [Fact]
    public void T_SND_4_AllSoundsAreThere()
    {
        string[] names =
        [
            .. from i in Enumerable.Range(1, 7) from low in new[] { "", "low-" } select $"whistle-{low}{i}",
            "whip", "garrocha", "chili", "struggle", "bark-1", "bark-2", "growl", "bone", "hoof-1", "hoof-2", "river", "rain", "thunder", "coin", "glass", "stamp", "harp",
            .. Enum.GetValues<AnimalKind>().Select(k => $"animal-{k.ToString().ToLowerInvariant()}"),
        ];
        foreach (string name in names)
            Assert.InRange(Read($"{name}.wav").Sound.Max(Math.Abs), 0.1, 0.95);

        // The tune: in three-four time, as long as the list says, never silent for long, and with no gap or click where it begins again.
        (int rate, double[] harp) = Read("harp.wav");
        Assert.InRange(HarpTune.Seconds, 14, 20);
        Assert.Equal(HarpTune.Seconds, harp.Length / (double)rate, 3);
        Assert.True(Math.Abs(harp[^1] - harp[0]) < 0.05, "Value: a click where it begins again");
        for (int at = 0; at + rate / 2 <= harp.Length; at += rate / 4)
            Assert.True(harp[at..(at + rate / 2)].Max(Math.Abs) > 0.03, $"Value: silent at {at / (double)rate:0.0} s");
        // Each note of the list is heard when the list says so: the sound swells there.
        int swells = HarpTune.Melody.Count(n =>
        {
            int at = (int)(n.At * rate), window = rate / 50;
            double Strength(int from) => Enumerable.Range(0, window).Sum(i => Math.Pow(harp[(from + i + harp.Length) % harp.Length], 2));
            return Strength(at) > Strength(at - window);
        });
        Assert.True(swells >= HarpTune.Melody.Count * 0.9, $"Value: only {swells} of {HarpTune.Melody.Count} notes begin where the list says");
        Assert.Equal(HarpTune.Melody.Select(n => n.At).Order(), HarpTune.Melody.Select(n => n.At));
        // Within the reach of a small harp, and all on the notes of its scale.
        Assert.All(HarpTune.Melody.Concat(HarpTune.Bass), n => Assert.InRange(n.Pitch, 36, 91));
        Assert.All(HarpTune.Bass.GroupBy(n => (int)(n.At / HarpTune.BarSeconds + 1e-6)), bar => Assert.Equal(3, bar.Count()));
    }

    private static double Pitch(double[] x, int rate, int lower = 1)
    {
        double Match(int lag) => Enumerable.Range(0, x.Length - lower * rate / 400).Sum(i => x[i] * x[i + lag]);
        int best = Enumerable.Range(lower * rate / 1200, lower * rate / 450 - lower * rate / 1200).MaxBy(Match);
        // What repeats after one swing repeats after two as well: the shorter one is the note.
        int half = Enumerable.Range(best / 2 - 2, 5).MaxBy(Match);
        if (half >= lower * rate / 1200 && Match(half) > 0.85 * Match(best))
            best = half;
        double a = Match(best - 1), b = Match(best), c = Match(best + 1);
        return rate / (best + (a - c) / (2 * (a - 2 * b + c)));
    }

    private static (int Rate, double[] Sound) Read(string name, [CallerFilePath] string here = "")
    {
        byte[] data = File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(here)!, "../../src/ElSilbon.Game/sounds", name));
        var sound = new double[(data.Length - 44) / 2];
        for (int i = 0; i < sound.Length; i++)
            sound[i] = BitConverter.ToInt16(data, 44 + i * 2) / 32768.0;
        return (BitConverter.ToInt32(data, 24), sound);
    }
}

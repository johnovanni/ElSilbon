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

    private static double Pitch(double[] x, int rate)
    {
        double Match(int lag) => Enumerable.Range(0, x.Length - rate / 400).Sum(i => x[i] * x[i + lag]);
        int best = Enumerable.Range(rate / 1200, rate / 450 - rate / 1200).MaxBy(Match);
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

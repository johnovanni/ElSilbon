namespace ElSilbon.Core.Tests;

public class SeededRandomTests
{
    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("jungle")]
    [InlineData("123456789012345678901234567890123456789012345678901234567890")]
    [InlineData("ñ")]
    [InlineData("")]
    public void T_CTL_4_AnySeedText(string text)
    {
        ulong seed = SeededRandom.SeedFrom(text);
        Assert.Equal(seed, SeededRandom.SeedFrom(text));
        Assert.Equal(seed, SeededRandom.SeedFrom($"  {text} "));
        Assert.InRange(new SeededRandom(seed).NextDouble(), 0, 1);
    }

    [Fact]
    public void DifferentTextsGiveDifferentSeeds() =>
        Assert.NotEqual(SeededRandom.SeedFrom("jungle"), SeededRandom.SeedFrom("jungla"));

    [Fact]
    public void Random_IsFixedForever()
    {
        // SplitMix64's published first outputs for seed 1234567.
        var random = new SeededRandom(1234567);
        Assert.Equal((6457827717110365317UL >> 11) * (1.0 / (1UL << 53)), random.NextDouble());
        Assert.Equal((3203168211198807973UL >> 11) * (1.0 / (1UL << 53)), random.NextDouble());
        Assert.Equal((9817491932198370423UL >> 11) * (1.0 / (1UL << 53)), random.NextDouble());
    }

    [Fact]
    public void Range_StaysInside()
    {
        var random = new SeededRandom(1);
        for (int i = 0; i < 10_000; i++)
            Assert.InRange(random.Range(-2, 3), -2, 3);
    }

    [Fact]
    public void Fork_DependsOnNameAndNotOnWhatWasDrawnBefore()
    {
        var a = new SeededRandom(9);
        double before = a.Fork("roads").NextDouble();
        a.NextDouble();
        Assert.Equal(before, a.Fork("roads").NextDouble());
        Assert.NotEqual(before, a.Fork("plants").NextDouble());
    }
}

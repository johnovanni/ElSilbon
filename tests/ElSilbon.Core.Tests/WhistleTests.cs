namespace ElSilbon.Core.Tests;

public class WhistleTests
{
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    private static WhistleReading At(double distance, double bearing = 0, double heading = 0) =>
        WhistleModel.Read(Vec2.FromHeading(heading + bearing) * distance, new Vec2(0, 0), heading, B);

    [Fact]
    public void T_WHI_1_LevelsAndLoudness()
    {
        (double, WhistleLevel)[] expected =
        [
            (401, WhistleLevel.None), (400, WhistleLevel.Loud), (251, WhistleLevel.Loud), (250, WhistleLevel.Medium),
            (121, WhistleLevel.Medium), (120, WhistleLevel.Faint), (40, WhistleLevel.Faint), (39, WhistleLevel.Silent),
        ];
        foreach ((double distance, WhistleLevel level) in expected)
            Assert.Equal(level, At(distance).Level);
        Assert.Equal(1, At(400).Loudness, 6);
        Assert.Equal(0, At(401).Loudness);
        Assert.Equal(0, At(39).Loudness);
        for (double d = 399; d >= 40; d--)
            Assert.True(At(d).Loudness < At(d + 1).Loudness && At(d).Loudness > 0.1);
    }

    [Fact]
    public void T_WHI_2_Directions()
    {
        for (int h = 0; h < 8; h++)
        {
            double heading = h * Math.PI / 4;
            Assert.Equal(Direction.Ahead, At(100, 0, heading).Direction);
            Assert.Equal(Direction.Right, At(100, Math.PI / 2, heading).Direction);
            Assert.Equal(Direction.Behind, At(100, Math.PI, heading).Direction);
            Assert.Equal(Direction.Left, At(100, -Math.PI / 2, heading).Direction);
            Assert.Equal(Direction.Ahead, At(100, 0.7, heading).Direction);
            Assert.Equal(Direction.Right, At(100, 0.87, heading).Direction);
        }

        Assert.Equal("WHISTLE: faint, straight ahead", Captions.Whistle(At(100), Direction.Ahead, false, Difficulty.Normal).Main);
        Assert.Equal("WHISTLE: faint, to your right", Captions.Whistle(At(100, 1.5), Direction.Ahead, false, Difficulty.Normal).Main);
        Assert.Equal("WHISTLE: loud, behind you", Captions.Whistle(At(300, 3), Direction.Ahead, false, Difficulty.Normal).Main);
        Assert.Equal("WHISTLE: softer, to your left", Captions.Whistle(At(200, -1.5), Direction.Ahead, false, Difficulty.Normal).Main);
        Assert.Equal("WHISTLE: medium, to your left", Captions.Whistle(At(200, -1.5), Direction.Ahead, true, Difficulty.Normal).Main);
        Assert.Equal("", Captions.Whistle(At(500), Direction.Ahead, false, Difficulty.Easy).Main);
    }

    [Fact]
    public void T_WHI_3_Silence()
    {
        Assert.Equal("WHISTLE: faint, behind you", Captions.Whistle(At(50, Math.PI), Direction.Behind, false, Difficulty.Normal).Main);
        foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
        {
            CaptionText silent = Captions.Whistle(At(39, 0), Direction.Behind, false, difficulty);
            Assert.Equal("THE WHISTLE HAS STOPPED. RUN OR HIDE!", silent.Main);
            Assert.Equal("Last heard: behind you.", silent.Detail);
        }
    }

    [Fact]
    public void T_WHI_4_OnlyEasyExplains()
    {
        foreach ((double distance, bool away, string detail) in new[]
                 {
                     (300.0, false, "He is far away."), (200, false, "He is coming closer."), (200, true, "He is moving off."),
                     (100, false, "He is NEAR."),
                 })
        {
            Assert.Equal(detail, Captions.Whistle(At(distance), Direction.Ahead, away, Difficulty.Easy).Detail);
            Assert.Equal("", Captions.Whistle(At(distance), Direction.Ahead, away, Difficulty.Normal).Detail);
            Assert.Equal("", Captions.Whistle(At(distance), Direction.Ahead, away, Difficulty.Hard).Detail);
        }
    }
}

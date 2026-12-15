namespace ElSilbon.Core.Tests;

public class GameClockTests
{
    [Theory]
    [InlineData(Difficulty.Easy, 45)]
    [InlineData(Difficulty.Normal, 35)]
    [InlineData(Difficulty.Hard, 30)]
    public void T_JRN_6_NightLength(Difficulty difficulty, int realMinutes)
    {
        var clock = new GameClock(GameBalance.For(difficulty), 0);
        for (int i = 0; i < realMinutes * 3600 - 120; i++)
            clock.Advance(1 / 60.0);
        Assert.False(clock.IsDawn);
        for (int i = 0; i < 121; i++)
            clock.Advance(1 / 60.0);
        Assert.True(clock.IsDawn);
        Assert.Equal("5:30 AM", clock.Text);
    }

    [Theory]
    [InlineData(0, "7:00 PM")]
    [InlineData(299, "11:59 PM")]
    [InlineData(300, "12:00 AM")]
    [InlineData(360, "1:00 AM")]
    [InlineData(365, "1:05 AM")]
    public void ClockText(int startMinute, string expected) =>
        Assert.Equal(expected, new GameClock(GameBalance.For(Difficulty.Normal), startMinute).Text);
}

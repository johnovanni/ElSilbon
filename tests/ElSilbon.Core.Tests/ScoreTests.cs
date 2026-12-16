namespace ElSilbon.Core.Tests;

public class ScoreTests
{
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    [Fact]
    public void T_PTS_1_HomeAndNotHome()
    {
        ScoreKeeper Night()
        {
            var score = new ScoreKeeper(B);
            score.ReachVillage();
            score.ReachVillage();
            Assert.Equal([300, 300, 300, 300, 300, 0], Enumerable.Range(0, 6).Select(_ => score.DriveOff()));
            return score;
        }

        ScoreKeeper home = Night();
        home.ReachHome(30.9);
        Assert.Equal(500 + 1500 + 3000 + 150, home.Total);

        ScoreKeeper failed = Night();
        failed.Fail();
        Assert.Equal(1000, failed.Total);
    }

    [Fact]
    public void T_VIL_6_CarriedPoints()
    {
        ScoreKeeper Carrying()
        {
            var score = new ScoreKeeper(B);
            score.Carry(750);
            Assert.Equal((750, 0), (score.Carried, score.Total));
            return score;
        }

        ScoreKeeper village = Carrying(), caught = Carrying(), home = Carrying();
        Assert.Equal(750, village.ReachVillage());
        Assert.Equal((0, 1000), (village.Carried, village.Total));
        caught.Fail();
        Assert.Equal((0, 750, 0), (caught.Carried, caught.Lost, caught.Total));
        home.ReachHome(0);
        Assert.Equal((0, 3750), (home.Carried, home.Total));
    }

    [Fact]
    public void T_DRK_1_DrinkWearsOffWhileTraveling()
    {
        var drink = new Drunkenness(B);
        drink.Add(50);
        for (int i = 0; i < 50 * 60; i++)
            drink.WearOff(1 / 60.0);
        Assert.Equal(40, drink.Level, 6);
        drink.Add(-60);
        Assert.Equal(0, drink.Level);
        drink.Add(99);
        Assert.False(drink.IsAsleep);
        drink.Add(20);
        Assert.Equal((100.0, true), (drink.Level, drink.IsAsleep));
        drink.Wake();
        Assert.Equal((50.0, false), (drink.Level, drink.IsAsleep));
    }

    [Theory]
    [InlineData(0, 120, 15)]
    [InlineData(50, 180, 15)]
    [InlineData(60, 192, 15)]
    [InlineData(61, 193.2, 10)]
    [InlineData(100, 240, 10)]
    public void T_DRK_3_DrinkAttractsHimAndTakesBreath(double level, double hunts, double runs)
    {
        var drink = new Drunkenness(B);
        drink.Add(level);
        var him = new Silbon(new Vec2(0, 1000), WorldGenerator.Create(1, 2), B, new SeededRandom(1));
        Assert.Equal(hunts, him.HuntDistance(new SilbonSenses(default, 0, false, false, false, 999, 250, drink.Lure)), 6);
        Assert.Equal(runs, drink.RunSeconds);
    }

    [Fact]
    public void T_DRK_3b_OutOfBreathSooner()
    {
        World world = WorldGenerator.Create(1, 2);
        var jungle = new JungleGenerator(world, B);
        double RunsFor(double seconds)
        {
            var player = new Player(world.Stretches[0].Main.PointAt(300), world.Stretches[0].Main.HeadingAt(300));
            for (double t = 0; ; t += 1 / 60.0)
            {
                player.Step(new PlayerInput(1, 0, 0, true), world, jungle, B, 1 / 60.0, seconds);
                if (!player.IsRunning || player.IsOutOfBreath)
                    return t;
            }
        }

        Assert.Equal(15, RunsFor(15), 1);
        Assert.Equal(10, RunsFor(10), 1);
    }
}

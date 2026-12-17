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
    public void T_DRK_1_DrinkWearsOffByTheClockOfTheNight()
    {
        var drink = new Drunkenness(B);
        drink.Add(20);
        drink.WearOff(60);
        Assert.Equal(10, drink.Level, 6);
        drink.WearOff(90);
        Assert.Equal(0, drink.Level);
        drink.Add(99);
        Assert.False(drink.IsAsleep);
        drink.Add(20);
        Assert.Equal((100.0, true), (drink.Level, drink.IsAsleep));
        // The same while walking, on every difficulty.
        foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
        {
            Game game = new(GameOptions.Short("sober up", difficulty, 0, false));
            game.Drink.Add(60);
            for (int i = 0; i < 60 * 240; i++)
                game.Advance(Game.StepSeconds, default);
            Assert.Equal(60 - game.Clock.Minutes / 6, game.Drink.Level, 3);
            Assert.True(game.Clock.Minutes > 50);
        }
    }

    [Theory]
    [InlineData(0, 120, 15, 3.5, 1, 1, 1)]
    [InlineData(29, 154.8, 15, 4.225, 1.0435, 1.145, 1)]
    [InlineData(30, 156, 10, 4.25, 1.045, 1.15, 1)]
    [InlineData(50, 180, 10, 4.75, 1.075, 1.25, 1.5)]
    [InlineData(100, 240, 10, 6, 1.15, 1.5, 1.5)]
    public void T_DRK_3_DrinkWeakensJuanAndMakesHimGrow(double level, double hunts, double runs, double height, double speed, double strength, double time)
    {
        var drink = new Drunkenness(B);
        drink.Add(level);
        var him = new Silbon(new Vec2(0, 1000), WorldGenerator.Create(1, 2), B, new SeededRandom(1));
        Assert.Equal(hunts, him.HuntDistance(new SilbonSenses(default, 0, false, false, false, 999, 250, drink.Share)), 6);
        Assert.Equal((runs, time), (drink.RunSeconds, drink.TimeFactor));
        Assert.Equal(height, drink.HisHeight, 6);
        Assert.Equal(speed, drink.HisSpeed, 6);
        Assert.Equal(strength, drink.HisStrength, 6);
    }

    [Fact]
    public void T_DRK_3c_AHorseAlwaysOutrunsHimAndHeNeverHuntsWhereHeAppears()
    {
        foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
        {
            GameBalance b = GameBalance.For(difficulty);
            Assert.True(b.HuntMost * (1 + b.HisSpeedMore) < b.HorseSpeed - 0.2);
            var him = new Silbon(new Vec2(0, 1000), WorldGenerator.Create(1, 2), b, new SeededRandom(1));
            Assert.True(him.HuntDistance(new SilbonSenses(default, 0, false, false, false, 999, 250, 1)) < b.AppearNearest);
        }
    }

    /// <summary>He hunts a runner on a long road without villages.</summary>
    [Fact]
    public void T_DRK_3d_HeIsFasterWhenJuanIsDrunk()
    {
        double After(double drunk)
        {
            World world = WorldGenerator.Create(3, 2);
            RoadPath road = world.Stretches[0].Main;
            var him = new Silbon(road.PointAt(400), world, B, new SeededRandom(1));
            for (int i = 0; i < 60 * 20; i++)
                him.Step(new SilbonSenses(road.PointAt(him.State == SilbonStateKind.Hunting ? road.Nearest(him.Position).Along + 60 : 460), 0, false, false, false, 999, 250, drunk), 1 / 60.0);
            Assert.Equal(SilbonStateKind.Hunting, him.State);
            return road.Nearest(him.Position).Along - 400;
        }

        Assert.InRange(After(1) / After(0), 1.1, 1.2);
    }

    [Fact]
    public void T_DRK_3e_HisGripIsStrongerWhenJuanIsDrunk()
    {
        double Grip(double strength)
        {
            var fight = new Fight(B, new SeededRandom(5)) { Strength = strength };
            double before = 0;
            while (true)
            {
                before = fight.Grip;
                if (fight.Step(1 / 60.0) is not null)
                    return fight.Grip - before;
            }
        }

        Assert.Equal(B.ClosedGrip * 0.5, Grip(1.5) - Grip(1), 6);
    }

    [Fact]
    public void T_DRK_4_ADrunkManWeavesAndFalls()
    {
        (double Off, int Falls, double Meters) Walk(double drunk, bool runs)
        {
            double off = 0, meters = 0;
            int falls = 0;
            for (int n = 0; n < 4; n++)
            {
                Game game = new(GameOptions.Short($"weave {n}", Difficulty.Normal, 0, false));
                game.Drink.Add(drunk);
                RoadPath road = game.World.Stretches[0].Main;
                for (int i = 0; i < 60 * 60; i++)
                {
                    Vec2 before = game.Player.Position;
                    bool wasDown = game.Player.IsDown;
                    game.Advance(Game.StepSeconds, new PlayerInput(1, 0, 0, runs));
                    if (wasDown && game.Player.IsDown)
                        Assert.Equal(before, game.Player.Position);
                    off = Math.Max(off, road.Nearest(game.Player.Position).Distance);
                    meters += game.Player.Position.DistanceTo(before);
                    falls += game.TakeEvents().Count(e => e is Stumbled);
                }
            }

            return (off, falls, meters);
        }

        (double soberOff, int none, double far) = Walk(0, true);
        Assert.True(soberOff < 1.5 && none == 0);
        Assert.InRange(Walk(45, false).Off, 0, 1.5);
        Assert.True(Walk(90, false) is { Off: > 1, Falls: 0 }, "Value: he walks straight, or falls when he only walks");
        (_, int fell, double less) = Walk(95, true);
        Assert.True(fell >= 2 && less < far, $"Value: fell {fell} times in four minutes");
        Assert.Equal(0, Walk(65, true).Falls);
    }

    /// <summary>He stands among the bushes for an hour of the game, and is as drunk all the time.</summary>
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(45, 0, 0)]
    [InlineData(60, 45, 110)]
    [InlineData(99, 95, 190)]
    public void T_DRK_4b_ADrunkManCannotStandStill(double drunk, int least, int most)
    {
        Game game = new(GameOptions.Short("sway", Difficulty.Easy, 0, false));
        Vec2 road = game.World.Stretches[0].Main.PointAt(500);
        Vec2 bush = game.Jungle.Near(road, 40).Where(p => p.Kind == PlantKind.Bush && game.World.TerrainAt(p.Position) == Terrain.Jungle).MinBy(p => p.Position.DistanceTo(road))!.Position;
        typeof(Player).GetMethod("StepTo", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(game.Player, [bush, null]);
        int rustled = 0, hidden = 0;
        for (int i = 0; i < 60 * 60 * 40 && game.Status == GameStatus.Playing; i++)
        {
            game.Drink.Add(drunk - game.Drink.Level);
            game.Advance(Game.StepSeconds, default);
            hidden += game.Player.IsHidden ? 1 : 0;
            foreach (GameEvent e in game.TakeEvents())
                if (e is Rustled)
                {
                    rustled++;
                    Assert.False(game.Player.IsHidden);
                }
        }

        Assert.InRange(rustled, least, most);
        // And a moment later he is hidden again.
        Assert.True(hidden > 60 * 60 * 38 * 0.85);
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

using Xunit.Abstractions;

namespace ElSilbon.Core.Tests;

public class FightTests(ITestOutputHelper output)
{
    private const double Dt = Game.StepSeconds;

    private static Game Held(string seed = "held", Difficulty difficulty = Difficulty.Normal)
    {
        for (int i = 0; ; i++)
        {
            Game game = new(new GameOptions($"{seed} {i}", difficulty));
            var walker = new Walker();
            walker.Play(game, g => g.Paused = g.Fight is not null, untilPaused: true);
            game.Paused = false;
            game.TakeEvents();
            if (game.Fight is not null)
                return game;
        }
    }

    private static PlayerInput Press(PlayerActions what) => new(0, 0, 0, false, what);

    private static (double Grip, double Courage) Read(Game g) => (g.Fight!.Grip, g.Silbon.Courage);

    private static void Wait(Game game, double seconds)
    {
        for (int i = 0; i < Math.Round(seconds / Dt); i++)
            game.Advance(Dt, default);
    }

    /// <summary>What this press changes, beside the rise of the grip in the same step.</summary>
    private static (double Grip, double Courage) Change(Game game, PlayerActions what)
    {
        (double grip, double courage) = Read(game);
        game.Advance(Dt, Press(what));
        return (Math.Round(game.Fight!.Grip - grip - game.Balance.GripPerSecond * Dt, 6), Math.Round(game.Silbon.Courage - courage, 6));
    }

    private static void WaitForRing(Game game, bool inside)
    {
        for (int i = 0; i < 300 && game.Fight!.IsInRing != inside; i++)
            game.Advance(Dt, default);
        Assert.Equal(inside, game.Fight!.IsInRing);
    }

    [Theory]
    [InlineData(Difficulty.Easy, 14.3)]
    [InlineData(Difficulty.Normal, 10)]
    [InlineData(Difficulty.Hard, 8.33)]
    public void T_FIG_1_HeldAndCaptured(Difficulty difficulty, double seconds)
    {
        Game game = Held(difficulty: difficulty);
        Vec2 place = game.Player.Position;
        double time = 0;
        while (game.Status == GameStatus.Playing)
        {
            game.Advance(Dt, new PlayerInput(1, 1, 0.1, true));
            time += Dt;
        }

        Assert.Equal(GameStatus.Captured, game.Status);
        Assert.InRange(time, seconds - 0.1, seconds + 0.1);
        // Held fast, and face to face.
        Assert.Equal(place, game.Player.Position);
        Assert.Equal(0, Vec2.WrapAngle(place.HeadingTo(game.Silbon.Position) - game.Player.Heading), 2);
        Assert.Equal(1, game.Fight!.Grip / 100, 6);
    }

    [Fact]
    public void T_FIG_1b_CourageComesBackWhenNothingHurtsHim()
    {
        Game game = Held();
        game.Belongings.AddChili(1);
        Assert.Equal(-30, Change(game, PlayerActions.Chili).Courage);
        Assert.Equal(0, game.Fight!.Grip, 1);
        Wait(game, 2.4);
        Assert.Equal(70, game.Silbon.Courage, 6);
        Wait(game, 2.1);
        Assert.Equal(74, game.Silbon.Courage, 1);
    }

    [Fact]
    public void T_FIG_1c_LostIsLostEvenWithADogOnHim()
    {
        var fight = new Fight(GameBalance.For(Difficulty.Hard));
        while (fight.Grip < 100)
            fight.Step(Dt);
        fight.Loosen(2);
        Assert.True(fight.IsLost);
    }

    [Fact]
    public void T_FIG_2_OneStruggleASecond()
    {
        Game game = Held();
        game.Belongings.LoseWeapons();
        Wait(game, 1);
        double courage = game.Silbon.Courage;
        for (int i = 0; i < 10; i++)
        {
            game.Advance(Dt, Press(PlayerActions.Strike));
            Wait(game, 0.08);
        }

        Assert.Equal(courage - 2, game.Silbon.Courage, 6);
        Wait(game, 0.1);
        Assert.Equal((-3, -2), Change(game, PlayerActions.Strike));
    }

    [Fact]
    public void T_FIG_3_TheWhipAndTheRing()
    {
        Game game = Held();
        WaitForRing(game, true);
        WaitForRing(game, false);
        Assert.Equal((-6, -7), Change(game, PlayerActions.Strike));
        Assert.True(game.TakeEvents().OfType<Struck>().Single() is { Kind: DefenseKind.Whip, IsTimed: false, Caption: "YOU HIT HIM! HIS COURAGE IS 93" });
        Wait(game, 1.4);
        Assert.Equal((0, 0), Change(game, PlayerActions.Strike));
        Wait(game, 0.1);
        WaitForRing(game, true);
        Assert.Equal((-12, -14), Change(game, PlayerActions.Strike));
        Assert.True(game.TakeEvents().OfType<Struck>().Single() is { Kind: DefenseKind.Whip, IsTimed: true });
    }

    [Fact]
    public void T_FIG_3b_TheRingIsFairToTheEye()
    {
        // Long enough to see and press: people need about a quarter of a second.
        var fight = new Fight(GameBalance.For(Difficulty.Hard));
        double inside = 0, first = -1;
        for (int i = 0; i < 60 * 16; i++)
        {
            fight.Step(Dt);
            inside += fight.IsInRing ? Dt : 0;
            if (first < 0 && fight.IsInRing)
                first = i * Dt;
            Assert.InRange(fight.SackSwing, -1, 1);
        }

        Assert.InRange(inside / 10, 0.4, 0.55);
        Assert.InRange(first, 0.5, 1);
    }

    [Fact]
    public void T_FIG_4_TheCatONineTailsWearsOut()
    {
        Game game = Held(difficulty: Difficulty.Easy);
        game.Belongings.TakeCatONineTails();
        Assert.Equal(DefenseKind.CatONineTails, game.Belongings.InHand);
        for (int i = 8; i > 1; i--)
        {
            Assert.Equal(i, game.Belongings.CatStrikes);
            (double grip, double before) = Read(game);
            Change(game, PlayerActions.Strike);
            Assert.Equal(before - 14, game.Silbon.Courage, 6);
            Assert.InRange(game.Fight!.Grip, 0, grip);
            Wait(game, 1.9);
            before = game.Silbon.Courage;
            Change(game, PlayerActions.Strike);
            Assert.Equal(before, game.Silbon.Courage, 6);
            Wait(game, 0.1);
        }

        game.TakeEvents();
        game.Advance(Dt, Press(PlayerActions.Strike));
        Assert.Contains(game.TakeEvents(), e => e.Caption == "THE CAT-O'-NINE-TAILS IS WORN OUT");
        Assert.Equal((0, DefenseKind.Whip), (game.Belongings.CatStrikes, game.Belongings.InHand));
    }

    [Fact]
    public void T_FIG_5_Chili()
    {
        Game game = Held();
        Assert.Equal(5, Enumerable.Range(0, 6).Sum(_ => game.Belongings.AddChili(1)));
        Wait(game, 3.5);
        Assert.Equal((-30, -30), Change(game, PlayerActions.Chili));
        Assert.Equal(4, game.Belongings.Chili);
        for (int i = 4; i > 0; i--)
            game.Belongings.SpendChili();
        Wait(game, 1.2);
        game.TakeEvents();
        Assert.Equal((0, 0), Change(game, PlayerActions.Chili));
        Assert.Equal("YOU HAVE NO CHILI", game.TakeEvents().OfType<Refused>().Single().Caption);
    }

    [Fact]
    public void T_FIG_6_Reach()
    {
        foreach ((PlayerActions what, double distance, double courage) in new[]
                 {
                     (PlayerActions.Strike, 5.0, 93.0), (PlayerActions.Strike, 6, 100), (PlayerActions.Chili, 12, 70), (PlayerActions.Chili, 13, 100),
                 })
        {
            GameBalance b = GameBalance.For(Difficulty.Normal);
            var have = new Belongings(b);
            have.AddChili(1);
            var him = new Silbon(new Vec2(0, distance), WorldGenerator.Create(1, 1, b), b, new SeededRandom(1));
            var defending = new Defending(have, b);
            GameEvent e = defending.Press(what, him, null, distance).Single();
            Assert.Equal(courage, him.Courage);
            Assert.Equal(courage < 100, e is Struck);
            Assert.Equal(courage < 100 && what == PlayerActions.Chili ? 0 : 1, have.Chili);
            // A try that can't reach him costs no time.
            Assert.Equal(courage == 100, defending.IsReady);
        }
    }

    [Fact]
    public void T_FIG_9b_OnePressCountsOnce()
    {
        Game game = Held();
        // Frames too short for a step, and then a long one.
        double before = game.Silbon.Courage;
        game.Advance(Dt / 4, Press(PlayerActions.Strike));
        Assert.Equal(before, game.Silbon.Courage);
        for (int i = 0; i < 4; i++)
            game.Advance(Dt / 2, default);
        Assert.True(game.Silbon.Courage < before);
        before = game.Silbon.Courage;
        for (int i = 0; i < 20; i++)
            game.Advance(0.1, default);
        Assert.True(game.Silbon.Courage >= before);
    }

    /// <param name="timed">The share of strikes that hit the ring.</param>
    private static (bool Won, double Share) Play(int seed, Difficulty difficulty, double timed, bool whip = true)
    {
        GameBalance b = GameBalance.For(difficulty);
        var random = new SeededRandom((ulong)seed);
        var him = new Silbon(new Vec2(0, 2), WorldGenerator.Create(1, 1, b), b, new SeededRandom(1));
        var fight = new Fight(b);
        var have = new Belongings(b);
        if (!whip)
            have.LoseWeapons();
        var defending = new Defending(have, b);
        var aim = new Aim(timed, random, b);
        int strikes = 0, inRing = 0;
        while (!fight.IsLost && him.Courage > 0)
        {
            him.Recover(Dt);
            fight.Step(Dt);
            defending.Step(Dt);
            if (whip ? !aim.Step(Dt, defending.IsReady) : !defending.IsReady)
                continue;
            strikes++;
            inRing += defending.Press(PlayerActions.Strike, him, fight, 2).OfType<Struck>().Single().IsTimed ? 1 : 0;
        }

        return (him.Courage <= 0, inRing / (double)strikes);
    }

    [Fact]
    public void T_FIG_7_WhoWins()
    {
        foreach (Difficulty d in Enum.GetValues<Difficulty>())
        {
            // People of every skill, sorted by how many of their strikes were in the ring.
            (bool Won, double Share)[] fights = [.. Enumerable.Range(0, 6000).Select(i => Play(i, d, i % 101 / 100.0))];
            double Rate(double from, double to) => fights.Where(f => f.Share >= from && f.Share < to).Average(f => f.Won ? 1.0 : 0);
            output.WriteLine($"FIGHTS {d}, by share in the ring: " + string.Join(", ", Enumerable.Range(0, 10).Select(i => i / 10.0)
                .Where(x => fights.Count(f => f.Share >= x && f.Share < x + 0.1) > 20).Select(x => $"{x:P0}-{x + 0.1:P0}: {Rate(x, x + 0.1):P0}")));
            if (d == Difficulty.Easy)
                Assert.True(Rate(0, 1.1) > 0.99);
            if (d != Difficulty.Normal)
                continue;
            // One strike in three is about where it turns.
            Assert.InRange(Rate(0, 0.2), 0, 0.05);
            Assert.InRange(Rate(0.25, 0.4), 0.3, 0.95);
            Assert.InRange(Rate(0.4, 1.1), 0.95, 1);
        }

        Assert.DoesNotContain(Enumerable.Range(0, 400), i => Play(i, Difficulty.Normal, 0, whip: false).Won);
        Assert.DoesNotContain(Enumerable.Range(0, 400), i => Play(i, Difficulty.Easy, 0, whip: false).Won);
    }

    [Fact]
    public void T_FIG_8_DrivenOffAndGone()
    {
        for (int seed = 0; seed < 12; seed++)
        {
            Game game = Held($"gone {seed}");
            game.Silbon.Frighten(100);
            game.Advance(Dt, default);
            Assert.Null(game.Fight);
            Assert.Contains(game.TakeEvents(), e => e is DrivenAway);
            Assert.Equal(GameStatus.Playing, game.Status);
            var walker = new Walker();
            double gone = 0;
            walker.Play(game, g =>
            {
                gone += ComputerPlayer.Frame;
                double distance = g.Silbon.Position.DistanceTo(g.Player.Position);
                if (gone > 12 && gone < 120)
                    Assert.True(distance >= 495, $"Value: {distance:0} m after {gone:0} s");
                if (gone < 120)
                    Assert.Equal(WhistleLevel.None, g.Whistle.Level);
                g.Paused = gone > 125 && g.Whistle.Level != WhistleLevel.None;
            }, untilPaused: true);
            Assert.True(game.Status == GameStatus.Home || (gone > 120 && game.Silbon.Courage == 100), $"Value: {game.Status} after {gone}");
            Assert.True(game.Whistle.Level is WhistleLevel.None or WhistleLevel.Loud);
        }
    }

    [Fact]
    public void T_FIG_8b_HeFleesRoundAVillage()
    {
        GameBalance b = GameBalance.For(Difficulty.Normal);
        World world = WorldGenerator.Create(3, 2, b);
        Vec2 village = world.Places[1].Position;
        for (int i = 0; i < 12; i++)
        {
            // The player, then him, then the village, all in line or nearly so.
            Vec2 toward = Vec2.FromHeading(i * Math.PI / 6);
            var him = new Silbon(village - toward * 110 + new Vec2(i % 3 - 1, 0), world, b, new SeededRandom(1));
            Vec2 player = village - toward * 113;
            him.Frighten(100);
            for (int k = 0; k < 60 * 25; k++)
            {
                him.Step(new SilbonSenses(player, 0, false, false, false, 999, 250), Dt);
                Assert.True(him.Position.DistanceTo(village) >= b.LampReach + b.VillageLimit - 0.01, $"Value: among the lamps after {k * Dt:0.0} s");
            }

            Assert.True(him.Position.DistanceTo(player) >= 495, $"Value: {him.Position.DistanceTo(player):0} m");
        }
    }

    [Fact]
    public void T_WHI_3d_WordsInStage2() =>
        Assert.Equal("THE WHISTLE HAS STOPPED. RUN, HIDE OR FIGHT!",
            Captions.Whistle(new(WhistleLevel.Silent, Direction.Behind, 3, 0), Direction.Behind, false, Difficulty.Normal).Main);
}

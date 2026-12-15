using Xunit.Abstractions;

namespace ElSilbon.Core.Tests;

public class GameTests(ITestOutputHelper output)
{
    private static readonly PlayerInput Walk = new(1, 0, 0, false);

    private static Game New(string seed = "1", Difficulty difficulty = Difficulty.Normal, bool silbon = true) =>
        new(new GameOptions(seed, difficulty, SilbonOn: silbon));

    [Fact]
    public void T_GEN_1_SameKeysSameGame()
    {
        static string Play()
        {
            Game game = New("1234");
            var keys = new SeededRandom(8);
            var log = new System.Text.StringBuilder();
            PlayerInput input = Walk;
            for (int i = 0; i < 10 * 60 * 30; i++)
            {
                if (i % 20 == 0)
                    input = new PlayerInput(keys.NextDouble() < 0.9 ? 1 : 0, (int)keys.Range(-1.4, 1.4), 0, keys.NextDouble() < 0.5);
                game.Advance(1 / 30.0, input);
                foreach (GameEvent e in game.TakeEvents())
                    log.Append(e);
                log.Append(game.Player.Position).Append(game.Silbon.Position).Append(game.Clock.Minutes);
            }

            return log.ToString();
        }

        Assert.Equal(Play(), Play());
    }

    [Fact]
    public void T_GEN_5_ReachesHome()
    {
        Game game = New(silbon: false);
        var events = new List<GameEvent>();
        Assert.Equal(GameStatus.Home, new Walker().Play(game, g => events.AddRange(g.TakeEvents())));
        Assert.Single(events.OfType<VillageReached>());
        Assert.Equal(GameStatus.Home, Assert.Single(events.OfType<Ended>()).Status);
        Assert.Empty(events.OfType<WhistleNote>());
        Assert.InRange(game.Route.Count, 100, 200);
        Vec2 end = game.Player.Position;
        game.Advance(0.1, Walk);
        Assert.Equal(end, game.Player.Position);
    }

    [Fact]
    public void T_JRN_3_RoadAndTrailStartDifferently()
    {
        foreach (string seed in new[] { "1", "2", "3", "4", "5" })
        {
            Game game = New(seed);
            Assert.Equal(450, game.Silbon.Position.DistanceTo(game.Player.Position), 0);
            Stretch stretch = game.World.Stretches[0];
            bool placed = false;
            var walker = new PathWalker(stretch.Trail);
            walker.Play(game, g =>
            {
                if (placed || g.World.TerrainAt(g.Player.Position) != Terrain.Trail)
                    return;
                placed = true;
                Assert.Equal(120, g.ViewDistance);
                Assert.InRange(g.Silbon.Position.DistanceTo(g.Player.Position), 298, 302);
            });
            Assert.True(placed);
            Assert.Equal(250, New(seed).ViewDistance);
        }
    }

    private sealed class PathWalker(RoadPath path) : ComputerPlayer
    {
        protected override PlayerInput Decide(Game game)
        {
            double along = path.Nearest(game.Player.Position).Along;
            return Toward(game, game.Player.Position.HeadingTo(path.PointAt(along + 6)), false);
        }
    }

    [Fact]
    public void T_JRN_7_PauseStopsTheClock()
    {
        Game game = New();
        game.Advance(1, Walk);
        game.Paused = true;
        (double minutes, Vec2 place) = (game.Clock.Minutes, game.Player.Position);
        for (int i = 0; i < 600; i++)
            game.Advance(0.1, Walk);
        Assert.Equal(minutes, game.Clock.Minutes);
        Assert.Equal(place, game.Player.Position);
    }

    [Fact]
    public void T_JRN_8_Dawn()
    {
        Game game = New();
        var ended = new List<Ended>();
        for (int i = 0; i < 40 * 600 && game.Status == GameStatus.Playing; i++)
        {
            game.Advance(0.1, default);
            ended.AddRange(game.TakeEvents().OfType<Ended>());
        }

        Assert.Equal(GameStatus.Dawn, game.Status);
        Assert.Equal("He reached your house first.", Assert.Single(ended).Caption);
    }

    [Fact]
    public void T_SIL_11_Captured()
    {
        int captured = Enumerable.Range(0, 20).Count(i => new Walker().Play(New($"{i}", Difficulty.Hard)) == GameStatus.Captured);
        Assert.True(captured > 0);
    }

    [Fact]
    public void T_TEC_4_NoJumpAfterSleep()
    {
        Game game = New();
        double minutes = game.Clock.Minutes;
        Vec2 place = game.Player.Position;
        game.Advance(7200, Walk);
        Assert.InRange(game.Player.Position.DistanceTo(place), 0.1, 0.41);
        Assert.InRange(game.Clock.Minutes - minutes, 0.01, 0.031);
    }

    [Fact]
    public void MouseTurnIsNeverLostOrDoubled()
    {
        Game fast = New(), slow = New();
        for (int i = 0; i < 240; i++)
            fast.Advance(1 / 240.0, new PlayerInput(0, 0, 0.001, false));
        for (int i = 0; i < 15; i++)
            slow.Advance(1 / 15.0, new PlayerInput(0, 0, 0.016, false));
        fast.Advance(0.05, default);
        slow.Advance(0.05, default);
        Assert.Equal(slow.Player.Heading, fast.Player.Heading, 6);
    }

    [Fact]
    public void T_SEE_1_EverythingHeardCanBeSeen()
    {
        var seen = new Dictionary<Type, GameEvent>();
        foreach (ComputerPlayer player in new ComputerPlayer[] { new Walker(), new Hider(), new Hider(), new Walker() })
            player.Play(New($"{seen.Count}"), g =>
            {
                foreach (GameEvent e in g.TakeEvents())
                    seen[e.GetType()] = e;
            });
        Assert.Equal(
            typeof(GameEvent).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(GameEvent))).OrderBy(t => t.Name),
            seen.Keys.OrderBy(t => t.Name));
        Assert.All(seen.Values, e => Assert.True(e.HasPictureSign || !string.IsNullOrEmpty(e.Caption), e.ToString()));
    }

    [Fact]
    public void WhistleIsSevenRisingNotesEverySixSeconds()
    {
        Game game = New();
        var notes = new List<(double Time, int Note)>();
        for (int i = 0; i < 3000; i++)
        {
            game.Advance(1 / 60.0, Walk);
            notes.AddRange(game.TakeEvents().OfType<WhistleNote>().Select(n => (i / 60.0, n.Note)));
        }

        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 0], notes.Take(8).Select(n => n.Note));
        Assert.InRange(notes[1].Time - notes[0].Time, 0.43, 0.47);
        Assert.InRange(notes[7].Time - notes[0].Time, 5.95, 6.05);
    }

    [Fact]
    public void T_SIL_9_NoWhistleStepSkipped()
    {
        Parallel.For(0, 300, i =>
        {
            Game game = New($"steps {i}", (Difficulty)(i % 3));
            WhistleLevel last = game.Whistle.Level;
            (i % 2 == 0 ? (ComputerPlayer)new Walker() : new Hider()).Play(game, g =>
            {
                Assert.True(g.Whistle.Level <= last + 1, $"seed {i}: {last} to {g.Whistle.Level}");
                last = g.Whistle.Level;
            });
        });
    }

    [Fact]
    public void T_TEC_3_ComputerPlayers()
    {
        var slowHome = new List<double>();
        foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
        {
            (double Captured, double Home, double Minutes, double Hunts) Rate(Func<ComputerPlayer> make)
            {
                var results = new (GameStatus Status, double Minutes, int Hunts)[difficulty == Difficulty.Normal ? 200 : 100];
                Parallel.For(0, results.Length, i =>
                {
                    int hunts = 0, frames = 0;
                    bool hunted = false;
                    GameStatus status = make().Play(New($"rate {i}", difficulty), g =>
                    {
                        hunts += g.IsHunted && !hunted ? 1 : 0;
                        hunted = g.IsHunted;
                        frames++;
                    });
                    results[i] = (status, frames * ComputerPlayer.Frame / 60, hunts);
                });
                return (results.Average(r => r.Status == GameStatus.Captured ? 1 : 0), results.Average(r => r.Status == GameStatus.Home ? 1 : 0),
                    results.Average(r => r.Minutes), results.Average(r => r.Hunts));
            }

            var walker = Rate(() => new Walker());
            var hider = Rate(() => new Hider());
            var late = Rate(() => new Hider(8));
            slowHome.Add(late.Home);
            output.WriteLine($"RATES {difficulty}: walker captured {walker.Captured:P0}, hunts {walker.Hunts:0.0}; hider home {hider.Home:P0}, captured {hider.Captured:P0}, {hider.Minutes:0.0} minutes, hunts {hider.Hunts:0.0}; home when 8 s slow to notice {late.Home:P0}");
            if (difficulty != Difficulty.Normal)
                continue;
            Assert.True(walker.Captured >= 0.6, $"Value: walker captured {walker.Captured:P0}");
            Assert.True(hider.Home >= 0.7, $"Value: hider home {hider.Home:P0}");
        }

        Assert.True(slowHome[0] > slowHome[1] + 0.1 && slowHome[0] > slowHome[2] + 0.2, "Value: Easy should forgive a slow player");
    }
}

using Xunit.Abstractions;

namespace ElSilbon.Core.Tests;

public class GameTests(ITestOutputHelper output)
{
    private static readonly PlayerInput Walk = new(1, 0, 0, false);

    private static Game New(string seed = "1", Difficulty difficulty = Difficulty.Normal, bool silbon = true) =>
        new(GameOptions.Short(seed, difficulty, silbonOn: silbon));

    [Fact]
    public void T_GEN_1_SameKeysSameGame()
    {
        static string Play()
        {
            Game game = New("1234");
            int nights = 1;
            var keys = new SeededRandom(8);
            var log = new System.Text.StringBuilder();
            PlayerInput input = Walk;
            for (int i = 0; i < 10 * 60 * 30; i++)
            {
                if (i % 20 == 0)
                    input = new PlayerInput(keys.NextDouble() < 0.9 ? 1 : 0, (int)keys.Range(-1.4, 1.4), 0, keys.NextDouble() < 0.5);
                // Ten minutes of play, in as many nights as it takes.
                if (game.Status != GameStatus.Playing)
                    game = New($"1234 {nights++}");
                game.Advance(1 / 30.0, input);
                foreach (GameEvent e in game.TakeEvents())
                    log.Append(e);
                log.Append(game.Player.Position).Append(game.Silbon.Position).Append(game.Clock.Minutes);
            }

            return log.ToString();
        }

        Assert.Equal(Play(), Play());
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("jungle")]
    [InlineData("123456789012345678901234567890123456789012345678901234567890")]
    [InlineData("ñ")]
    [InlineData("")]
    public void T_CTL_4b_AnyWordStartsAGame(string word)
    {
        Game game = New(word);
        for (int i = 0; i < 600; i++)
            game.Advance(0.05, Walk);
        Assert.NotEqual(game.World.Places[0].Position, game.Player.Position);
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
        foreach (ComputerPlayer player in new ComputerPlayer[] { new Walker(), new Hider(), new Hider(), new Walker(), new Fighter(0.5), new Fighter(0.2), new Fighter(1), new Fighter(0.7), new Fighter(new Hammering(0.3, PlayerActions.StrikeLeft, PlayerActions.StrikeRight)), new Fighter(new Hammering(0.1, PlayerActions.StrikeLeft)) })
            player.Play(New($"{seen.Count}"), g =>
            {
                foreach (GameEvent e in g.TakeEvents())
                    seen[e.GetType()] = e;
            });
        Game early = New();
        early.Advance(0.1, new PlayerInput(0, 0, 0, false, PlayerActions.Strike));
        foreach (GameEvent e in early.TakeEvents())
            seen[e.GetType()] = e;
        Game drunk = New();
        drunk.Drink.Add(99);
        new Hider().Play(drunk, g =>
        {
            foreach (GameEvent e in g.TakeEvents())
                seen[e.GetType()] = e;
            g.Drink.Add(1);
            g.Paused = seen.ContainsKey(typeof(Stumbled)) && seen.ContainsKey(typeof(Rustled));
        }, untilPaused: true);
        Game edge = New(silbon: false);
        new EdgeWalker(edge.World).Play(edge, g =>
        {
            foreach (GameEvent e in g.TakeEvents())
                seen[e.GetType()] = e;
            g.Paused = seen.ContainsKey(typeof(EdgeReached));
        }, untilPaused: true);
        foreach (GameEvent e in RideTests.EventsOfAllRides().Concat(LostDogAndMusiciansTests.EventsOnTheWay()).Concat(HomeTests.EventsAtTheDoor()).Concat(FightTests.EventsOfARescue()).Concat(StormTests.EventsInTheStorm()))
            seen[e.GetType()] = e;
        Assert.Equal(
            typeof(GameEvent).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(GameEvent))).OrderBy(t => t.Name),
            seen.Keys.OrderBy(t => t.Name));
        Assert.All(seen.Values, e => Assert.True(e.HasPictureSign || !string.IsNullOrEmpty(e.Caption), e.ToString()));
    }

    [Fact]
    public void T_WHI_8b_TunesComeFasterAsHeComesNearer()
    {
        var gaps = new Dictionary<WhistleLevel, List<double>>();
        for (int i = 0; i < 20; i++)
        {
            Game game = New($"tunes {i}");
            double now = 0, began = -1;
            int expected = 0;
            WhistleLevel level = WhistleLevel.None;
            new Walker().Play(game, g =>
            {
                now += ComputerPlayer.Frame;
                foreach (WhistleNote note in g.TakeEvents().OfType<WhistleNote>())
                {
                    Assert.True(note.Note == 0 || note.Note == expected, $"Value: note {note.Note} after {expected - 1}");
                    expected = note.Note + 1;
                    if (note.Note != 0)
                        continue;
                    if (began >= 0 && note.Level == level)
                        (gaps.TryGetValue(level, out List<double>? list) ? list : gaps[level] = []).Add(now - began);
                    (began, level) = (now, note.Level);
                }
            });
        }

        output.WriteLine("TUNES " + string.Join(", ", gaps.OrderBy(g => g.Key).Select(g => $"{g.Key}: every {g.Value.Average():0.0} s ({g.Value.Min():0.0}-{g.Value.Max():0.0})")));
        Assert.InRange(gaps[WhistleLevel.Medium].Average(), 12, 30);
        Assert.InRange(gaps[WhistleLevel.Faint].Average(), 3, 9);
        Assert.True(!gaps.TryGetValue(WhistleLevel.Loud, out List<double>? far) || far.Average() > 25);
    }

    [Fact]
    public void T_WHI_8c_ANewStepIsHeardSoon()
    {
        Parallel.For(0, 60, i =>
        {
            Game game = New($"soon {i}");
            WhistleLevel last = game.Whistle.Level;
            double waiting = -1;
            new Walker().Play(game, g =>
            {
                bool tune = g.TakeEvents().OfType<WhistleNote>().Any(n => n.Note == 0);
                if (g.Whistle.Level > last && g.Whistle.Level != WhistleLevel.Silent)
                    waiting = 0;
                last = g.Whistle.Level;
                waiting = tune || last is WhistleLevel.None or WhistleLevel.Silent ? -1 : waiting < 0 ? -1 : waiting + ComputerPlayer.Frame;
                Assert.True(waiting < 8.2, $"Value: seed {i}, {last}: nothing heard for {waiting:0.0} s after he came nearer");
            });
        });
    }

    [Fact]
    public void T_SIL_5f_NobodyIsCaughtWhileHidden()
    {
        foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
        {
            int caught = 0, hidden = 0;
            Parallel.For(0, 100, i =>
            {
                Game game = New($"probe {i}", difficulty);
                if (new LateHider().Play(game) != GameStatus.Captured)
                    return;
                Interlocked.Increment(ref caught);
                if (game.Player.IsHidden)
                    Interlocked.Increment(ref hidden);
            });
            output.WriteLine($"LATE {difficulty}: waits for the silence, then hides: caught {caught} of 100, {hidden} while the screen said HIDDEN");
            Assert.Equal(0, hidden);
        }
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
            int many = difficulty == Difficulty.Normal ? 200 : 80;
            (double Captured, double Home, double Minutes, double Hunts) Rate(Func<int, ComputerPlayer> make, int nights)
            {
                var results = new (GameStatus Status, double Minutes, int Hunts)[nights];
                Parallel.For(0, results.Length, i =>
                {
                    int hunts = 0, frames = 0;
                    bool hunted = false;
                    GameStatus status = make(i).Play(New($"rate {i}", difficulty), g =>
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

            var walker = Rate(_ => new Walker(), many);
            var hider = Rate(_ => new Hider(), many);
            var late = Rate(_ => new Hider(11), many);
            slowHome.Add(late.Home);
            output.WriteLine($"RATES {difficulty}: walker captured {walker.Captured:P0}, hunts {walker.Hunts:0.0}; hider home {hider.Home:P0}, captured {hider.Captured:P0}, {hider.Minutes:0.0} minutes, hunts {hider.Hunts:0.0}; home when 11 s slow to notice {late.Home:P0}");
            foreach (Route route in new[] { Route.Trail, Route.Jungle })
            {
                var other = Rate(_ => new Hider(0, route), many / 2);
                output.WriteLine($"RATES {difficulty}, {route}: hider home {other.Home:P0}, captured {other.Captured:P0}, {other.Minutes:0.0} minutes, hunts {other.Hunts:0.0}");
                if (difficulty == Difficulty.Normal)
                    Assert.True(other.Captured <= 0.15 && other.Home >= 0.7, $"Value: {route} hider home {other.Home:P0}, captured {other.Captured:P0}");
            }

            foreach ((double seconds, bool helped) in new[] { (0.5, false), (0.7, true), (0.7, false), (0.9, true) })
            {
                var fighter = Rate(i => new Fighter(new Person(seconds, 0.05, new SeededRandom((ulong)i)), helped), many / 8);
                output.WriteLine($"RATES {difficulty}: fighter, {seconds} s for a hand{(helped ? ", dogs and chili" : ", whip only")}: home {fighter.Home:P0}, captured {fighter.Captured:P0}, {fighter.Minutes:0.0} minutes, hunts {fighter.Hunts:0.0}");
            }

            if (difficulty != Difficulty.Normal)
                continue;
            Assert.True(walker.Captured >= 0.6, $"Value: walker captured {walker.Captured:P0}");
            Assert.True(hider.Home >= 0.7, $"Value: hider home {hider.Home:P0}");
        }

        Assert.True(slowHome[0] > slowHome[1] + 0.1 && slowHome[0] > slowHome[2] + 0.2, "Value: Easy should forgive a slow player");
    }

    /// <summary>Goes round the middle village through the jungle, and then home.</summary>
    private sealed class VillageAvoider(World world) : ComputerPlayer
    {
        private readonly Queue<Vec2> _around = new(
            from meters in new[] { -100.0, -50, 0, 50, 100 }
            let along = Vec2.FromHeading(world.Stretches[0].Main.HeadingAt(1e9))
            let aside = new Vec2(along.Y, -along.X)
            select world.Places[1].Position + along * meters - aside * (60 * world.RiverSide));

        protected override PlayerInput Decide(Game game)
        {
            Vec2 here = game.Player.Position;
            if (_around.Count > 0 && here.DistanceTo(_around.Peek()) < 5)
                _around.Dequeue();
            bool near = here.DistanceTo(world.Places[1].Position) < 135;
            return Toward(game, near && _around.Count > 0 ? here.HeadingTo(_around.Peek()) : OnAlong(game), false);
        }
    }

    /// <summary>Leaves the road at once and walks until the jungle closes.</summary>
    private sealed class EdgeWalker(World world) : ComputerPlayer
    {
        private readonly double _heading = world.Stretches[0].Main.HeadingAt(0) + Math.PI;

        protected override PlayerInput Decide(Game game) => Toward(game, _heading, false);
    }

    [Fact]
    public void T_GEN_5b_HomeCountsEvenAfterGoingRoundTheVillage()
    {
        int avoided = 0;
        for (int i = 0; i < 12; i++)
        {
            Game game = New($"round {i}", silbon: false);
            bool visited = false;
            GameStatus end = new VillageAvoider(game.World).Play(game, g => visited |= g.TakeEvents().OfType<VillageReached>().Any());
            avoided += visited ? 0 : 1;
            Assert.Equal(GameStatus.Home, end);
        }

        Assert.True(avoided >= 4, $"Value: only {avoided} went round");
    }

    [Fact]
    public void T_JRN_11b_TheEdgeSaysSo()
    {
        Game game = New(silbon: false);
        var said = new List<EdgeReached>();
        new EdgeWalker(game.World).Play(game, g =>
        {
            said.AddRange(g.TakeEvents().OfType<EdgeReached>());
            g.Paused = said.Count > 0;
        }, untilPaused: true);
        Assert.Equal("The jungle is too thick to go on here.", Assert.Single(said).Caption);
    }

    [Fact]
    public void T_WHI_3b_LastHeardTurnsWithThePlayer()
    {
        for (int i = 0; i < 40; i++)
        {
            Game game = New($"turn {i}");
            new Walker().Play(game, g =>
            {
                if (g.Whistle.Level != WhistleLevel.Silent || g.Paused)
                    return;
                string before = g.Caption.Detail;
                // Half a turn on the spot, in less time than he needs to get anywhere else.
                for (int k = 0; k < 6; k++)
                    g.Advance(1 / 60.0, new PlayerInput(0, 0, Math.PI / 6, false));
                (string, string)[] opposite = [("ahead", "behind"), ("left", "right")];
                Assert.Contains(opposite, o => (before.Contains(o.Item1) && g.Caption.Detail.Contains(o.Item2)) || (before.Contains(o.Item2) && g.Caption.Detail.Contains(o.Item1)));
                g.Paused = true;
            }, untilPaused: true);
        }
    }
}

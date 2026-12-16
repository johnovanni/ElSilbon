using System.Reflection;
using Xunit.Abstractions;

namespace ElSilbon.Core.Tests;

public class RideTests(ITestOutputHelper output)
{
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    /// <summary>A night whose first village has this ride.</summary>
    private static Game With(VillageChoice ride, int skip = 0, bool silbon = false)
    {
        for (int i = 0; ; i++)
        {
            Game game = new(new GameOptions($"ride {i}", Difficulty.Normal, SilbonOn: silbon));
            if (game.Village![ride].WhyNot is null && skip-- == 0)
                return game;
        }
    }

    private static Game Riding(VillageChoice ride, int skip = 0, bool silbon = false)
    {
        Game game = With(ride, skip, silbon);
        Assert.True(game.Village!.Choose(ride).IsDone);
        Assert.Null(game.Village);
        Assert.NotNull(game.Rides.Current);
        return game;
    }

    private static void Press(Game game, PlayerActions key) => game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, key));

    private static void Wait(Game game, double seconds)
    {
        for (int i = 0; i < seconds * 60; i++)
            game.Advance(Game.StepSeconds, default);
    }

    private static PlayerInput Along(Game game)
    {
        double off = Vec2.WrapAngle(game.Player.Position.HeadingTo(game.World.Ahead(game.Player.Position, 18).Place) - game.Player.Heading);
        return new PlayerInput(Math.Abs(off) < 1 ? 1 : 0, 0, Math.Clamp(off, -0.1, 0.1), false);
    }

    private static void RideUntil(Game game, Func<bool> done, Action? each = null)
    {
        for (int i = 0; i < 60 * 600 && !done(); i++)
        {
            game.Advance(Game.StepSeconds, Along(game));
            each?.Invoke();
        }

        Assert.True(done());
    }

    private static void Set(object on, string property, object value) => on.GetType().GetProperty(property)!.SetValue(on, value);

    private static void Befriend(Game game, int dogs)
    {
        foreach (Dog dog in game.Dogs.All.Take(dogs))
        {
            game.Dogs.Befriend(dog);
            Set(dog, "Position", game.Player.Position + new Vec2(1, 1));
        }
    }

    internal static IEnumerable<GameEvent> EventsOfAllRides()
    {
        var events = new List<GameEvent>();
        foreach (VillageChoice ride in new[] { VillageChoice.Horse, VillageChoice.Motorcycle, VillageChoice.Bus })
        {
            Game game = Riding(ride);
            RideUntil(game, () => game.Rides.Current is null);
            events.AddRange(game.TakeEvents());
        }

        return events;
    }

    [Fact]
    public void T_MOV_5_HowOftenThereAreRides()
    {
        int horses = 0, motorcycles = 0;
        for (int i = 0; i < 300; i++)
        {
            var rides = new Rides(WorldGenerator.Create((ulong)i, 5, B), B);
            horses += Enumerable.Range(0, 5).Count(v => rides.HorseAt(v) is not null);
            motorcycles += Enumerable.Range(0, 5).Count(v => rides.MotorcycleAt(v) is not null);
        }

        Assert.InRange(horses / 1500.0, 0.45, 0.55);
        Assert.InRange(motorcycles / 1500.0, 0.29, 0.38);
    }

    [Fact]
    public void T_MOV_4_TheHorseGoesOneStretch()
    {
        Game game = Riding(VillageChoice.Horse);
        Assert.Equal(40, game.Belongings.Money);
        double fastest = 0, seconds = 0;
        RideUntil(game, () => game.Rides.Current is null, () => (fastest, seconds) = (Math.Max(fastest, game.Rides.Current?.Speed ?? 0), seconds + Game.StepSeconds));
        Assert.Equal(10, fastest, 1);
        Assert.Equal(game.World.Places[1], game.World.VillageAt(game.Player.Position));
        Assert.InRange(seconds, 125, 165);
        Assert.Contains(game.TakeEvents(), e => e is RideDid { Deed: RideDeed.WentHome });
        // After a while it is back where it came from, and may be asked for again.
        Wait(game, 7);
        Assert.NotNull(game.Rides.HorseAt(0));
    }

    [Fact]
    public void T_MOV_4b_ItFeelsHimAndThrowsJuan()
    {
        int thrown = 0;
        var left = new System.Collections.Concurrent.ConcurrentBag<double>();
        Parallel.For(0, 16, i =>
        {
            Game game = Riding(VillageChoice.Horse, i, silbon: true);
            Vec2 meeting = game.World.Stretches[0].Main.PointAt(500);
            bool earsSeen = false, wasAfraid = false;
            double afraid = -1;
            for (int s = 0; s < 60 * 300 && game.Status == GameStatus.Playing && game.Rides.Current is Horse; s++)
            {
                double away = game.Silbon.Position.DistanceTo(game.Player.Position);
                Assert.Equal(away <= 250 && game.Silbon.State != SilbonStateKind.DrivenOff, game.HorseEars is not null);
                earsSeen |= game.HorseEars is not null;
                // It waits on the road until the safe minute is over, and then goes to meet him, as nobody should.
                bool waits = s < 60 * 62;
                double off = Vec2.WrapAngle(game.Player.Position.HeadingTo(waits ? meeting : game.Silbon.Position) - game.Player.Heading);
                bool goes = Math.Abs(off) < 1 && !(waits && game.Player.Position.DistanceTo(meeting) < 8);
                Vec2 before = game.Player.Position;
                game.Advance(Game.StepSeconds, new PlayerInput(goes ? 1 : 0, 0, Math.Clamp(off, -0.1, 0.1), false));
                if (wasAfraid && afraid > 1)
                    Assert.InRange(game.Player.Position.DistanceTo(before), 0, 1e-9);
                foreach (RideDid e in game.TakeEvents().OfType<RideDid>())
                {
                    wasAfraid |= e.Deed == RideDeed.Afraid;
                    if (e.Deed != RideDeed.Threw)
                        continue;
                    Interlocked.Increment(ref thrown);
                    Assert.True(earsSeen && wasAfraid, "Value: thrown without a warning");
                    left.Add(afraid);
                    Assert.InRange(game.Silbon.Position.DistanceTo(game.Player.Position), 20, 25.5);
                    Horse horse = game.Rides.All.OfType<Horse>().Single(h => h.IsRunning);
                    Assert.Contains(game.World.Places[horse.Village].Name, e.Caption);
                    for (int k = 0; k < 360 && game.Status == GameStatus.Playing; k++)
                        game.Advance(Game.StepSeconds, default);
                    if (game.Status != GameStatus.Playing)
                        return;
                    Assert.Equal((1, true), (horse.Village, horse.IsAtVillage));
                    Assert.Equal(game.World.Places[1], game.World.VillageAt(horse.Position));
                    Assert.NotNull(game.Rides.HorseAt(1));
                }

                afraid = wasAfraid ? afraid + Game.StepSeconds : -1;
            }
        });
        output.WriteLine($"RATES horse: thrown {thrown} of 16 who rode at him, {left.Min():0.0} to {left.Max():0.0} seconds after the warning");
        Assert.True(thrown >= 8 && left.Min() > 3.5, $"Value: thrown {thrown} of 16, {left.Min():0.0} s after the warning");
    }

    [Fact]
    public void T_MOV_4c_NobodyHidesOnAHorseButItWaits()
    {
        Game game = Riding(VillageChoice.Horse);
        RoadPath road = game.World.Stretches[0].Main;
        RideUntil(game, () => road.Nearest(game.Player.Position).Along > 500);
        double aside = road.HeadingAt(500) + Math.PI / 2;
        for (int i = 0; i < 60 * 12; i++)
            game.Advance(Game.StepSeconds, new PlayerInput(i < 60 * 6 ? 1 : 0, 0, Math.Clamp(Vec2.WrapAngle(aside - game.Player.Heading), -0.1, 0.1), false));
        Assert.Equal(Terrain.Jungle, game.World.TerrainAt(game.Player.Position));
        Assert.Equal(Cover.OnHorse, game.Player.Cover);
        Press(game, PlayerActions.Use);
        Assert.Null(game.Rides.Current);
        Wait(game, 1.2);
        Assert.Equal("E   GET ON THE HORSE", game.Prompt);
        Assert.NotEqual(Cover.OnHorse, game.Player.Cover);
        Press(game, PlayerActions.Use);
        Assert.IsType<Horse>(game.Rides.Current);
    }

    [Fact]
    public void T_MOV_5b_TheMotorcycle()
    {
        Game game = Riding(VillageChoice.Motorcycle);
        Assert.Equal(25, game.Belongings.Money);
        double meters = 0, fastest = 0;
        Vec2 before = game.Player.Position;
        RideUntil(game, () => game.Rides.Current is null, () =>
        {
            meters += game.Player.Position.DistanceTo(before);
            before = game.Player.Position;
            fastest = Math.Max(fastest, game.Rides.Current?.Speed ?? 0);
            Assert.True(game.World.TerrainAt(before) is Terrain.Road or Terrain.Trail or Terrain.Village);
        });
        Assert.Equal(18, fastest, 1);
        Assert.InRange(meters, 1990, 2010);
        Assert.Contains(game.TakeEvents(), e => e is RideDid { Deed: RideDeed.OutOfFuel });
        Assert.Null(game.Rides.WaitingNear(game.Player.Position));
    }

    [Fact]
    public void T_MOV_5c_NotIntoTheJungle()
    {
        int told = 0;
        for (int n = 0; n < 6; n++)
        {
            Game game = Riding(VillageChoice.Motorcycle, n);
            var keys = new SeededRandom((ulong)n);
            PlayerInput input = default;
            Vec2 before = game.Player.Position;
            for (int i = 0; i < 60 * 60; i++)
            {
                // Anyhow, mostly with the key for forward held down.
                if (i % 25 == 0)
                    input = new PlayerInput(keys.NextDouble() < 0.9 ? 1 : -1, (int)keys.Range(-1.9, 1.9), 0, false);
                game.Advance(Game.StepSeconds, input);
                if (game.Rides.Current is null)
                    break;
                Assert.True(game.World.TerrainAt(game.Player.Position) is Terrain.Road or Terrain.Trail or Terrain.Village, $"Value: on {game.World.TerrainAt(game.Player.Position)}");
                Assert.InRange(game.Player.Position.DistanceTo(before), 0, 18 / 60.0 * 1.6 + 0.12);
                before = game.Player.Position;
                told += game.TakeEvents().Any(e => e is RideDid { Deed: RideDeed.NotIntoJungle }) ? 1 : 0;
            }
        }

        Assert.True(told >= 6, "Value: nothing says why it can't go there");
    }

    /// <summary>Puts him anywhere, as no rule allows.</summary>
    private static void Put(Silbon him, Vec2 place) => Set(him, "Position", place);

    [Theory]
    [InlineData(320)]
    [InlineData(180)]
    [InlineData(80)]
    [InlineData(20)]
    public void T_MOV_6_TheEngineHidesEverySign(double distance)
    {
        Game game = Riding(VillageChoice.Motorcycle, silbon: true);
        game.TakeEvents();
        for (int i = 0; i < 30; i++)
        {
            // Behind the player, where the headlight doesn't fall.
            Put(game.Silbon, game.Player.Position - Vec2.FromHeading(game.Player.Heading) * distance);
            game.Advance(Game.StepSeconds, default);
            Assert.Equal(WhistleLevel.None, game.Whistle.Level);
            Assert.Equal("ENGINE TOO LOUD TO HEAR", game.Caption.Main);
            Assert.Null(game.HeadlightShows);
        }

        Assert.DoesNotContain(game.TakeEvents(), e => e is WhistleNote);
        typeof(Game).GetMethod("GetOff", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game, [true]);
        Put(game.Silbon, game.Player.Position - Vec2.FromHeading(game.Player.Heading) * distance);
        // So that he isn't put back outside the village first.
        game.GetType().GetMethod("Listen", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game, null);
        Assert.NotEqual(WhistleLevel.None, game.Whistle.Level);
        Assert.DoesNotContain("ENGINE", game.Caption.Main);
    }

    [Fact]
    public void T_MOV_6b_TheHeadlight()
    {
        Game game = Riding(VillageChoice.Motorcycle, silbon: true);
        MethodInfo listen = typeof(Game).GetMethod("Listen", BindingFlags.NonPublic | BindingFlags.Instance)!;
        foreach ((double distance, double bearing, bool seen) in new[] { (149.0, 0.0, true), (149, 0.35, true), (149, 0.5, false), (152, 0, false), (60, -0.3, true), (60, 3, false) })
        {
            Put(game.Silbon, game.Player.Position + Vec2.FromHeading(game.Player.Heading + bearing) * distance);
            listen.Invoke(game, null);
            Assert.Equal(seen, game.HeadlightShows is not null);
            Assert.Equal(seen ? "YOUR HEADLIGHT SHOWS HIM!" : "ENGINE TOO LOUD TO HEAR", game.Caption.Main);
        }
    }

    [Fact]
    public void T_MOV_9_TheEngineDrawsHim()
    {
        var him = new Silbon(new Vec2(0, 1000), WorldGenerator.Create(1, 2), B, new SeededRandom(1));
        double Hunts(double lure) => him.HuntDistance(new SilbonSenses(default, 0, false, false, false, 999, 250, lure));
        Assert.Equal(180, Hunts(B.EngineLure), 6);
        // He may appear at 300 meters. Nobody should be hunted in the same moment.
        Assert.Equal(270, Hunts(2 * B.EngineLure), 6);
    }

    [Fact]
    public void T_MOV_7_TheBus()
    {
        int broke = 0;
        Parallel.For(0, 100, i =>
        {
            Game game = new(new GameOptions($"bus {i}", (Difficulty)(i % 3), SilbonOn: i % 2 == 0));
            int breakdowns = 0;
            game.Belongings.AddMoney(100);
            for (int v = 0; v < 4; v++)
            {
                VillageStop village = game.Village!;
                int wait = village[VillageChoice.Bus].Minutes, money = game.Belongings.Money;
                Assert.InRange(wait, 0, 60);
                double before = game.Clock.Minutes;
                Assert.True(village.Choose(VillageChoice.Bus).IsDone);
                Assert.Equal((money - 8, before + wait), (game.Belongings.Money, game.Clock.Minutes));
                double seconds = 0;
                while (game.Rides.Current is Bus bus)
                {
                    bool stood = bus.IsBroken;
                    game.Advance(Game.StepSeconds, default);
                    seconds += Game.StepSeconds;
                    breakdowns += game.TakeEvents().Count(e => e is RideDid { Deed: RideDeed.BrokeDown });
                    Assert.True(game.Fight is null || stood, $"Value: taken out of a moving bus, {i}");
                    Assert.True(seconds < 200);
                }

                // He may have come while it stood.
                if (game.Status != GameStatus.Playing || game.Fight is not null)
                    return;
                Assert.Equal(game.World.Places[v + 1], game.World.VillageAt(game.Player.Position));
                game.Advance(Game.StepSeconds, default);
                Press(game, PlayerActions.Use);
                Assert.Equal(v + 1, game.Village!.Index);
            }

            Assert.InRange(breakdowns, 0, 1);
            Interlocked.Add(ref broke, breakdowns);
            Assert.Equal("NO BUS GOES FARTHER THAN THIS", game.Village!.Choose(VillageChoice.Bus).Words);
        });
        output.WriteLine($"RATES bus: broke down in {broke} of 100 nights with four rides");
        Assert.InRange(broke, 30, 90);
    }

    [Fact]
    public void T_MOV_7b_TheTimetable()
    {
        var rides = new Rides(WorldGenerator.Create(5, 5, B), B);
        for (int village = 0; village < 4; village++)
        {
            var leaves = new HashSet<int>();
            for (double now = 0; now < 500; now += 0.7)
            {
                int wait = rides.MinutesToBus(village, now);
                Assert.InRange(wait, 0, 60);
                leaves.Add((int)(now + wait + 1e-6) % 60);
            }

            Assert.True(leaves.Count == 1, $"Value: leaves at {string.Join(", ", leaves)} past the hour");
        }

        int none = 0;
        for (int i = 0; i < 20; i++)
        {
            Game late = new(new GameOptions($"late {i}", Difficulty.Normal, StartMinute: 605));
            VillageActivity bus = late.Village![VillageChoice.Bus];
            Assert.Equal(bus.Minutes >= 25, bus.WhyNot == "NO MORE BUSES TONIGHT");
            none += bus.WhyNot is null ? 0 : 1;
        }

        Assert.InRange(none, 1, 19);
    }

    [Fact]
    public void T_MOV_7c_GettingOffABrokenBusAndOnAgain()
    {
        for (int i = 0, seen = 0; seen < 5; i++)
        {
            Game game = new(new GameOptions($"broken {i}", Difficulty.Normal, SilbonOn: false));
            game.Village!.Choose(VillageChoice.Bus);
            while (game.Rides.Current is Bus { IsBroken: false })
                game.Advance(Game.StepSeconds, default);
            if (game.Rides.Current is not Bus bus)
                continue;
            seen++;
            game.Advance(Game.StepSeconds, default);
            Assert.StartsWith("E   GET OFF THE BUS (IT GOES ON IN 45", game.Prompt);
            Press(game, PlayerActions.Use);
            Assert.Null(game.Rides.Current);
            Wait(game, 20);
            Assert.StartsWith("E   GET ON THE BUS", game.Prompt);
            Press(game, PlayerActions.Use);
            Assert.Equal(bus, game.Rides.Current);
            Assert.InRange(bus.BrokenFor, 20, 26);
            while (game.Rides.Current is Bus)
                game.Advance(Game.StepSeconds, default);
            Assert.Equal(game.World.Places[1], game.World.VillageAt(game.Player.Position));
        }
    }

    [Theory]
    [InlineData(VillageChoice.Horse)]
    [InlineData(VillageChoice.Motorcycle)]
    [InlineData(VillageChoice.Bus)]
    public void T_MOV_8_GettingOffAnywhereWithThreeDogs(VillageChoice ride)
    {
        for (int n = 0; n < 5; n++)
        {
            Game game = With(ride, n);
            Befriend(game, 3);
            game.Village!.Choose(ride);
            (int rides, int ahead) = ride switch { VillageChoice.Horse => (0, 0), VillageChoice.Motorcycle => (1, 2), _ => (3, 0) };
            Assert.Equal((rides, ahead), (game.Dogs.Friends.Count(d => d.State == DogState.Riding), game.Dogs.Friends.Count(d => d.State == DogState.WaitsAhead)));
            for (int i = 0; i < 60 * (10 + n * 13); i++)
                game.Advance(Game.StepSeconds, Along(game));
            if (game.Rides.Current is null)
                continue;
            Press(game, PlayerActions.Use);
            Assert.Null(game.Rides.Current);
            if (ride == VillageChoice.Horse)
                Assert.All(game.Dogs.Friends, d => Assert.InRange(d.Position.DistanceTo(game.Player.Position), 0, 25));
            Assert.Equal(3 - ahead, game.Dogs.Friends.Count(d => d.State == DogState.Following));
            Goer.Go(game, game.World.Places[game.World.NearestWay(game.Player.Position).Stretch.Index + 1].Position);
            Assert.All(game.Dogs.Friends, d => Assert.Equal(DogState.Following, d.State));
        }
    }

    [Fact]
    public void T_DOG_10_TiredDogsRestOnTheBusAndNoneIsForgotten()
    {
        Game game = With(VillageChoice.Bus);
        Befriend(game, 3);
        Dog[] dogs = [.. game.Dogs.Friends];
        typeof(Dog).GetMethod("Tire", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(dogs[0], null);
        Set(dogs[1], "State", DogState.Away);
        game.Village!.Choose(VillageChoice.Bus);
        Wait(game, 45);
        Assert.False(dogs[0].IsTired);
        Assert.Equal(DogState.WaitsAhead, dogs[1].State);
        while (game.Rides.Current is not null)
            game.Advance(Game.StepSeconds, default);
        Assert.All(dogs, d => Assert.Equal(DogState.Following, d.State));
    }

    [Fact]
    public void T_MOV_12_BackToTheVillageOnAMotorcycle()
    {
        Game game = Riding(VillageChoice.Motorcycle);
        Press(game, PlayerActions.Use);
        VillageStop village = game.Village!;
        Assert.Null(village[VillageChoice.RideOn].WhyNot);
        Assert.Equal("NO MOTORCYCLE HERE", village[VillageChoice.Motorcycle].WhyNot);
        village.Choose(VillageChoice.RideOn);
        Assert.IsType<Motorcycle>(game.Rides.Current);
        Press(game, PlayerActions.Use);
        game.Village!.Choose(VillageChoice.Walk);
        Assert.Null(game.Rides.Current);
        game.Advance(Game.StepSeconds, default);
        Assert.Equal("E   GET ON THE MOTORCYCLE", game.Prompt);
    }

    /// <summary>He comes from behind, where the headlight doesn't fall, to a player who stands on the road.</summary>
    [Fact]
    public void T_MOV_6c_AStandingEngineGoesOffAndHeIsNeverSudden()
    {
        for (int n = 0; n < 5; n++)
        {
            Game game = Riding(VillageChoice.Motorcycle, n, silbon: true);
            RideUntil(game, () => game.World.Stretches[0].Main.Nearest(game.Player.Position).Along > 600);
            Wait(game, 6);
            Assert.False(game.IsEngineRunning);
            Assert.IsType<Motorcycle>(game.Rides.Current);
            Put(game.Silbon, game.Player.Position - Vec2.FromHeading(game.Player.Heading) * 200);
            var heard = new HashSet<WhistleLevel>();
            bool reaching = false;
            for (int i = 0; i < 60 * 200 && game.Fight is null; i++)
            {
                game.Advance(Game.StepSeconds, default);
                heard.Add(game.Whistle.Level);
                reaching |= game.Caption.Main == "HE IS REACHING FOR YOU!";
            }

            Assert.NotNull(game.Fight);
            Assert.True(reaching && heard.Contains(WhistleLevel.Faint) && heard.Contains(WhistleLevel.Silent), $"Value: heard {string.Join(", ", heard)}, reaching {reaching}");
        }

        // Even with the engine running, the last meters are not hidden.
        Game loud = Riding(VillageChoice.Motorcycle, silbon: true);
        RideUntil(loud, () => loud.World.Stretches[0].Main.Nearest(loud.Player.Position).Along > 700);
        Put(loud.Silbon, loud.Player.Position + Vec2.FromHeading(loud.Player.Heading + 2) * 60);
        for (int i = 0; i < 60 && loud.Silbon.State != SilbonStateKind.Hunting; i++)
            loud.Advance(Game.StepSeconds, default);
        Put(loud.Silbon, loud.Player.Position + Vec2.FromHeading(loud.Player.Heading + 2) * 12);
        loud.Advance(Game.StepSeconds, default);
        Assert.Equal((true, "HE IS REACHING FOR YOU!"), (loud.IsEngineRunning, loud.Caption.Main));
    }

    [Theory]
    [InlineData(1.6, "right")]
    [InlineData(-1.6, "left")]
    [InlineData(3.1, "behind")]
    public void T_MOV_6d_AfterTheEngineTheScreenKnowsWhereHeIs(double bearing, string where)
    {
        Game game = Riding(VillageChoice.Motorcycle, silbon: true);
        MethodInfo listen = typeof(Game).GetMethod("Listen", BindingFlags.NonPublic | BindingFlags.Instance)!;
        Put(game.Silbon, game.Player.Position + Vec2.FromHeading(game.Player.Heading + bearing) * 30);
        listen.Invoke(game, null);
        typeof(Game).GetMethod("GetOff", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game, [true]);
        listen.Invoke(game, null);
        Assert.Equal(WhistleLevel.Silent, game.Whistle.Level);
        Assert.Contains(where, game.Caption.Detail);
    }

    [Fact]
    public void T_MOV_7d_ABrokenBusSaysWhenItLeaves()
    {
        for (int i = 0, seen = 0; seen < 3; i++)
        {
            Game game = new(new GameOptions($"broken {i}", Difficulty.Normal, SilbonOn: false));
            game.Village!.Choose(VillageChoice.Bus);
            while (game.Rides.Current is Bus { IsBroken: false })
                game.Advance(Game.StepSeconds, default);
            if (game.Rides.Current is not Bus bus)
                continue;
            seen++;
            Wait(game, 5);
            Press(game, PlayerActions.Use);
            Wait(game, 1);
            Assert.StartsWith("E   GET ON THE BUS (IT GOES ON IN 3", game.Prompt);
            game.TakeEvents();
            Press(game, PlayerActions.Use);
            string said = game.TakeEvents().OfType<RideDid>().Single().Caption!;
            Assert.Contains("IT GOES ON IN 3", said);
            Assert.DoesNotContain("LEAVES", said);
            Press(game, PlayerActions.Use);
            // Into the bushes, and there too one is told.
            Vec2 bushes = game.Player.Position + Vec2.FromHeading(bus.Heading + Math.PI / 2) * 20;
            for (int k = 0; k < 60 * 60 && bus.IsBroken; k++)
            {
                double off = Vec2.WrapAngle(game.Player.Position.HeadingTo(bushes) - game.Player.Heading);
                game.Advance(Game.StepSeconds, new PlayerInput(game.Player.Position.DistanceTo(bushes) > 1.5 ? 1 : 0, 0, Math.Clamp(off, -0.1, 0.1), false));
            }

            Assert.Contains(game.TakeEvents(), e => e is RideDid { Deed: RideDeed.Mended } m && m.Caption!.Contains("WITHOUT YOU"));
        }
    }

    [Fact]
    public void T_MOV_4d_RoundAVillageTheHorseStillGoesHome()
    {
        Game game = Riding(VillageChoice.Horse);
        Place village = game.World.Places[1];
        RideUntil(game, () => game.Player.Position.DistanceTo(village.Position) < 60);
        // In a half circle round its lamps, and on.
        double start = village.Position.HeadingTo(game.Player.Position);
        for (int i = 0; i < 60 * 120 && game.Rides.Current is not null; i++)
        {
            double at = Vec2.WrapAngle(village.Position.HeadingTo(game.Player.Position) - start);
            Vec2 to = Math.Abs(at) < 2.6 ? village.Position + Vec2.FromHeading(start + Math.Abs(at) + 0.3) * 50 : game.World.Stretches[1].Main.PointAt(200);
            double off = Vec2.WrapAngle(game.Player.Position.HeadingTo(to) - game.Player.Heading);
            game.Advance(Game.StepSeconds, new PlayerInput(Math.Abs(off) < 1 ? 1 : 0, 0, Math.Clamp(off, -0.1, 0.1), false));
        }

        IReadOnlyList<GameEvent> events = game.TakeEvents();
        Assert.Null(game.Rides.Current);
        Assert.DoesNotContain(events, e => e is VillageReached);
        Assert.Contains(events, e => e is RideDid { Deed: RideDeed.WentHome });
        Assert.InRange(game.World.Stretches[1].Main.Nearest(game.Player.Position).Along, 40, 140);
    }

    [Fact]
    public void T_MOV_12b_ReachingForSomethingTooFastDoesNotEndTheRide()
    {
        Game game = Riding(VillageChoice.Horse);
        Find coins = game.Finds.First(f => f.Kind == FindKind.Coins && game.World.NearestWay(f.Position) is { IsMain: true, Stretch.Index: 0 });
        RideUntil(game, () => game.Player.Position.DistanceTo(coins.Position) < 5);
        game.TakeEvents();
        game.Advance(Game.StepSeconds, Along(game) with { Pressed = PlayerActions.Use });
        Assert.IsType<Horse>(game.Rides.Current);
        Assert.False(coins.IsTaken);
        Assert.Contains(game.TakeEvents(), e => e.Caption == "TOO FAST. SLOW DOWN FIRST");
    }

    [Fact]
    public void T_DOG_10b_OnTheLastStretchTheyFindJuanAgain()
    {
        Game game = new(new GameOptions("last", Difficulty.Normal, SilbonOn: false));
        Befriend(game, 3);
        Vec2 road = game.World.Stretches[^1].Main.PointAt(500);
        game.Village!.Choose(VillageChoice.Walk);
        typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [road, null]);
        game.Dogs.GetOn(1);
        Assert.Equal(2, game.Dogs.Friends.Count(d => d.State == DogState.WaitsAhead));
        game.Dogs.GetOff(game.Player.Position, 0, isLastStretch: true);
        Wait(game, 130);
        Assert.All(game.Dogs.Friends, d => Assert.Equal(DogState.Following, d.State));
    }
}

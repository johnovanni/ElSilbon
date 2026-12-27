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
            Game game = VillageTests.New($"ride {i}", silbon: silbon);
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

    /// <summary>Puts him anywhere, as no rule allows.</summary>
    private static void Put(Silbon him, Vec2 place) => Set(him, "Position", place);

    private static void Befriend(Game game, int dogs)
    {
        foreach (Dog dog in game.Dogs.All.Take(dogs))
        {
            game.Dogs.Befriend(dog);
            Set(dog, "Position", game.Player.Position + new Vec2(1, 1));
        }
    }

    /// <summary>All that can be told of rides, from riding them.</summary>
    internal static IEnumerable<GameEvent> EventsOfAllRides()
    {
        var events = new List<GameEvent>();
        foreach (VillageChoice ride in new[] { VillageChoice.Horse, VillageChoice.Mule, VillageChoice.Boat })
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
        int horses = 0, mules = 0;
        for (int i = 0; i < 300; i++)
        {
            var rides = new Rides(WorldGenerator.Create((ulong)i, 5, B), B);
            horses += Enumerable.Range(0, 5).Count(v => rides.HorseAt(v) is not null);
            mules += Enumerable.Range(0, 5).Count(v => rides.MuleAt(v) is not null);
        }

        Assert.InRange(horses / 1500.0, 0.45, 0.55);
        Assert.InRange(mules / 1500.0, 0.4, 0.5);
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

    [Theory]
    [InlineData(VillageChoice.Horse)]
    [InlineData(VillageChoice.Mule)]
    public void T_MOV_4c_NobodyHidesOnAnAnimalButItWaits(VillageChoice ride)
    {
        Game game = Riding(ride);
        string name = ride.ToString().ToUpperInvariant();
        RoadPath road = game.World.Stretches[0].Main;
        RideUntil(game, () => road.Nearest(game.Player.Position).Along > 500);
        double aside = road.HeadingAt(500) - game.World.RiverSide * Math.PI / 2;
        for (int i = 0; i < 60 * 12; i++)
            game.Advance(Game.StepSeconds, new PlayerInput(i < 60 * 6 ? 1 : 0, 0, Math.Clamp(Vec2.WrapAngle(aside - game.Player.Heading), -0.1, 0.1), false));
        Assert.Equal(Terrain.Jungle, game.World.TerrainAt(game.Player.Position));
        Assert.Equal(Cover.Mounted, game.Player.Cover);
        Press(game, PlayerActions.Use);
        Assert.Null(game.Rides.Current);
        Wait(game, 1.2);
        Assert.Equal($"E   GET ON THE {name}", game.Prompt);
        Assert.NotEqual(Cover.Mounted, game.Player.Cover);
        Press(game, PlayerActions.Use);
        Assert.Equal(name, game.Rides.Current!.Kind.ToString().ToUpperInvariant());
    }

    [Fact]
    public void T_MOV_5b_TheMuleGoesTwoStretches()
    {
        Game game = Riding(VillageChoice.Mule);
        Assert.Equal(30, game.Belongings.Money);
        var mule = (Mule)game.Rides.Current!;
        double fastest = 0;
        RideUntil(game, () => game.World.VillageAt(game.Player.Position) == game.World.Places[1], () => fastest = Math.Max(fastest, mule.Speed));
        Assert.Equal(6.5, fastest, 1);
        Wait(game, 1);
        Assert.Equal(mule, game.Rides.Current);
        // Nobody has to pay again to ride on.
        Press(game, PlayerActions.Use);
        VillageTests.NoCup(game);
        Assert.Null(game.Village![VillageChoice.RideOn].WhyNot);
        Assert.Equal("RIDE ON, BY MULE", game.Village![VillageChoice.RideOn].Name);
        game.Village!.Choose(VillageChoice.RideOn);
        RideUntil(game, () => game.Rides.Current is null);
        Assert.Equal(game.World.Places[2], game.World.VillageAt(game.Player.Position));
        Assert.Contains(game.TakeEvents(), e => e is RideDid { Kind: RideKind.Mule, Deed: RideDeed.WentHome });
    }

    [Fact]
    public void T_MOV_5c_AMuleStandsWhenHeIsNearButThrowsNobody()
    {
        for (int n = 0; n < 4; n++)
        {
            Game game = Riding(VillageChoice.Mule, n, silbon: true);
            RideUntil(game, () => game.World.Stretches[0].Main.Nearest(game.Player.Position).Along > 500);
            game.TakeEvents();
            double heading = game.Player.Heading;
            void HoldHim(double meters, int steps)
            {
                for (int i = 0; i < steps; i++)
                {
                    Put(game.Silbon, game.Player.Position + Vec2.FromHeading(heading) * meters);
                    game.Advance(Game.StepSeconds, new PlayerInput(1, 0, 0, false));
                }
            }

            HoldHim(62, 30);
            Assert.True(game.Rides.Current!.Speed > 3);
            HoldHim(55, 60);
            Vec2 stands = game.Player.Position;
            HoldHim(30, 240);
            Assert.Equal((stands, 0.0), (game.Player.Position, game.Rides.Current!.Speed));
            Assert.IsType<Mule>(game.Rides.Current);
            HoldHim(75, 60);
            Assert.Equal(stands, game.Player.Position);
            HoldHim(85, 60);
            Assert.NotEqual(stands, game.Player.Position);
            Assert.Equal([RideDeed.WontMove, RideDeed.MovesAgain], game.TakeEvents().OfType<RideDid>().Select(e => e.Deed));
            // Juan can always get off and run.
            HoldHim(40, 30);
            Press(game, PlayerActions.Use);
            Assert.Null(game.Rides.Current);
        }
    }

    [Fact]
    public void T_MOV_7_TheBoat()
    {
        int grounded = 0;
        Parallel.For(0, 100, i =>
        {
            Game game = VillageTests.New($"boat {i}", (Difficulty)(i % 3), i % 2 == 0);
            game.Belongings.AddMoney(100);
            for (int v = 0; v < 4; v++)
            {
                VillageStop village = game.Village!;
                VillageTests.NoCup(game);
                int wait = village[VillageChoice.Boat].Minutes, money = game.Belongings.Money;
                Assert.InRange(wait, 0, 60);
                double before = game.Clock.Minutes;
                Assert.True(village.Choose(VillageChoice.Boat).IsDone);
                Assert.Equal((money - 8, before + wait), (game.Belongings.Money, game.Clock.Minutes));
                double seconds = 0;
                while (game.Rides.Current is Boat)
                {
                    Assert.Equal(Terrain.Water, game.World.TerrainAt(game.Player.Position));
                    game.Advance(Game.StepSeconds, default);
                    seconds += Game.StepSeconds;
                    if (game.TakeEvents().Any(e => e is RideDid { Deed: RideDeed.Grounded }))
                        Interlocked.Increment(ref grounded);
                    Assert.Null(game.Fight);
                    // He may step through a caño, but never into the river.
                    Assert.False(game.World.IsInRiver(game.Silbon.Position));
                    Assert.True(seconds < 260);
                }

                Assert.InRange(seconds, 130, 240);
                Assert.Equal(game.World.Places[v + 1], game.World.VillageAt(game.Player.Position));
                Press(game, PlayerActions.Use);
                Assert.Equal(v + 1, game.Village!.Index);
            }

            VillageTests.NoCup(game);
            Assert.Equal("NO BOAT GOES FARTHER TONIGHT", game.Village!.Choose(VillageChoice.Boat).Words);
        });
        output.WriteLine($"RATES boat: aground {grounded} times in 400 trips");
        Assert.InRange(grounded, 160, 240);
    }

    [Fact]
    public void T_MOV_7c_TheBoatTurnsSmoothly()
    {
        double sharpest = 0, off = 0, slowest = double.MaxValue;
        object gate = new();
        Parallel.For(0, 40, i =>
        {
            World world = WorldGenerator.Create((ulong)i + 1, 5, B);
            RoadPath river = world.River!;
            double most = 0, aside = 0, least = double.MaxValue;
            var boat = new Boat(0, river, 450, river.Length - 450, null, B);
            var drift = typeof(Boat).GetMethod("Drift", BindingFlags.NonPublic | BindingFlags.Instance)!.CreateDelegate<Func<double, RideDeed?>>(boat);
            while (!boat.HasArrived)
            {
                (double heading, Vec2 from) = (boat.Heading, boat.Position);
                drift(Game.StepSeconds);
                double way = from.HeadingTo(boat.Position), gone = from.DistanceTo(boat.Position);
                most = Math.Max(most, Math.Abs(Vec2.WrapAngle(boat.Heading - heading)));
                // It points where it goes, and stays in the middle of the river.
                Assert.True(boat.HasArrived || Math.Abs(Vec2.WrapAngle(way - boat.Heading)) < 0.01, $"Value: it slides sideways by {Vec2.WrapAngle(way - boat.Heading):0.000}");
                aside = Math.Max(aside, river.Nearest(boat.Position).Distance);
                least = boat.HasArrived ? least : Math.Min(least, gone / Game.StepSeconds);
            }

            lock (gate)
                (sharpest, off, slowest) = (Math.Max(sharpest, most), Math.Max(off, aside), Math.Min(slowest, least));
        });
        output.WriteLine($"RATES boat: turns by {sharpest * 180 / Math.PI:0.00} degrees at most in one step, {sharpest / Game.StepSeconds * 180 / Math.PI:0} a second; {off:0.0} m from the middle; never slower than {slowest:0.0} m/s");
        Assert.True(sharpest / Game.StepSeconds <= 0.35, $"Value: it turns at {sharpest / Game.StepSeconds * 180 / Math.PI:0} degrees a second");
        Assert.True(off < 2 && slowest > B.BoatSpeed * 0.9, $"Value: {off:0.0} m from the middle, {slowest:0.0} m/s");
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
                int wait = rides.MinutesToBoat(village, now);
                Assert.InRange(wait, 0, 60);
                leaves.Add((int)(now + wait + 1e-6) % 60);
            }

            Assert.True(leaves.Count == 1, $"Value: leaves at {string.Join(", ", leaves)} past the hour");
        }

        int none = 0;
        for (int i = 0; i < 20; i++)
        {
            Game late = VillageTests.New($"late {i}", start: 605);
            VillageActivity boat = late.Village![VillageChoice.Boat];
            Assert.Equal(boat.Minutes >= 25, boat.WhyNot == "NO MORE BOATS TONIGHT");
            none += boat.WhyNot is null ? 0 : 1;
        }

        Assert.InRange(none, 1, 19);
    }

    [Fact]
    public void T_MOV_7c_AshoreAnywhereOnTheRightSide()
    {
        for (int n = 0; n < 8; n++)
        {
            Game game = Riding(VillageChoice.Boat, n);
            Befriend(game, 0);
            var boat = (Boat)game.Rides.Current!;
            Wait(game, 2 + n * 17);
            if (!boat.IsRidden)
                continue;
            Assert.Contains("GO ASHORE", game.Prompt);
            Press(game, PlayerActions.Use);
            Assert.Null(game.Rides.Current);
            Assert.NotEqual(Terrain.Water, game.World.TerrainAt(game.Player.Position));
            // The boat goes on without Juan, and he can walk to the road.
            Assert.True(boat.IsThere);
            Place next = game.World.Places[1];
            (_, _, _, double along) = game.World.NearestWay(game.Player.Position);
            Goer.Go(game, game.World.Stretches[0].Main.PointAt(Math.Max(20, along)));
            Assert.Equal(Terrain.Road, game.World.TerrainAt(game.Player.Position) == Terrain.Village ? Terrain.Road : game.World.TerrainAt(game.Player.Position));
            Assert.False(next.IsHome);
        }
    }

    [Theory]
    [InlineData(VillageChoice.Horse)]
    [InlineData(VillageChoice.Mule)]
    [InlineData(VillageChoice.Boat)]
    public void T_MOV_8_GettingOffAnywhereWithThreeDogs(VillageChoice ride)
    {
        for (int n = 0; n < 5; n++)
        {
            Game game = With(ride, n);
            Befriend(game, 3);
            game.Village!.Choose(ride);
            Assert.Equal(ride == VillageChoice.Boat ? 3 : 0, game.Dogs.Friends.Count(d => d.State == DogState.Riding));
            for (int i = 0; i < 60 * (10 + n * 13); i++)
                game.Advance(Game.StepSeconds, Along(game));
            if (game.Rides.Current is null)
                continue;
            Press(game, PlayerActions.Use);
            Assert.Null(game.Rides.Current);
            Assert.All(game.Dogs.Friends, d => Assert.InRange(d.Position.DistanceTo(game.Player.Position), 0, 25));
            Assert.Equal(3, game.Dogs.Friends.Count(d => d.State == DogState.Following));
            Assert.All(game.Dogs.Friends, d => Assert.NotEqual(Terrain.Water, game.World.TerrainAt(d.Position)));
        }
    }

    [Fact]
    public void T_DOG_10_TiredDogsRestInTheBoatAndNoneIsForgotten()
    {
        Game game = With(VillageChoice.Boat);
        Befriend(game, 3);
        Dog[] dogs = [.. game.Dogs.Friends];
        typeof(Dog).GetMethod("Tire", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(dogs[0], null);
        Set(dogs[1], "State", DogState.Away);
        game.Village!.Choose(VillageChoice.Boat);
        Wait(game, 45);
        Assert.False(dogs[0].IsTired);
        Assert.Equal(DogState.Away, dogs[1].State);
        while (game.Rides.Current is not null)
            game.Advance(Game.StepSeconds, default);
        game.Advance(Game.StepSeconds, default);
        Assert.All(dogs, d => Assert.Equal(DogState.Following, d.State));
    }

    [Fact]
    public void T_MOV_12_BackToTheVillageOnAMule()
    {
        Game game = Riding(VillageChoice.Mule);
        Press(game, PlayerActions.Use);
        VillageTests.NoCup(game);
        VillageStop village = game.Village!;
        Assert.Null(village[VillageChoice.RideOn].WhyNot);
        Assert.Equal("NO MULE TO HIRE HERE", village[VillageChoice.Mule].WhyNot);
        village.Choose(VillageChoice.RideOn);
        Assert.IsType<Mule>(game.Rides.Current);
        Press(game, PlayerActions.Use);
        VillageTests.NoCup(game);
        game.Village!.Choose(VillageChoice.Walk);
        // It belongs here, and goes back to its place.
        Assert.Null(game.Rides.Current);
        Wait(game, 0.1);
        Assert.NotNull(game.Rides.MuleAt(0));
    }

    [Theory]
    [InlineData(VillageChoice.Horse, 1)]
    [InlineData(VillageChoice.Mule, 2)]
    public void T_MOV_4d_RoundAVillageTheAnimalStillGoesHome(VillageChoice ride, int last)
    {
        Game game = Riding(ride);
        Place village = game.World.Places[last];
        RideUntil(game, () => game.Player.Position.DistanceTo(village.Position) < 60);
        // In a half circle round its lamps, on the side without the river, and on.
        double start = village.Position.HeadingTo(game.Player.Position);
        int way = game.World.RiverSide;
        for (int i = 0; i < 60 * 180 && game.Rides.Current is not null; i++)
        {
            double at = Vec2.WrapAngle(village.Position.HeadingTo(game.Player.Position) - start);
            Vec2 to = Math.Abs(at) < 2.6 ? village.Position + Vec2.FromHeading(start + way * (Math.Abs(at) + 0.3)) * 50 : game.World.Stretches[last].Main.PointAt(200);
            double off = Vec2.WrapAngle(game.Player.Position.HeadingTo(to) - game.Player.Heading);
            game.Advance(Game.StepSeconds, new PlayerInput(Math.Abs(off) < 1 ? 1 : 0, 0, Math.Clamp(off, -0.1, 0.1), false));
        }

        IReadOnlyList<GameEvent> events = game.TakeEvents();
        Assert.Null(game.Rides.Current);
        Assert.DoesNotContain(events, e => e is VillageReached reached && reached.Place == village);
        Assert.Contains(events, e => e is RideDid { Deed: RideDeed.WentHome });
        Assert.InRange(game.World.Stretches[last].Main.Nearest(game.Player.Position).Along, 40, 140);
    }

    [Fact]
    public void T_MOV_12b_ReachingForSomethingTooFastDoesNotEndTheRide()
    {
        Game game = Riding(VillageChoice.Horse);
        Find coins = game.Finds.First(f => f.Kind == FindKind.Coins && !f.IsInHut && game.World.NearestWay(f.Position) is { IsMain: true, Stretch.Index: 0 });
        RideUntil(game, () => game.Player.Position.DistanceTo(coins.Position) < 30);
        // The rider leans toward the purse, as somebody who means to pick it up would.
        for (int i = 0; i < 60 * 30 && game.Player.Position.DistanceTo(coins.Position) >= 4; i++)
        {
            double off = Vec2.WrapAngle(game.Player.Position.HeadingTo(coins.Position) - game.Player.Heading);
            game.Advance(Game.StepSeconds, new PlayerInput(Math.Abs(off) < 1 ? 1 : 0, 0, Math.Clamp(off, -0.1, 0.1), false));
        }

        game.TakeEvents();
        game.Advance(Game.StepSeconds, Along(game) with { Pressed = PlayerActions.Use });
        Assert.IsType<Horse>(game.Rides.Current);
        Assert.False(coins.IsTaken);
        Assert.Contains(game.TakeEvents(), e => e.Caption == "TOO FAST. SLOW DOWN FIRST");
    }
}

using System.Reflection;

namespace ElSilbon.Core.Tests;

/// <summary>A reason to leave the road, and one more reason not to drink.</summary>
public class TreasureTests
{
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    private static Game New(string seed = "treasure", double drunk = 0)
    {
        Game game = VillageTests.New(seed);
        game.Village!.Choose(VillageChoice.Walk);
        game.Drink.Add(drunk);
        game.TakeEvents();
        return game;
    }

    private static Find First(Game game, Func<Treasure, bool> which) => game.Finds.First(f => f.Treasure is { } t && which(t));

    private static void Put(Game game, Vec2 place)
    {
        typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [place, 0.0]);
        game.Advance(Game.StepSeconds, default);
    }

    private static string Take(Game game, Find find)
    {
        Put(game, find.Position + new Vec2(1, 1));
        game.TakeEvents();
        game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
        Assert.True(find.IsTaken, $"Value: not taken, the prompt was {game.Prompt}");
        return string.Join(" ", game.TakeEvents().OfType<Told>().Select(t => t.What));
    }

    /// <summary>One moment at which his head is clear.</summary>
    private static string SoberUp(Game game)
    {
        game.TakeEvents();
        game.Drink.Add(-99);
        game.Advance(Game.StepSeconds, default);
        return string.Join(" ", game.TakeEvents().OfType<Told>().Select(t => t.What));
    }

    [Fact]
    public void T_TRE_1_OneRealAndOneFalseOffEachWay()
    {
        var kinds = new System.Collections.Concurrent.ConcurrentBag<TreasureKind>();
        int wanted = 0, there = 0;
        Parallel.For(0, 60, i =>
        {
            World world = WorldGenerator.Create((ulong)i, 5, B);
            var jungle = new JungleGenerator(world, B);
            IReadOnlyList<Dog> dogs = FindGenerator.Create(world, B).Dogs;
            IReadOnlyList<Find> all = TreasureGenerator.Create(world, jungle, dogs, B);
            Assert.Equal(all.Select(f => (f.Treasure, f.Position)), TreasureGenerator.Create(world, jungle, dogs, B).Select(f => (f.Treasure, f.Position)));
            Interlocked.Add(ref wanted, world.Stretches.Count * 4);
            Interlocked.Add(ref there, all.Count);
            foreach (Find find in all)
            {
                Treasure treasure = find.Treasure!;
                kinds.Add(treasure.Kind);
                (_, _, double off, _) = world.NearestWay(find.Position);
                (double least, double most) = treasure.IsFalse ? (B.FalseAsideLeast, B.FalseAsideMost)
                    : treasure.Kind == TreasureKind.Jar ? (B.JarAsideLeast, B.JarAsideMost) : (B.TrinketAsideLeast, B.TrinketAsideMost);
                Assert.True(off >= least - 5 && off <= most + 0.1, $"Value: {treasure.Kind} {off:0.0} m off the way on map {i}");
                Assert.Equal(Terrain.Jungle, world.TerrainAt(find.Position));
                Assert.False(world.IsInRiver(find.Position, 3) || world.IsInCreek(find.Position, 3), $"Value: in the water on map {i}");
                Assert.All(dogs, d => Assert.True(d.Position.DistanceTo(find.Position) > 12, $"Value: beside a dog on map {i}"));
                Assert.Equal(treasure.IsFalse, treasure.Worth == 0);
                Assert.False(jungle.Near(find.Position, 2).Any(), $"Value: a plant hides it on map {i}");
            }

            // Nobody can take both at one place.
            Assert.All(all, f => Assert.All(all.Where(o => o != f), o => Assert.True(o.Position.DistanceTo(f.Position) > 15, $"Value: two together on map {i}")));
        });
        Assert.True(there >= wanted * 0.95, $"Value: {there} of {wanted}");
        Assert.Equal(Enum.GetValues<TreasureKind>().Length, kinds.Distinct().Count());
        double jars = kinds.Count(k => k == TreasureKind.Jar) / (double)kinds.Count(k => k < TreasureKind.Stones);
        Assert.InRange(jars, 0.3, 0.5);
        Assert.True(kinds.Count(k => k == TreasureKind.Toad) < kinds.Count(k => k == TreasureKind.Stones), "Value: as many toads as stones");
    }

    /// <summary>The other things keep their numbers, which older saves know them by.</summary>
    [Fact]
    public void T_TRE_1b_AfterEverythingElse()
    {
        Game game = New();
        int others = FindGenerator.Create(game.World, B).Finds.Count;
        Assert.True(game.Finds.Count > others);
        Assert.All(game.Finds.Take(others), f => Assert.Null(f.Treasure));
        Assert.All(game.Finds.Skip(others), f => Assert.Equal(FindKind.Treasure, f.Kind));
    }

    [Theory]
    [InlineData(TreasureKind.Jar, 1000, "MOROCOTAS! (GOLD COINS)")]
    [InlineData(TreasureKind.Spur, 300, "SILVER SPUR")]
    [InlineData(TreasureKind.Medal, 250, "SAINT'S MEDAL")]
    [InlineData(TreasureKind.Purse, 200, "PURSE")]
    public void T_TRE_2_FoundSober(TreasureKind kind, int points, string words)
    {
        Game game = Enumerable.Range(0, 30).Select(i => New($"treasure {i}")).First(g => g.Finds.Any(f => f.Treasure?.Kind == kind));
        string told = Take(game, First(game, t => t.Kind == kind));
        Assert.Contains(words, told);
        Assert.Contains("POINTS TO CARRY", told);
        Assert.Equal((points, 0, 0), (game.Score.Carried, game.Thinks, game.Score.Total));
        // The next village keeps it, like points from a dance.
        Put(game, game.World.Places[1].Position + new Vec2(3, 3));
        Assert.Equal((0, points), (game.Score.Carried, game.Score.Kept));
    }

    [Fact]
    public void T_TRE_3_FalseLightsAreForDrunkEyes()
    {
        Game sober = New();
        Find light = First(sober, t => t.IsFalse);
        Put(sober, light.Position + new Vec2(1, 1));
        Assert.False(sober.IsThere(light));
        Assert.Null(sober.Prompt);
        sober.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
        Assert.False(light.IsTaken);

        Game drunk = New(drunk: 60);
        light = First(drunk, t => t.IsFalse);
        Assert.True(drunk.IsThere(light));
        string told = Take(drunk, light);
        Assert.Contains("JUAN THINKS", told);
        Assert.Contains("2,000 POINTS", told);
        Assert.Equal((2000, 0, 0), (drunk.Thinks, drunk.Score.Carried, drunk.Score.Total));
        // A real one is there as well, and he can't tell which is which.
        Find real = First(drunk, t => t.Kind == TreasureKind.Jar);
        Assert.True(drunk.IsThere(real));
        Assert.Equal(told, Take(drunk, real));
        Assert.Equal((4000, 0), (drunk.Thinks, drunk.Score.Carried));
    }

    [Fact]
    public void T_TRE_4_SoberHeSeesWhatItIs()
    {
        Game game = New(drunk: 60);
        Take(game, First(game, t => t.Kind == TreasureKind.Jar));
        // Still drunk, nothing changes.
        for (int i = 0; i < 300; i++)
            game.Advance(Game.StepSeconds, default);
        Assert.Equal(2000, game.Thinks);
        string truth = SoberUp(game);
        Assert.Contains("THE GOLD COINS ARE REAL: 1,000 POINTS", truth);
        Assert.Equal((0, 1000), (game.Thinks, game.Score.Carried));

        foreach ((TreasureKind kind, string words) in new[] { (TreasureKind.Stones, "RIVER STONES"), (TreasureKind.Stirrup, "RUSTY STIRRUP"), (TreasureKind.Husks, "CORN HUSKS"), (TreasureKind.Toad, "TOAD") })
        {
            game = Enumerable.Range(0, 40).Select(i => New($"treasure {i}", 60)).First(g => g.Finds.Any(f => f.Treasure?.Kind == kind));
            Take(game, First(game, t => t.Kind == kind));
            truth = SoberUp(game);
            Assert.Contains(words, truth);
            Assert.Equal((0, 0, 0), (game.Thinks, game.Score.Carried, game.Score.Total));
            Assert.Equal(kind == TreasureKind.Toad, game.Toad is not null);
        }

        // It hops off, and is gone.
        Vec2 first = game.Toad!.Value.Place;
        for (int i = 0; i < 60 * 3; i++)
            game.Advance(Game.StepSeconds, default);
        Assert.True(game.Toad!.Value.Place.DistanceTo(first) > 1, "Value: the toad stays");
        for (int i = 0; i < 60 * 3; i++)
            game.Advance(Game.StepSeconds, default);
        Assert.Null(game.Toad);
    }

    [Fact]
    public void T_TRE_5_TheShopkeeperTellsHim()
    {
        Game game = New(drunk: 70);
        Take(game, First(game, t => t.IsFalse && t.Kind != TreasureKind.Toad));
        Take(game, First(game, t => t.Kind == TreasureKind.Jar));
        Put(game, game.World.Places[1].Position + new Vec2(3, 3));
        game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
        VillageTests.NoCup(game);
        Assert.Equal(4000, game.Thinks);
        string words = game.Village!.Choose(VillageChoice.Eat).Words;
        Assert.Contains("ESO NO VALE NADA", words);
        Assert.Contains("(That is worth nothing", words);
        Assert.Contains("THE GOLD COINS ARE REAL", words);
        // He has brought it here, so it is safe at once.
        Assert.Equal((0, 0, 1000), (game.Thinks, game.Score.Carried, game.Score.Kept));
    }

    [Fact]
    public void T_TRE_5b_BeforeHeGoesOn()
    {
        Game game = New(drunk: 90);
        Take(game, First(game, t => t.Kind == TreasureKind.Jar));
        Put(game, game.World.Places[1].Position + new Vec2(3, 3));
        game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
        VillageTests.NoCup(game);
        game.TakeEvents();
        game.Village!.Choose(VillageChoice.Walk);
        IReadOnlyList<GameEvent> events = game.TakeEvents();
        Assert.Contains(events.OfType<Told>(), t => t.What.Contains("THE GOLD COINS ARE REAL"));
        Assert.Equal((0, 1000), (game.Thinks, game.Score.Kept));
        // The save that is made on leaving knows it.
        Assert.Equal((1000, 0), (events.OfType<NightSaved>().Last().Save.Kept, events.OfType<NightSaved>().Last().Save.InDoubt.Count));
    }

    /// <summary>What he had with him when he came to a village is as safe as if he had known it, and what he found after that isn't.</summary>
    [Fact]
    public void T_TRE_5c_SafeSinceTheVillage()
    {
        Game game = New(drunk: 90);
        Take(game, First(game, t => t.Kind == TreasureKind.Jar));
        Put(game, game.World.Places[1].Position + new Vec2(3, 3));
        // Through the village without stopping, and saved there.
        NightSave save = game.TakeEvents().OfType<NightSaved>().Last().Save;
        foreach (Game later in new[] { game, Game.Load(save) })
        {
            if (later.Village is not null)
            {
                VillageTests.NoCup(later);
                Assert.Single(later.InDoubt);
                continue;
            }

            Put(later, later.World.Stretches[1].Main.PointAt(150));
            SoberUp(later);
            Assert.Equal((0, 0, 1000), (later.Thinks, later.Score.Carried, later.Score.Kept));
        }

        Assert.Equal(save.InDoubt, save.InDoubtButSafe);

        // Back to the first village with it: it isn't safe there, and neither is a sober man's.
        game = New(drunk: 70);
        Take(game, First(game, t => t.Kind == TreasureKind.Jar));
        Put(game, game.World.Places[0].Position + new Vec2(3, 3));
        game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
        VillageTests.NoCup(game);
        game.Village!.Choose(VillageChoice.Eat);
        Assert.Equal((0, 1000, 0), (game.Thinks, game.Score.Carried, game.Score.Kept));
    }

    [Fact]
    public void T_TRE_5d_EatingBeforeTheCup()
    {
        Game game = New(drunk: 60);
        Take(game, First(game, t => t.Kind == TreasureKind.Jar));
        Put(game, game.World.Places[1].Position + new Vec2(3, 3));
        game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
        Assert.True(game.Village!.IsCupOffered);
        string words = game.Village.AnswerCup(CupAnswer.EatFirst).Words;
        Assert.Contains("YOU EAT FIRST", words);
        Assert.Contains("THE GOLD COINS ARE REAL", words);
    }

    /// <summary>Dawn comes while he eats, and the last page still tells it.</summary>
    [Fact]
    public void T_TRE_6c_DawnAtTheTable()
    {
        Game game = New(drunk: 90);
        Take(game, First(game, t => t.IsFalse));
        Put(game, game.World.Places[1].Position + new Vec2(3, 3));
        NightSave save = game.TakeEvents().OfType<NightSaved>().Last().Save;
        game = Game.Load(save with { Minutes = B.NightMinutes - 1 });
        VillageTests.NoCup(game);
        game.Village!.Choose(VillageChoice.Eat);
        Assert.Equal(GameStatus.Dawn, game.Status);
        Assert.Contains("GOLD", game.LastTruth);
    }

    [Fact]
    public void T_TRE_6_Saved()
    {
        Game game = New(drunk: 90);
        Take(game, First(game, t => t.IsFalse));
        Take(game, First(game, t => t.Kind == TreasureKind.Jar));
        Put(game, game.World.Places[1].Position + new Vec2(3, 3));
        NightSave save = game.TakeEvents().OfType<NightSaved>().Last().Save;
        Game loaded = Game.Load(save);
        Assert.Equal((game.Thinks, 4000), (loaded.Thinks, game.Thinks));
        Assert.Equal(game.InDoubt.Select(f => f.Position), loaded.InDoubt.Select(f => f.Position));
        Assert.All(loaded.InDoubt, f => Assert.True(f.IsTaken));
    }

    /// <summary>Dawn doesn't wait until he is sober.</summary>
    [Fact]
    public void T_TRE_6b_TheEndOfTheNightShowsIt()
    {
        Game game = New(drunk: 100);
        Take(game, First(game, t => t.IsFalse));
        Take(game, First(game, t => t.Kind == TreasureKind.Jar));
        typeof(GameClock).GetMethod("Spend", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)!.Invoke(game.Clock, [B.NightMinutes]);
        game.Drink.Add(100);
        game.Advance(Game.StepSeconds, default);
        Assert.Equal(GameStatus.Dawn, game.Status);
        Assert.Equal((0, 1000), (game.Thinks, game.Score.Lost));
        Assert.Contains("ONLY", game.LastTruth.Replace("IT WAS A TOAD", "ONLY"));
    }

    [Fact]
    public void T_TRE_7_PeopleSay()
    {
        Game game = New();
        Find jar = First(game, t => t.Kind == TreasureKind.Jar), other = game.Finds.Last(f => f.Treasure is { IsFalse: false });
        Vec2 near = jar.Position + new Vec2(0, 30);
        typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [near, near.HeadingTo(jar.Position)]);
        string Hear()
        {
            for (int i = 0; i < 60; i++)
                game.Advance(Game.StepSeconds, default);
            return string.Join(" ", game.TakeEvents().OfType<Told>().Select(t => t.What));
        }

        Assert.Contains("BLUISH LIGHT", Hear());
        near = other.Position + new Vec2(0, 30);
        typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [near, near.HeadingTo(other.Position)]);
        Assert.DoesNotContain("BLUISH LIGHT", Hear());
    }
}

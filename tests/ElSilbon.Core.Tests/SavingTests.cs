using System.Reflection;

namespace ElSilbon.Core.Tests;

public class SavingTests
{
    private static NightSave Again(NightSave save)
    {
        var shelf = new Shelf(null);
        shelf.Put("night", save);
        return shelf.Get<NightSave>("night")!;
    }

    /// <summary>Everything the player has and sees, in words.</summary>
    private static string Seen(Game g) => string.Join("\n",
        $"points {g.Score.Total} carried {g.Score.Carried} kept {g.Score.Kept} villages {g.Score.Villages} driven off {g.Score.TimesDrivenOff} times back {g.Score.TimesBack}",
        $"whip {g.Belongings.HasWhip} pole {g.Belongings.GarrochaStrikes} chili {g.Belongings.Chili} arepas {g.Belongings.Arepas} money {g.Belongings.Money} in hand {g.Belongings.InHand}",
        "dogs " + string.Join(", ", g.Dogs.Friends.Select(d => $"{d.Name} {d.State} tired {d.IsTired}")),
        "lost dogs " + string.Join(", ", g.Dogs.All.Where(d => d.State == DogState.Lost).Select(d => $"{d.Name} {d.Position.X:0} {d.Position.Y:0}")),
        "finds " + string.Join("", g.Finds.Select(f => f.IsTaken ? "x" : "o")) + $" thinks {g.Thinks}",
        $"on {g.Rides.Current?.Kind} " + string.Join(", ", g.Rides.All.OfType<Mount>().Select(m => $"{m.Kind} of {m.Village} at home {m.IsAtVillage} waits {m.IsWaiting}")),
        $"gone {g.Silbon.State == SilbonStateKind.DrivenOff} whistle {g.Whistle.Level} {g.Whistle.Direction}");

    /// <summary>What changes from one frame to the next, and by how much it may.</summary>
    private static (double Is, double Within)[] Moving(Game g) =>
    [
        (g.Clock.Minutes, 0.02), (g.World.DistanceHome(g.Player.Position), 1), (g.Player.Heading, 0.2), (g.Player.Breath, 0.01), (g.Drink.Level, 0.01),
        (g.Silbon.Courage, 0.1), (g.Silbon.Position.DistanceTo(g.Player.Position), 1),
    ];

    private static readonly Dictionary<string, Habits> Kinds = new()
    {
        ["on foot"] = new(),
        ["by mule"] = new(Arms: false, Rides: [VillageChoice.RideOn, VillageChoice.Mule, VillageChoice.Horse]),
        ["by boat"] = new(Sings: true, Rides: [VillageChoice.Boat]),
        ["drunk"] = new(Cups: 2, Dances: true, Rides: [VillageChoice.Horse]),
    };

    /// <summary>Without him nothing makes a rider get off, so this one still sits in the saddle in the next village.</summary>
    private static bool IsPeaceful(string kind) => kind == "by mule";

    private static List<(NightSave Save, string Seen, (double Is, double Within)[] Moving)> SavesOf(string kind, int seed)
    {
        var saves = new List<(NightSave, string, (double, double)[])>();
        Game game = new(new GameOptions($"save {seed}", Difficulty.Normal, SilbonOn: !(IsPeaceful(kind) && seed % 2 == 0)));
        var player = new Traveler(Kinds[kind], new Person(0.6, 0.02, new SeededRandom((ulong)seed)));
        player.Play(game, g =>
        {
            foreach (NightSaved e in g.TakeEvents().OfType<NightSaved>())
                saves.Add((e.Save, Seen(g), Moving(g)));
        });
        return saves;
    }

    /// <summary>At every village, on foot, by mule, by boat and drunk: what is there after loading is what was there.</summary>
    [Fact]
    public void T_SAV_1_TheSameNight()
    {
        (string Kind, int Seed)[] nights = [.. from kind in Kinds.Keys from seed in Enumerable.Range(1, 5) select (kind, seed)];
        var all = new List<NightSave>[nights.Length];
        Parallel.For(0, nights.Length, i =>
        {
            all[i] = [];
            foreach ((NightSave save, string seen, (double Is, double Within)[] moving) in SavesOf(nights[i].Kind, nights[i].Seed))
            {
                all[i].Add(save);
                Game loaded = Game.Load(Again(save));
                // A frame or less of the night has passed since the save was made.
                Assert.Equal(seen, Seen(loaded));
                foreach (((double Is, double Within) was, (double Is, double) now) in moving.Zip(Moving(loaded)))
                    Assert.InRange(now.Is, was.Is - was.Within, was.Is + was.Within);
            }
        });
        NightSave[] saves = [.. all.SelectMany(a => a)];
        Assert.True(saves.Length > 80, $"Value: only {saves.Length} saves");
        Assert.Contains(saves, s => s.Departure is null && s.Friends.Count > 0);
        Assert.Contains(saves, s => s.Departure is null && s.Drunk > 30);
        VillageChoice[] never = [.. new[] { VillageChoice.Walk, VillageChoice.Horse, VillageChoice.Mule, VillageChoice.RideOn, VillageChoice.Boat }.Where(how => saves.All(s => s.Departure != how))];
        Assert.True(never.Length == 0, $"Value: nobody left by {string.Join(", ", never)}");
    }

    /// <summary>Two games from one save play the same to the end, and the end is a real one.</summary>
    [Fact]
    public void T_SAV_1b_ToTheEnd()
    {
        string[] kinds = [.. Kinds.Keys];
        Parallel.For(0, 8, i =>
        {
            List<(NightSave Save, string, (double, double)[])> saves = SavesOf(kinds[i % 4], 20 + i);
            NightSave save = saves[Math.Min(saves.Count - 1, 2 + i % 3)].Save;
            string[] ends = [.. Enumerable.Range(0, 2).AsParallel().Select(_ =>
            {
                Game game = Game.Load(Again(save));
                new Traveler(Kinds[kinds[i % 4]], new Person(0.6, 0.02, new SeededRandom(5))).Play(game);
                Assert.NotEqual(GameStatus.Playing, game.Status);
                return $"{game.Status} {game.Clock.Minutes:R} {game.Player.Position} {game.Silbon.Position} {Seen(game)}";
            })];
            Assert.Equal(ends[0], ends[1]);
        });
    }

    /// <summary>Nothing about a saved night is forgotten: whoever gives the game or its parts something new to remember is asked here whether it belongs into the save.</summary>
    [Fact]
    public void T_SAV_1c_NewMemoryIsSavedToo()
    {
        var known = new Dictionary<Type, int> { [typeof(Game)] = 77, [typeof(DogPack)] = 14, [typeof(Dog)] = 19, [typeof(Silbon)] = 19, [typeof(Player)] = 11, [typeof(Belongings)] = 7, [typeof(ScoreKeeper)] = 11, [typeof(Tricks)] = 8, [typeof(VillagePast)] = 5, [typeof(AnimalChorus)] = 6, [typeof(Glimpses)] = 6 };
        string[] changed = [.. known.Select(k => (k.Key.Name, Count: k.Value, Now: k.Key.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Length))
            .Where(k => k.Now != k.Count).Select(k => $"{k.Name} remembers {k.Now} things, not {k.Count}")];
        Assert.True(changed.Length == 0, $"Value: {string.Join("; ", changed)}. Does the new one belong into NightSave? Then change this number.");
    }

    private static (NightFile File, Game Game) AtVillageWithPoints()
    {
        Game game = new(new GameOptions("back", Difficulty.Normal));
        var file = new NightFile { Id = "one" };
        VillageTests.NoCup(game);
        game.Village!.Choose(VillageChoice.Walk);
        game.Score.Carry(2250);
        typeof(Silbon).GetProperty("Position")!.SetValue(game.Silbon, game.World.Places[^1].Position);
        typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [game.World.Places[1].Position + new Vec2(3, 3), 0.0]);
        game.Advance(1 / 60.0, default);
        foreach (NightSaved e in game.TakeEvents().OfType<NightSaved>())
            file.Add(e.Save);
        return (file, game);
    }

    [Fact]
    public void T_SAV_2_GoingBack()
    {
        (NightFile file, Game game) = AtVillageWithPoints();
        Assert.Equal(2500, game.Score.Total);
        Assert.Equal(1, file.Newest!.Farthest);
        game.Advance(1 / 60.0, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
        VillageTests.NoCup(game);
        game.Village!.Choose(VillageChoice.Walk);
        foreach (NightSaved e in game.TakeEvents().OfType<NightSaved>())
            file.Add(e.Save);
        Assert.Equal(VillageChoice.Walk, file.Newest.Departure);
        Assert.Equal(0, file.CostOfGoingOn);

        // He is caught. The save made on leaving is gone, and going on costs.
        file.End();
        Assert.True(file.IsOver);
        Assert.Null(file.Newest!.Departure);
        Assert.Equal(1000, file.CostOfGoingOn);
        Game back = Game.Load(file.GoBackTo(1));
        Assert.Equal((1500, 1, 1000), (back.Score.Total, back.Score.TimesBack, back.Score.ForGoingBack));
        Assert.False(file.IsOver);
        // Closed and opened again now, it is still paid for, and not paid for twice.
        Assert.Equal(0, file.CostOfGoingOn);
        Assert.Equal(1500, Game.Load(file.GoOn()!).Score.Total);

        // A second time costs a thousand more, and never more than there is.
        file.End();
        Assert.Equal(500, file.PointsAfterGoingBack(1));
        Assert.Equal(500, Game.Load(file.GoBackTo(1)).Score.Total);
        file.End();
        back = Game.Load(file.GoBackTo(1));
        Assert.Equal((0, 3, 2500), (back.Score.Total, back.Score.TimesBack, back.Score.ForGoingBack));
        // Half is lost of what is left, not of what it cost.
        back.Score.Carry(400);
        back.Score.ReachVillage();
        back.Score.Fail();
        Assert.Equal((400 + 250) / 2, back.Score.Total);
    }

    /// <summary>Who had less than a thousand pays what there was, and isn't asked for the rest later.</summary>
    [Fact]
    public void T_SAV_2c_NoDebts()
    {
        (NightFile file, _) = AtVillageWithPoints();
        NightSave first = file.Newest! with { Kept = 250 };
        file.Add(first);
        file.End();
        Assert.Equal((0, 500), (file.GoBackTo(1).Points, file.Paid));
        file.Add(first with { Kept = 3250, Farthest = 2, Minutes = first.Minutes + 60, TimesBack = 1, ForGoingBack = 500 });
        file.End();
        Assert.Equal((3000, 2000), (file.Newest!.Points, file.PointsAfterGoingBack(2)));
        Assert.Equal(2000, file.GoBackTo(2).Points);

        // Paid a thousand at the third village, then only 300 at the first, where there was no more. The next time costs a thousand again.
        (file, _) = AtVillageWithPoints();
        first = file.Newest! with { Kept = 50 };
        file.Add(first);
        NightSave third = first with { Kept = 2250, Farthest = 3, Minutes = first.Minutes + 60 };
        file.Add(third);
        file.End();
        Assert.Equal(1000, third.Points - file.GoBackTo(3).Points);
        file.End();
        NightSave again = file.GoBackTo(1);
        Assert.Equal((0, first.Points), (again.Points, again.ForGoingBack));
        file.Add(third with { TimesBack = 2, ForGoingBack = again.ForGoingBack });
        file.End();
        Assert.Equal(1000, file.Newest!.Points - file.PointsAfterGoingBack(3));
    }

    /// <summary>A file that can be read, but tells of a night that can't be.</summary>
    [Fact]
    public void T_SAV_3d_ImpossibleNights()
    {
        NightSave good = AtVillageWithPoints().File.Newest!;
        Assert.NotNull(Game.TryLoad(good));
        Assert.Null(Game.TryLoad(good with { At = 77 }));
        Assert.Null(Game.TryLoad(good with { Dogs = [] }));
        Assert.Null(Game.TryLoad(good with { Luck = [1] }));
        Assert.Null(Game.TryLoad(good with { Minutes = 9999 }));
        Assert.Null(Game.TryLoad(good with { Player = new Vec2(double.NaN, 0) }));
        Assert.Null(Game.TryLoad(good with { Departure = VillageChoice.Whip }));
    }

    /// <summary>Later villages are forgotten when Juan goes back to an earlier one, and a night without a village can't be gone on with.</summary>
    [Fact]
    public void T_SAV_2b_WhatIsForgotten()
    {
        (NightFile file, Game game) = AtVillageWithPoints();
        typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [game.World.Places[2].Position + new Vec2(3, 3), 0.0]);
        game.Advance(1 / 60.0, default);
        foreach (NightSaved e in game.TakeEvents().OfType<NightSaved>())
            file.Add(e.Save);
        file.End();
        Assert.Equal([1, 2], file.Arrivals.Keys.Order());
        Assert.Equal(2, file.Newest!.Farthest);
        file.GoBackTo(1);
        Assert.Equal([1], file.Arrivals.Keys);

        var first = new NightFile { Id = "two" };
        Game start = new(new GameOptions("back", Difficulty.Normal));
        VillageTests.NoCup(start);
        start.Village!.Choose(VillageChoice.Walk);
        first.Add(start.TakeEvents().OfType<NightSaved>().Single().Save);
        Assert.NotNull(first.Newest);
        first.End();
        Assert.Null(first.Newest);
    }

    /// <summary>A file that was cut off, is empty or is nonsense is set aside, and the game goes on with a fresh one.</summary>
    [Fact]
    public void T_SAV_3_DamagedFiles()
    {
        string folder = Path.Combine(Path.GetTempPath(), "elsilbon-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var shelf = new Shelf(folder);
            Assert.Null(shelf.Get<Settings>("settings"));
            shelf.Put("settings", new Settings { Whistle = 7 });
            Assert.Equal(7, new Shelf(folder).Get<Settings>("settings")!.Whistle);
            string file = Path.Combine(folder, "settings.json"), good = File.ReadAllText(file);
            int aside = 0;
            foreach (string bad in new[] { good[..(good.Length / 2)], "", "null", "\0\0\0\0", "{\"Whistle\":\"loud\"}", "[1,2]" })
            {
                File.WriteAllText(file, bad);
                Assert.Null(shelf.Get<Settings>("settings"));
                Assert.False(File.Exists(file), $"Value: \"{bad}\" is still in the way");
                Assert.Equal(++aside, Directory.GetFiles(folder, "settings.damaged-*.json").Length);
            }

            // Numbers that make no sense are put right.
            File.WriteAllText(file, "{\"Whistle\":99,\"Animals\":-4,\"Captions\":17,\"Newer\":true}");
            Assert.Equal((10, 0, CaptionSize.Normal), shelf.Get<Settings>("settings")!.PutRight() is var s ? (s.Whistle, s.Animals, s.Captions) : default);
            shelf.Remove("settings");
            Assert.Null(shelf.Get<Settings>("settings"));
            Assert.Null(shelf.Problem);
        }
        finally
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
        }
    }

    /// <summary>A disk that refuses stops nothing: it is said, and kept in memory.</summary>
    [Fact]
    public void T_SAV_3b_ARefusingDisk()
    {
        string notAFolder = Path.GetTempFileName();
        try
        {
            var shelf = new Shelf(notAFolder);
            shelf.Put("settings", new Settings { Whistle = 3 });
            Assert.NotNull(shelf.Problem);
            Assert.Equal(3, shelf.Get<Settings>("settings")!.Whistle);
        }
        finally
        {
            File.Delete(notAFolder);
        }
    }

    private static string NewFolder() => Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "elsilbon-test-" + Guid.NewGuid().ToString("N"))).FullName;

    /// <summary>What was kept last counts, though an older file lies on the disk and can't be replaced.</summary>
    [Fact]
    public void T_SAV_3e_TheOldFileNeverComesBack()
    {
        string folder = NewFolder(), file = Path.Combine(folder, "night.json");
        try
        {
            var shelf = new Shelf(folder);
            shelf.Put("night", new Settings { Whistle = 1 });
            // Somebody else holds the file: it can be read, but neither replaced nor deleted.
            using (File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                shelf.Put("night", new Settings { Whistle = 2 });
                Assert.NotNull(shelf.Problem);
                Assert.Equal(2, shelf.Get<Settings>("night")!.Whistle);
                // Something else can be written. That doesn't make the first one safe.
                shelf.Put("settings", new Settings { Whistle = 9 });
                Assert.NotNull(shelf.Problem);
                Assert.Equal(2, shelf.Get<Settings>("night")!.Whistle);
                shelf.Remove("night");
                Assert.Null(shelf.Get<Settings>("night"));
            }

            shelf.Put("night", new Settings { Whistle = 3 });
            Assert.Null(shelf.Problem);
            Assert.Equal(3, new Shelf(folder).Get<Settings>("night")!.Whistle);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    /// <summary>A file that can't be read just now isn't lost, and nothing is written over it.</summary>
    [Fact]
    public void T_SAV_3f_ALockedFile()
    {
        string folder = NewFolder(), file = Path.Combine(folder, "scores.json");
        try
        {
            new Shelf(folder).Put("scores", new Settings { Whistle = 1 });
            var shelf = new Shelf(folder);
            using (File.Open(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Assert.Null(shelf.Get<Settings>("scores"));
                Assert.NotNull(shelf.Problem);
            }

            shelf.Put("scores", new Settings { Whistle = 2 });
            Assert.NotNull(shelf.Problem);
            Assert.Equal(2, shelf.Get<Settings>("scores")!.Whistle);
            Assert.Equal(1, new Shelf(folder).Get<Settings>("scores")!.Whistle);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [Fact]
    public void T_SAV_3g_ThePlayerIsTold()
    {
        string folder = NewFolder();
        try
        {
            File.WriteAllText(Path.Combine(folder, "night.json"), "{");
            var shelf = new Shelf(folder);
            Assert.Null(shelf.Get<NightFile>("night"));
            Assert.Equal(["night"], shelf.TakeDamaged());
            Assert.Empty(shelf.TakeDamaged());
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    /// <summary>Files that can be read, with contents that nobody could have saved.</summary>
    [Fact]
    public void T_SAV_3h_ImpossibleFiles()
    {
        NightFile good = AtVillageWithPoints().File;
        NightSave save = good.Newest!;
        Assert.True(good.CanBeRead);
        Assert.False(new NightFile { Id = "x", Arrivals = { [2] = save } }.CanBeRead);
        Assert.False(new NightFile { Id = "x", Arrivals = { [1] = null! } }.CanBeRead);
        Assert.False(new NightFile { Id = "x", IsOver = true, Departure = save with { Departure = VillageChoice.Walk } }.CanBeRead);

        string folder = NewFolder();
        try
        {
            File.WriteAllText(Path.Combine(folder, "scores.json"), "{\"Lines\":[null,{\"Night\":\"a\",\"Points\":5,\"Difficulty\":\"Easy\",\"Word\":\"luna\",\"Date\":\"2026-12-28\",\"IsHome\":true}]}");
            ScoreTable table = new Shelf(folder).Get<ScoreTable>("scores")!.PutRight();
            Assert.Equal(5, Assert.Single(table.Best(Difficulty.Easy)).Points);
            File.WriteAllText(Path.Combine(folder, "scores.json"), "{\"Lines\":[{\"Night\":\"a\",\"Points\":5}]}");
            Assert.Null(new Shelf(folder).Get<ScoreTable>("scores"));
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    /// <summary>Whoever presses E in the very moment of arriving has still arrived.</summary>
    [Fact]
    public void T_SAV_1d_StoppingAtOnce()
    {
        Game game = new(new GameOptions("back", Difficulty.Normal));
        VillageTests.NoCup(game);
        game.Village!.Choose(VillageChoice.Walk);
        game.TakeEvents();
        typeof(Silbon).GetProperty("Position")!.SetValue(game.Silbon, game.World.Places[^1].Position);
        typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [game.World.Places[1].Position + new Vec2(3, 3), 0.0]);
        game.Advance(1 / 60.0, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
        Assert.NotNull(game.Village);
        NightSave arrival = Assert.Single(game.TakeEvents().OfType<NightSaved>()).Save;
        Assert.Equal((1, null), (arrival.At, arrival.Departure));
        Assert.NotNull(Game.TryLoad(arrival));
    }

    /// <summary>A save holds places on the map. When the map maker changes, the number must change too, and old saves are set aside.</summary>
    [Fact]
    public void T_SAV_3c_AnotherMap()
    {
        ulong print = 17;
        foreach (string word in new[] { "luna", "jungle", "caño" })
        {
            World world = WorldGenerator.Create(SeededRandom.SeedFrom(word), 5);
            (IReadOnlyList<Find> finds, IReadOnlyList<Dog> dogs) = FindGenerator.Create(world, GameBalance.For(Difficulty.Normal));
            foreach (Vec2 p in world.Places.Select(p => p.Position).Concat(finds.Select(f => f.Position)).Concat(dogs.Select(d => d.Position)))
                print = print * 1099511628211 + (ulong)(long)Math.Round(p.X) * 7 + (ulong)(long)Math.Round(p.Y);
        }

        Assert.True((NightSave.CurrentVersion, print) == (1, 1756593408573332484UL), $"Value: version {NightSave.CurrentVersion}, map {print}");
        (NightFile file, _) = AtVillageWithPoints();
        Assert.True(file.CanBeRead);
        file.Add(file.Newest! with { Version = NightSave.CurrentVersion + 1 });
        Assert.False(file.CanBeRead);
    }

    [Fact]
    public void T_PTS_2_TenBest()
    {
        var table = new ScoreTable();
        for (int i = 1; i <= 11; i++)
            Assert.True(table.Add(new ScoreLine($"night {i}", i * 100, Difficulty.Normal, "luna", "2026-12-28", i % 2 == 0)));
        table.Add(new ScoreLine("other", 50, Difficulty.Hard, "sol", "2026-12-28", false));
        Assert.Equal(Enumerable.Range(2, 10).Reverse().Select(i => i * 100), table.Best(Difficulty.Normal).Select(l => l.Points));
        Assert.Equal(50, Assert.Single(table.Best(Difficulty.Hard)).Points);
        Assert.Empty(table.Best(Difficulty.Easy));
        Assert.False(table.Add(new ScoreLine("poor", 150, Difficulty.Normal, "luna", "2026-12-28", false)));

        // One night is there once, with its best end, however often somebody goes back.
        Assert.True(table.Add(new ScoreLine("night 5", 5000, Difficulty.Normal, "luna", "2026-12-28", true)));
        Assert.False(table.Add(new ScoreLine("night 5", 4000, Difficulty.Normal, "luna", "2026-12-28", false)));
        Assert.Equal(5000, table.Best(Difficulty.Normal).Single(l => l.Night == "night 5").Points);
        Assert.Equal(10, table.Best(Difficulty.Normal).Count);
    }
}

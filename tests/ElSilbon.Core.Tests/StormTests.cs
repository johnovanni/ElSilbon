namespace ElSilbon.Core.Tests;

public class StormTests
{
    private const double Dt = 1 / 60.0;
    private const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    // Made once for all these tests.
    private static readonly Lazy<World[]> Worlds = new(() => [.. ParallelEnumerable.Range(1, 320).AsOrdered().Select(seed => WorldGenerator.Create((ulong)seed, 5, B))]);

    private static IEnumerable<(World World, Stretch Stretch)> Dealt(EncounterKind kind, int count) =>
        Worlds.Value
            .Select(w => (w, w.Stretches.FirstOrDefault(s => s.Encounter == kind)))
            .Where(p => p.Item2 is not null).Take(count)!;

    /// <summary>Juan on this way, and him off to one side.</summary>
    private static EncounterScene Scene(World world, Stretch stretch, bool trail, double share)
    {
        RoadPath way = trail ? stretch.Trail : stretch.Main;
        double along = way.Length * share;
        Vec2 juan = way.PointAt(along);
        var him = new Silbon(world.OnLand(juan + Vec2.FromHeading(way.HeadingAt(along) - world.RiverSide * Math.PI / 2) * 350), world, B, new SeededRandom(1));
        return new EncounterScene(world, stretch, new Player(juan, way.HeadingAt(along)), him, B, new SeededRandom(world.Seed), 100);
    }

    /// <summary>For T_SEE_1: what a storm and the wrong whistle tell.</summary>
    internal static List<GameEvent> EventsInTheStorm()
    {
        var told = new List<GameEvent>();
        foreach (EncounterKind kind in new[] { EncounterKind.Rainstorm, EncounterKind.WrongWhistle })
        {
            (World world, Stretch stretch) = Dealt(kind, 1).First();
            EncounterScene scene = Scene(world, stretch, false, 0.4);
            Encounter encounter = Encounter.For(kind, true);
            Assert.True(encounter.TryStart(scene));
            while (encounter.Step(scene, Dt))
                told.AddRange(encounter.TakeEvents());
        }

        return told;
    }

    /// <summary>A bird whistles from ahead, while he is behind.</summary>
    [Fact]
    public void T_ENC_13_WrongWhistle()
    {
        int tried = 0;
        foreach ((World world, Stretch stretch) in Dealt(EncounterKind.WrongWhistle, 100))
            foreach (bool trail in new[] { false, true })
            {
                tried++;
                EncounterScene scene = Scene(world, stretch, trail, 0.55);
                Encounter encounter = Encounter.For(EncounterKind.WrongWhistle, !trail);
                Assert.True(encounter.TryStart(scene), $"Value: seed {world.Seed}, trail {trail}");
                Vec2 juan = scene.Player.Position, him = scene.Silbon.Position;
                Assert.InRange(him.DistanceTo(juan), 300, 340);
                var calls = new List<(AnimalCalls Call, double At)>();
                double now = 0;
                while (encounter.Step(scene, Dt))
                {
                    now += Dt;
                    calls.AddRange(encounter.TakeEvents().OfType<AnimalCalls>().Select(c => (c, now)));
                }

                Assert.InRange(now, 49.5, 50.5);
                Assert.InRange(calls.Count, 6, 7);
                foreach ((AnimalCalls call, _) in calls)
                {
                    Assert.Equal(AnimalKind.Pauraque, call.Kind);
                    Assert.InRange(call.From.DistanceTo(juan), 40, 110);
                    double apart = Math.Abs(Vec2.WrapAngle(juan.HeadingTo(call.From) - juan.HeadingTo(him)));
                    Assert.True(apart >= Math.PI / 2, $"Value: the bird is only {apart * 180 / Math.PI:0} degrees from him");
                }

                for (int i = 1; i < calls.Count; i++)
                    Assert.InRange(calls[i].At - calls[i - 1].At, 7.9, 8.1);
            }

        Assert.Equal(200, tried);

        // Nothing whistles over his own notes, and the bird is still when he is near.
        (World w, Stretch s) = Dealt(EncounterKind.WrongWhistle, 1).First();
        EncounterScene near = Scene(w, s, false, 0.55);
        Encounter one = Encounter.For(EncounterKind.WrongWhistle, true);
        Assert.True(one.TryStart(near));
        for (int i = 0; i < 60 * 9; i++)
            Assert.True(one.Step(near with { IsWhistling = true }, Dt));
        Assert.DoesNotContain(one.TakeEvents(), e => e is AnimalCalls);
        Assert.False(one.Step(near with { Player = new Player(near.Silbon.Position + new Vec2(149, 0), 0) }, Dt));
    }

    [Fact]
    public void T_ENC_13b_Rainstorm()
    {
        int tried = 0;
        foreach ((World world, Stretch stretch) in Dealt(EncounterKind.Rainstorm, 100))
            foreach (bool trail in new[] { false, true })
            {
                tried++;
                EncounterScene scene = Scene(world, stretch, trail, 0.45);
                var storm = (Rainstorm)Encounter.For(EncounterKind.Rainstorm, !trail);
                Assert.True(storm.TryStart(scene), $"Value: seed {world.Seed}, trail {trail}");
                Assert.InRange(scene.Silbon.Position.DistanceTo(scene.Player.Position), 300, 400);
                double now = 0, before = 0;
                double? lightning = null;
                while (storm.Step(scene, Dt))
                {
                    now += Dt;
                    Assert.InRange(Math.Abs(storm.Rain - before), 0, Dt / 6 + 1e-6);
                    before = storm.Rain;
                    if (now is > 6.1 and < 83.9)
                        Assert.Equal(1, storm.Rain);
                    foreach (GameEvent e in storm.TakeEvents())
                        if (e is Lightning)
                        {
                            if (lightning is { } last)
                                Assert.InRange(now - last, 9 - Dt, 18 + Dt);
                            lightning = now;
                        }
                        else if (e is Thunder)
                        {
                            Assert.InRange(now - lightning!.Value, 2 - Dt, 4 + Dt);
                        }
                }

                Assert.InRange(now, 89.9, 90.1);
                Assert.True(lightning > 60, "Value: no lightning toward the end");
                Assert.True(storm.Rain < 0.01);
            }

        Assert.Equal(200, tried);
    }

    /// <summary>He gains on a walker in the rain, as on the long straight.</summary>
    [Fact]
    public void T_ENC_13c_HeComesFasterInTheRain()
    {
        (World world, Stretch stretch) = Dealt(EncounterKind.Rainstorm, 1).First();
        EncounterScene scene = Scene(world, stretch, false, 0.45);
        Encounter storm = Encounter.For(EncounterKind.Rainstorm, true);
        Assert.True(storm.TryStart(scene));
        double along = stretch.Main.Length * 0.45, now = 0;
        while (scene.Silbon.State != SilbonStateKind.Hunting && now < 90)
        {
            now += Dt;
            along += B.WalkSpeed * Dt;
            Vec2 juan = stretch.Main.PointAt(Math.Min(along, stretch.Main.Length - 100));
            storm.Step(scene with { Player = new Player(juan, 0) }, Dt);
            scene.Silbon.Step(new SilbonSenses(juan, 0, false, false, false, 100, 130), Dt);
        }

        Assert.InRange(now, 25, 89);
    }

    /// <summary>In a real night: how far one sees, that nothing calls, and that the toads are busy afterward.</summary>
    [Fact]
    public void T_ENC_13d_TheNightInTheRain()
    {
        foreach (bool trail in new[] { false, true })
        {
            Game game = Enumerable.Range(0, 200).Select(i => new Game(new GameOptions($"rain {i}", Difficulty.Normal))).First(g => g.World.Stretches.Any(s => s.Encounter == EncounterKind.Rainstorm));
            Stretch stretch = game.World.Stretches.First(s => s.Encounter == EncounterKind.Rainstorm);
            VillageTests.NoCup(game);
            game.Village!.Choose(VillageChoice.Walk);
            RoadPath way = trail ? stretch.Trail : stretch.Main;
            double along = way.Length * 0.4;
            typeof(Player).GetMethod("StepTo", Inside)!.Invoke(game.Player, [way.PointAt(along), way.HeadingAt(along)]);
            typeof(Game).GetField("_sinceVillage", Inside)!.SetValue(game, 100.0);
            if (trail)
                ((HashSet<int>)typeof(Game).GetField("_trailsStarted", Inside)!.GetValue(game)!).Add(stretch.Index);
            void FarOff() => typeof(Silbon).GetProperty("Position")!.SetValue(game.Silbon, game.World.OnLand(game.Player.Position + Vec2.FromHeading(way.HeadingAt(along) + Math.PI) * 380));
            FarOff();
            Assert.Equal(0, game.Rain);
            double least = 999;
            int calls = 0;
            bool rained = false;
            for (int i = 0; i < 60 * 100 && (game.Rain > 0 || !rained); i++)
            {
                // He is kept away: only the weather is looked at here.
                FarOff();
                game.Advance(Dt, default);
                rained |= game.Rain > 0;
                least = Math.Min(least, game.ViewDistance);
                calls += game.TakeEvents().Count(e => e is AnimalCalls) * (game.Rain >= 1 ? 1 : 0);
                if (game.Rain >= 1)
                    Assert.Equal(trail ? 85 : 130, game.ViewDistance, 6);
            }

            Assert.True(rained, "Value: it never rained");
            Assert.Equal(trail ? 85 : 130, least, 6);
            Assert.Equal(0, calls);
            Assert.True(game.IsWet);
            for (int i = 0; i < 60 * 299; i++)
            {
                FarOff();
                game.Advance(Dt, default);
            }

            Assert.True(game.IsWet);
            for (int i = 0; i < 60 * 3; i++)
                game.Advance(Dt, default);
            Assert.False(game.IsWet);
        }

        // Twice as many toads.
        int Toads(bool isWet)
        {
            var chorus = new AnimalChorus(new SeededRandom(3), B);
            int toads = 0;
            for (double t = 0; t < 40_000; t += 0.25)
                toads += chorus.Step(0.25, new AnimalMoment(300, default, 0, null) { IsWet = isWet }).Count(e => e is AnimalCalls { Kind: AnimalKind.Toad });
            return toads;
        }

        Assert.InRange(Toads(true) / (double)Toads(false), 1.7, 2.3);
    }

    /// <summary>T-ENC-10d: most bolts stand where Juan looks, or he would hardly ever see one (ES-028). Each has a shape of its own.</summary>
    [Fact]
    public void T_ENC_10d_BoltsAreSeen()
    {
        var bolts = new List<(double Off, int Shape)>();
        foreach ((World world, Stretch stretch) in Dealt(EncounterKind.Rainstorm, 60))
        {
            List<Lightning> Strike()
            {
                EncounterScene scene = Scene(world, stretch, false, 0.45);
                Encounter storm = Encounter.For(EncounterKind.Rainstorm, true);
                Assert.True(storm.TryStart(scene));
                var all = new List<Lightning>();
                while (storm.Step(scene, Dt))
                    all.AddRange(storm.TakeEvents().OfType<Lightning>());
                bolts.AddRange(all.Select(l => (Math.Abs(Vec2.WrapAngle(l.Heading - scene.Player.Heading)), l.Shape)));
                return all;
            }

            Assert.Equal(Strike(), Strike());
        }

        Assert.InRange(bolts.Count(b => b.Off < 0.61) / (double)bolts.Count, 0.6, 0.85);
        Assert.Contains(bolts, b => b.Off > 2);
        Assert.True(bolts.Select(b => b.Shape).Distinct().Count() > 50);
    }

    /// <summary>A real flash, but only one: it rises once and then only falls, and never comes twice within two seconds. Nothing flickers.</summary>
    [Fact]
    public void T_SEE_9_OneFlashAtATime()
    {
        double before = 0;
        bool falls = false;
        for (double t = 0; t < 3; t += 0.01)
        {
            double now = Lightning.Brightness(t);
            Assert.InRange(now, 0, 1);
            falls |= now < before;
            Assert.True(!falls || now <= before, $"Value: it rises again at {t:0.00} s");
            before = now;
            Assert.InRange(Lightning.BoltLight(t), 0, 1);
            Assert.True(Lightning.BoltLight(t) == 0 || t < 0.46);
        }

        Assert.Equal(0, Lightning.Brightness(0));
        Assert.True(Lightning.Brightness(0.06) > 0.95);
        Assert.InRange(Lightning.Brightness(0.36), 0.4, 0.6);
        Assert.Equal(0, Lightning.Brightness(1.4));
        Assert.True(Lightning.BoltLight(0.06) > 0.95);
        foreach ((World world, Stretch stretch) in Dealt(EncounterKind.Rainstorm, 60))
        {
            EncounterScene scene = Scene(world, stretch, false, 0.45);
            Encounter storm = Encounter.For(EncounterKind.Rainstorm, true);
            Assert.True(storm.TryStart(scene));
            double since = 99;
            while (storm.Step(scene, Dt))
            {
                since += Dt;
                foreach (GameEvent _ in storm.TakeEvents().Where(e => e is Lightning))
                {
                    Assert.True(since > 2);
                    since = 0;
                }
            }
        }
    }
}

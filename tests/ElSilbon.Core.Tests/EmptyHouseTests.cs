using System.Reflection;

namespace ElSilbon.Core.Tests;

public class EmptyHouseTests
{
    private const double Dt = 1 / 60.0;
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    private static IEnumerable<(World World, Stretch Stretch)> WithHuts(int count) =>
        Enumerable.Range(1, 400).Select(seed => WorldGenerator.Create((ulong)seed, 5, B))
            .Select(w => (w, w.Stretches.FirstOrDefault(s => s.Encounter == EncounterKind.EmptyHouse)))
            .Where(p => p.Item2 is not null).Take(count)!;

    /// <summary>Juan walking toward the hut on this way, 320 m away as the crow flies, and him far off.</summary>
    private static (EncounterScene Scene, Hut Hut, RoadPath Way) Before(World world, Stretch stretch, bool trail)
    {
        RoadPath way = trail ? stretch.Trail : stretch.Main;
        Hut hut = world.Huts.Single(h => h.Stretch == stretch.Index && h.IsOnTrail == trail);
        double along = stretch.Fork + 11, at = way.Nearest(hut.House.Door).Along;
        while (along < at && way.PointAt(along).DistanceTo(hut.Seat) > B.StandingFarthest)
            along += 1;
        Vec2 juan = way.PointAt(along);
        var him = new Silbon(world.OnLand(juan + Vec2.FromHeading(way.HeadingAt(along) - world.RiverSide * Math.PI / 2) * 350), world, B, new SeededRandom(1));
        return (new EncounterScene(world, stretch, new Player(juan, way.HeadingAt(along)), him, B, new SeededRandom(5), 100), hut, way);
    }

    private static SilbonSenses At(Vec2 juan, bool running = false) => new(juan, 0, false, false, false, 100, 250, Running: running);

    [Fact]
    public void T_ENC_5_HeCountsAtTheHut()
    {
        int started = 0, tried = 0;
        foreach ((World world, Stretch stretch) in WithHuts(10))
            foreach (bool trail in new[] { false, true })
            {
                tried++;
                (EncounterScene scene, Hut hut, RoadPath way) = Before(world, stretch, trail);
                // The hut stands beside this way, dark, out of the water and of everybody's way.
                Assert.InRange(way.Nearest(hut.House.Door).Distance, 6, 14);
                Assert.Equal(House.EmptyLook, hut.House.Look);
                Assert.False(world.IsInCreek(hut.Seat, 1) || world.IsInRiver(hut.Seat, 1));
                Assert.All(hut.House.Corners(0.5), c => Assert.True(way.Nearest(c).Distance > B.RoadHalfWidth + 1));
                if (scene.Player.Position.DistanceTo(hut.Seat) < Cano.Nearest(B, !trail))
                    continue;
                Assert.True(Encounter.For(EncounterKind.EmptyHouse, !trail).TryStart(scene));
                started++;
                Silbon him = scene.Silbon;
                Assert.Equal((SilbonStateKind.Counting, hut.Seat), (him.State, him.Position));

                // Walking past at 30 m he counts on, and the count goes up.
                Vec2 past = hut.Seat + (way.PointAt(way.Nearest(hut.Seat).Along) - hut.Seat).Normalized() * 30;
                int counted = him.BonesCounted;
                for (int i = 0; i < 60 * 10; i++)
                    him.Step(At(past), Dt);
                Assert.Equal((SilbonStateKind.Counting, hut.Seat), (him.State, him.Position));
                Assert.True(him.BonesCounted > counted);

                // Until he has counted all, and goes.
                for (int i = 0; i < 60 * (B.CountSeconds - 9); i++)
                    him.Step(At(past), Dt);
                Assert.Equal((SilbonStateKind.Withdrawing, 0), (him.State, him.BonesCounted));
            }

        Assert.True(started >= tried * 0.9, $"Value: began at {started} huts of {tried}");
    }

    [Fact]
    public void T_ENC_5b_WhatMakesHimLookUp()
    {
        (World world, Stretch stretch) = WithHuts(1).Single();
        Vec2 Toward(Hut hut, double meters) => hut.Seat + Vec2.FromHeading(hut.House.Facing) * meters;
        foreach ((string what, Action<Silbon, Hut> does) in new (string, Action<Silbon, Hut>)[]
                 {
                     ("walking at 24 m", (him, hut) => him.Step(At(Toward(hut, 24)), Dt)),
                     ("running at 59 m", (him, hut) => him.Step(At(Toward(hut, 59), running: true), Dt)),
                     ("a strike", (him, hut) => { him.Frighten(3); him.Step(At(Toward(hut, 70)), Dt); }),
                 })
        {
            (EncounterScene scene, Hut hut, _) = Before(world, stretch, false);
            Assert.True(Encounter.For(EncounterKind.EmptyHouse, true).TryStart(scene));
            does(scene.Silbon, hut);
            Assert.True(scene.Silbon.State == SilbonStateKind.Hunting, $"Value: {what}: {scene.Silbon.State}");
        }
    }

    [Fact]
    public void T_ENC_5c_WhatIsInside()
    {
        for (int seed = 0, seen = 0; seen < 3; seed++)
        {
            Game game = VillageTests.New($"hut {seed}");
            if (game.World.Huts.Count == 0)
                continue;
            seen++;
            Hut hut = game.World.Huts[0];
            Find loot = game.Finds.Single(f => f.Position == hut.Loot);
            game.Village!.Choose(VillageChoice.Walk);
            Vec2 door = hut.Loot + Vec2.FromHeading(hut.House.Facing) * 2;
            typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [door, hut.House.Facing + Math.PI]);
            game.Advance(Game.StepSeconds, default);
            Assert.Equal("E   LOOK INSIDE THE HUT", game.Prompt);
            (int money, int chili, int arepas) = (game.Belongings.Money, game.Belongings.Chili, game.Belongings.Arepas);
            game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
            Assert.True(loot.IsTaken);
            Assert.True(game.Belongings.Money + game.Belongings.Chili + game.Belongings.Arepas > money + chili + arepas);
            Assert.Contains(game.TakeEvents(), e => e is Told t && t.What.StartsWith("INSIDE THE HUT", StringComparison.Ordinal));
            game.Advance(Game.StepSeconds, default);
            Assert.NotEqual("E   LOOK INSIDE THE HUT", game.Prompt);
        }
    }

    [Fact]
    public void T_ENC_5d_ChiliInTheHutWithAFullBag()
    {
        for (int seed = 0; ; seed++)
        {
            Game game = VillageTests.New($"hut chili {seed}");
            if (game.World.Huts.Select(h => game.Finds.Single(f => f.Position == h.Loot)).FirstOrDefault(f => f.Kind == FindKind.Chili) is not { } loot)
                continue;
            Hut hut = game.World.Huts.Single(h => h.Loot == loot.Position);
            game.Village!.Choose(VillageChoice.Walk);
            game.Belongings.AddChili(9);
            Vec2 door = hut.Loot + Vec2.FromHeading(hut.House.Facing) * 2;
            typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [door, hut.House.Facing + Math.PI]);
            game.Advance(Game.StepSeconds, default);
            Assert.Equal("E   LOOK INSIDE THE HUT", game.Prompt);
            game.TakeEvents();
            game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
            // Somebody left other things too: nobody walks away with nothing (ES-024).
            Assert.True(loot.IsTaken);
            Assert.True(game.Belongings.Arepas > 0 || game.Belongings.Money > game.Balance.MoneyAtStart);
            Assert.Equal(game.Balance.ChiliMost, game.Belongings.Chili);
            Assert.Contains(game.TakeEvents(), e => e is Told t && t.What.StartsWith("INSIDE THE HUT", StringComparison.Ordinal));
            return;
        }
    }

    [Fact]
    public void T_HOU_5_NobodyWalksIntoAHut()
    {
        foreach ((World world, Stretch _) in WithHuts(6))
        {
            var jungle = new JungleGenerator(world, B);
            foreach (Hut hut in world.Huts)
            {
                var player = new Player(hut.House.Door + Vec2.FromHeading(hut.House.Facing) * 6, hut.House.Facing + Math.PI);
                for (int i = 0; i < 60 * 5; i++)
                {
                    player.Step(new PlayerInput(1, 0, 0, false), world, jungle, B, Dt);
                    Assert.False(hut.House.Contains(player.Position, 0.25));
                }
            }
        }
    }
}

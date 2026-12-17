namespace ElSilbon.Core.Tests;

public class RiverTests
{
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    [Fact]
    public void T_RIV_1_BesideTheWholeWay()
    {
        Parallel.For(0, 150, i =>
        {
            World world = WorldGenerator.Create((ulong)i, 1 + i % 5, B);
            RoadPath river = world.River!;
            foreach (Place place in world.Places)
            {
                Assert.True(river.Nearest(place.Position).Distance is > 19 and < 33, $"Value: {river.Nearest(place.Position).Distance:0.0} m from {place.Name}, map {i}");
                // Always on the same side, and Juan can stand in the village.
                Assert.Equal(place.Position, world.OnLand(place.Position));
            }

            for (int k = 1; k < world.Places.Count; k++)
                Assert.True(world.LandingAt(k) > world.LandingAt(k - 1) + 600);
            foreach (Stretch stretch in world.Stretches)
                foreach (RoadPath way in new[] { stretch.Main, stretch.Trail })
                    for (double s = 0; s < way.Length; s += 10)
                    {
                        Vec2 p = way.PointAt(s);
                        Assert.True(river.Nearest(p).Distance > 18, $"Value: the way is {river.Nearest(p).Distance:0.0} m from the river, map {i}");
                        Assert.Equal(p, world.OnLand(p));
                    }

            // It doesn't cross itself, or turn sharply.
            for (double s = 20; s < river.Length; s += 10)
                Assert.True(Math.Abs(Vec2.WrapAngle(river.HeadingAt(s) - river.HeadingAt(s - 20))) < 0.9, $"Value: a sharp bend at {s}, map {i}");
            foreach (House house in world.Houses)
                foreach (Vec2 corner in house.Corners(0.5))
                    Assert.True(river.Nearest(corner).Distance > B.RiverHalfWidth, $"Value: a house in the river, map {i}");
        });
    }

    [Fact]
    public void T_RIV_2_NobodyWalksIntoIt()
    {
        for (int n = 0; n < 6; n++)
        {
            Game game = new(GameOptions.Short($"river {n}", Difficulty.Normal, 0, false));
            Vec2 across = game.World.River!.PointAt(game.World.LandingAt(0) + 150) * 1;
            Vec2 away = across + (across - game.World.OnLand(across)) * 4;
            for (int i = 0; i < 60 * 90; i++)
            {
                double off = Vec2.WrapAngle(game.Player.Position.HeadingTo(away) - game.Player.Heading);
                game.Advance(Game.StepSeconds, new PlayerInput(1, 0, Math.Clamp(off, -0.1, 0.1), true));
                Assert.NotEqual(Terrain.Water, game.World.TerrainAt(game.Player.Position));
                Assert.Equal(game.Player.Position, game.World.OnLand(game.Player.Position, 0));
            }

            Assert.Contains(game.TakeEvents(), e => e is EdgeReached { IsRiver: true });
        }
    }

    [Fact]
    public void T_RIV_3_NothingLiesOrGrowsInIt()
    {
        for (int i = 0; i < 40; i++)
        {
            World world = WorldGenerator.Create((ulong)i, 5, B);
            (IReadOnlyList<Find> finds, IReadOnlyList<Dog> dogs) = FindGenerator.Create(world, B);
            Assert.All(finds.Select(f => f.Position).Concat(dogs.Select(d => d.Position)), p => Assert.True(world.River!.Nearest(p).Distance > B.RiverHalfWidth + 2));
            if (i >= 6)
                continue;
            var jungle = new JungleGenerator(world, B);
            for (double s = 50; s < world.River!.Length - 50; s += 60)
                Assert.DoesNotContain(jungle.Near(world.River.PointAt(s), 30), p => world.River.Nearest(p.Position).Distance < B.RiverHalfWidth);
        }
    }

    [Fact]
    public void T_RIV_4_HeStaysOnThisSide()
    {
        Parallel.For(0, 24, i =>
        {
            Game game = new(new GameOptions($"bank {i}", (Difficulty)(i % 3)));
            VillageTests.NoCup(game);
            new Traveler(new Habits(i % 3), new Person(0.75, 0.06, new SeededRandom((ulong)i))).Play(game, g =>
            {
                // Measured here, and not by the rule that keeps him there.
                (double distance, double along) = g.World.River!.Nearest(g.Silbon.Position);
                Vec2 from = g.Silbon.Position - g.World.River.PointAt(along);
                bool isBeyond = from.Dot(Vec2.FromHeading(g.World.River.HeadingAt(along) + g.World.RiverSide * Math.PI / 2)) > 0;
                Assert.True(distance > 7 && (!isBeyond || distance > 700), $"Value: {g.Silbon.State} {distance:0.0} m from the middle of the river, beyond: {isBeyond}");
            });
        });
    }

    /// <summary>Juan stands on the bank, and he comes from the side along it.</summary>
    [Fact]
    public void T_RIV_5_HeGoesAlongTheBankAndIsNotStuck()
    {
        for (int n = 0; n < 10; n++)
        {
            World world = WorldGenerator.Create((ulong)n, 2, B);
            RoadPath river = world.River!;
            double at = world.LandingAt(0) + 250;
            Vec2 juan = world.OnLand(river.PointAt(at), 1), from = world.OnLand(river.PointAt(at + 110), 1);
            var him = new Silbon(from, world, B, new SeededRandom((ulong)n));
            for (int i = 0; i < 60 * 60 && him.State != SilbonStateKind.Holding; i++)
                him.Step(new SilbonSenses(juan, 0, false, false, false, 999, 250), 1 / 60.0);
            Assert.Equal(SilbonStateKind.Holding, him.State);
            // And when he has lost his courage, he gets away.
            him.Frighten(100);
            for (int i = 0; i < 60 * 20; i++)
                him.Step(new SilbonSenses(juan, 0, false, false, false, 999, 250), 1 / 60.0);
            Assert.True(him.Position.DistanceTo(juan) > 495, $"Value: only {him.Position.DistanceTo(juan):0} m away after 20 seconds");
        }
    }

    /// <summary>After he has looked for somebody who hides, he goes off, wherever that is, and can be heard going.</summary>
    [Fact]
    public void T_RIV_7_HeGivesUpEverywhere()
    {
        for (int n = 0; n < 12; n++)
        {
            World world = WorldGenerator.Create((ulong)n, 3, B);
            RoadPath road = world.Stretches[1].Main;
            for (double at = 60; at < road.Length - 40; at += 45)
            {
                Vec2 juan = road.PointAt(at) + Vec2.FromHeading(road.HeadingAt(at) + Math.PI / 2) * (n % 2 == 0 ? 10 : -10);
                Vec2 start = juan + Vec2.FromHeading(n) * 60;
                if (world.OnLand(juan, 2) != juan || world.OnLand(start, 2) != start || world.Places.Any(p => p.Position.DistanceTo(start) < 92))
                    continue;
                var him = new Silbon(start, world, B, new SeededRandom(1));
                double farthest = 0;
                for (int i = 0; i < 60 * 75; i++)
                {
                    him.Step(new SilbonSenses(juan, 0, true, true, false, 999, 250), 1 / 60.0);
                    Assert.NotEqual(SilbonStateKind.Hunting, him.State);
                    farthest = Math.Max(farthest, him.Position.DistanceTo(juan));
                }

                Assert.True(farthest >= 200, $"Value: he stays within {farthest:0} m, map {n}, at {at:0}");
            }
        }
    }

    /// <summary>Driven off with the river behind him, near villages and far from them, he is gone in time.</summary>
    [Fact]
    public void T_RIV_6_HeGetsAwayFromEverywhere()
    {
        for (int n = 0; n < 12; n++)
        {
            World world = WorldGenerator.Create((ulong)n, 3, B);
            for (double at = world.LandingAt(0) + 100; at < world.LandingAt(3); at += 70)
            {
                Vec2 place = world.River!.PointAt(at), bank = world.OnLand(place, 4);
                if (world.Places.Any(p => p.Position.DistanceTo(bank) < 92))
                    continue;
                var him = new Silbon(bank, world, B, new SeededRandom(1));
                Vec2 juan = bank + (bank - place).Normalized() * 3;
                him.Frighten(100);
                for (int i = 0; i < 60 * 15; i++)
                    him.Step(new SilbonSenses(juan, 0, false, false, false, 999, 250), 1 / 60.0);
                Assert.True(him.Position.DistanceTo(juan) > 450, $"Value: {him.Position.DistanceTo(juan):0} m after 15 s, map {n}, at {at:0}");
            }
        }
    }
}

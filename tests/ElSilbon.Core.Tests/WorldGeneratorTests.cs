namespace ElSilbon.Core.Tests;

public class WorldGeneratorTests
{
    public static IEnumerable<World> Worlds(int count, int stretches = 2) =>
        Enumerable.Range(1, count).Select(seed => WorldGenerator.Create((ulong)seed, stretches));

    [Fact]
    public void T_JRN_1_Lengths()
    {
        foreach (World world in Worlds(200))
        {
            Assert.Equal(2, world.Stretches.Count);
            Assert.Equal(3, world.Places.Count);
            foreach (Stretch stretch in world.Stretches)
            {
                Vec2 from = world.Places[stretch.Index].Position, to = world.Places[stretch.Index + 1].Position;
                Assert.InRange(stretch.Main.Length, 1300, 1500);
                Assert.InRange(stretch.Trail.Length, 900, 1100);
                foreach (RoadPath path in new[] { stretch.Main, stretch.Trail })
                {
                    Assert.InRange(path.PointAt(0).DistanceTo(from), 0, 1);
                    Assert.InRange(path.PointAt(path.Length).DistanceTo(to), 0, 1);
                }
            }
        }
    }

    [Fact]
    public void T_JRN_12_TheWholeWayHome()
    {
        Parallel.For(0, 200, i =>
        {
            Game game = new(new GameOptions($"whole {i}", (Difficulty)(i % 3)));
            World world = game.World;
            Assert.Equal(6, world.Places.Count);
            Assert.Equal(5, world.Places.Count(p => !p.IsHome));
            Assert.Equal(6, world.Places.Select(p => p.Name).Distinct().Count());
            Assert.True(world.Places[^1].IsHome);
            Assert.InRange(world.Stretches.Sum(s => s.Main.Length), 6500, 7500);
            Assert.Equal(0, game.Clock.Minutes);
        });
    }

    [Fact]
    public void T_GEN_2_SeedsMakeMaps()
    {
        Vec2[] Points(ulong seed) =>
            [.. WorldGenerator.Create(seed, 2).Stretches.SelectMany(s => Enumerable.Range(0, 100).Select(i => s.Main.PointAt(i * 13)))];
        Assert.Equal(Points(1), Points(1));
        Assert.NotEqual(Points(1), Points(2));
    }

    [Fact]
    public void T_JRN_9_DirectionHome()
    {
        foreach (World world in Worlds(50))
        {
            double all = world.Stretches.Sum(s => s.Main.Length), last = double.MaxValue;
            Assert.InRange(world.DistanceHome(world.Places[0].Position), all - 5, all + 5);
            foreach (Stretch stretch in world.Stretches)
                for (double s = 0; s < stretch.Main.Length - 70; s += 10)
                {
                    Vec2 here = stretch.Main.PointAt(s);
                    double facing = stretch.Main.HeadingAt(s), home = world.DirectionHome(here);
                    Assert.InRange(Vec2.WrapAngle(home - facing), -Math.PI / 4, Math.PI / 4);
                    Assert.InRange(Vec2.WrapAngle(home - (facing + Math.PI / 2)), -3 * Math.PI / 4, -Math.PI / 4);
                    Assert.InRange(world.DistanceHome(here), 0, last + 1e-6);
                    last = world.DistanceHome(here);
                }
        }
    }

    [Fact]
    public void ArrowPointsBackToTheRoadWhenLost()
    {
        World world = WorldGenerator.Create(4, 2);
        RoadPath main = world.Stretches[0].Main;
        double facing = main.HeadingAt(500);
        Vec2 lost = main.PointAt(500) + Vec2.FromHeading(facing + Math.PI / 2) * 20;
        Assert.InRange(Vec2.WrapAngle(world.DirectionHome(lost) - (facing - Math.PI / 2)), -0.4, 0.4);
    }

    [Fact]
    public void StraightIsStraight()
    {
        foreach (World world in Worlds(200))
        {
            Stretch stretch = Assert.Single(world.Stretches, s => s.Encounter == EncounterKind.LongStraight);
            (double from, double to) = stretch.Straight!.Value;
            Assert.Equal(200, to - from, 6);
            double heading = stretch.Main.HeadingAt(from + 1);
            for (double s = from + 1; s < to; s += 3)
                Assert.InRange(Vec2.WrapAngle(stretch.Main.HeadingAt(s) - heading), -0.035, 0.035);
            Assert.Single(world.Stretches, s => s.Encounter == EncounterKind.StandingInRoad && s.Straight is null);
        }
    }

    [Fact]
    public void NoBendIsTooTight()
    {
        foreach (World world in Worlds(100))
            foreach (Stretch stretch in world.Stretches)
                for (double s = 0; s < stretch.Main.Length - 20; s += 5)
                    Assert.InRange(Math.Abs(Vec2.WrapAngle(stretch.Main.HeadingAt(s + 20) - stretch.Main.HeadingAt(s))), 0, 0.5);
    }

    [Fact]
    public void TheForkIsNearTheVillageAndTheWaysPartProperly()
    {
        foreach (World world in Worlds(200))
            foreach (Stretch stretch in world.Stretches)
            {
                Assert.InRange(stretch.Fork, 100, 200);
                Assert.InRange(stretch.Trail.Nearest(stretch.Main.PointAt(stretch.Fork - 1)).Distance, 0, 0.5);
                for (double s = stretch.Fork + 90; s < stretch.Main.Length - stretch.Fork - 90; s += 10)
                    Assert.True(stretch.Trail.Nearest(stretch.Main.PointAt(s)).Distance > 40, $"seed {world.Seed} at {s}");
            }
    }

    [Theory]
    [InlineData(2, 200)]
    [InlineData(5, 100)]
    public void RoadsDoNotCross(int stretches, int count)
    {
        foreach (World world in Worlds(count, stretches))
            foreach (Stretch a in world.Stretches)
                foreach (Stretch b in world.Stretches.Where(b => b.Index > a.Index))
                    foreach (RoadPath pa in new[] { a.Main, a.Trail })
                        foreach (RoadPath pb in new[] { b.Main, b.Trail })
                            for (double s = 0; s < pa.Length - 60; s += 10)
                                Assert.True(pb.Nearest(pa.PointAt(s)).Distance > 20, $"seed {world.Seed}, {a.Index} and {b.Index} at {s}");
    }

    [Fact]
    public void TerrainIsWhatItLooksLike()
    {
        World world = WorldGenerator.Create(7, 2);
        Stretch stretch = world.Stretches[0];
        Vec2 road = stretch.Main.PointAt(600), side = Vec2.FromHeading(stretch.Main.HeadingAt(600) + Math.PI / 2);
        Assert.Equal(Terrain.Village, world.TerrainAt(world.Places[0].Position - new Vec2(29 * world.RiverSide, 0)));
        Assert.Equal(Terrain.Road, world.TerrainAt(road + side * 3.9));
        Assert.Equal(Terrain.Jungle, world.TerrainAt(road + side * 4.2));
        Assert.Equal(Terrain.Trail, world.TerrainAt(stretch.Trail.PointAt(500)));
        Assert.Equal(Terrain.ThickJungle, world.TerrainAt(new Vec2(-3000, 0)));
        Assert.Equal(world.Places[1], world.VillageAt(world.Places[1].Position));
        Assert.Null(world.VillageAt(road));
        Assert.True(world.Places[^1].IsHome);
        Assert.False(world.Places[0].IsHome);
    }

    [Fact]
    public void QuickLookupAgreesWithMeasuringEveryWay()
    {
        World world = WorldGenerator.Create(12, 5);
        var random = new SeededRandom(3);
        for (int i = 0; i < 4000; i++)
        {
            Stretch s = random.Pick(world.Stretches);
            Vec2 p = s.Main.PointAt(random.Range(0, 1400)) + new Vec2(random.Range(-1, 1), random.Range(-1, 1)) * random.Range(0, 450);
            double main = world.Stretches.Min(x => x.Main.Nearest(p).Distance), trail = world.Stretches.Min(x => x.Trail.Nearest(p).Distance);
            Assert.InRange(world.NearestWay(p).Distance, Math.Min(main, trail), Math.Min(main, trail + 0.5) + 1e-9);
            Terrain expected = world.River!.Nearest(p).Distance < 7 || world.Creeks.Any(c => c.Water.Nearest(p).Distance < c.HalfWidth && !c.IsOnLog(p) && !c.IsOnFord(p)) ? Terrain.Water : world.VillageAt(p) is not null ? Terrain.Village : main <= 4 ? Terrain.Road : trail <= 1.5 ? Terrain.Trail
                : Math.Min(main, trail) > 300 ? Terrain.ThickJungle : Terrain.Jungle;
            Assert.Equal(expected, world.TerrainAt(p));
        }
    }
}

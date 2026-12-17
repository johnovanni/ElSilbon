namespace ElSilbon.Core.Tests;

public class CanoTests
{
    private const double Dt = 1 / 60.0;
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    /// <summary>Maps whose night deals the caño, with its stretch.</summary>
    private static IEnumerable<(World World, Stretch Stretch, Creek Creek)> WithCreeks(int count)
    {
        int found = 0;
        for (ulong seed = 1; found < count; seed++)
        {
            World world = WorldGenerator.Create(seed, 5, B);
            if (world.Stretches.FirstOrDefault(s => s.Creek is not null) is not { Creek: { } creek } stretch)
                continue;
            found++;
            yield return (world, stretch, creek);
        }
    }

    private static bool IsWet(Creek creek, Vec2 p) => creek.Water.Nearest(p).Distance < creek.HalfWidth;

    /// <summary>Where on this way the creek crosses it, and how often.</summary>
    private static (int Times, double Along) Crossings(Creek creek, RoadPath way)
    {
        (int times, double first, bool was) = (0, -1, false);
        for (double s = 0; s < way.Length; s += 0.5)
        {
            bool wet = IsWet(creek, way.PointAt(s));
            if (wet && !was)
                (times, first) = (times + 1, first < 0 ? s : first);
            was = wet;
        }

        return (times, first);
    }

    [Fact]
    public void T_CAN_1_TheCreekCrossesBothWays()
    {
        int maps = 0, nights = 0;
        for (ulong seed = 1; seed <= 300; seed++)
        {
            World world = WorldGenerator.Create(seed, 5, B);
            Stretch? dealt = world.Stretches.FirstOrDefault(s => s.Encounter == EncounterKind.Cano);
            if (dealt is null)
                continue;
            nights++;
            Assert.All(world.Stretches.Where(s => s != dealt), s => Assert.Null(s.Creek));
            if (dealt.Creek is not { } creek)
                continue;
            maps++;
            foreach (RoadPath way in new[] { dealt.Main, dealt.Trail })
            {
                (int times, double along) = Crossings(creek, way);
                Assert.Equal(1, times);
                Assert.InRange(along / way.Length, 0.3, 0.7);
            }

            Assert.True(world.River!.Nearest(creek.Water.Points[^1]).Distance < B.RiverHalfWidth, $"Value: it doesn't reach the river, map {seed}");
            Assert.True(dealt.Main.Nearest(creek.Water.Points[0]).Distance >= 150, $"Value: it begins only {dealt.Main.Nearest(creek.Water.Points[0]).Distance:0} m from the road, map {seed}");
            Assert.All(world.Places, p => Assert.True(creek.Water.Nearest(p.Position).Distance > B.LampReach + 30));
            (IReadOnlyList<Find> finds, IReadOnlyList<Dog> dogs) = FindGenerator.Create(world, B);
            Assert.All(finds.Select(f => f.Position).Concat(dogs.Select(d => d.Position)), p => Assert.True(creek.Water.Nearest(p).Distance > creek.HalfWidth + 2, $"Value: something lies in the caño, map {seed}"));
        }

        // Nearly every night that deals it can make it. Otherwise he stands in the road instead.
        Assert.True(maps >= nights * 0.9 && maps >= 50, $"Value: {maps} creeks in {nights} nights");
    }

    [Fact]
    public void T_CAN_2b_TheCaptionSaysWhatACanoIs() =>
        Assert.Equal("The caño (creek) is too deep to wade. Cross on the log, or by the stones on the road.", new EdgeReached(IsCreek: true).Caption);

    [Fact]
    public void T_CAN_2_OnlyAtTheLogOrTheFord()
    {
        foreach ((World world, Stretch stretch, Creek creek) in WithCreeks(12))
        {
            var jungle = new JungleGenerator(world, B);
            // Straight across, halfway between road and trail.
            double half = creek.Water.Nearest(creek.Log).Along / 2 + creek.Water.Nearest(creek.Ford).Along / 2;
            Vec2 middle = creek.Water.PointAt(half), across = Vec2.FromHeading(creek.Water.HeadingAt(half) + Math.PI / 2);
            var player = new Player(middle - across * 12, Math.Atan2(across.X, across.Y));
            for (int i = 0; i < 60 * 20; i++)
            {
                player.Step(new PlayerInput(1, 0, 0, false), world, jungle, B, Dt);
                Assert.NotEqual(Terrain.Water, world.TerrainAt(player.Position));
            }

            Assert.True(player.IsAtEdge && creek.SideOf(player.Position) == creek.SideOf(middle - across * 12), "Value: walked across the caño");
            // Along the trail over the log, and along the road over the ford.
            foreach ((RoadPath way, Vec2 crossing) in new[] { (stretch.Trail, creek.Log), (stretch.Main, creek.Ford) })
            {
                double at = way.Nearest(crossing).Along;
                var walker = new Player(way.PointAt(at - 20), way.HeadingAt(at - 20));
                for (int i = 0; i < 60 * 12; i++)
                {
                    double off = Vec2.WrapAngle(walker.Position.HeadingTo(way.PointAt(way.Nearest(walker.Position).Along + 4)) - walker.Heading);
                    walker.Step(new PlayerInput(1, 0, Math.Clamp(off, -0.1, 0.1), false), world, jungle, B, Dt);
                    Assert.NotEqual(Terrain.Water, world.TerrainAt(walker.Position));
                }

                Assert.True(way.Nearest(walker.Position).Along > at + 15, $"Value: stuck at the {(way == stretch.Trail ? "log" : "ford")}");
            }
        }
    }

    [Fact]
    public void T_CAN_3_HeWaitsBeyond()
    {
        int started = 0, tried = 0;
        foreach ((World world, Stretch stretch, Creek creek) in WithCreeks(12))
            foreach (bool trail in new[] { true, false })
            {
                tried++;
                RoadPath way = trail ? stretch.Trail : stretch.Main;
                double crossing = way.Nearest(trail ? creek.Log : creek.Ford).Along, nearest = Cano.Nearest(B, !trail);
                Vec2 waits = way.PointAt(crossing + B.CanoWaitsBeyond);
                // Walking on: the first place past the fork from which he may be put there.
                double along = stretch.Fork + 11;
                while (along < crossing && waits.DistanceTo(way.PointAt(along)) > B.StandingFarthest)
                    along += 1;
                Vec2 start = way.PointAt(along);
                // Before the fork it doesn't begin.
                var before = new EncounterScene(world, stretch, new Player(way.PointAt(stretch.Fork - 20), way.HeadingAt(0)), new Silbon(start + new Vec2(600, 0), world, B, new SeededRandom(1)), B, new SeededRandom(5), 100);
                Assert.False(Encounter.For(EncounterKind.Cano, !trail).TryStart(before));
                if (waits.DistanceTo(start) < nearest)
                    continue;
                var him = new Silbon(world.OnLand(start + Vec2.FromHeading(way.HeadingAt(along) - world.RiverSide * Math.PI / 2) * 350), world, B, new SeededRandom(1));
                var scene = new EncounterScene(world, stretch, new Player(start, way.HeadingAt(along)), him, B, new SeededRandom(5), 100);
                Assert.True(Encounter.For(EncounterKind.Cano, !trail).TryStart(scene), $"Value: seed {world.Seed} trail {trail} along {along:0} fork {stretch.Fork:0} crossing {crossing:0} dist {waits.DistanceTo(start):0} way {scene.PlayerWay().IsMain} quiet {scene.IsQuiet} him {him.Position.DistanceTo(start):0}");
                started++;
                Assert.InRange(way.Nearest(him.Position).Along - crossing, 11, 13);
                Assert.InRange(way.Nearest(him.Position).Distance, 0, 0.1);
                // He waits while Juan is on this side, however near.
                Vec2 stood = him.Position;
                foreach (double back in new[] { 200.0, 80, 20, creek.HalfWidth + 1 })
                {
                    Vec2 juan = way.PointAt(crossing - back);
                    for (int i = 0; i < 30; i++)
                        him.Step(new SilbonSenses(juan, 0, false, false, false, 100, 250), Dt);
                    Assert.Equal((SilbonStateKind.Standing, stood), (him.State, him.Position));
                }

                // Over the water he comes for him.
                Vec2 over = way.PointAt(crossing + creek.HalfWidth + 1.5);
                him.Step(new SilbonSenses(over, 0, false, false, false, 100, 250), Dt);
                Assert.Equal(SilbonStateKind.Hunting, him.State);
            }

        Assert.True(started >= tried * 0.9, $"Value: began on {started} ways of {tried}");
    }

    [Fact]
    public void T_CAN_4_ItMayBeginInTheVillagesFirstMinute()
    {
        // He can't hunt before Juan crosses, so he may already be put beyond the caño while the village is near. Never where Juan can see it.
        int started = 0;
        foreach ((World world, Stretch stretch, Creek creek) in WithCreeks(12))
        {
            RoadPath way = stretch.Main;
            double crossing = way.Nearest(creek.Ford).Along, along = stretch.Fork + 11;
            Vec2 waits = way.PointAt(crossing + B.CanoWaitsBeyond);
            while (along < crossing && waits.DistanceTo(way.PointAt(along)) > B.StandingFarthest)
                along += 1;
            Vec2 start = way.PointAt(along);
            if (waits.DistanceTo(start) < B.AppearNearest)
                continue;
            var him = new Silbon(world.OnLand(start + Vec2.FromHeading(way.HeadingAt(along) - world.RiverSide * Math.PI / 2) * 350), world, B, new SeededRandom(1));
            var scene = new EncounterScene(world, stretch, new Player(start, way.HeadingAt(along)), him, B, new SeededRandom(5), 10);
            Assert.True(Encounter.For(EncounterKind.Cano, true).TryStart(scene));
            Assert.True(him.Position.DistanceTo(start) >= B.AppearNearest);
            started++;
        }

        Assert.True(started > 0);
    }
}

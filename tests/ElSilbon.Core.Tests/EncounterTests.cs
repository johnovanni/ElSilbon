namespace ElSilbon.Core.Tests;

public class EncounterTests
{
    private const double Dt = 1 / 60.0;
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    private static EncounterScene Scene(World world, EncounterKind kind, double share, bool trail = false, double sinceVillage = 100, double hisDistance = 350)
    {
        Stretch stretch = world.Stretches.First(s => s.Encounter == kind);
        RoadPath way = trail ? stretch.Trail : stretch.Main;
        double along = kind == EncounterKind.LongStraight && !trail ? stretch.Straight!.Value.From + 1 : way.Length * share;
        Vec2 player = way.PointAt(along);
        var him = new Silbon(player + Vec2.FromHeading(way.HeadingAt(along) + Math.PI / 2) * hisDistance, world, B, new SeededRandom(1));
        return new EncounterScene(world, stretch, new Player(player, way.HeadingAt(along)), him, B, new SeededRandom(5), sinceVillage);
    }

    [Fact]
    public void T_ENC_11_TheDeck()
    {
        var dealt = new Dictionary<EncounterKind, int>();
        for (ulong seed = 0; seed < 500; seed++)
        {
            EncounterKind[] night = [.. WorldGenerator.Create(seed, 5).Stretches.Select(s => s.Encounter)];
            Assert.Equal(5, night.Distinct().Count());
            Assert.True(EncounterDeck.IsGentle(night[0]), $"Value: {night[0]} first");
            Assert.True(EncounterDeck.IsHard(night[^1]), $"Value: {night[^1]} last");
            foreach (EncounterKind kind in night)
                dealt[kind] = dealt.GetValueOrDefault(kind) + 1;
        }

        Assert.Equal(Enum.GetValues<EncounterKind>().Length, dealt.Count);
        Assert.All(dealt.Values, n => Assert.True(n >= 300, $"Value: {string.Join(", ", dealt)}"));
        // A short night, for tests and samples only, keeps the first two.
        foreach (World world in WorldGeneratorTests.Worlds(50))
            Assert.Equal([EncounterKind.StandingInRoad, EncounterKind.LongStraight], world.Stretches.Select(s => s.Encounter).Order());
    }

    /// <summary>Whichever way Juan goes, what the stretch has dealt can begin there.</summary>
    [Fact]
    public void T_ENC_12_EveryWayMeetsIt()
    {
        foreach (EncounterKind kind in new[] { EncounterKind.StandingInRoad, EncounterKind.LongStraight })
            foreach (bool trail in new[] { false, true })
            {
                int started = 0, tried = 0;
                foreach (World world in Enumerable.Range(1, 60).Select(seed => WorldGenerator.Create((ulong)seed, 5)).Where(w => w.Stretches.Any(s => s.Encounter == kind)))
                {
                    tried++;
                    EncounterScene scene = Scene(world, kind, 0.4, trail);
                    started += Encounter.For(kind, !trail).TryStart(scene) ? 1 : 0;
                }

                Assert.True(tried >= 15 && started == tried, $"Value: {kind} on the {(trail ? "trail" : "road")} began {started} times of {tried}");
            }
    }

    [Fact]
    public void T_ENC_1_StandingInTheRoad()
    {
        foreach (World world in WorldGeneratorTests.Worlds(100))
            foreach (bool trail in new[] { false, true })
            {
                EncounterScene scene = Scene(world, EncounterKind.StandingInRoad, 0.36, trail);
                var encounter = new StandingInRoad();
                Assert.True(encounter.TryStart(scene));
                Assert.InRange(scene.Silbon.Position.DistanceTo(scene.Player.Position), 300, 340);
                RoadPath way = trail ? scene.Stretch.Trail : scene.Stretch.Main;
                Assert.InRange(way.Nearest(scene.Silbon.Position).Distance, 0, 0.1);
                Assert.True(way.Nearest(scene.Silbon.Position).Along > way.Nearest(scene.Player.Position).Along);
                Assert.Equal(SilbonStateKind.Standing, scene.Silbon.State);

                Vec2 stood = scene.Silbon.Position;
                double seconds = 0;
                while (encounter.Step(scene, Dt))
                {
                    seconds += Dt;
                    scene.Silbon.Step(new SilbonSenses(scene.Player.Position, 0, false, false, false, 100, 250), Dt);
                    if (seconds < 89.9)
                        Assert.Equal(stood, scene.Silbon.Position);
                }

                Assert.InRange(seconds, 89.9, 90.2);
                Assert.NotEqual(SilbonStateKind.Standing, scene.Silbon.State);
            }
    }

    [Fact]
    public void T_ENC_1b_GoRoundHimAndHeMovesAgain()
    {
        EncounterScene scene = Scene(WorldGenerator.Create(3, 2), EncounterKind.StandingInRoad, 0.36);
        var encounter = new StandingInRoad();
        encounter.TryStart(scene);
        RoadPath way = scene.Stretch.Main;
        double his = way.Nearest(scene.Silbon.Position).Along;
        Vec2 past = way.PointAt(his + 5) + Vec2.FromHeading(way.HeadingAt(his) + Math.PI / 2) * 130;
        EncounterScene around = scene with { Player = new Player(past, 0) };
        Assert.False(encounter.Step(around, Dt));
        Assert.Equal(SilbonStateKind.Stalking, scene.Silbon.State);
    }

    [Fact]
    public void T_ENC_2_LongStraight()
    {
        foreach (World world in WorldGeneratorTests.Worlds(200))
        {
            EncounterScene scene = Scene(world, EncounterKind.LongStraight, 0);
            var encounter = new LongStraight();
            Assert.True(encounter.TryStart(scene));
            RoadPath way = scene.Stretch.Main;
            Assert.InRange(scene.Silbon.Position.DistanceTo(scene.Player.Position), 300, 400);
            Assert.True(way.Nearest(scene.Silbon.Position).Along < way.Nearest(scene.Player.Position).Along);
        }
    }

    [Fact]
    public void T_ENC_2b_HeGainsOnAWalkerOnTheStraight()
    {
        EncounterScene scene = Scene(WorldGenerator.Create(3, 2), EncounterKind.LongStraight, 0);
        var encounter = new LongStraight();
        encounter.TryStart(scene);
        RoadPath way = scene.Stretch.Main;
        double along = way.Nearest(scene.Player.Position).Along, seconds = 0;
        bool hunted = false;
        for (; seconds < 75 && !hunted; seconds += Dt)
        {
            along += 4 * Dt;
            EncounterScene now = scene with { Player = new Player(way.PointAt(along), 0) };
            encounter.Step(now, Dt);
            scene.Silbon.Step(new SilbonSenses(now.Player.Position, 0, false, false, false, 100, 250), Dt);
            hunted = scene.Silbon.State == SilbonStateKind.Hunting;
        }

        Assert.True(hunted);
        Assert.InRange(seconds, 30, 75);
    }

    [Fact]
    public void T_SIL_8b_NoEncounterInTheGraceOrWhenHeIsClose()
    {
        World world = WorldGenerator.Create(3, 2);
        Assert.False(new StandingInRoad().TryStart(Scene(world, EncounterKind.StandingInRoad, 0.36, sinceVillage: 59)));
        Assert.False(new StandingInRoad().TryStart(Scene(world, EncounterKind.StandingInRoad, 0.36, hisDistance: 240)));
        Assert.False(new StandingInRoad().TryStart(Scene(world, EncounterKind.StandingInRoad, 0.3)));
        Assert.False(new StandingInRoad().TryStart(Scene(world, EncounterKind.StandingInRoad, 0.7)));
        Assert.False(new LongStraight().TryStart(Scene(world, EncounterKind.LongStraight, 0, sinceVillage: 59)));
    }
}

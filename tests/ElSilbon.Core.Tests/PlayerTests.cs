namespace ElSilbon.Core.Tests;

public class PlayerTests
{
    private const double Dt = 1 / 60.0;
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);
    private static readonly PlayerInput Walk = new(1, 0, 0, false);
    private static readonly PlayerInput Run = new(1, 0, 0, true);
    private static readonly PlayerInput Stand = new(0, 0, 0, false);

    private readonly World _world = WorldGenerator.Create(11, 2);
    private readonly JungleGenerator _jungle;

    public PlayerTests() => _jungle = new JungleGenerator(_world, B);

    private Player OnRoad(double along = 40)
    {
        RoadPath main = _world.Stretches[0].Main;
        return new Player(main.PointAt(along), main.HeadingAt(along));
    }

    private void Go(Player player, PlayerInput input, double seconds)
    {
        for (int i = 0; i < Math.Round(seconds / Dt); i++)
            player.Step(input, _world, _jungle, B, Dt);
    }

    private IEnumerable<Vec2> JunglePlaces(int count)
    {
        var random = new SeededRandom(2);
        while (count > 0)
        {
            Vec2 p = _world.Stretches[0].Main.PointAt(random.Range(0, 1300)) + new Vec2(random.Range(-150, 150), random.Range(-150, 150));
            if (_world.TerrainAt(p) != Terrain.Jungle || _world.NearestWay(p).Distance < 20)
                continue;
            count--;
            yield return p;
        }
    }

    [Theory]
    [InlineData(false, 4)]
    [InlineData(true, 7)]
    public void T_MOV_1_SpeedOnRoad(bool run, double meters)
    {
        Player player = OnRoad();
        Vec2 from = player.Position;
        Go(player, run ? Run : Walk, 1);
        Assert.Equal(meters, player.Position.DistanceTo(from), 2);
    }

    [Theory]
    [InlineData(false, 2.5)]
    [InlineData(true, 5.5)]
    public void T_MOV_1_SpeedInJungle(bool run, double meters)
    {
        // A place with no trunk in the way.
        Vec2 from = JunglePlaces(500).First(p => !_jungle.Near(p, 8).Any(x => x.Kind == PlantKind.Palm));
        var player = new Player(from, 1);
        Go(player, run ? Run : Walk, 1);
        Assert.Equal(meters, player.Position.DistanceTo(from), 2);
    }

    [Fact]
    public void T_MOV_2_Breath()
    {
        Player player = OnRoad();
        double ran = 0;
        for (int i = 0; i < 20 * 60; i++)
        {
            player.Step(Run, _world, _jungle, B, Dt);
            ran += player.IsRunning ? Dt : 0;
        }

        Assert.InRange(ran, 14.9, 15.1);
        Go(player, Walk, 5);
        Go(player, Run, 0.1);
        Assert.False(player.IsRunning);
        Go(player, Walk, 5.5);
        Go(player, Run, 0.1);
        Assert.True(player.IsRunning);
    }

    [Fact]
    public void T_MOV_3_RoadHelp()
    {
        foreach (World world in WorldGeneratorTests.Worlds(50))
        {
            var jungle = new JungleGenerator(world, B);
            RoadPath main = world.Stretches[0].Main;
            var player = new Player(main.PointAt(40), main.HeadingAt(40));
            for (int i = 0; i < 75 * 60; i++)
            {
                player.Step(Walk, world, jungle, B, Dt);
                Assert.Equal(Terrain.Road, world.TerrainAt(player.Position));
            }

            for (int i = 0; i < 60 * 4; i++)
                player.Step(new PlayerInput(1, i < 60 ? 1 : 0, 0, false), world, jungle, B, Dt);
            Assert.NotEqual(Terrain.Road, world.TerrainAt(player.Position));
        }
    }

    [Fact]
    public void TurningByKeyAndMouse()
    {
        Player player = OnRoad();
        double before = player.Heading;
        Go(player, new PlayerInput(0, 1, 0, false), 0.5);
        Assert.Equal(0.8, Vec2.WrapAngle(player.Heading - before), 2);
        player.Step(new PlayerInput(0, 0, -0.8, false), _world, _jungle, B, Dt);
        Assert.Equal(0, Vec2.WrapAngle(player.Heading - before), 2);
    }

    [Fact]
    public void BackwardIsHalfSpeed()
    {
        Player player = OnRoad();
        Vec2 from = player.Position;
        Go(player, new PlayerInput(-1, 0, 0, true), 1);
        Assert.Equal(2, player.Position.DistanceTo(from), 2);
    }

    [Fact]
    public void T_JRN_4_TrunksStopYouButNeverTrapYou()
    {
        Plant[] palms = [.. JunglePlaces(200).SelectMany(p => _jungle.Near(p, 20)).Where(p => p.Kind == PlantKind.Palm).Distinct().Take(100)];
        Assert.Equal(100, palms.Length);
        foreach (Plant palm in palms)
        {
            var player = new Player(palm.Position - new Vec2(0, 4), 0);
            for (int i = 0; i < 5 * 60; i++)
            {
                player.Step(Walk, _world, _jungle, B, Dt);
                Assert.True(player.Position.DistanceTo(palm.Position) >= palm.Radius);
            }

            Assert.True(player.Position.Y > palm.Position.Y + 1, $"stopped {player.Position.DistanceTo(palm.Position)} m from {palm}");
        }
    }

    [Fact]
    public void T_JRN_11_EdgeOfTheWorld()
    {
        for (int d = 0; d < 36; d++)
        {
            Player player = OnRoad(700);
            player = new Player(player.Position, d * Math.PI / 18);
            for (int i = 0; i < 10 * 60 * 60; i++)
            {
                // Holding a turn key for an instant keeps the road help from steering.
                player.Step(new PlayerInput(1, 0, i % 10 == 0 ? 1e-9 : 0, false), _world, _jungle, B, Dt);
                if (i % 60 == 0)
                    Assert.NotEqual(Terrain.ThickJungle, _world.TerrainAt(player.Position));
            }

            Vec2 end = player.Position;
            player = new Player(end, player.Heading + Math.PI);
            Go(player, Walk, 10);
            Assert.True(player.Position.DistanceTo(end) > 10);
        }
    }

    [Fact]
    public void Hidden_OnlyWhenStillAmongBushes()
    {
        Plant bush = JunglePlaces(50).SelectMany(p => _jungle.Near(p, 10)).First(p => p.Kind == PlantKind.Bush);
        var player = new Player(bush.Position + new Vec2(1, 0), 0);
        Go(player, Stand, 0.9);
        Assert.False(player.IsHidden);
        Go(player, Stand, 0.2);
        Assert.True(player.IsHidden);
        Go(player, new PlayerInput(0, 1, 0, false), 0.5);
        Assert.True(player.IsHidden);
        player.Step(Walk, _world, _jungle, B, Dt);
        Assert.False(player.IsHidden);

        Player onRoad = OnRoad(400);
        Go(onRoad, Stand, 5);
        Assert.False(onRoad.IsHidden);
    }

    [Fact]
    public void T_SIL_4b_TheScreenSaysHowToHide()
    {
        Assert.Equal("HIDDEN", Captions.Hiding(Cover.Hidden));
        Assert.Equal("IN THE BUSHES: STAND STILL TO HIDE", Captions.Hiding(Cover.Bushes));
        Assert.Equal("NO BUSHES HERE: GO FARTHER IN", Captions.Hiding(Cover.Bare));
        Assert.Equal("", Captions.Hiding(Cover.None));

        Plant bush = JunglePlaces(50).SelectMany(p => _jungle.Near(p, 10)).First(p => p.Kind == PlantKind.Bush);
        var player = new Player(bush.Position, 0);
        player.Step(default, _world, _jungle, B, Dt);
        Assert.Equal(Cover.Bushes, player.Cover);
        for (int i = 0; i < 70; i++)
            player.Step(default, _world, _jungle, B, Dt);
        Assert.Equal(Cover.Hidden, player.Cover);
        var onRoad = new Player(_world.Stretches[0].Main.PointAt(500), 0);
        onRoad.Step(default, _world, _jungle, B, Dt);
        Assert.Equal(Cover.None, onRoad.Cover);
    }

    [Fact]
    public void T_SIL_4c_NearlyEverywhereBesideTheRoadIsCover()
    {
        int hidden = 0, all = 0;
        RoadPath main = _world.Stretches[0].Main;
        for (double along = 100; along < main.Length - 100; along += 3)
            foreach (double side in new[] { -15.0, -10, -8, -6, 6, 8, 10, 15 })
            {
                Vec2 place = main.PointAt(along) + Vec2.FromHeading(main.HeadingAt(along) + Math.PI / 2) * side;
                bool bare = _world.Stretches[0].Straight is { } s && along > s.From - 30 && along < s.To + 30;
                if (bare || _world.TerrainAt(place) != Terrain.Jungle)
                    continue;
                all++;
                hidden += _jungle.IsAmongBushes(place) ? 1 : 0;
            }

        Assert.True(hidden >= 0.9 * all, $"Value: only {100.0 * hidden / all:0}% of {all} places");
    }
}

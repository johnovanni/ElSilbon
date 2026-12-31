namespace ElSilbon.Core.Tests;

public class HouseTests
{
    private const double Dt = Game.StepSeconds;

    [Fact]
    public void T_HOU_1_NobodyWalksThroughAHouse()
    {
        Game game = new(GameOptions.Short("houses", Difficulty.Easy, silbonOn: false));
        Assert.True(game.World.Houses.Count >= 8);
        GameBalance b = game.Balance;
        Place village = game.World.Places[1];
        foreach (House house in game.World.Houses.Where(h => village.Position.DistanceTo(h.Door) < 30))
            foreach (double aside in new[] { 0, 0.7, -2.5 })
            {
                Vec2 from = house.Door + Vec2.FromHeading(house.Facing) * 6, to = house.Door - Vec2.FromHeading(house.Facing) * 3 + Vec2.FromHeading(house.Facing + 1.57) * aside;
                var player = new Player(from, from.HeadingTo(to));
                for (int i = 0; i < 60 * 6; i++)
                {
                    player.Step(new PlayerInput(1, 0, 0, true), game.World, game.Jungle, b, Dt);
                    Assert.DoesNotContain(game.World.Houses, h => h.Contains(player.Position, 0.25));
                }

                Assert.True(from.DistanceTo(player.Position) > 5, "Value: the player never reached the wall");
                // Straight at the wall one stands still. At a slant one slides along it.
                var slanting = new Player(from, from.HeadingTo(to) + 0.6);
                for (int i = 0; i < 60 * 3; i++)
                    slanting.Step(new PlayerInput(1, 0, 0, false), game.World, game.Jungle, b, Dt);
                Assert.True(slanting.Position.DistanceTo(from) > 7, $"Value: stuck after {slanting.Position.DistanceTo(from):0.0} m");
            }
    }

    [Fact]
    public void T_HOU_2_NothingLiesInAHouseAndTheRoadsAreFree()
    {
        for (ulong seed = 0; seed < 60; seed++)
        {
            GameBalance b = GameBalance.For(Difficulty.Normal);
            World world = WorldGenerator.Create(seed, 5, b);
            (IReadOnlyList<Find> finds, IReadOnlyList<Dog> dogs) = FindGenerator.Create(world, b);
            foreach (Vec2 place in finds.Select(f => f.Position).Concat(dogs.Select(d => d.Position)))
                Assert.Equal(place, world.OutsideHouses(place, 0.5));
            foreach (Stretch stretch in world.Stretches)
                foreach (RoadPath way in new[] { stretch.Main, stretch.Trail })
                    for (double along = 0; along < way.Length; along += along < 60 || along > way.Length - 60 ? 1 : 200)
                        Assert.DoesNotContain(world.Houses.Where(h => h.Look != House.HomeLook), h => h.Contains(way.PointAt(along), 1));
            // All of every house is among the lamps, or a hut, where the walls are looked for too.
            foreach (House house in world.Houses)
                foreach (int side in new[] { -1, 1 })
                {
                    Vec2 back = house.Door - Vec2.FromHeading(house.Facing) * house.Depth + Vec2.FromHeading(house.Facing + Math.PI / 2) * (side * house.HalfWidth);
                    Assert.True(world.VillageAt(back) is not null || house.Look == House.EmptyLook);
                    Vec2 inside = house.Door - Vec2.FromHeading(house.Facing) * (house.Depth / 2);
                    Assert.False(house.Contains(world.OutsideHouses(inside, 0.3), 0.29));
                }
        }
    }

    [Fact]
    public void T_HOU_3_DogsGoRoundHouses()
    {
        GameBalance b = GameBalance.For(Difficulty.Normal);
        World world = WorldGenerator.Create(5, 2, b);
        Vec2 village = world.Places[1].Position;
        var pack = new DogPack(Enumerable.Range(0, 3).Select(i => new Dog($"D{i}", "", village, 1, false, 0)), b, new SeededRandom(1), world);
        foreach (Dog dog in pack.All)
            pack.Befriend(dog);
        for (int i = 0; i < 60 * 40; i++)
        {
            double angle = i * Dt * 0.3;
            pack.Step(village + Vec2.FromHeading(angle) * 13, angle, null, null, Dt);
            Assert.All(pack.All, d => Assert.DoesNotContain(world.Houses, h => h.Contains(d.Position, 0.4)));
        }
    }

    [Fact]
    public void T_HOU_4_DogsFindTheWayRoundAndNeverRunOnTheSpot()
    {
        GameBalance b = GameBalance.For(Difficulty.Normal);
        for (ulong seed = 1; seed < 6; seed++)
        {
            World world = WorldGenerator.Create(seed, 2, b);
            Vec2 village = world.Places[1].Position;
            foreach (House house in world.Houses.Where(h => h.Door.DistanceTo(village) < 30))
            {
                // Behind this house, while the player stands before it and looks at the door.
                Vec2 behind = house.Door - Vec2.FromHeading(house.Facing) * (house.Depth + 2), player = house.Door + Vec2.FromHeading(house.Facing) * 4;
                var pack = new DogPack(Enumerable.Range(0, 3).Select(i => new Dog($"D{i}", "", behind, 1, false, 0)), b, new SeededRandom(1), world);
                foreach (Dog dog in pack.All)
                    pack.Befriend(dog);
                for (int i = 0; i < 60 * 12; i++)
                {
                    Vec2[] was = [.. pack.All.Select(d => d.Position)];
                    pack.Step(player, house.Facing + Math.PI, null, null, Dt);
                    for (int k = 0; k < 3; k++)
                        Assert.Equal(was[k].DistanceTo(pack.All[k].Position) / Dt, pack.All[k].Speed, 3);
                }

                Assert.All(pack.All, d =>
                {
                    Assert.True(d.Position.DistanceTo(player) < 9, $"Value: {d.Position.DistanceTo(player):0} m away on map {seed}");
                    Assert.True(d.Speed < 0.6, $"Value: still running at {d.Speed:0.0}");
                });
            }
        }
    }
}

namespace ElSilbon.Core.Tests;

public class HouseTests
{
    private const double Dt = Game.StepSeconds;

    [Fact]
    public void T_HOU_1_NobodyWalksThroughAHouse()
    {
        Game game = new(new GameOptions("houses", Difficulty.Easy, SilbonOn: false));
        Assert.True(game.World.Houses.Count >= 12);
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
            // All of every house is among the lamps, where the walls are looked for.
            foreach (House house in world.Houses)
                foreach (int side in new[] { -1, 1 })
                    Assert.NotNull(world.VillageAt(house.Door - Vec2.FromHeading(house.Facing) * house.Depth + Vec2.FromHeading(house.Facing + Math.PI / 2) * (side * house.HalfWidth)));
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
}

namespace ElSilbon.Core.Tests;

public class JungleGeneratorTests
{
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    [Fact]
    public void T_JRN_5_Bushes()
    {
        foreach (World world in WorldGeneratorTests.Worlds(50))
        {
            var jungle = new JungleGenerator(world, B);
            foreach (Stretch stretch in world.Stretches)
                for (double s = 60; s < stretch.Main.Length - 60; s += 20)
                {
                    bool open = stretch.Straight is { } w && s > w.From - 25 && s < w.To + 25;
                    if (open)
                        continue;
                    foreach (int side in new[] { -1, 1 })
                    {
                        Vec2 middle = stretch.Main.PointAt(s);
                        var across = Vec2.FromHeading(stretch.Main.HeadingAt(s) + side * Math.PI / 2);
                        Assert.Contains(jungle.Near(middle, 16), p => p.Kind == PlantKind.Bush
                            && (p.Position - middle).Dot(across) > 0 && world.NearestWay(p.Position).Distance < 12);
                    }
                }
        }
    }

    [Fact]
    public void T_ENC_2a_LongStraightIsBare()
    {
        foreach (World world in WorldGeneratorTests.Worlds(200))
        {
            var jungle = new JungleGenerator(world, B);
            Stretch stretch = world.Stretches.Single(s => s.Straight is not null);
            for (double s = stretch.Straight!.Value.From; s <= stretch.Straight.Value.To; s += 10)
                Assert.DoesNotContain(jungle.Near(stretch.Main.PointAt(s), 25), p => p.Kind == PlantKind.Bush);
        }
    }

    [Fact]
    public void NothingOnTheRoadOrInTheVillage()
    {
        foreach (World world in WorldGeneratorTests.Worlds(20))
        {
            var jungle = new JungleGenerator(world, B);
            foreach (Stretch stretch in world.Stretches)
                foreach ((RoadPath path, double half) in new[] { (stretch.Main, 4.0), (stretch.Trail, 1.5) })
                    for (double s = 0; s < path.Length; s += 5)
                        Assert.DoesNotContain(jungle.Near(path.PointAt(s), half + 0.5), _ => true);
            foreach (Place place in world.Places)
                Assert.DoesNotContain(jungle.Near(place.Position, 27), _ => true);
        }
    }

    [Fact]
    public void T_JRN_11c_ThickAtTheEdge()
    {
        World world = WorldGenerator.Create(5, 2);
        var jungle = new JungleGenerator(world, B);
        RoadPath main = world.Stretches[0].Main;
        Vec2 outward = Vec2.FromHeading(main.HeadingAt(0) + Math.PI);
        int inside = jungle.Near(main.PointAt(0) + outward * 150, 12).Count();
        int edge = jungle.Near(main.PointAt(0) + outward * 304, 12).Count();
        Assert.True(edge > inside * 2, $"Value: {edge} plants at the edge, {inside} inside");
    }

    [Fact]
    public void SamePlantsWhicheverWayYouCome()
    {
        World world = WorldGenerator.Create(5, 2);
        Plant[] a = [.. new JungleGenerator(world, B).PlantsIn(3, 8)];
        var other = new JungleGenerator(world, B);
        other.PlantsIn(9, 9);
        Assert.Equal(a, other.PlantsIn(3, 8));
        Assert.NotEmpty(a);
        Assert.All(a, p => Assert.True(p.Position.X is >= 60 and < 80 && p.Position.Y is >= 160 and < 180));
    }
}

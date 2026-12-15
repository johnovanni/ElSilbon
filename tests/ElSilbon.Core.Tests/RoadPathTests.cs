namespace ElSilbon.Core.Tests;

public class RoadPathTests
{
    private static readonly RoadPath Corner = new([new(0, 0), new(0, 100), new(50, 100)]);

    [Fact]
    public void LengthPointAndHeading()
    {
        Assert.Equal(150, Corner.Length, 9);
        Assert.Equal(new Vec2(0, 40), Corner.PointAt(40));
        Assert.Equal(new Vec2(20, 100), Corner.PointAt(120));
        Assert.Equal(new Vec2(0, 0), Corner.PointAt(-5));
        Assert.Equal(new Vec2(50, 100), Corner.PointAt(999));
        Assert.Equal(0, Corner.HeadingAt(40), 9);
        Assert.Equal(Math.PI / 2, Corner.HeadingAt(120), 9);
    }

    [Fact]
    public void Nearest_AgreesWithCheckingEveryPoint()
    {
        World world = WorldGenerator.Create(3, 2);
        RoadPath path = world.Stretches[0].Main;
        var random = new SeededRandom(1);
        for (int i = 0; i < 300; i++)
        {
            var p = path.PointAt(random.Range(0, path.Length)) + new Vec2(random.Range(-400, 400), random.Range(-400, 400));
            double slow = Enumerable.Range(0, (int)path.Length * 2 + 3).Min(s => path.PointAt(s / 2.0).DistanceTo(p));
            (double distance, double s) = path.Nearest(p);
            Assert.InRange(distance, slow - 0.3, slow + 1e-9);
            Assert.Equal(distance, path.PointAt(s).DistanceTo(p), 6);
        }
    }
}

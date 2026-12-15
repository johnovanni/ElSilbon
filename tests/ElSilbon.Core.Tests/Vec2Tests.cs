namespace ElSilbon.Core.Tests;

public class Vec2Tests
{
    [Fact]
    public void Heading_GrowsClockwiseFromNorth()
    {
        Vec2 east = Vec2.FromHeading(Math.PI / 2);
        Assert.Equal(1, east.X, 9);
        Assert.Equal(0, east.Y, 9);
        Assert.Equal(Math.PI, new Vec2(0, 0).HeadingTo(new Vec2(0, -1)), 9);
    }

    [Fact]
    public void Arithmetic()
    {
        var a = new Vec2(3, 4);
        Assert.Equal(5, a.Length, 9);
        Assert.Equal(5, new Vec2(1, 1).DistanceTo(new Vec2(4, 5)), 9);
        Assert.Equal(new Vec2(4, 6), a + new Vec2(1, 2));
        Assert.Equal(new Vec2(2, 2), a - new Vec2(1, 2));
        Assert.Equal(new Vec2(6, 8), a * 2);
        Assert.Equal(1, a.Normalized().Length, 9);
        Assert.Equal(new Vec2(0, 0), new Vec2(0, 0).Normalized());
    }

    [Theory]
    [InlineData(3 * Math.PI, Math.PI)]
    [InlineData(-Math.PI / 2, -Math.PI / 2)]
    [InlineData(1.5 * Math.PI, -Math.PI / 2)]
    public void WrapAngle_StaysWithinHalfATurn(double angle, double expected) =>
        Assert.Equal(Math.Abs(expected), Math.Abs(Vec2.WrapAngle(angle)), 9);
}

using AdventOfCode.Core.Models;

namespace AdventOfCode.Core.Tests.Models;

public class VectorTests
{
    [Theory]
    [InlineData(0, 0, 1, 1, 1, 1)]
    [InlineData(0, 0, -1, -1, -1, -1)]
    [InlineData(0, 0, 10, 5, 10, 5)]
    [InlineData(3, 7, 2, -8, 5, -1)]
    public void Apply_GivesExpectedPoint(int x, int y, int dx, int dy, int expectedX, int expectedY)
    {
        var point = new Point(x, y);
        var vec = new Vector(dx, dy);
        
        var result = vec.ApplyTo(point);
        
        Assert.Equal(expectedX, result.X);
        Assert.Equal(expectedY, result.Y);
    }

    [Theory]
    [InlineData(0, 0, true, 0, 0)]
    [InlineData(0, 0, false, 0, 0)]
    [InlineData(-2, 4, true, -4, -2)]
    [InlineData(-2, 4, false, 4, 2)]
    [InlineData(-3, -2, true, 2, -3)]
    [InlineData(-3, -2, false, -2, 3)]
    public void Rotate90Degrees_GivesExpectedVector(int dx, int dy, bool clockwise, int expectedDx, int expectedDy)
    {
        var vec = new Vector(dx, dy);
        
        var result = vec.Rotate90Degrees(clockwise);
        
        Assert.Equal(expectedDx, result.Dx);
        Assert.Equal(expectedDy, result.Dy);
    }
}
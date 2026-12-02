using AdventOfCode.Solutions.Y2026;

namespace AdventOfCode.Solutions.Tests.Y2026;

public class Day02Tests
{
    [Theory]
    [InlineData("r", "6")]
    [InlineData("o", "1")]
    [InlineData("y", "2")]
    [InlineData("g", "3")]
    [InlineData("b", "4")]
    [InlineData("v", "5")]
    [InlineData("or", "6")]
    [InlineData("ro", "7")]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void PartOne_ReturnsExpected(string input,  string expected)
    {
        var puzzle = new Day02();

        var result = puzzle.SolvePart1(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("r", "6")]
    [InlineData("o", "1")]
    [InlineData("y", "2")]
    [InlineData("g", "3")]
    [InlineData("b", "4")]
    [InlineData("v", "5")]
    [InlineData("or", "7")]
    [InlineData("ro", "7")]
    [InlineData("rybryb", "32")]
    [InlineData("rrbbyy", "32")]
    [InlineData("vrvbvg", "33")]
    [InlineData("rvvvbg", "33")]
    [InlineData("vvvvvv", "35")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    public void PartTwo_ReturnsExpected(string input,  string expected)
    {
        var puzzle = new Day02();

        var result = puzzle.SolvePart2(input);

        Assert.Equal(expected, result);
    }
}
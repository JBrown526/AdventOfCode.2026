using AdventOfCode.Solutions.Y2026;

namespace AdventOfCode.Solutions.Tests.Y2026;

public class Day08Tests
{
    [Theory]
    [InlineData("""
                Seed: abcde
                Password start: 60
                Password length: 8
                """, "dceacbed")]
    public void PartOne_ReturnsExpected(string input, string expected)
    {
        var solution = new Day08();

        var result = solution.SolvePart1(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("""
                Seed: abcde
                Password start: 60
                Password length: 8
                """, "edebcaac")]
    public void PartTwo_ReturnsExpected(string input, string expected)
    {
        var solution = new Day08();

        var result = solution.SolvePart2(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("abcde", 1, "abcde")]
    [InlineData("abcde", 6, "abcdea")]
    [InlineData("abcde", 7, "abcdeacb")]
    public void ExpandPassword_ReturnsExpected(string input, int requiredLength, string expected)
    {
        var result = Day08.ExpandPassword(input, requiredLength);

        Assert.Equal(expected, result);
    }
}
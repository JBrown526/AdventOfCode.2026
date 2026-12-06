using AdventOfCode.Solutions.Y2026;

namespace AdventOfCode.Solutions.Tests.Y2026;

public class Day06Tests
{
    [Theory]
    [InlineData("2-1,3", "2")]
    [InlineData("""
                7-8
                6-9,8
                1-4,6
                5-7,6,2
                9-2,4
                3-1
                8-3
                """, "6")]
    public void PartOne_ReturnsExpected(string input, string expected)
    {
        var solution = new Day06();
        
        var result = solution.SolvePart1(input);
        
        Assert.Equal(expected, result);
    }
    
    [Theory]
    [InlineData("", "")]
    public void PartTwo_ReturnsExpected(string input, string expected)
    {
        var solution = new Day06();
        
        var result = solution.SolvePart2(input);
        
        Assert.Equal(expected, result);
    }
}
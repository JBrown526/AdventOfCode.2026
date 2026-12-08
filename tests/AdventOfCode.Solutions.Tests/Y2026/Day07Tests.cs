using AdventOfCode.Solutions.Y2026;

namespace AdventOfCode.Solutions.Tests.Y2026;

public class Day07Tests
{
    [Theory]
    [InlineData("""
                A is at 10606,13707
                B is +17,-161 from A
                C is -91,+60 from D
                E is at 10379,13888
                G is +0,-0 from H
                SHOVEL is between F and C
                F is at 9960,13817
                D is between E and B
                """, "10185,13797")]
    [InlineData("SHOVEL is at 10185,13797", "10185,13797")]
    [InlineData("""
                A is at 10185,13797
                SHOVEL is +10,-6 from A
                """, "10195,13791")]
    [InlineData("""
                A is at 10185,13797
                B is at 10185,13799
                SHOVEL is between A and B
                """, "10185,13798")]
    [InlineData("""
               A is at 1,1
               SHOVEL is 1,1 from A
               """, "2,2")]
    [InlineData("""
                A is at 1,1
                A is 1,1 from SHOVEL
                """, "0,0")]
    public void PartOne_ReturnsExpected(string input, string expected)
    {
        var solution = new Day07();

        var result = solution.SolvePart1(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("", "")]
    public void PartTwo_ReturnsExpected(string input, string expected)
    {
        var solution = new Day07();

        var result = solution.SolvePart2(input);

        Assert.Equal(expected, result);
    }
}
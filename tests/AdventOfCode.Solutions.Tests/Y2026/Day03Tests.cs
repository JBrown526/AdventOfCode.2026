using AdventOfCode.Solutions.Y2026;

namespace AdventOfCode.Solutions.Tests.Y2026;

public class Day03Tests
{
    [Theory]
    [InlineData("""
                .....
                .....
                .....
                .....
                .....
                """, "0")]
    [InlineData("""
                #...#
                .....
                .....
                .....
                #...#
                """, "1")]
    [InlineData("""
                .#..#
                .....
                .....
                .#..#
                .....
                """, "1")]
    [InlineData("""
                .....
                .....
                .##..
                .##..
                .....
                """, "1")]
    [InlineData("""
                #.###
                .##.#
                ##.##
                .#.#.
                .##.#
                """, "1")]
    [InlineData("""
                #..#
                .##.
                .##.
                #..#
                """, "2")]
    [InlineData("""
                #...#
                .....
                ..#.#
                .....
                #.#.#
                """, "2")]
    [InlineData("""
                #...#..
                .......
                ..#...#
                .......
                #...#..
                .......
                ..#...#
                """, "2")]
    [InlineData("""
                .##..
                .##.#
                .....
                #.##.
                ..##.
                """, "2")]
    [InlineData("""
                #.#.#
                .....
                #.#.#
                .....
                #.#.#
                """, "5")]
    [InlineData("""
                #####
                #####
                #####
                #####
                #####
                """, "30")]
    public void PartOne_ReturnsExpected(string input, string expected)
    {
        var puzzle = new Day03();
        
        var result = puzzle.SolvePart1(input);
        
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("""
                .....
                .....
                .....
                .....
                .....
                """, "0")]
    [InlineData("""
                #...#
                .....
                .....
                .....
                #...#
                """, "1")]
    [InlineData("""
                .#...
                ....#
                .....
                #....
                ...#.
                """, "1")]
    [InlineData("""
                ..#..
                .....
                #...#
                .....
                ..#..
                """, "1")]
    [InlineData("""
                ....#..
                .......
                #......
                .......
                ......#
                .......
                ..#....
                """, "1")]
    [InlineData("""
                #..#..#
                .......
                .......
                #..#..#
                .......
                .......
                #..#..#
                """, "6")]
    [InlineData("""
                ..#....
                ....#..
                .#....#
                ...#...
                #....#.
                ..#....
                ....#..
                """, "6")]
    [InlineData("""
                #.###
                .##.#
                ##.##
                .#.#.
                .##.#
                """, "5")]
    [InlineData("""
                #######
                #######
                #######
                #######
                #######
                #######
                #######
                """, "196")]
    public void PartTwo_ReturnsExpected(string input, string expected)
    {
        var puzzle = new Day03();
        
        var result = puzzle.SolvePart2(input);
        
        Assert.Equal(expected, result);
    }
}
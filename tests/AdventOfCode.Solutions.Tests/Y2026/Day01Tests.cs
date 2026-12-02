using AdventOfCode.Solutions.Y2026;

namespace AdventOfCode.Solutions.Tests.Y2026;

public class Day01Tests
{
    private const string ExampleInput = """
                                        1
                                        2
                                        2
                                        3
                                        3
                                        4
                                        5
                                        5
                                        6
                                        """;

    [Fact]
    public void PartOne_ReturnsExpected()
    {
        var puzzle = new Day01();

        var result = puzzle.SolvePart1(ExampleInput);

        Assert.Equal("30", result);
    }

    [Fact]
    public void PartTwo_ReturnsExpected()
    {
        var puzzle = new Day01();

        var result = puzzle.SolvePart2(ExampleInput);

        Assert.Equal("24", result);
    }
}
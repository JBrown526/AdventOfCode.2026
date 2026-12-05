using AdventOfCode.Solutions.Y2026;

namespace AdventOfCode.Solutions.Tests.Y2026;

public class Day05Tests
{
    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", "4268")]
    public void PartOne_ReturnsExpected(string input, string expected)
    {
        var solution = new Day05();

        var result = solution.SolvePart1(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("placeholder", "placeholder")]
    public void PartTwo_ReturnsExpected(string input, string expected)
    {
        var solution = new Day05();

        var result = solution.SolvePart2(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("", '1', "1")]
    [InlineData("123", '4', "1234")]
    [InlineData("111", '1', "1111")]
    public void NumericButton_ReturnsExpected(string input, char number, string expected)
    {
        var button = new Day05.NumericButton(number);

        var result = button.ApplyTo(input);

        Assert.Equal(expected, result);
    }
    
    [Theory]
    [InlineData("0", '0', "0")]
    [InlineData("1", '0', "0")]
    [InlineData("0", '1', "0")]
    [InlineData("1", '1', "1")]
    [InlineData("1", '5', "5")]
    [InlineData("123", '2', "246")]
    public void MultiplicationButton_ReturnsExpected(string input, char number, string expected)
    {
        var button = new Day05.MultiplicationButton(number);

        var result = button.ApplyTo(input);

        Assert.Equal(expected, result);
    }
    
    [Theory]
    [InlineData("0", '1', "0")]
    [InlineData("1", '1', "1")]
    [InlineData("2", '2', "1")]
    [InlineData("123", '2', "61")]
    [InlineData("10", '9', "1")]
    public void DivisionButton_ReturnsExpected(string input, char number, string expected)
    {
        var button = new Day05.DivisionButton(number);

        var result = button.ApplyTo(input);

        Assert.Equal(expected, result);
    }
}
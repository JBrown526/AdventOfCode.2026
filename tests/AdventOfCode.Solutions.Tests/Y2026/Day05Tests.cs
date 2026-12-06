using AdventOfCode.Solutions.Y2026;

namespace AdventOfCode.Solutions.Tests.Y2026;

public class Day05Tests
{
    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", "4268")]
    [InlineData("[0->9] [oct] [1->9] [*6] [7] [bksp] [5] [*9] [/2]", "28566")]
    public void PartOne_ReturnsExpected(string input, string expected)
    {
        var solution = new Day05();

        var result = solution.SolvePart1(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", "35332647")]
    public void PartTwo_ReturnsExpected(string input, string expected)
    {
        var solution = new Day05();

        var result = solution.SolvePart2(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("0", '4', "4")]
    [InlineData("3", '4', "34")]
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

    [Theory]
    [InlineData("11", '1', '0', "0")]
    [InlineData("123", '1', '0', "23")]
    [InlineData("123", '0', '9', "123")]
    [InlineData("123", '1', '4', "423")]
    [InlineData("221", '2', '8', "881")]
    [InlineData("777", '7', '3', "333")]
    public void ConversionButton_ReturnsExpected(string input, char search, char replace, string expected)
    {
        var button = new Day05.ConversionButton(search, replace);

        var result = button.ApplyTo(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("0", "0")]
    [InlineData("1", "1")]
    [InlineData("2", "2")]
    [InlineData("3", "3")]
    [InlineData("4", "4")]
    [InlineData("5", "5")]
    [InlineData("6", "6")]
    [InlineData("7", "7")]
    [InlineData("8", "10")]
    [InlineData("9", "11")]
    [InlineData("10", "12")]
    [InlineData("123", "173")]
    public void OctalButton_ReturnsExpected(string input, string expected)
    {
        var button = Day05.OctalButton.Instance;

        var result = button.ApplyTo(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("0", "0")]
    [InlineData("1", "0")]
    [InlineData("12", "1")]
    [InlineData("123", "12")]
    [InlineData("1234", "123")]
    public void BackspaceButton_ReturnsExpected(string input, string expected)
    {
        var button = Day05.BackspaceButton.Instance;

        var result = button.ApplyTo(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("[1]", typeof(Day05.NumericButton), "", "1")]
    [InlineData("[*2]", typeof(Day05.MultiplicationButton), "2", "4")]
    [InlineData("[/2]", typeof(Day05.DivisionButton), "4", "2")]
    [InlineData("[1->2]", typeof(Day05.ConversionButton), "123", "223")]
    [InlineData("[oct]", typeof(Day05.OctalButton), "123", "173")]
    [InlineData("[bksp]", typeof(Day05.BackspaceButton), "123", "12")]
    public void ButtonParser_ReturnsExpected(string buttonInput, object type, string testInput, string expected)
    {
        var button = Day05.ParseButton(buttonInput);

        Assert.IsType((Type)type, button);

        var result = button.ApplyTo(testInput);
        Assert.Equal(expected, result);
    }
}
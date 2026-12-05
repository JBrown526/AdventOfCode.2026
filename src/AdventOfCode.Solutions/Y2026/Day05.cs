using AdventOfCode.Core;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 05)]
public class Day05 : IPuzzle
{
    public string SolvePart1(string input)
    {
        throw new NotImplementedException();
    }

    public string SolvePart2(string input)
    {
        throw new NotImplementedException();
    }

    public interface IButton
    {
        public string ApplyTo(string input);
    }

    public class NumericButton(char value) : IButton
    {
        public string ApplyTo(string input)
        {
            var result = $"{input}{value}";
            return result;
        }
    }

    public class MultiplicationButton(char value) : IButton
    {
        public string ApplyTo(string input)
        {
            var current = int.Parse(input);
            var number = value - '0';
            var result = current * number;
            return result.ToString();
        }
    }
    
    public class DivisionButton(char value) : IButton
    {
        public string ApplyTo(string input)
        {
            var current = int.Parse(input);
            var number = value - '0';
            var result = current / number;
            return result.ToString();
        }
    }

    public class ConversionButton(char searchValue, char replaceValue) : IButton
    {
        public string ApplyTo(string input)
        {
            var result = input.Replace(searchValue, replaceValue);
            return result;
        }
    }
    
    public class OctalButton : IButton
    {
        public string ApplyTo(string input)
        {
            var current = int.Parse(input);
            var result = Convert.ToString(current, 8);
            return result;
        }
    }
    
    public class BackspaceButton : IButton
    {
        public string ApplyTo(string input)
        {
            var result = input[..^1];
            return result;
        }
    }
}
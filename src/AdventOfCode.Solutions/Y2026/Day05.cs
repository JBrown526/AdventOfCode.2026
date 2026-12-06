using AdventOfCode.Core;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 05)]
public class Day05 : IPuzzle
{
    public string SolvePart1(string input)
    {
        var buttons = ParseButtons(input);

        var results = GetResults("0", buttons, ["0"], 3);
        return results.Sum(int.Parse).ToString();
    }

    public string SolvePart2(string input)
    {
        var buttons = ParseButtons(input);

        var results = GetResults("0", buttons, ["0"]);
        return results.Sum(int.Parse).ToString();
    }

    private static HashSet<string> GetResults(
        string input,
        IButton[] buttons,
        HashSet<string> results,
        int maxCallDepth = 0, // means no max depth
        int callDepth = 0)
    {
        if (maxCallDepth > 0 && callDepth >= maxCallDepth)
        {
            return results;
        }

        foreach (var button in buttons)
        {
            var result = button.ApplyTo(input);
            if (result.Length > 4)
            {
                // invalid
                continue;
            }

            var isNew = results.Add(result);

            if (!isNew && (maxCallDepth == 0 || callDepth >= maxCallDepth - 1))
            {
                // if we don't have a call depth limit, then we will have explored all possibilities
                // if we have a call depth limit, we should continue searching
                // unless it's the last call, as another button may lead to a new result
                continue;
            }

            GetResults(result, buttons, results, maxCallDepth, callDepth + 1);
        }

        return results;
    }

    private static IButton[] ParseButtons(string buttonInput)
    {
        return
        [
            .. buttonInput.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(ParseButton)
        ];
    }

    public static IButton ParseButton(string buttonInput)
    {
        return buttonInput switch
        {
            ['[', '*', var value, ']'] => new MultiplicationButton(value),
            ['[', '/', var value, ']'] => new DivisionButton(value),
            ['[', var from, '-', '>', var to, ']'] => new ConversionButton(from, to),
            ['[', var value, ']'] => new NumericButton(value),
            "[bksp]" => BackspaceButton.Instance,
            "[oct]" => OctalButton.Instance,
            _ => throw new FormatException($"Invalid button: {buttonInput}")
        };
    }

    public interface IButton
    {
        public string ApplyTo(string input);
    }

    public class NumericButton(char value) : IButton
    {
        public string ApplyTo(string input)
        {
            var result = input == "0"
                ? value.ToString()
                : $"{input}{value}";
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
            var result = input
                .Replace(searchValue, replaceValue)
                .TrimStart('0');

            return result.Length == 0
                ? "0"
                : result;
        }
    }

    public class OctalButton : IButton
    {
        public static OctalButton Instance { get; } = new();

        private OctalButton()
        {
        }

        public string ApplyTo(string input)
        {
            var current = int.Parse(input);
            var result = Convert.ToString(current, 8);
            return result;
        }
    }

    public class BackspaceButton : IButton
    {
        public static BackspaceButton Instance { get; } = new();

        private BackspaceButton()
        {
        }

        public string ApplyTo(string input)
        {
            var result = input.Length <= 1
                ? "0"
                : input[..^1];
            return result;
        }
    }
}
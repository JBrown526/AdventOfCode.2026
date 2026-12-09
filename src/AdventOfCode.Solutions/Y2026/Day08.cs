using System.Text;
using AdventOfCode.Core;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 08)]
public class Day08 : IPuzzle
{
    public string SolvePart1(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var inputs = lines.Select(l =>
                l.Split(": ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[1])
            .ToArray();

        var seed = inputs[0];
        var startIndex = int.Parse(inputs[1]) - 1;
        var length = int.Parse(inputs[2]);

        var requiredExpansionLength = startIndex + length;

        var expandedPassword = ExpandPassword(seed, requiredExpansionLength);

        return expandedPassword[startIndex..(startIndex + length)];
    }

    public string SolvePart2(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var inputs = lines.Select(l =>
                l.Split(": ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[1])
            .ToArray();

        var seed = inputs[0];
        var startIndex = int.Parse(inputs[1]) - 1;
        var length = int.Parse(inputs[2]);

        var requiredExpansionLength = startIndex + length;

        var expandedPassword = ExpandPassword(seed, requiredExpansionLength);

        return expandedPassword[startIndex..(startIndex + length)];
    }

    public static string ExpandPassword(string seed, int requiredLength)
    {
        var level = 0;
        while (seed.Length < requiredLength)
        {
            var expansionTarget = seed[level.. (level++ + level)];
            var reversed = new string(expansionTarget.Reverse().ToArray());
            seed += reversed;
        }

        return seed;
    }
}
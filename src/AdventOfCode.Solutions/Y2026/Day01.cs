using AdventOfCode.Core;
using AdventOfCode.Core.Utilities;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 01)]
public class Day01 : IPuzzle
{
    public string SolvePart1(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var partCount = lines.GetFrequencies();

        return partCount
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Select(kvp => int.Parse(kvp.Key))
            .Aggregate(1, (current, neededPart) => current * neededPart)
            .ToString();
    }

    public string SolvePart2(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var partCount = lines.GetFrequencies();

        return partCount
            .OrderBy(x => x.Value)
            .Take(3)
            .Select(kvp => int.Parse(kvp.Key))
            .Aggregate(1, (current, neededPart) => current * neededPart)
            .ToString();
    }
}
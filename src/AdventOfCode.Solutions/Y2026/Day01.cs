using AdventOfCode.Core;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 01)]
public class Day01 : IPuzzle
{
    public string SolvePart1(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        Dictionary<string, int> partCount = [];

        foreach (var line in lines)
        {
            if (!partCount.TryGetValue(line, out _))
            {
                partCount[line] = 0;
            }

            partCount[line]++;
        }

        return partCount
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Select(kvp => int.Parse(kvp.Key))
            .Aggregate(1, (current, neededPart) => current * neededPart)
            .ToString();
    }

    public string SolvePart2(string input)
    {
        throw new NotImplementedException();
    }
}
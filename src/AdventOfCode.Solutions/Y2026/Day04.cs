using System.Buffers;
using AdventOfCode.Core;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 04)]
public class Day04 : IPuzzle
{
    private static readonly SearchValues<char> SearchAlphabet = SearchValues.Create("roygbv");

    public string SolvePart1(string input)
    {
        var lines = input.Split('\n',
            StringSplitOptions.RemoveEmptyEntries |
            StringSplitOptions.TrimEntries);

        return lines.Sum(GetMinimumInstructionLength).ToString();
    }

    public string SolvePart2(string input)
    {
        var lines = input.Split('\n',
            StringSplitOptions.RemoveEmptyEntries |
            StringSplitOptions.TrimEntries);

        return GetMinimumInstructionLength(string.Concat(lines)).ToString();
    }

    private static int GetMinimumInstructionLength(string input)
    {
        var length = GetMinimumLength(input);
        var requiredIndices = GetKnownIndices(input);

        var buffer = ArrayPool<char>.Shared.Rent(input.Length);

        try
        {
            while (!IsValidInstructionLength(input, requiredIndices, buffer.AsSpan(0, length)))
            {
                length++;
            }
        }
        finally
        {
            ArrayPool<char>.Shared.Return(buffer);
        }

        return length;
    }

    private static int[] GetKnownIndices(string input)
    {
        var count = 0;
        var indexes = input.Length <= 1024 
            ? stackalloc int[input.Length] 
            : new int[input.Length];

        var startIndex = 0;
        var inputSpan = input.AsSpan();
        while (true)
        {
            var index = inputSpan[startIndex..].IndexOfAny(SearchAlphabet);
            if (index == -1)
            {
                break;
            }

            var absoluteIndex = startIndex + index;
            indexes[count++] = absoluteIndex;
            startIndex = absoluteIndex + 1;
        }

        return [.. indexes[..count]];
    }

    private static bool IsValidInstructionLength(
        string input,
        ReadOnlySpan<int> requiredIndices,
        Span<char> expectedValues)
    {
        expectedValues.Clear();

        foreach (var itemIndex in requiredIndices)
        {
            var item = input[itemIndex];

            var valueIndex = itemIndex % expectedValues.Length;
            if (expectedValues[valueIndex] == '\0')
            {
                expectedValues[valueIndex] = item;
                continue;
            }

            if (expectedValues[valueIndex] == item)
            {
                continue;
            }

            return false;
        }

        return true;
    }

    private static int GetMinimumLength(string input)
    {
        var charset = input.ToHashSet();
        charset.Remove('?');
        return Math.Max(1, charset.Count);
    }
}
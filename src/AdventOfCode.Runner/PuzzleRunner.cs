using System.Diagnostics;
using AdventOfCode.Core;

namespace AdventOfCode.Runner;

public sealed class PuzzleRunner(
    PuzzleRegistry registry,
    IInputProvider inputProvider)
{
    public PuzzleResult Run(int year, int day, int part)
    {
        if (part is not (1 or 2))
        {
            throw new ArgumentOutOfRangeException(nameof(part));
        }

        var puzzle = registry.Create(year, day);
        var input = inputProvider.GetInput(year, day);

        var stopwatch = Stopwatch.StartNew();

        var answer = part switch
        {
            1 => puzzle.SolvePart1(input),
            2 => puzzle.SolvePart2(input),
            _ => throw new UnreachableException(),
        };

        return new PuzzleResult(
            year,
            day,
            part,
            answer,
            stopwatch.Elapsed);
    }
}
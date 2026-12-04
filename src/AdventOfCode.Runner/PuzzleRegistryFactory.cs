using AdventOfCode.Solutions.Y2026;

namespace AdventOfCode.Runner;

public static class PuzzleRegistryFactory
{
    public static PuzzleRegistry Create()
    {
        return new PuzzleRegistry(typeof(Day01).Assembly);
    }
}
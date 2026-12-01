namespace AdventOfCode.Runner;

public sealed record PuzzleResult(
    int Year,
    int Day,
    int Part,
    string Answer,
    TimeSpan Elapsed)
{
    public override string ToString()
    {
        return $"Year {Year:D4} | " +
               $"Day: {Day:D2} | " +
               $"Part: {Part:D1} | " +
               $"Answer: {Answer} | " +
               $" Elapsed: {Elapsed.TotalMilliseconds:F3} ms";
    }
}
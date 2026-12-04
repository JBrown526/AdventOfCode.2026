using AdventOfCode.Core;
using BenchmarkDotNet.Attributes;

namespace AdventOfCode.Runner.Benchmarks;

[MemoryDiagnoser]
public class PuzzleBenchmark
{
    public static int SelectedYear { get; set; }
    public static int SelectedDay { get; set; }
    public static string SelectedInputDirectory { get; set; } = null!;

    public static IEnumerable<int> Years => [SelectedYear];
    public static IEnumerable<int> Days => [SelectedDay];
    public static IEnumerable<string> InputDirectories => [SelectedInputDirectory];

    [ParamsSource(nameof(Years))] public int Year { get; set; }
    [ParamsSource(nameof(Days))] public int Day { get; set; }

    [ParamsSource(nameof(InputDirectories))]
    public string InputDirectory { get; set; } = null!;

    private IPuzzle _puzzle = null!;
    private string _input = null!;

    [GlobalSetup]
    public void Setup()
    {
        var registry = PuzzleRegistryFactory.Create();
        var inputProvider = new FileInputProvider(InputDirectory);

        _puzzle = registry.Create(Year, Day);
        _input = inputProvider.GetInput(Year, Day);
    }

    [Benchmark]
    public string Part1() => _puzzle.SolvePart1(_input);

    [Benchmark]
    public string Part2() => _puzzle.SolvePart2(_input);
}
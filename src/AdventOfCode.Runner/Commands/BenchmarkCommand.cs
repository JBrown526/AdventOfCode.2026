using System.CommandLine;
using AdventOfCode.Runner.Benchmarks;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Filters;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;

namespace AdventOfCode.Runner.Commands;

public class BenchmarkCommand
{
    public static Command Create()
    {
        var yearOption = new Option<int>("--year", "-y")
        {
            Description = "The puzzle year",
        };

        var dayOption = new Option<int>("--day", "-d")
        {
            Description = "The puzzle day",
        };

        var partOption = new Option<int?>("--part", "-p")
        {
            Description = "The puzzle part. Defaults to both"
        };

        var inputDirectoryOption = new Option<DirectoryInfo>("--input-directory", "-i")
        {
            Description = "Override the default input directory",
        };

        var quickOption = new Option<bool>("--quick", "-q")
        {
            Description = "Quick run"
        };

        var command = new Command("benchmark", "Benchmark a puzzle")
        {
            yearOption,
            dayOption,
            partOption,
            inputDirectoryOption,
            quickOption
        };

        command.SetAction(result =>
        {
            var inputDirectory =
                result.GetValue(inputDirectoryOption)?.FullName
                ?? "inputs";

            var year = result.GetValue(yearOption);
            var day = result.GetValue(dayOption);
            var part = result.GetValue(partOption);
            var quick = result.GetValue(quickOption);

            Run(inputDirectory, year, day, part, quick);
        });

        return command;
    }

    private static void Run(string inputDirectory, int year, int day, int? part, bool quick)
    {
        if (part is not (null or 1 or 2))
        {
            throw new ArgumentOutOfRangeException(nameof(part));
        }

        PuzzleBenchmark.SelectedYear = year;
        PuzzleBenchmark.SelectedDay = day;
        PuzzleBenchmark.SelectedInputDirectory = Path.GetFullPath(inputDirectory);

        var config = ManualConfig.Create(DefaultConfig.Instance);

        config.AddJob(quick ? Job.ShortRun : Job.Default);

        if (part.HasValue)
        {
            config.AddFilter(new SimpleFilter(benchmark =>
                benchmark.Descriptor.WorkloadMethod.Name == $"Part{part.Value}"));
        }

        BenchmarkRunner.Run<PuzzleBenchmark>(config);
    }
}
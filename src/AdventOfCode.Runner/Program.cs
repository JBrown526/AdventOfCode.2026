using System.CommandLine;
using AdventOfCode.Runner.Commands;

namespace AdventOfCode.Runner;

public static class Program
{
    public static int Main(string[] args)
    {
        var registry = PuzzleRegistryFactory.Create();

        var rootCommand = new RootCommand("Advent of Code puzzle runner.");
        rootCommand.Subcommands.Add(RunCommand.Create(registry));
        rootCommand.Subcommands.Add(ListCommand.Create(registry));
        rootCommand.Subcommands.Add(BenchmarkCommand.Create());

        return rootCommand.Parse(args).Invoke();
    }
}
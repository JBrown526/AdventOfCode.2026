using System.CommandLine;
using AdventOfCode.Runner.Commands;
using AdventOfCode.Solutions.Y2026;

namespace AdventOfCode.Runner;

public static class Program
{
    public static int Main(string[] args)
    {
        var registry = new PuzzleRegistry(typeof(Day01).Assembly);

        var rootCommand = new RootCommand("Advent of Code puzzle runner.");

        rootCommand.Subcommands.Add(RunCommand.Create(registry));
        rootCommand.Subcommands.Add(ListCommand.Create(registry));

        return rootCommand.Parse(args).Invoke();
    }
}
using System.CommandLine;

namespace AdventOfCode.Runner.Commands;

public static class ListCommand
{
    public static Command Create(PuzzleRegistry registry)
    {
        var yearOption = new Option<int?>("--year", "-y")
        {
            Description = "Filter puzzles by year."
        };

        var command = new Command("list", "List implemented puzzles.")
        {
            yearOption
        };

        command.SetAction(result =>
        {
            var year = result.GetValue(yearOption);

            var puzzles = registry.AvailablePuzzles()
                .Where(puzzle => year is null || puzzle.Year == year)
                .GroupBy(puzzle => puzzle.Year);

            foreach (var group in puzzles)
            {
                Console.WriteLine(group.Key);

                foreach (var puzzle in group)
                {
                    Console.WriteLine($"  Day {puzzle.Day:D2}");
                }
            }

            return 0;
        });

        return command;
    }
}
using System.CommandLine;

namespace AdventOfCode.Runner.Commands;

public static class RunCommand
{
    public static Command Create(PuzzleRegistry registry)
    {
        var yearOption = new Option<int>("--year", "-y")
        {
            Description = "The puzzle year",
        };

        var dayOption = new Option<int?>("--day", "-d")
        {
            Description = "The puzzle day",
        };

        var partOption = new Option<int?>("--part", "-p")
        {
            Description = "The puzzle part. Defaults to both"
        };

        var allOption = new Option<bool>("--all", "-a")
        {
            Description = "Run all implemented puzzles for the year",
        };

        var inputDirectoryOption = new Option<DirectoryInfo>("--input-directory", "-i")
        {
            Description = "Override the default input directory",
        };
        
        yearOption.Validators.Add(result =>
        {
            if (result.GetValue(yearOption) < 2015)
            {
                result.AddError("Year must be 2015 or later.");
            }
            else if (result.GetValue(yearOption) > DateTime.UtcNow.Year)
            {
                result.AddError("Year must not be in the future.");
            }
        });
        
        dayOption.Validators.Add(result =>
        {
            if (result.GetValue(dayOption) is < 1 or > 25)
            {
                result.AddError("Day must be between 1 and 25.");
            }
        });
        
        partOption.Validators.Add(result =>
        {
            if (result.GetValue(partOption) is not (null or 1 or 2))
            {
                result.AddError("Part must be 1 or 2.");
            }
        });
        
        var command = new Command("run", "Run Advent of Code puzzles.")
        {
            yearOption,
            dayOption,
            partOption,
            allOption,
            inputDirectoryOption
        };
        
        command.Validators.Add(result =>
        {
            var day = result.GetValue(dayOption);
            var all = result.GetValue(allOption);

            if (all && day.HasValue)
            {
                result.AddError("Cannot specify both --day and --all.");
            }
        });
        
        command.SetAction(result =>
        {
            var inputDirectory =
                result.GetValue(inputDirectoryOption)?.FullName
                ?? "inputs";

            var inputProvider = new FileInputProvider(inputDirectory);
            var runner = new PuzzleRunner(registry, inputProvider);

            return Execute(
                runner,
                registry,
                result.GetValue(yearOption),
                result.GetValue(dayOption),
                result.GetValue(partOption),
                result.GetValue(allOption));
        });

        return command;
    }
    
    private static int Execute(
        PuzzleRunner runner,
        PuzzleRegistry registry,
        int year,
        int? day,
        int? part,
        bool all)
    {
        var availableDays = registry.AvailablePuzzles()
            .Where(puzzle => puzzle.Year == year)
            .Select(puzzle => puzzle.Day)
            .Order()
            .ToArray();

        if (availableDays.Length == 0)
        {
            Console.Error.WriteLine(
                $"No puzzles implemented for {year}.");

            return 1;
        }

        int[] days = all
            ? availableDays
            : [day ?? availableDays.Max()];

        int[] parts = part.HasValue
            ? [part.Value]
            : [1, 2];

        var exitCode = 0;

        foreach (var selectedDay in days)
        {
            foreach (var selectedPart in parts)
            {
                try
                {
                    var result = runner.Run(
                        year,
                        selectedDay,
                        selectedPart);

                    PrintResult(result);
                }
                catch (NotImplementedException)
                {
                    Console.WriteLine(
                        $"{year} Day {selectedDay:D2} | " +
                        $"Part {selectedPart} | Not implemented");
                }
                catch (Exception exception)
                {
                    Console.Error.WriteLine(
                        $"{year} Day {selectedDay:D2} | " +
                        $"Part {selectedPart} | {exception.Message}");

                    exitCode = 1;
                }
            }
        }

        return exitCode;
    }

    private static void PrintResult(PuzzleResult result)
    {
        Console.WriteLine(result.ToString());
    }
}
using AdventOfCode.Core;

namespace AdventOfCode.Runner;

public class FileInputProvider(string inputDirectory) : IInputProvider
{
    public string GetInput(int year, int day)
    {
        var path = Path.Combine(
            inputDirectory,
            year.ToString(),
            $"day{day:D2}.txt");

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Input not found for {year}, day {day:D2}",
                path);
        }

        return File.ReadAllText(path);
    }
}
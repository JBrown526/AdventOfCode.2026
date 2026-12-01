using System.Reflection;
using AdventOfCode.Core;

namespace AdventOfCode.Runner;

public class PuzzleRegistry
{
    private readonly Dictionary<(int Year, int Day), Type> _puzzles;

    public PuzzleRegistry(Assembly assembly)
    {
        _puzzles = assembly
            .GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false } &&
                           typeof(IPuzzle).IsAssignableFrom(type))
            .Select(type => new
            {
                Type = type,
                Attribute = type.GetCustomAttribute<PuzzleAttribute>()
            })
            .Where(puzzle => puzzle.Attribute is not null)
            .ToDictionary(
                puzzle => (
                    puzzle.Attribute!.Year,
                    puzzle.Attribute.Day),
                puzzle => puzzle.Type);
    }

    public IPuzzle Create(int year, int day)
    {
        if (!_puzzles.TryGetValue((year, day), out var type))
        {
            throw new KeyNotFoundException($"No puzzle registered for {year}, day {day}");
        }

        return (IPuzzle)Activator.CreateInstance(type)!;
    }

    public IEnumerable<(int Year, int Day)> AvailablePuzzles()
    {
        return _puzzles.Keys
            .OrderBy(puzzle => puzzle.Year)
            .ThenBy(puzzle => puzzle.Day);
    }
}
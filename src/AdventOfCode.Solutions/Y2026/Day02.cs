using AdventOfCode.Core;
using AdventOfCode.Core.Utilities;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 02)]
public class Day02 : IPuzzle
{
    public string SolvePart1(string input)
    {
        var distance = 0;
        var currentPosition = 0;
        
        foreach (var waypointPosition in input.Select(GetInOrderPosition))
        {
            distance += CalculateDistance(currentPosition, waypointPosition);
            currentPosition = waypointPosition;
        }

        return distance.ToString();
    }

    public string SolvePart2(string input)
    {
        var distance = 0;
        var currentPosition = 0;
        var frequencies = input.Select(GetInOrderPosition).GetFrequencies();

        while (frequencies.Count != 0)
        {
            var nextBest = frequencies.Keys.MaxBy(key => CalculateDistance(currentPosition, key));
            distance += CalculateDistance(currentPosition, nextBest);
            frequencies[nextBest]--;
            
            // best move will always be to go to the same waypoint, so we don't need to search again
            distance += 6 * frequencies[nextBest];
            frequencies.Remove(nextBest);
            
            currentPosition = nextBest;
        }
        
        return distance.ToString();
    }

    private static int CalculateDistance(int current, int waypoint)
    {
        if (current < waypoint)
        {
            return waypoint - current;
        }

        if (current > waypoint)
        {
            return 6 - current + waypoint;
        }

        return 6;
    }

    private static int GetInOrderPosition(char waypoint)
    {
        return waypoint switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new ArgumentOutOfRangeException(nameof(waypoint), waypoint, "Waypoint must be in [r,o,y,g,b,v]"),
        };
    }
}
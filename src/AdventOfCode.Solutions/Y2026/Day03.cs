using AdventOfCode.Core;
using AdventOfCode.Core.Models;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 03)]
public class Day03 : IPuzzle
{
    public string SolvePart1(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var squares = 0;
        var height = lines.Length;
        var width = lines[0].Length;

        // enumerate the grid, skip the end as they can never form a square
        for (var y = 0; y < height - 1; y++)
        {
            for (var x = 0; x < width - 1; x++)
            {
                var positon = lines[y][x];
                if (positon != '#')
                {
                    continue;
                }

                var maxCheck = Math.Min(height - y, width - x);
                for (var offset = 1; offset < maxCheck; offset++)
                {
                    if (lines[y][x + offset] != '#')
                    {
                        continue;
                    }

                    if (lines[y + offset][x] != '#')
                    {
                        continue;
                    }

                    if (lines[y + offset][x + offset] != '#')
                    {
                        continue;
                    }

                    squares++;
                }
            }
        }

        return squares.ToString();
    }

    public string SolvePart2(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var squares = 0;
        var uncheckedPoints = GetPoints(lines);
        var allPoints = uncheckedPoints.ToArray();
        for (var i = 0; i < allPoints.Length; i++)
        {
            var pointA = allPoints[i];
            for (var j = i + 1; j < allPoints.Length; j++)
            {
                var pointB = allPoints[j];
                var firstSide = Vector.From(pointA, pointB);

                var secondSide = firstSide.Rotate90Degrees(true);
                var pointC = secondSide.ApplyTo(pointB);
                if (!uncheckedPoints.Contains(pointC))
                {
                    continue;
                }

                // point D is reachable from point A using the second side vector
                var pointD = secondSide.ApplyTo(pointA);
                if (!uncheckedPoints.Contains(pointD))
                {
                    continue;
                }

                // We know point A exists so no need to check it, we have a square.
                squares++;
            }

            // we've now checked point A, we don't want duplicates so remove it from consideration
            uncheckedPoints.Remove(pointA);
        }

        return squares.ToString();
    }

    private static HashSet<Point> GetPoints(string[] lines)
    {
        HashSet<Point> points = [];
        for (var y = 0; y < lines.Length; y++)
        {
            for (var x = 0; x < lines[0].Length; x++)
            {
                if (lines[y][x] != '#')
                {
                    continue;
                }

                points.Add(new Point(x, y));
            }
        }

        return points;
    }
}
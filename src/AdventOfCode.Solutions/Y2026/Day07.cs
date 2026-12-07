using AdventOfCode.Core;
using AdventOfCode.Core.Models;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 07)]
public class Day07 : IPuzzle
{
    public string SolvePart1(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var instructionQueue = new Queue<string>(lines.Length);
        foreach (var line in lines)
        {
            instructionQueue.Enqueue(line);
        }

        var unprocessedInstructions = 0;
        var nodes = new NodeCollection();
        while (instructionQueue.Count > 0)
        {
            if (unprocessedInstructions > instructionQueue.Count)
            {
                // We can't resolve the remaining instructions
                break;
            }
            
            var instruction = instructionQueue.Dequeue();
            if (!nodes.TryAddInstruction(instruction))
            {
                // have a dependency that needs resolving, so try again later
                // inefficient but i cba to resolve a dependency tree or sth 
                instructionQueue.Enqueue(instruction);
                unprocessedInstructions++;
                continue;
            }
            
            unprocessedInstructions = 0;
            if (nodes.TryGetNode("SHOVEL", out var shovelNode))
            {
                return $"{shovelNode.Point.X},{shovelNode.Point.Y}";
            }
        }

        if (!nodes.TryGetNode("SHOVEL", out var shovel))
        {
            throw new KeyNotFoundException("Shovel not found");
        }

        return $"{shovel.Point.X},{shovel.Point.Y}";
    }

    public string SolvePart2(string input)
    {
        throw new NotImplementedException();
    }

    public readonly record struct Node(string Label, Point Point);

    public class NodeCollection
    {
        private readonly Dictionary<string, Node> _nodes = [];

        public bool TryGetNode(string label, out Node node)
        {
            return _nodes.TryGetValue(label, out node);
        }

        public bool TryAddInstruction(string instruction)
        {
            var parts = instruction.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            Node newNode;
            switch (parts)
            {
                case [var label, "is", "at", var coordinateString]:
                    var coordinates = coordinateString.Split(',',
                        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    newNode = new Node(label, new Point(int.Parse(coordinates[0]), int.Parse(coordinates[1])));
                    break;
                case [var label, "is", var translationString, "from", var refLabel]:
                    if (!_nodes.TryGetValue(refLabel, out var refNode))
                    {
                        return false;
                    }

                    var translations = translationString.Split(',',
                        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    newNode = new Node(label, new Point(
                        refNode.Point.X + int.Parse(translations[0]),
                        refNode.Point.Y + int.Parse(translations[1])));
                    break;
                case [var label, "is", "between", var refLabelA, "and", var refLabelB]:
                    if (!_nodes.TryGetValue(refLabelA, out var refNodeA))
                    {
                        return false;
                    }

                    if (!_nodes.TryGetValue(refLabelB, out var refNodeB))
                    {
                        return false;
                    }

                    newNode = new Node(label, new Point(
                        (refNodeA.Point.X + refNodeB.Point.X) / 2,
                        (refNodeA.Point.Y + refNodeB.Point.Y) / 2));
                    break;
                default:
                    throw new FormatException($"Invalid instruction format: {instruction}");
            }

            _nodes.Add(newNode.Label, newNode);
            return true;
        }
    }
}
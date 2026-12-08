using System.Diagnostics;
using AdventOfCode.Core;
using AdventOfCode.Core.Models;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 07)]
public class Day07 : IPuzzle
{
    public string SolvePart1(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var nodes = GetNodes(lines);

        if (!nodes.TryGetNode("SHOVEL", out var shovel))
        {
            throw new KeyNotFoundException("Shovel not found");
        }

        return $"{shovel.Point.X},{shovel.Point.Y}";
    }

    public string SolvePart2(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var nodes = GetNodes(lines);

        if (!nodes.TryGetNode("X", out var theSpot))
        {
            throw new KeyNotFoundException("X not found");
        }

        return $"{theSpot.Point.X},{theSpot.Point.Y}";
    }

    public NodeCollection GetNodes(string[] lines)
    {
        var instructionQueue = new Queue<string>(lines.Length);
        foreach (var line in lines)
        {
            instructionQueue.Enqueue(line);
        }
        
        var unprocessedInstructionCount = 0;
        var nodes = new NodeCollection();
        while (instructionQueue.Count > 0)
        {
            if (unprocessedInstructionCount > instructionQueue.Count)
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
                unprocessedInstructionCount++;
                continue;
            }

            unprocessedInstructionCount = 0;
        }

        return nodes;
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

            Node newNode = default;
            var parsed = (parts) switch
            {
                [var label, "is", "at", var coordinateString] =>
                    TryParseAAtXyInstruction(label, coordinateString, out newNode),
                [var labelA, "is", var translationString, "from", var labelB] =>
                    TryParseAFromBInstruction(labelA, translationString, labelB, out newNode),
                [var labelA, "is", "between", var labelB, "and", var labelC] =>
                    TryParseABetweenBAndCInstruction(labelA, labelB, labelC, out newNode),
                _ => false,
            };

            if (!parsed)
            {
                return false;
            }

            _nodes.Add(newNode.Label, newNode);
            return true;
        }

        private static bool TryParseAAtXyInstruction(string label, string coordinateString, out Node node)
        {
            var coordinates = coordinateString.Split(',',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            node = new Node(label, new Point(int.Parse(coordinates[0]), int.Parse(coordinates[1])));

            return true;
        }

        private bool TryParseAFromBInstruction(string labelA, string translationString, string labelB, out Node node)
        {
            var translations = translationString.Split(',',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // do we know about the B node?
            if (_nodes.TryGetValue(labelB, out var nodeB))
            {
                node = new Node(labelA, new Point(
                    nodeB.Point.X + int.Parse(translations[0]),
                    nodeB.Point.Y + int.Parse(translations[1])));

                return true;
            }

            // maybe we know about the A node?
            if (_nodes.TryGetValue(labelA, out var nodeA))
            {
                node = new Node(labelB, new Point(
                    nodeA.Point.X - int.Parse(translations[0]),
                    nodeA.Point.Y - int.Parse(translations[1])));

                return true;
            }

            node = default;
            return false;
        }

        private bool TryParseABetweenBAndCInstruction(string labelA, string labelB, string labelC, out Node node)
        {
            var knownA = _nodes.TryGetValue(labelA, out var nodeA);
            var knownB = _nodes.TryGetValue(labelB, out var nodeB);
            var knownC = _nodes.TryGetValue(labelC, out var nodeC);

            switch (knownA, knownB, knownC)
            {
                case (false, true, true):
                    node = new Node(labelA, new Point(
                        (nodeB.Point.X + nodeC.Point.X) / 2,
                        (nodeB.Point.Y + nodeC.Point.Y) / 2));
                    return true;
                case (true, false, true):
                    node = new Node(labelB, new Point(
                        nodeA.Point.X * 2 - nodeC.Point.X,
                        nodeA.Point.Y * 2 - nodeC.Point.Y));
                    return true;
                case (true, true, false):
                    node = new Node(labelC, new Point(
                        nodeA.Point.X * 2 - nodeB.Point.X,
                        nodeA.Point.Y * 2 - nodeC.Point.Y));
                    return true;
                default:
                    node = default;
                    return false;
            }
        }
    }
}
using System.Collections;
using System.Diagnostics;
using AdventOfCode.Core;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 06)]
public class Day06 : IPuzzle
{
    public string SolvePart1(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var nodeCollection = new NodeCollection();
        nodeCollection.ParseNodes(lines);

        var midNode = nodeCollection.Nodes.MinBy(n => n.GetMaxDistance());

        return midNode!.Id;
    }

    public string SolvePart2(string input)
    {
        throw new NotImplementedException();
    }

    [DebuggerDisplay("Node: {Id}, Connections: {Connections.Count}")]
    public class Node(string id)
    {
        public string Id { get; } = id;

        public List<Node> Connections { get; } = [];

        public int GetMaxDistance()
        {
            Queue<(Node Node, int Distance)> queue = [];
            HashSet<string> visited = [];

            queue.Enqueue((this, 0));
            visited.Add(Id);

            var maxDistance = 0;
            while (queue.TryDequeue(out var currentNode))
            {
                maxDistance = currentNode.Distance; // guaranteed to be max distance because bfs
                foreach (var connection in currentNode.Node.Connections)
                {
                    if (visited.Add(connection.Id))
                    {
                        queue.Enqueue((connection, currentNode.Distance + 1));
                    }
                }
            }

            return maxDistance;
        }
    }

    public class NodeCollection
    {
        public List<Node> Nodes { get; } = [];

        private readonly Dictionary<string, Node> _nodeMap = [];

        public void ParseNodes(IEnumerable<string> definitions)
        {
            foreach (var definition in definitions)
            {
                ParseNode(definition);
            }
        }

        private void ParseNode(string definition)
        {
            var parts = definition.Split('-', 2,
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var nodeId = parts[0];
            var connections = parts[1].Split(',',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            EnsureNodeExists(nodeId);

            foreach (var connection in connections)
            {
                EnsureNodesConnected(nodeId, connection);
            }
        }

        private Node EnsureNodeExists(string nodeId)
        {
            if (!_nodeMap.TryGetValue(nodeId, out var node))
            {
                node = new Node(nodeId);
                _nodeMap[nodeId] = node;
                Nodes.Add(node);
            }

            return node;
        }

        private void EnsureNodesConnected(string nodeIdA, string nodeIdB)
        {
            var nodeA = EnsureNodeExists(nodeIdA);
            var nodeB = EnsureNodeExists(nodeIdB);

            if (!nodeA.Connections.Contains(nodeB))
            {
                nodeA.Connections.Add(nodeB);
                nodeB.Connections.Add(nodeA);
            }
        }
    }
}
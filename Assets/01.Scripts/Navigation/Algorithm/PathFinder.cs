using Navigation.Core;
using System.Collections.Generic;
using UnityEngine;

namespace Navigation.Algorithm
{
    /// <summary>
    /// A* Pathfinding 핵심 로직
    /// GridMap 기반 최단 경로 탐색
    /// </summary>
    public sealed class PathFinder
    {
        private readonly GridMap grid;

        private readonly PriorityQueue<PathNode> openSet = new();
        private readonly HashSet<Node> closedSet = new();

        // GC 방지용 재사용 buffer (최대 8개 이웃)
        private readonly Node[] neighbours = new Node[8];

        public PathFinder(GridMap grid)
        {
            this.grid = grid;
        }

        public List<Vector2> FindPath(Vector2 startWorld, Vector2 goalWorld)
        {
            Vector2Int startIndex = grid.WorldToGrid(startWorld);
            Vector2Int goalIndex = grid.WorldToGrid(goalWorld);

            if (!grid.IsValidIndex(startIndex) || !grid.IsValidIndex(goalIndex))
                return null;

            Node startNode = grid.GetNode(startIndex);
            Node goalNode = grid.GetNode(goalIndex);

            if (startNode == null || goalNode == null)
                return null;

            if (!startNode.IsWalkable || !goalNode.IsWalkable)
                return null;

            openSet.Clear();
            closedSet.Clear();

            PathNode start = new PathNode(startNode);
            start.GCost = 0;
            start.HCost = GetDistance(startNode, goalNode);

            openSet.Enqueue(start);

            var nodeMap = new Dictionary<Node, PathNode>();

            nodeMap[startNode] = start;

            while (openSet.Count > 0)
            {
                PathNode current = openSet.Dequeue();

                if (current.Node == goalNode)
                {
                    return ReconstructPath(current);
                }

                closedSet.Add(current.Node);

                int count = grid.GetNeighbours(current.Node, neighbours);

                for (int i = 0; i < count; i++)
                {
                    Node neighbour = neighbours[i];

                    if (!neighbour.IsWalkable)
                        continue;

                    if (closedSet.Contains(neighbour))
                        continue;

                    int tentativeG = current.GCost + GetDistance(current.Node, neighbour);

                    if (!nodeMap.TryGetValue(neighbour, out PathNode neighbourPath))
                    {
                        neighbourPath = new PathNode(neighbour);
                        nodeMap[neighbour] = neighbourPath;
                    }
                    else if (tentativeG >= neighbourPath.GCost && neighbourPath.GCost != 0)
                    {
                        continue;
                    }

                    neighbourPath.Parent = current;
                    neighbourPath.GCost = tentativeG;
                    neighbourPath.HCost = GetDistance(neighbour, goalNode);

                    openSet.Enqueue(neighbourPath);
                }
            }

            return null;
        }
        private List<Vector2> ReconstructPath(PathNode endNode)
        {
            List<Vector2> path = new();

            PathNode current = endNode;

            while (current != null)
            {
                path.Add(current.Node.WorldPosition);
                current = current.Parent;
            }

            path.Reverse();

            return path;
        }
        private int GetDistance(Node a, Node b)
        {
            int dx = Mathf.Abs(a.Index.x - b.Index.x);
            int dy = Mathf.Abs(a.Index.y - b.Index.y);

            return dx + dy;
        }
    }
}
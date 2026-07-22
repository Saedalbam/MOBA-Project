using Navigation.Core;

namespace Navigation.Algorithm
{
    /// <summary>
    /// A* 알고리즘에서 사용하는 경로 탐색용 노드 데이터
    /// </summary>
    public sealed class PathNode : System.IComparable<PathNode>
    {
        public Node Node;

        public PathNode Parent;

        public int GCost; // 시작점 → 현재
        public int HCost; // 현재 → 목표
        public int FCost => GCost + HCost;

        public PathNode(Node node)
        {
            Node = node;
        }

        public int CompareTo(PathNode other)
        {
            int compare = FCost.CompareTo(other.FCost);
            if (compare == 0)
                compare = HCost.CompareTo(other.HCost);

            return compare;
        }
    }
}
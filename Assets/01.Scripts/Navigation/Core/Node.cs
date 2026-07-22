using UnityEngine;

namespace Navigation.Core
{
    /// <summary>
    /// Navigation Grid를 구성하는 노드입니다.
    /// </summary>
    ///
    /// <remarks>
    /// Node는 맵 자체의 정보만 보관합니다.
    /// 길찾기 탐색 상태(GCost, HCost, Parent)는
    /// PathNode가 별도로 관리합니다.
    /// </remarks>
    public sealed class Node
    {
        public Vector2Int Index { get; }

        public Vector2 WorldPosition { get; }

        public bool IsWalkable { get; }

        public Node(
            Vector2Int index,
            Vector2 worldPosition,
            bool isWalkable)
        {
            Index = index;
            WorldPosition = worldPosition;
            IsWalkable = isWalkable;
        }


        public override string ToString()
        {
            return $"Node ({Index.x}, {Index.y})";
        }
    }
}
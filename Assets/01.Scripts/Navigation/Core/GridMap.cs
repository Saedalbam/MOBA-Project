using UnityEngine;

namespace Navigation.Core
{
    /// <summary>
    /// Navigation Grid 데이터를 관리하는 클래스입니다.
    /// </summary>
    public sealed class GridMap
    {
        private readonly Node[,] _nodes;

        public int Width { get; }

        public int Height { get; }

        // Debug용 접근자 
        public Node[,] Nodes => _nodes;

        public float CellSize { get; }

        // Grid의 좌하단(World Left Bottom) 위치
        public Vector2 Origin { get; }

        // 8방향 이동 오프셋 
        private static readonly Vector2Int[] NeighbourOffsets =
        {
            new(-1, -1), new(0, -1), new(1, -1),
            new(-1,  0),              new(1,  0),
            new(-1,  1), new(0,  1),  new(1,  1)
        };

        public GridMap(
            Node[,] nodes,
            float cellSize,
            Vector2 origin)
        {
            _nodes = nodes;

            Width = nodes.GetLength(0);
            Height = nodes.GetLength(1);

            CellSize = cellSize;
            Origin = origin;
        }

        /// <summary>
        /// Grid 좌표에 해당하는 Node를 반환합니다.
        /// </summary>
        public Node GetNode(Vector2Int index)
        {
            UnityEngine.Debug.Assert(IsValidIndex(index));

            return _nodes[index.x, index.y];
        }

        /// <summary>
        /// Grid 범위 안에 존재하는 좌표인지 검사합니다.
        /// </summary>
        public bool IsValidIndex(Vector2Int index)
        {
            return index.x >= 0 &&
                   index.y >= 0 &&
                   index.x < Width &&
                   index.y < Height;
        }

        /// <summary>
        /// 월드 좌표를 Grid 좌표로 변환합니다.
        /// </summary>
        public Vector2Int WorldToGrid(Vector2 worldPosition)
        {
            // Origin 기준 로컬 좌표로 변환
            Vector2 local = worldPosition - Origin;

            // CellSize 기준으로 나눠 Grid Index 계산
            int x = Mathf.FloorToInt(local.x / CellSize);
            int y = Mathf.FloorToInt(local.y / CellSize);

            return new Vector2Int(x, y);
        }

        /// <summary>
        /// Grid 좌표를 월드 좌표(셀 중심)로 변환합니다.
        /// </summary>

        public Vector2 GridToWorld(Vector2Int index)
        {
            // 셀 중심을 기준으로 계산
            float x = Origin.x + (index.x + 0.5f) * CellSize;
            float y = Origin.y + (index.y + 0.5f) * CellSize;

            return new Vector2(x, y);
        }

        /// <summary>
        /// 주변 이동 가능한 노드를 buffer에 채웁니다.
        /// </summary>
        /// <param name="node">기준 노드</param>
        /// <param name="buffer">결과를 담을 배열 (최대 8개)</param>
        /// <returns>유효한 이웃 개수</returns>
        public int GetNeighbours(Node node, Node[] buffer)
        {
            UnityEngine.Debug.Assert(buffer != null);
            UnityEngine.Debug.Assert(buffer.Length >= 8);

            int count = 0;

            Vector2Int index = node.Index;

            for (int i = 0; i < NeighbourOffsets.Length; i++)
            {
                Vector2Int offset = NeighbourOffsets[i];
                Vector2Int neighbourIndex = index + offset;

                // 1. 범위 체크
                if (!IsValidIndex(neighbourIndex))
                    continue;

                Node neighbour = _nodes[neighbourIndex.x, neighbourIndex.y];

                // 2. 이동 불가면 제외
                if (!neighbour.IsWalkable)
                    continue;

                // 3. 대각선 코너 컷 방지
                if (IsDiagonal(offset))
                {
                    Vector2Int sideA = new Vector2Int(index.x + offset.x, index.y);
                    Vector2Int sideB = new Vector2Int(index.x, index.y + offset.y);

                    if (!IsValidIndex(sideA) || !IsValidIndex(sideB))
                        continue;

                    if (!_nodes[sideA.x, sideA.y].IsWalkable ||
                        !_nodes[sideB.x, sideB.y].IsWalkable)
                    {
                        continue;
                    }
                }

                buffer[count++] = neighbour;
            }

            return count;
        }

        private static bool IsDiagonal(Vector2Int offset)
        {
            return offset.x != 0 && offset.y != 0;
        }
    }
}
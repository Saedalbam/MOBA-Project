using Navigation.Algorithm;
using Navigation.Core;
using UnityEngine;

namespace Navigation.Runtime
{
    [ExecuteAlways] // Edit Mode에서도 Debug를 위해 실행 가능 
    public sealed class NavigationGrid : MonoBehaviour
    {
        [SerializeField] private PolygonCollider2D _navArea;
        [SerializeField] private float _cellSize = 0.25f;
        [SerializeField] private LayerMask _obstacleLayer;

        private GridMap _gridMap;

        public GridMap GridMap => _gridMap;

        private PathFinder _pathFinder;

        public PathFinder PathFinder => _pathFinder;
        private void OnEnable()
        {
            CreateGrid(); 
            CreatePath();
        }

        private void OnValidate()
        {
            // Inspector 변경 시 즉시 재생성
            CreateGrid(); 
            CreatePath();
        }

        private void CreatePath()
        {
            _pathFinder = new PathFinder(_gridMap);
        }

        private void CreateGrid()
        {
            if (_navArea == null)
                return;

            Bounds bounds = _navArea.bounds;
            Vector2 origin = bounds.min;

            int width = Mathf.CeilToInt(bounds.size.x / _cellSize);
            int height = Mathf.CeilToInt(bounds.size.y / _cellSize);

            Node[,] nodes = new Node[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector2 worldPos = GridToWorld(origin, x, y);

                    if (!_navArea.OverlapPoint(worldPos))
                    {
                        nodes[x, y] = new Node(new Vector2Int(x, y), worldPos, false);
                        continue;
                    }

                    bool blocked = Physics2D.OverlapBox(
                        worldPos,
                        Vector2.one * (_cellSize * 0.9f),
                        0f,
                        _obstacleLayer
                    );

                    nodes[x, y] = new Node(
                        new Vector2Int(x, y),
                        worldPos,
                        !blocked
                    );
                }
            }

            _gridMap = new GridMap(nodes, _cellSize, origin);
        }

        private Vector2 GridToWorld(Vector2 origin, int x, int y)
        {
            return new Vector2(
                origin.x + (x + 0.5f) * _cellSize,
                origin.y + (y + 0.5f) * _cellSize
            );
        }
    }
}
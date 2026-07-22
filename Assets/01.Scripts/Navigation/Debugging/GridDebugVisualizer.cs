using Navigation.Core;
using Navigation.Runtime;
using UnityEngine;

namespace Navigation.Debugging
{
    /// <summary>
    /// GridMap을 시각적으로 검증하기 위한 Debug Visualizer입니다.
    /// </summary>
    public sealed class GridDebugVisualizer : MonoBehaviour
    {

        [Header("References")]
        [SerializeField] 
        private NavigationGrid _navigationGrid;

        [Header("Debug Settings")]
        [SerializeField] 
        private bool _drawGrid = true;

        [Header("Colors")]
        [SerializeField] 
        private Color _walkableColor = new Color(0, 1, 0, 0.35f);

        [SerializeField] 
        private Color _blockedColor = new Color(1, 0, 0, 0.35f);

        [SerializeField]
        [Range(0.1f, 1f)]
        private float dotSize = 0.8f;


        private void OnDrawGizmos()
        {
            if (_navigationGrid == null)
                return;

            var grid = _navigationGrid.GridMap;
            if (grid == null)
                return;

            DrawGrid(grid);
        }

        private void DrawGrid(GridMap grid)
        {
            if (!_drawGrid)
                return;

            // Grid 내부 접근 
            Node[,] nodes = grid.Nodes;

            int width = nodes.GetLength(0);
            int height = nodes.GetLength(1);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Node node = nodes[x, y];

                    Gizmos.color = node.IsWalkable ? _walkableColor : _blockedColor;

                    Gizmos.DrawCube(
                        node.WorldPosition,
                        Vector3.one * grid.CellSize * dotSize
                    );
                }
            }
        }
    }
}
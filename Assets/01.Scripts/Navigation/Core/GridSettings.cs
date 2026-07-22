using UnityEngine;

namespace Navigation.Core
{
    /// <summary>
    /// Navigation Grid 생성에 필요한 설정을 보관합니다.
    /// 
    /// ScriptableObject를 사용하여
    /// 여러 씬에서 동일한 설정을 공유할 수 있습니다.
    /// </summary>
    [CreateAssetMenu(
        fileName = "GridSettings",
        menuName = "Navigation/Grid Settings")]
    public sealed class GridSettings : ScriptableObject
    {
        [Header("Grid")]

        [SerializeField]
        [Tooltip("노드 하나의 월드 크기(Unit)")]
        [Min(0.05f)]
        private float _nodeSize = 0.25f;

        [SerializeField]
        [Tooltip("길찾기에서 장애물로 인식할 Layer")]
        private LayerMask _obstacleMask;

        [Header("Debug")]

        [SerializeField]
        [Tooltip("SceneView에서 Grid를 표시합니다.")]
        private bool _drawGrid = true;

        [SerializeField]
        [Tooltip("이동 불가능한 노드를 빨간색으로 표시합니다.")]
        private bool _drawObstacle = true;

        public float NodeSize => _nodeSize;

        public LayerMask ObstacleMask => _obstacleMask;

        public bool DrawGrid => _drawGrid;

        public bool DrawObstacle => _drawObstacle;
    }
}
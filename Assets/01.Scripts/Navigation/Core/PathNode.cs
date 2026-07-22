using System;

namespace Navigation.Core
{
    /// <summary>
    /// A* 탐색 중 사용하는 임시 노드입니다.
    /// </summary>
    /// <remarks>
    /// Node의 불변 데이터를 수정하지 않기 위해
    /// 탐색 상태를 별도로 관리합니다.
    /// </remarks>
    internal sealed class PathNode
    {
        #region Properties

        /// <summary>
        /// 실제 Grid Node입니다.
        /// </summary>
        public Node Node { get; }

        /// <summary>
        /// 시작 노드부터 현재 노드까지의 이동 비용입니다.
        /// </summary>
        public int GCost { get; set; }

        /// <summary>
        /// 현재 노드에서 목표 노드까지의 예상 비용입니다.
        /// </summary>
        public int HCost { get; set; }

        /// <summary>
        /// A* 우선순위 계산에 사용하는 총 비용입니다.
        /// </summary>
        public int FCost => GCost + HCost;

        /// <summary>
        /// 경로 복원을 위한 부모 노드입니다.
        /// </summary>
        public PathNode Parent { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// PathNode를 생성합니다.
        /// </summary>
        public PathNode(Node node)
        {
            Node = node;

            // 아직 방문하지 않은 상태를 의미합니다.
            GCost = int.MaxValue;
            HCost = 0;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// 탐색 상태를 초기화합니다.
        /// </summary>
        public void Reset()
        {
            GCost = int.MaxValue;
            HCost = 0;
            Parent = null;
        }

        #endregion
    }
}
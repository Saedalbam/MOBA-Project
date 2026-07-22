using System;
using UnityEngine;

namespace Game.Lanes
{
    /// <summary>
    /// 하나의 Lane을 구성하는 Waypoint들을 관리합니다.
    /// Lane은 Waypoint의 순서와 조회만 담당하며,
    /// 이동 로직은 LaneFollower가 담당합니다.
    /// </summary>
    public sealed class Lane : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private Transform waypointRoot;

        /// <summary>
        /// Hierarchy 순서대로 캐싱된 Waypoint 목록입니다.
        /// </summary>
        private Waypoint[] waypoints = Array.Empty<Waypoint>();

        /// <summary>
        /// Lane에 포함된 Waypoint 개수입니다.
        /// </summary>
        public int Count => waypoints.Length;

        /// <summary>
        /// 첫 번째 Waypoint입니다.
        /// </summary>
        public Waypoint FirstWaypoint
        {
            get
            {
                Debug.Assert(waypoints.Length > 0);
                return waypoints[0];
            }
        }

        /// <summary>
        /// 마지막 Waypoint입니다.
        /// </summary>
        public Waypoint LastWaypoint
        {
            get
            {
                Debug.Assert(waypoints.Length > 0);
                return waypoints[^1];
            }
        }

        private void Awake()
        {
            CacheWaypoints();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
                return;

            CacheWaypoints();
        }
#endif

        /// <summary>
        /// 유효한 Waypoint 인덱스인지 검사합니다.
        /// </summary>
        public bool IsValidIndex(int index)
        {
            return index >= 0 &&
                   index < waypoints.Length;
        }

        /// <summary>
        /// 지정한 인덱스의 Waypoint를 반환합니다.
        /// </summary>
        public Waypoint GetWaypoint(int index)
        {
            Debug.Assert(IsValidIndex(index));

            return waypoints[index];
        }

        /// <summary>
        /// 현재 위치에서 가장 가까운 Waypoint의 인덱스를 반환합니다.
        /// </summary>
        public int GetClosestWaypointIndex(Vector2 worldPosition)
        {
            Debug.Assert(waypoints.Length > 0);

            int closestIndex = 0;
            float closestDistance = float.MaxValue;

            for (int i = 0; i < waypoints.Length; i++)
            {
                float sqrDistance =
                    ((Vector2)waypoints[i].transform.position - worldPosition).sqrMagnitude;

                if (sqrDistance < closestDistance)
                {
                    closestDistance = sqrDistance;
                    closestIndex = i;
                }
            }

            return closestIndex;
        }

        /// <summary>
        /// 진행 방향에 따른 다음 Waypoint 인덱스를 반환합니다.
        /// 반환된 인덱스는 범위를 벗어날 수 있습니다.
        /// </summary>
        public int GetNextIndex(int currentIndex, LaneDirection direction)
        {
            return direction == LaneDirection.Forward
                ? currentIndex + 1
                : currentIndex - 1;
        }



        /// <summary>
        /// Hierarchy 순서대로 Waypoint를 캐싱합니다.
        /// </summary>
        private void CacheWaypoints()
        {
            Debug.Assert(waypointRoot != null);

            if (waypointRoot == null)
            {
                waypoints = Array.Empty<Waypoint>();
                return;
            }

            int childCount = waypointRoot.childCount;

            waypoints = new Waypoint[childCount];

            for (int i = 0; i < childCount; i++)
            {
                Transform child = waypointRoot.GetChild(i);

                bool success = child.TryGetComponent(out Waypoint waypoint);

                Debug.Assert(
                    success,
                    $"{child.name} does not contain a Waypoint component.");

                if (!success)
                    continue;

                waypoints[i] = waypoint;
            }

            Debug.Assert(
                waypoints.Length > 0,
                $"{name} does not contain any Waypoints.");
        }
    }
}
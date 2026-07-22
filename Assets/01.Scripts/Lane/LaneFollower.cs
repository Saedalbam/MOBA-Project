using UnityEngine;

namespace Game.Lanes
{
    /// <summary>
    /// Lane을 따라 이동하는 진행 상태를 관리합니다.
    /// 실제 이동은 NavigationAgent가 담당합니다.
    /// </summary>
    public sealed class LaneFollower
    {
        private Lane lane;

        private LaneDirection direction;

        private int currentIndex;

        private bool hasReachedEnd;

        public int CurrentIndex => currentIndex;

        public bool HasReachedEnd => hasReachedEnd;

        public Vector2 CurrentTargetPosition =>
            lane.GetWaypoint(currentIndex).transform.position;


        /// <summary>
        /// Lane 진행을 초기화합니다.
        /// </summary>
        public void Initialize(
            Lane lane,
            LaneDirection direction)
        {
            this.lane = lane;
            this.direction = direction;

            hasReachedEnd = false;

            currentIndex =
                direction == LaneDirection.Forward
                ? 0
                : this.lane.Count - 1;
        }

        /// <summary>
        /// 현재 위치를 기준으로 Lane 진행 상태를 복구합니다.
        /// 이미 지나온 Waypoint는 건너뛰고 다음 목표 Waypoint를 선택합니다.
        /// </summary>

        public void RecoverProgress(Vector2 currentPosition)
        {
            if (direction == LaneDirection.Forward)
            {
                for (int i = currentIndex; i < lane.Count - 1; i++)
                {
                    Vector2 current = lane.GetWaypoint(i).transform.position;
                    Vector2 next = lane.GetWaypoint(i + 1).transform.position;

                    // current -> next 방향
                    Vector2 forward = next - current;

                    // current 기준 현재 위치
                    Vector2 offset = currentPosition - current;

                    // current를 지나지 않았다.
                    if (Vector2.Dot(forward, offset) <= 0f)
                        break;

                    currentIndex = i + 1;
                }
            }
            else
            {
                for (int i = currentIndex; i > 0; i--)
                {
                    Vector2 current = lane.GetWaypoint(i).transform.position;
                    Vector2 previous = lane.GetWaypoint(i - 1).transform.position;

                    // current -> previous 방향
                    Vector2 forward = previous - current;

                    Vector2 offset = currentPosition - current;

                    if (Vector2.Dot(forward, offset) <= 0f)
                        break;

                    currentIndex = i - 1;
                }
            }
        }
        /// <summary>
        /// 현재 Waypoint에 도착했으면 다음 Waypoint로 진행합니다.
        /// </summary>

        public bool TryAdvance(
            Vector2 currentPosition,
            float arriveDistance)
        {
            if (hasReachedEnd)
                return false;

            float sqrDistance =
                (CurrentTargetPosition - currentPosition).sqrMagnitude;

            if (sqrDistance > arriveDistance * arriveDistance)
                return false;

            int nextIndex =
                lane.GetNextIndex(
                    currentIndex,
                    direction);

            if (!lane.IsValidIndex(nextIndex))
            {
                hasReachedEnd = true;
                return false;
            }

            currentIndex = nextIndex;

            return true;
        }
    }
}
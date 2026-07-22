using Game.Teams;
using UnityEngine;

namespace Game.Lanes
{
    /// <summary>
    /// 팀과 라인에 따른 Lane 정보를 제공합니다.
    /// </summary>
    public sealed class LaneManager : MonoBehaviour
    {
        [Header("Lanes")]
        [SerializeField]
        private Lane topLane;

        [SerializeField]
        private Lane bottomLane;

        /// <summary>
        /// 팀과 라인에 맞는 Lane 배정 정보를 반환합니다.
        /// </summary>
        public LaneAssignment GetAssignment(
            TeamType team,
            LaneType laneType)
        {
            Lane lane = GetLane(laneType);

            LaneDirection direction =
                team == TeamType.Blue
                ? LaneDirection.Forward
                : LaneDirection.Reverse;

            return new LaneAssignment(
                lane,
                direction);
        }

        private Lane GetLane(LaneType laneType)
        {
            return laneType switch
            {
                LaneType.Top => topLane,
                LaneType.Bottom => bottomLane,

                _ => null
            };
        }
    }
}
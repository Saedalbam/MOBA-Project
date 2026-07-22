
namespace Game.Lanes
{
    /// <summary>
    /// Lane 배정 정보를 나타내는 데이터입니다.
    /// </summary>
    public readonly struct LaneAssignment
    {
        public Lane Lane { get; }

        // 라인 진행 방향입니다.
        public LaneDirection Direction { get; }

        public LaneAssignment(
            Lane lane,
            LaneDirection direction)
        {
            Lane = lane;
            Direction = direction;
        }
    }
}
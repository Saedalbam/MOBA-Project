namespace Game.Lanes
{
    /// <summary>
    /// Lane 진행 방향입니다.
    /// </summary>
    public enum LaneDirection
    {
        /// <summary>
        /// Waypoint 0 → 마지막
        /// </summary>
        Forward,

        /// <summary>
        /// 마지막 → Waypoint 0
        /// </summary>
        Reverse
    }
}
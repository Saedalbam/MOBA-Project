using UnityEngine;

namespace Game.Units.Data
{
    [CreateAssetMenu(menuName = "Game/Units/JungleData")]
    public sealed class JungleData : UnitData
    {
        [Header("Jungle")]
        public float LeashRange;

        public float PatrolRange;

        public float RespawnTime;

        public int GoldReward;

        public int ExperienceReward;
    }
}
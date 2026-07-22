using UnityEngine;
using Game.Units.Types;

namespace Game.Units.Data
{
    [CreateAssetMenu(menuName = "Game/Units/MinionData")]
    public sealed class MinionData : UnitData
    {
        [Header("Minion")]
        public MinionType Type;

        public float StructureDamageMultiplier = 1f;

        public int GoldReward;
        public int ExperienceReward;
    }
}
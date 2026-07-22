using UnityEngine;

namespace Game.Units.Data
{
    [CreateAssetMenu(menuName = "Game/Units/UnitData")]
    public abstract class UnitData : ScriptableObject
    {
        [Header("Health")]
        public float MaxHP;
        public float HealthRegen;

        [Header("Attack")]
        public float AttackDamage;
        public float AttackRange;
        public float AttackSpeed;

        [Header("Defense")]
        public float Armor;
        public float MagicResist;

        [Header("Movement")]
        public float MoveSpeed;

        [Header("AI")]
        public float AggroRange;

        [Header("Unit Type")]
        public UnitType UnitType;

        [Header("Unity References")]
        public float Height = 1f;

    }
}
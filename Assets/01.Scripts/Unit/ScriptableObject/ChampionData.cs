using UnityEngine;
namespace Game.Units.Data
{
    [CreateAssetMenu(menuName = "Game/Units/ChampionData")]

    public sealed class ChampionData : UnitData
    {
        [Header("Resource")]
        public float MaxMana;
        public float ManaRegen;

        [Header("Ability")]
        public float AbilityPower;
        public float AbilityHaste;

        [Header("Critical")]
        public float CriticalChance;
        public float CriticalDamage;

        [Header("Penetration")]
        public float ArmorPenetration;
        public float MagicPenetration;

        [Header("Etc")]
        public float LifeSteal;
        public float Tenacity;
    }
}

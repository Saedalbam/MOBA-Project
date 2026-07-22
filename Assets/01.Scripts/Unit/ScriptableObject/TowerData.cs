using Game.Units.Data;
using UnityEngine;
namespace Game.Units.Data
{
    [CreateAssetMenu(menuName = "Game/Units/TowerData")]
    public sealed class TowerData : UnitData
    {
        [Header("Tower")]
        public float ProjectileSpeed;

        public float AttackWindup;
    }
}
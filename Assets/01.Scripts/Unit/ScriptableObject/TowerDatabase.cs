using UnityEngine;

namespace Game.Units.Data
{
    /// <summary>
    /// 게임에서 사용하는 타워 데이터를 보관합니다.
    /// </summary>
    [CreateAssetMenu(
        fileName = "TowerDatabase",
        menuName = "Game/Units/Tower Database")]
    public sealed class TowerDatabase : ScriptableObject
    {
        #region Fields

        [Header("Tower Definitions")]

        [SerializeField]
        private TowerDefinition _nexusTower;

        [SerializeField]
        private TowerDefinition _outerTower;

        [SerializeField]
        private TowerDefinition _innerTower;

        [SerializeField]
        private TowerDefinition _inhibitorTower;

        #endregion

        #region Properties

        public TowerDefinition NexusTower => _nexusTower;

        public TowerDefinition OuterTower => _outerTower;

        public TowerDefinition InnerTower => _innerTower;

        public TowerDefinition InhibitorTower => _inhibitorTower;

        #endregion
    }
}
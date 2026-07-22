using System;
using Game.Units.Data;
using Game.Units.Types;
using UnityEngine;

namespace Game.Units
{
    /// <summary>
    /// 타워 프리팹과 데이터를 연결합니다.
    /// </summary>
    [Serializable]
    public struct TowerDefinition
    {
        [SerializeField]
        private TowerType _towerType;

        [SerializeField]
        private TowerData _data;

        [SerializeField]
        private GameObject _prefab;

        public TowerType TowerType => _towerType;
        public TowerData Data => _data;
        public GameObject Prefab => _prefab;
    }
}
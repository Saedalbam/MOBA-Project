using Game.Teams;
using Game.Units.Data;
using UnityEngine;

namespace Game.Buildings
{
    /// <summary>
    /// 씬에 배치된 건물의 설정을 정의하는 컴포넌트입니다.
    /// </summary>
    public sealed class BuildingSettings : MonoBehaviour
    {
        [SerializeField]
        private UnitData _data;

        [SerializeField]
        private TeamType _team;

        public UnitData Data => _data;
        public TeamType Team => _team;
    }
}
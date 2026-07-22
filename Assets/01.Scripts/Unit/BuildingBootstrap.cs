using Game.Battle;
using Game.Units;
using Game.Units.Managers;
using Game.Units.Stats;
using UnityEngine;

namespace Game.Buildings
{
    /// <summary>
    /// 씬에 미리 배치된 건물을 초기화하고 UnitManager에 등록합니다.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BuildingBootstrap : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private UnitManager unitManager;

        [Header("Scene Buildings Root")]
        [SerializeField]
        private Transform buildingRoot;

        private void Start()
        {
            BuildingSettings[] buildings =buildingRoot.GetComponentsInChildren<BuildingSettings>(true);

            foreach (BuildingSettings building in buildings)
            {
                if (!building.TryGetComponent(out UnitController unit))
                {
                    Debug.LogError(
                        $"'{building.name}'에 UnitController가 없습니다.",
                        building);

                    continue;
                }

                unit.Initialize(
                    building.Data,
                    building.Team,
                    unitManager);

                unit.ApplyStats(TowerStatCalculator.Create(building.Data, BattleManager.Instance.CurrentGameSeconds));

                unit.OnDeath += HandleTowerDeath;

                unitManager.Register(unit);
            }
        }
        private void HandleTowerDeath(UnitController unit)
        {
            unit.OnDeath -= HandleTowerDeath;

            unitManager.Unregister(unit);

            Destroy(unit.gameObject);
        }
    }
}
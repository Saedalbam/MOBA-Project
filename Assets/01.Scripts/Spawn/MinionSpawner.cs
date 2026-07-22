using Game.Lanes;
using Game.Teams;
using Game.Units;
using Game.Units.Data;
using Game.Units.Managers;
using Game.Units.Runtime;
using Game.Units.Types;
using Game.Waves;
using Navigation.Runtime;
using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// 일정 주기로 미니언을 생성합니다.
    /// </summary>
    public sealed class MinionSpawner : MonoBehaviour
    {
        [SerializeField]
        private UnitManager unitManager;

        [SerializeField]
        private MinionDatabase minionDatabase;

        [Header("Spawn")]
        [SerializeField]
        private Transform spawnPoint;

        [Header("Lane")]
        [SerializeField]
        private LaneManager laneManager;

        [SerializeField] 
        private NavigationGrid navigationGrid;

        [SerializeField]
        private TeamType team;

        [SerializeField]
        private LaneType laneType;

        [Header("Option")]
        [SerializeField]
        private float spawnInterval = 0.25f;

        [SerializeField]
        private Transform spawnRoot;

        [SerializeField]
        private GameObjectPool pool;


        private void Spawn(MinionType type)
        {
            MinionDatabase.Entry entry = minionDatabase.Get(type);

            GameObject prefab = entry.Prefab;
            UnitData data = entry.Data;

            GameObject instance = pool.Get(prefab);

            instance.transform.SetPositionAndRotation(spawnPoint.position, Quaternion.identity);

            if (!instance.TryGetComponent(out UnitController unit))
            {
                Debug.LogError($"{instance.name} missing UnitController");

                pool.Release(instance);

                return;
            }

            if (!instance.TryGetComponent(out MinionController minion))
            {
                Debug.LogError($"{instance.name} missing MinionController");

                pool.Release(instance);

                return;
            }

            LaneAssignment assignment =laneManager.GetAssignment(team, laneType);

            unit.Initialize(data, team, unitManager);

            minion.Initialize(assignment,navigationGrid.PathFinder);

            unit.OnDeath += HandleMinionDeath;

            unitManager.Register(unit);
        }
      

        public void SpawnWave(WaveDefinition wave)
        {
            StartCoroutine(SpawnWaveRoutine(wave));
        }
        private IEnumerator SpawnWaveRoutine(WaveDefinition wave)
        {
            for (int i = 0; i < wave.Entries.Length; i++)
            {
                WaveEntry entry = wave.Entries[i];

                for (int j = 0; j < entry.Count; j++)
                {
                    Spawn(entry.MinionType);

                    // 스폰 간격
                    yield return new WaitForSeconds(spawnInterval);
                }
            }
        }
        private void HandleMinionDeath(UnitController unit)
        {
            unit.OnDeath -= HandleMinionDeath;

            unitManager.Unregister(unit);

            pool.Release(unit.gameObject);
        }
    }
}
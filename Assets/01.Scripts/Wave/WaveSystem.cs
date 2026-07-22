using System.Collections.Generic;
using Game.Spawning;
using UnityEngine;

namespace Game.Waves
{
    /// <summary>
    /// 전체 게임의 웨이브 흐름을 관리합니다.
    /// 일정 시간마다 Wave를 선택하고 Spawner들에게 생성 요청을 전달합니다.
    /// </summary>
    public sealed class WaveSystem : MonoBehaviour
    {
        private const int CannonWave = 3;
        [Header("Wave Data")]
        [SerializeField]
        private WaveDatabase database;

        [Header("Timing")]
        [SerializeField]
        private float waveInterval = 30f;

        [Header("Spawners")]
        [SerializeField]
        private List<MinionSpawner> spawners = new();

        private int _waveIndex;
        private float _timer;

        private void Start()
        {
            _waveIndex = 0;
            // 게임 시작 시 바로 생성 
            _timer = waveInterval;
        }
        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer < waveInterval)
                return;

            _timer -= waveInterval;

            ExecuteWave();
        }

        private void ExecuteWave()
        {
            _waveIndex++;

            WaveDefinition wave = SelectWave();

            for (int i = 0; i < spawners.Count; i++)
            {
                spawners[i].SpawnWave(wave);
            }
        }

        private WaveDefinition SelectWave()
        {
            // 기본 규칙 (확장 가능 구조)
            // 3웨이브마다 Cannon

            if (_waveIndex % CannonWave == 0)
                return database.CannonWave;

            return database.NormalWave;
        }
    }
}
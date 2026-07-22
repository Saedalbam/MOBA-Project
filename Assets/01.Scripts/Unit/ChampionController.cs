using Game.Units.Stats;
using System.Collections;
using UnityEngine;

namespace Game.Units.Runtime
{
    /// <summary>
    /// 챔피언 생명주기를 관리합니다.
    /// 부활과 성장 이벤트 연결만 담당합니다.
    /// </summary>
    [RequireComponent(typeof(UnitController))]
    public sealed class ChampionController : MonoBehaviour
    {
        [SerializeField]
        private float respawnTime = 5f;

        [SerializeField]
        private Transform respawnPoint;


        private UnitController unit;

        private ChampionProgression progression;

        private bool dead;


        private void Awake()
        {
            unit = GetComponent<UnitController>();

            progression = new ChampionProgression();

            progression.OnLevelUp += HandleLevelUp;
        }


        public void Initialize()
        {
            unit.Health.OnDeath += HandleDeath;
        }


        private void OnDestroy()
        {
            if (unit.Health != null)
                unit.Health.OnDeath -= HandleDeath;

            progression.OnLevelUp -= HandleLevelUp;
        }


        public void AddExperience(float amount)
        {
            progression.AddExperience(amount);
        }


        private void HandleLevelUp(int level)
        {
            UnitStats stats = ChampionStatCalculator.Create(unit.Data,level);

            unit.ApplyStats(stats);
        }


        private void HandleDeath()
        {
            if (dead)
                return;

            dead = true;

            StartCoroutine(RespawnRoutine());
        }


        private IEnumerator RespawnRoutine()
        {
            yield return new WaitForSeconds(respawnTime);

            transform.position = respawnPoint.position;

            unit.Health.Revive();

            dead = false;
        }
    }
}
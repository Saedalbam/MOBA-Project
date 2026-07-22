using Game.Teams;
using Game.Units.Data;
using Game.Units.Health;
using Game.Units.Managers;
using System;
using UnityEngine;

namespace Game.Units
{
    /// <summary>
    /// 유닛의 생명주기와 구성요소를 관리하는 컨트롤러입니다.
    /// </summary>
    public sealed class UnitController : MonoBehaviour, IUnit 
    {
        public UnitData Data { get; private set; }
        public UnitStats Stats { get; private set; }
        public UnitHealth Health { get; private set; }

        /// <summary>
        /// 외부에서는 인터페이스만 노출하여 UI가 구현체에 의존하지 않도록 합니다.
        /// </summary>
        IHealthProvider IUnit.Health => Health;

        public UnitCombat Combat { get; private set; }
        public TeamType Team { get; private set; }

        public bool IsAlive => Health != null && !Health.IsDead;

        public Transform Transform => transform;
        public UnitQuery Query { get; private set; }


        /// <summary>
        /// 유닛이 사망했음을 알립니다.
        /// 이후 처리(부활, 제거 등)는 각 Controller가 담당합니다.
        /// </summary>
        public event Action<UnitController> OnDeath;

        public void Initialize(UnitData data, TeamType team, UnitManager unitManager)
        {
            Data = data;
            Team = team;

            Query = unitManager.Query;
        }

        private void HandleDeath()
        {
            OnDeath?.Invoke(this);
        }

        private void OnDestroy()
        {
            if (Health != null)
                Health.OnDeath -= HandleDeath;
        }
        public void ApplyStats(UnitStats stats)
        {
            Stats = stats;

            Health = new UnitHealth(Stats);

            Combat = new UnitCombat(this);

            Health.OnDeath += HandleDeath;
        }
    }
}
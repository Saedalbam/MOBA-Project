using Game.Units;
using Game.Units.Managers;
using Game.Units.Runtime;
using System.Collections.Generic;
using UnityEngine;

namespace Game.UI
{
    /// <summary>
    /// 월드 HPBar의 생성, 제거, 위치 갱신을 담당합니다.
    /// </summary>
    public sealed class HPBarSystem : MonoBehaviour
    {
        private sealed class Entry
        {
            public IUnit Unit;
            public HPBar HPBar;
        }

        [SerializeField]
        private Camera worldCamera;

        [SerializeField]
        private Canvas canvas;

        [SerializeField]
        private GameObjectPool pool;

        [SerializeField]
        private UnitManager unitManager;

        [SerializeField]
        private HPBar championPrefab;

        [SerializeField]
        private HPBar towerPrefab;

        [SerializeField]
        private HPBar monsterPrefab;

        /// <summary>
        /// 유닛과 HPBar의 관계를 관리합니다.
        /// </summary>
        private readonly Dictionary<IUnit, Entry> entries = new();

        private void OnEnable()
        {
            unitManager.OnUnitRegistered += HandleUnitRegistered;
            unitManager.OnUnitUnregistered += HandleUnitUnregistered;
        }

        private void OnDisable()
        {
            unitManager.OnUnitRegistered -= HandleUnitRegistered;
            unitManager.OnUnitUnregistered -= HandleUnitUnregistered;
        }

        private void LateUpdate()
        {
            foreach (Entry entry in entries.Values)
            {
                entry.HPBar.SetScreenPosition(worldCamera.WorldToScreenPoint(entry.Unit.Transform.position + Vector3.up * entry.Unit.Stats.Height));
            }
        }

        private void HandleUnitRegistered(IUnit unit)
        {
            if (unit is not UnitController controller)
                return;

            Create(controller);
        }

        private void HandleUnitUnregistered(IUnit unit)
        {
            if (!entries.TryGetValue(unit, out Entry entry))
                return;

            entry.HPBar.ResetState();

            pool.Release(entry.HPBar.gameObject);

            entries.Remove(unit);
        }

        private void Create(UnitController unit)
        {
            HPBar prefab = GetPrefab(unit);

            GameObject obj = pool.Get(prefab.gameObject);

            obj.transform.SetParent(canvas.transform, false);

            HPBar hpBar = obj.GetComponent<HPBar>();

            hpBar.Bind(unit.Health);

            entries.Add(unit, new Entry
            {
                Unit = unit,
                HPBar = hpBar,
            });
        }
        private HPBar GetPrefab(UnitController unit)
        {
            return unit.Data.UnitType switch
            {
                UnitType.Champion => championPrefab,
                UnitType.Structure => towerPrefab,
                UnitType.Jungle => monsterPrefab,
                UnitType.JungleBoss => monsterPrefab,
                _ => championPrefab
            };
        }

    }
}
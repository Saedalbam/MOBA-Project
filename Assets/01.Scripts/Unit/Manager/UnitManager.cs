using Game.Units.Runtime;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Units.Managers
{
    /// <summary>
    /// 현재 씬에 존재하는 모든 유닛을 관리합니다.
    /// </summary>
    public sealed class UnitManager : MonoBehaviour
    {

        private readonly List<IUnit> units = new();


        public event Action<IUnit> OnUnitRegistered;

        public event Action<IUnit> OnUnitUnregistered;
        /// <summary>
        /// 현재 살아있는 모든 유닛입니다.
        /// </summary>
        public IReadOnlyList<IUnit> Units => units;

        /// <summary>
        /// 유닛 검색 객체입니다.
        /// </summary>
        public UnitQuery Query { get; private set; }

        private void Awake()
        {
            Query = new UnitQuery(units);
        }

        public void Register(IUnit unit)
        {
            if (unit == null)
                return;

            if (units.Contains(unit))
                return;

            units.Add(unit);

            OnUnitRegistered?.Invoke(unit);
        }

        public void Unregister(IUnit unit)
        {
            if (unit == null)
                return;

            units.Remove(unit);

            OnUnitUnregistered?.Invoke(unit);
        }
    }
}

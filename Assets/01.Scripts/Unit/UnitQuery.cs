using Game.Teams;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Units
{
    /// <summary>
    /// 등록된 유닛 목록에서 공격 가능한 대상을 검색합니다.
    /// </summary>
    public sealed class UnitQuery
    {
        private readonly IReadOnlyList<IUnit> _units;


        public UnitQuery(IReadOnlyList<IUnit> units)
        {
            _units = units;
        }


        /// <summary>
        /// 사거리 내 적 유닛을 검색합니다.
        /// </summary>
        public int Query(
            Vector2 position,
            float range,
            TeamType team,
            UnitController[] results)
        {
            int count = 0;


            for (int i = 0; i < _units.Count; i++)
            {
                IUnit unit = _units[i];


                if (!unit.IsAlive)
                    continue;


                if (unit.Team == team)
                    continue;


                float distance = Vector2.Distance(
                    position,
                    unit.Transform.position);


                if (distance > range)
                    continue;


                if (unit is UnitController controller)
                {
                    results[count++] = controller;
                }
            }


            return count;
        }
    }
}
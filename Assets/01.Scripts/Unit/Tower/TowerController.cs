using Game.Units.Runtime;
using UnityEngine;

namespace Game.Units.Runtime
{
    /// <summary>
    /// 움직이지 않는 타워 AI입니다.
    /// 사거리 내 적만 탐색하여 공격합니다.
    /// </summary>
    [RequireComponent(typeof(UnitController))]
    public sealed class TowerController : MonoBehaviour
    {
        private readonly UnitController[] queryBuffer = new UnitController[32];

        private UnitController unit;

        private UnitController currentTarget;

        private void Awake()
        {
            unit = GetComponent<UnitController>();
        }

        private void Update()
        {
            if (!unit.IsAlive)
                return;

            unit.Combat.Tick(Time.deltaTime);

            if (currentTarget != null)
            {
                if (currentTarget.IsAlive &&
                    IsInRange(currentTarget))
                {
                    unit.Combat.Attack(currentTarget);
                    return;
                }

                currentTarget = null;
            }

            if (TryAcquireTarget(out UnitController target))
            {
                currentTarget = target;
                unit.Combat.Attack(target);
            }
        }

        private bool IsInRange(UnitController target)
        {
            return Vector2.Distance(
                transform.position,
                target.transform.position)
                <= unit.Stats.AttackRange;
        }

        private bool TryAcquireTarget(out UnitController target)
        {
            int count = unit.Query.Query(
                transform.position,
                unit.Stats.AttackRange,
                unit.Team,
                queryBuffer);

            float nearest = float.MaxValue;
            target = null;

            for (int i = 0; i < count; i++)
            {
                UnitController unit = queryBuffer[i];

                if (unit == null || !unit.IsAlive)
                    continue;

                float dist = Vector2.Distance(
                    transform.position,
                    unit.transform.position);

                if (dist < nearest)
                {
                    nearest = dist;
                    target = unit;
                }
            }

            return target != null;
        }
    }
}
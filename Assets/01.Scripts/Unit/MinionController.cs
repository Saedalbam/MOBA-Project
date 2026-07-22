using Game.Lanes;
using Game.Units.Managers;
using Game.Units.Runtime;
using Game.Units.Stats;
using Navigation.Algorithm;
using Navigation.Runtime;
using UnityEngine;

namespace Game.Units.Runtime
{
    public sealed class MinionController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float arriveDistance = 0.2f;

        private readonly UnitController[] queryBuffer = new UnitController[32];

        private UnitController unit;
        private NavigationAgent navigationAgent;

        private LaneFollower laneFollower;

        private UnitController currentTarget;

        private Vector2 lastMoveTarget;

        private bool initialized;

        private bool wasCombat;

        public void Initialize(LaneAssignment assignment, PathFinder pathFinder)
        {
            ResetRuntimeState();

            unit.ApplyStats(MinionStatCalculator.Create(unit.Data,Game.Battle.BattleManager.Instance.CurrentGameSeconds));

            laneFollower.Initialize(assignment.Lane, assignment.Direction);

            navigationAgent.Initialize(pathFinder, unit.Stats.MoveSpeed);

            navigationAgent.SetDestination(laneFollower.CurrentTargetPosition);

            lastMoveTarget = laneFollower.CurrentTargetPosition;

            initialized = true;
        }
        private void ResetRuntimeState()
        {
            currentTarget = null;

            wasCombat = false;

            lastMoveTarget = Vector2.zero;

            initialized = false;
        }
        private void Awake()
        {
            unit = GetComponent<UnitController>();

            navigationAgent = GetComponent<NavigationAgent>();

            laneFollower = new LaneFollower();
        }

        private void Update()
        {
            if (!initialized)
                return;

            unit.Combat.Tick(Time.deltaTime);

            // 1. 기존 타겟 유지
            if (currentTarget != null && currentTarget.IsAlive)
            {
                wasCombat = true;
                HandleCombat(currentTarget);
                return;
            }

            // 2. 새 타겟 탐색
            if (TryAcquireTarget(out UnitController target))
            {
                wasCombat = true;
                currentTarget = target;
                HandleCombat(currentTarget);
                return;
            }

            // 3. Lane 이동
            currentTarget = null;
            HandleLaneMovement();
        }

        private void HandleCombat(UnitController target)
        {
            float dist = Vector2.Distance(transform.position, target.transform.position);

            if (dist > unit.Stats.AttackRange)
            {
                Vector2 pos = target.transform.position;

                if (!navigationAgent.HasPath ||
                    Vector2.Distance(lastMoveTarget, pos) > 0.2f)
                {
                    navigationAgent.SetDestination(pos);
                    lastMoveTarget = pos;
                }

                return;
            }

            navigationAgent.Stop();

            unit.Combat.Attack(target);
        }

        private void HandleLaneMovement()
        {
            if (wasCombat)
            {
                wasCombat = false;

                laneFollower.RecoverProgress(transform.position);

                navigationAgent.SetDestination(
                    laneFollower.CurrentTargetPosition);

                lastMoveTarget =
                    laneFollower.CurrentTargetPosition;

                return;
            }
            // 먼저 Waypoint 진행 여부 확인
            if (laneFollower.TryAdvance(
                transform.position,
                arriveDistance))
            {
                navigationAgent.SetDestination(
                    laneFollower.CurrentTargetPosition);

                return;
            }

            // 아직 Waypoint에 도착하지 않았는데
            // Path만 끝난 경우
            if (!navigationAgent.HasPath)
            {
                float distance = Vector2.Distance(
                    transform.position,
                    laneFollower.CurrentTargetPosition);

                if (distance > arriveDistance)
                {
                    navigationAgent.SetDestination(
                        laneFollower.CurrentTargetPosition);
                }
            }
        }

        private bool TryAcquireTarget(out UnitController target)
        {
            int count = unit.Query.Query(
                     transform.position,
                     unit.Stats.AggroRange,
                     unit.Team,
                     queryBuffer);


            float bestDist = float.MaxValue;
            target = null;

            for (int i = 0; i < count; i++)
            {
                var c = queryBuffer[i];

                if (c == null || !c.IsAlive)
                    continue;

                float d = Vector2.Distance(transform.position, c.transform.position);

                if (d < bestDist)
                {
                    bestDist = d;
                    target = c;
                }
            }

            return target != null;
        }
    }
}
using Game.Units.Data;

namespace Game.Units
{
    /// <summary>
    /// 유닛의 런타임 스탯입니다.
    /// </summary>
    public sealed class UnitStats
    {
        #region Properties

        public float MaxHP { get; private set; }

        public float AttackDamage { get; private set; }

        public float AggroRange { get; private set; }
        public float AttackRange { get; private set; }

        public float AttackSpeed { get; private set; }

        public float MoveSpeed { get; private set; }

        public float Height { get; private set; }
        #endregion

        #region Constructor

        public UnitStats(
                  float maxHp,
                  float attackDamage,
                  float aggroRange,
                  float attackRange,
                  float attackSpeed,
                  float moveSpeed,
                  float height)
        {
            MaxHP = maxHp;
            AttackDamage = attackDamage;
            AggroRange = aggroRange;
            AttackRange = attackRange;
            AttackSpeed = attackSpeed;
            MoveSpeed = moveSpeed;
            Height = height;
        }

        #endregion
    }
}
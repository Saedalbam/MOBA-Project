using Game.Units.Data;

namespace Game.Units.Stats
{
    /// <summary>
    /// 타워 생성 시 스탯을 계산합니다.
    /// </summary>
    public static class TowerStatCalculator
    {
        public static UnitStats Create(
            UnitData data,
            float currentGameSeconds)
        {
            int elapsedMinutes = (int)(currentGameSeconds / 60f);

            float maxHp =
                data.MaxHP + (elapsedMinutes * 200f);

            float attackDamage =
                data.AttackDamage + (elapsedMinutes * 10f);

            float attackSpeed =
                data.AttackSpeed;

            return new UnitStats(
                maxHp,
                attackDamage,
                data.AggroRange,
                data.AttackRange,
                attackSpeed,
                data.MoveSpeed,
                data.Height);
        }
    }
}
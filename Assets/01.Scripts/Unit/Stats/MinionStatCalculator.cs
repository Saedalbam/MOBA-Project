using Game.Units.Data;

namespace Game.Units.Stats
{
    /// <summary>
    /// 미니언 생성 시 스탯을 계산합니다.
    /// </summary>
    public static class MinionStatCalculator
    {
        /// <summary>
        /// 현재 게임 시간 기준 미니언 스탯을 생성합니다.
        /// </summary>
        public static UnitStats Create(
            UnitData data,
            float currentGameSeconds)
        {
            int elapsedMinutes = (int)(currentGameSeconds / 60f);


            float maxHp =data.MaxHP +(elapsedMinutes * 15f);


            float attackDamage =data.AttackDamage + (elapsedMinutes * 2f);


            float attackSpeed =data.AttackSpeed + (elapsedMinutes * 0.01f);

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
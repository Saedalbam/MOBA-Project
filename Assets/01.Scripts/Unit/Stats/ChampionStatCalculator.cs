using Game.Units.Data;

namespace Game.Units.Stats
{
    /// <summary>
    /// 챔피언 레벨에 따른 성장 스탯을 계산합니다.
    /// </summary>
    public static class ChampionStatCalculator
    {
        /// <summary>
        /// 현재 레벨 기준 챔피언 스탯을 생성합니다.
        /// </summary>
        public static UnitStats Create(
            UnitData data,
            int level)
        {
            int growthLevel =
                level - 1;

            float maxHp =data.MaxHP +(growthLevel * 100f);


            float attackDamage =data.AttackDamage + (growthLevel * 5f);


            float attackSpeed =data.AttackSpeed + (growthLevel * 0.02f);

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
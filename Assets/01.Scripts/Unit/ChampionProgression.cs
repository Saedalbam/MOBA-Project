using System;

namespace Game.Units
{
    /// <summary>
    /// 챔피언의 성장 상태를 관리합니다.
    /// 경험치와 레벨업만 담당합니다.
    /// </summary>
    public sealed class ChampionProgression
    {
        private const float RequiredExperience = 100f;

        public int Level { get; private set; } = 1;

        public float Experience { get; private set; }

       // 레벨 상승 시 호출되는 이벤트
        public event Action<int> OnLevelUp;

        public void AddExperience(float amount)
        {
            if (amount <= 0f)
                return;

            Experience += amount;

            while (Experience >= GetRequiredExperience())
            {
                Experience -= GetRequiredExperience();

                Level++;

                OnLevelUp?.Invoke(Level);
            }
        }
        private float GetRequiredExperience()
        {
            return Level * RequiredExperience;
        }
    }
}
using Game.Units.Health;
using System;

namespace Game.Units
{
    /// <summary>
    /// 유닛의 체력만 담당하는 객체입니다.
    /// </summary>
    public sealed class UnitHealth : IHealthProvider
    {
        public float CurrentHP { get; private set; }

        public float MaxHP { get; }

        public bool IsDead => CurrentHP <= 0f;

        public event Action OnDeath;

        /// <summary>
        /// HP가 변경될 때 호출됩니다.
        /// </summary>
        public event Action<float, float> OnHpChanged;

        public UnitHealth(UnitStats stats)
        {
            MaxHP = stats.MaxHP;
            CurrentHP = MaxHP;
        }

        public void TakeDamage(float damage)
        {
            if (IsDead)
                return;

            CurrentHP = Math.Max(CurrentHP - damage, 0f);

            OnHpChanged?.Invoke(CurrentHP, MaxHP);

            if (CurrentHP <= 0f)
            {
                CurrentHP = 0f;
                OnDeath?.Invoke();
            }
        }

        public void Heal(float value)
        {   
            if (IsDead)
                return;

            CurrentHP = Math.Min(CurrentHP + value, MaxHP);

            OnHpChanged?.Invoke(CurrentHP, MaxHP);
        }

        /// <summary>
        /// 최대 체력으로 부활시킵니다.
        /// </summary>
        public void Revive()
        {
            CurrentHP = MaxHP;

            OnHpChanged?.Invoke(
                CurrentHP,
                MaxHP);
        }
    }
}
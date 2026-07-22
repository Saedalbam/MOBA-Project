using System;

namespace Game.Units.Health
{
    /// <summary>
    /// HP 정보를 외부(UI 등)에 제공하는 인터페이스입니다.
    /// </summary>
    public interface IHealthProvider
    {
        float CurrentHP { get; }
        float MaxHP { get; }


        /// <summary>
        /// HP가 변경될 때 호출됩니다.
        /// </summary>
        event Action<float, float> OnHpChanged;
    }
}
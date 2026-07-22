using UnityEngine;

namespace Game.Waves
{
    /// <summary>
    /// 게임에서 사용하는 웨이브 데이터를 보관합니다.
    /// Wave 선택 규칙은 WaveSystem이 담당합니다.
    /// </summary>
    [CreateAssetMenu(
        fileName = "WaveDatabase",
        menuName = "Game/Waves/Wave Database")]
    public sealed class WaveDatabase : ScriptableObject
    {
        [Header("Wave Definitions")]

        [SerializeField]
        private WaveDefinition _normalWave;

        [SerializeField]
        private WaveDefinition _cannonWave;

        [SerializeField]
        private WaveDefinition _superWave;

        /// <summary>
        /// 일반 웨이브입니다.
        /// </summary>
        public WaveDefinition NormalWave => _normalWave;

        /// <summary>
        /// 공성 웨이브입니다.
        /// </summary>
        public WaveDefinition CannonWave => _cannonWave;

        /// <summary>
        /// 슈퍼 웨이브입니다.
        /// </summary>
        public WaveDefinition SuperWave => _superWave;
    }
}
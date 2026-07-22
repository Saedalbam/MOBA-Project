using System;
using UnityEngine;

namespace Game.Waves
{
    /// <summary>
    /// 하나의 웨이브를 정의합니다.
    /// </summary>
    [Serializable]
    public sealed class WaveDefinition
    {
        [SerializeField]
        private WaveEntry[] _entries = Array.Empty<WaveEntry>();

        /// <summary>
        /// 웨이브에 포함된 생성 정보입니다.
        /// </summary>
        public WaveEntry[] Entries => _entries;
    }
}
using System;
using Game.Units.Types;
using UnityEngine;

namespace Game.Waves
{
    /// <summary>
    /// 웨이브에서 생성할 미니언 정보를 나타냅니다.
    /// </summary>
    [Serializable]
    public struct WaveEntry
    {
        [SerializeField]
        private MinionType _minionType;

        [Min(1)]
        [SerializeField]
        private int _count;

        public MinionType MinionType => _minionType;

        public int Count => _count;
    }
}
using Game.Units.Types;
using Game.Units.Data;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Units
{
    [CreateAssetMenu(menuName = "Game/Units/Minion Database")]
    public sealed class MinionDatabase : ScriptableObject
    {
        [System.Serializable]
        public struct Entry
        {
            public MinionType Type;
            public GameObject Prefab;
            public MinionData Data;
        }

        [SerializeField]
        private Entry[] _entries;

        private Dictionary<MinionType, Entry> map;

        public Entry Get(MinionType type)
        {
            map ??= Build();
            return map[type];
        }

        private Dictionary<MinionType, Entry> Build()
        {
            var dict = new Dictionary<MinionType, Entry>();

            foreach (var e in _entries)
            {
                dict[e.Type] = e;
            }

            return dict;
        }
    }
}
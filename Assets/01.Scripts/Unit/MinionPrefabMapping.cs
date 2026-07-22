using Game.Units.Types;
using UnityEngine;

namespace Game.Spawning
{
    [System.Serializable]
    public sealed class MinionPrefabMapping
    {
        public MinionType Type;
        public GameObject Prefab;
    }
}
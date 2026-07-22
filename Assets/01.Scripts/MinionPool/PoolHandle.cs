using UnityEngine;
using UnityEngine.Pool;

namespace Game
{
    /// <summary>
    /// 이 오브젝트가 속한 Pool을 저장하는 인프라 컴포넌트입니다.
    /// </summary>
    public sealed class PoolHandle : MonoBehaviour
    {
        internal IObjectPool<GameObject> Pool { get; set; }
    }
}
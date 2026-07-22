using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Game
{
    /// <summary>
    /// 프리팹별 GameObject Pool을 관리합니다.
    /// </summary>
    public sealed class GameObjectPool : MonoBehaviour
    {

        [SerializeField]
        private Transform poolRoot;

        private readonly Dictionary<GameObject, IObjectPool<GameObject>> pools = new();

        public GameObject Get(GameObject prefab)
        {
            return GetPool(prefab).Get();
        }

        public void Release(GameObject instance)
        {
            if (!instance.TryGetComponent(out PoolHandle handle))
            {
                Destroy(instance);
                return;
            }

            handle.Pool?.Release(instance);
        }
        private IObjectPool<GameObject> GetPool(GameObject prefab)
        {
            if (pools.TryGetValue(prefab, out var pool))
                return pool;

            ObjectPool<GameObject> createdPool = null;

            createdPool = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    GameObject obj = Instantiate(prefab, poolRoot);

                    PoolHandle handle = obj.GetComponent<PoolHandle>();

                    if (handle == null)
                        handle = obj.AddComponent<PoolHandle>();

                    handle.Pool = createdPool;

                    return obj;
                },

                actionOnGet: obj =>
                {
                    obj.SetActive(true);
                },

                actionOnRelease: obj =>
                {
                    obj.SetActive(false);
                    obj.transform.SetParent(poolRoot);
                },

                actionOnDestroy: obj =>
                {
                    Destroy(obj);
                },

                collectionCheck: true,
                defaultCapacity: 16,
                maxSize: 256);

            pools.Add(prefab, createdPool);

            return createdPool;
        }
    }
}
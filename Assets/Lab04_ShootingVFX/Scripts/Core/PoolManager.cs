using System.Collections.Generic;
using UnityEngine;

namespace Lab04
{
    public class PoolManager : MonoBehaviour
    {
        public static PoolManager Instance { get; private set; }

        private readonly Dictionary<GameObject, Queue<GameObject>> _pools = new();
        private readonly Dictionary<GameObject, GameObject> _instanceToPrefab = new();

        private void Awake()
        {
            Instance = this;
        }

        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null) return null;

            if (!_pools.TryGetValue(prefab, out Queue<GameObject> queue))
            {
                queue = new Queue<GameObject>();
                _pools[prefab] = queue;
            }

            GameObject instance = null;
            while (queue.Count > 0 && instance == null)
            {
                instance = queue.Dequeue();
            }

            if (instance == null)
            {
                instance = Instantiate(prefab, position, rotation);
                _instanceToPrefab[instance] = prefab;
            }
            else
            {
                instance.transform.SetPositionAndRotation(position, rotation);
                instance.SetActive(true);
            }

            return instance;
        }

        public void Despawn(GameObject instance)
        {
            if (instance == null) return;

            instance.SetActive(false);

            if (_instanceToPrefab.TryGetValue(instance, out GameObject prefab))
            {
                if (!_pools.TryGetValue(prefab, out Queue<GameObject> queue))
                {
                    queue = new Queue<GameObject>();
                    _pools[prefab] = queue;
                }

                queue.Enqueue(instance);
            }
            else
            {
                Destroy(instance);
            }
        }
    }
}
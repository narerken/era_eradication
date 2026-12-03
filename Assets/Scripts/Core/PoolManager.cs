using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Eradication.Core
{
    /// <summary>
    /// Generic reusable-object pool. Added for Assignment 14-15's performance
    /// requirement: avoids repeated Instantiate/Destroy GC churn for frequently
    /// spawned objects (enemy projectiles today; usable for any prefab).
    /// See README "Performance" and the before/after Profiler GC Alloc captures.
    /// </summary>
    public class PoolManager : MonoBehaviour
    {
        public static PoolManager Instance { get; private set; }

        private readonly Dictionary<Component, Queue<Component>> _pools = new();
        private readonly Dictionary<Component, Component> _prefabOf = new();
        private readonly HashSet<Component> _pooled = new();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public T Get<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
        {
            if (_pools.TryGetValue(prefab, out var queue))
            {
                while (queue.Count > 0)
                {
                    var next = queue.Dequeue();
                    if (next == null) continue; // destroyed across a scene load
                    _pooled.Remove(next);
                    next.transform.SetPositionAndRotation(position, rotation);
                    next.gameObject.SetActive(true);
                    return (T)next;
                }
            }

            var created = Instantiate(prefab, position, rotation, transform);
            _prefabOf[created] = prefab;
            return created;
        }

        /// <summary>Deactivates and returns the instance to its pool, either now or after a delay.</summary>
        public void Release(Component instance, float delay = 0f)
        {
            if (instance == null) return;
            if (delay > 0f) { StartCoroutine(ReleaseAfter(instance, delay)); return; }
            if (_pooled.Contains(instance)) return; // already released (hit + lifetime race)

            instance.gameObject.SetActive(false);
            if (!_prefabOf.TryGetValue(instance, out var prefab)) return; // not a pooled instance

            if (!_pools.TryGetValue(prefab, out var queue))
            {
                queue = new Queue<Component>();
                _pools[prefab] = queue;
            }
            queue.Enqueue(instance);
            _pooled.Add(instance);
        }

        private IEnumerator ReleaseAfter(Component instance, float delay)
        {
            yield return new WaitForSeconds(delay);
            Release(instance);
        }
    }
}

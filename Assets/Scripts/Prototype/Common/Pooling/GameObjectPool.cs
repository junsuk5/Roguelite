using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Roguelite.Prototype.Common
{
    public interface IPoolable
    {
        void OnSpawned();
        void OnDespawned();
    }

    public static class PoolRegistry
    {
        private static readonly List<Action> ClearHandlers = new List<Action>();

        public static void RegisterClearHandler(Action clearAction)
        {
            if (clearAction != null && !ClearHandlers.Contains(clearAction))
            {
                ClearHandlers.Add(clearAction);
            }
        }

        public static void ClearAll()
        {
            for (int i = 0; i < ClearHandlers.Count; i++)
            {
                ClearHandlers[i]?.Invoke();
            }
        }
    }

    public sealed class ComponentPool<T> where T : Component
    {
        private readonly ObjectPool<T> _pool;

        public int CountActive => _pool.CountActive;
        public int CountInactive => _pool.CountInactive;

        public ComponentPool(Func<T> createFunc, int defaultCapacity = 16, int maxSize = 256)
        {
            _pool = new ObjectPool<T>(
                createFunc: createFunc,
                actionOnGet: item =>
                {
                    if (item != null)
                    {
                        item.gameObject.SetActive(true);
                        if (item is IPoolable poolable)
                        {
                            poolable.OnSpawned();
                        }
                    }
                },
                actionOnRelease: item =>
                {
                    if (item != null)
                    {
                        if (item is IPoolable poolable)
                        {
                            poolable.OnDespawned();
                        }

                        item.gameObject.SetActive(false);
                    }
                },
                actionOnDestroy: item =>
                {
                    if (item != null)
                    {
                        UnityEngine.Object.Destroy(item.gameObject);
                    }
                },
                collectionCheck: false,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize);

            PoolRegistry.RegisterClearHandler(Clear);
        }

        public T Get()
        {
            return _pool.Get();
        }

        public void Release(T item)
        {
            if (item == null || !item.gameObject.activeSelf)
            {
                return;
            }

            _pool.Release(item);
        }

        public void Clear()
        {
            _pool.Clear();
        }
    }
}

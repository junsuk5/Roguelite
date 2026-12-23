# Core Architecture Reference Templates

Replace `<RootNamespace>` with the project's root namespace (for example, `Roguelite.Prototype`).

## 1. `GameEventBus` (`Common/EventSystem/EventSystem.cs`)

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

namespace <RootNamespace>.Common
{
    public interface IGameEvent
    {
    }

    public static class GameEventBus
    {
        private static readonly Dictionary<Type, List<Delegate>> Subscribers = new Dictionary<Type, List<Delegate>>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnSubsystemRegistration()
        {
            ClearAll();
        }

        public static void Subscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            if (handler == null)
            {
                return;
            }

            Type key = typeof(T);
            if (!Subscribers.TryGetValue(key, out List<Delegate> list))
            {
                list = new List<Delegate>();
                Subscribers[key] = list;
            }

            if (!list.Contains(handler))
            {
                list.Add(handler);
            }
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            if (handler == null)
            {
                return;
            }

            if (Subscribers.TryGetValue(typeof(T), out List<Delegate> list))
            {
                list.Remove(handler);
            }
        }

        public static void Publish<T>(T evt) where T : struct, IGameEvent
        {
            if (!Subscribers.TryGetValue(typeof(T), out List<Delegate> list) || list.Count == 0)
            {
                return;
            }

            // Snapshot allows handlers to Unsubscribe or ClearAll safely mid-dispatch.
            Delegate[] snapshot = list.ToArray();
            for (int i = 0; i < snapshot.Length; i++)
            {
                if (snapshot[i] is Action<T> typed)
                {
                    typed.Invoke(evt);
                }
            }
        }

        public static void ClearAll()
        {
            Subscribers.Clear();
        }
    }
}
```

## 2. Domain Event Definition (`Model/GameplayEvents.cs`)

```csharp
using <RootNamespace>.Common;

namespace <RootNamespace>.Model
{
    public readonly struct SampleOccurredEvent : IGameEvent
    {
        public readonly int Value;

        public SampleOccurredEvent(int value)
        {
            Value = value;
        }
    }
}
```

## 3. `ComponentPool<T>` (`Common/Pooling/GameObjectPool.cs`)

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace <RootNamespace>.Common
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

        public T Get() => _pool.Get();

        public void Release(T item)
        {
            if (item == null || !item.gameObject.activeSelf)
            {
                return;
            }

            _pool.Release(item);
        }

        public void Clear() => _pool.Clear();
    }
}
```

## 4. Controller Subscription Lifecycle

```csharp
private void OnEnable()
{
    GameEventBus.Subscribe<SampleOccurredEvent>(HandleSampleOccurred);
}

private void OnDisable()
{
    GameEventBus.Unsubscribe<SampleOccurredEvent>(HandleSampleOccurred);
}
```

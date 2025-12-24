using GameFramework.Utils;
using System;
using System.Collections.Generic;

namespace GameFramework.Pool
{
    public class PoolManager : Singleton<PoolManager>
    {
        private readonly Dictionary<Type, object> _pools = new Dictionary<Type, object>();

        public ObjectPool<T> CreatePool<T>(Func<T> createFunc, Action<T> onGet = null, 
            Action<T> onRelease = null, Action<T> onDestroy = null, 
            int initialSize = 0, int maxSize = 10000) where T : class
        {
            Type type = typeof(T);
            if (_pools.ContainsKey(type))
            {
                throw new Exception($"Pool for type {type} already exists.");
            }

            var pool = new ObjectPool<T>(createFunc, onGet, onRelease, onDestroy, initialSize, maxSize);
            _pools.Add(type, pool);
            return pool;
        }

        public ObjectPool<T> GetPool<T>() where T : class
        {
            Type type = typeof(T);
            if (_pools.TryGetValue(type, out object pool))
            {
                return (ObjectPool<T>)pool;
            }
            return null;
        }

        public void ClearPool<T>() where T : class
        {
            if (_pools.TryGetValue(typeof(T), out object pool))
            {
                ((ObjectPool<T>)pool).Clear();
            }
        }

        public void ClearAllPools()
        {
            foreach (var pool in _pools.Values)
            {
                var methodInfo = pool.GetType().GetMethod("Clear");
                methodInfo?.Invoke(pool, null);
            }
        }
    }
} 
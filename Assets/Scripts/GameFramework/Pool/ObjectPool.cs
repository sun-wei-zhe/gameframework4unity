using System;
using System.Collections.Generic;

namespace GameFramework.Pool
{
    public class ObjectPool<T> where T : class
    {
        private readonly Stack<T> _pool;
        private readonly Func<T> _createFunc;
        private readonly Action<T> _onGet;
        private readonly Action<T> _onRelease;
        private readonly Action<T> _onDestroy;
        private readonly int _maxSize;

        public ObjectPool(Func<T> createFunc, Action<T> onGet = null, Action<T> onRelease = null, 
            Action<T> onDestroy = null, int initialSize = 0, int maxSize = 10000)
        {
            _pool = new Stack<T>(initialSize);
            _createFunc = createFunc ?? throw new ArgumentNullException(nameof(createFunc));
            _onGet = onGet;
            _onRelease = onRelease;
            _onDestroy = onDestroy;
            _maxSize = maxSize;

            // 预填充对象池
            for (int i = 0; i < initialSize; i++)
            {
                _pool.Push(createFunc());
            }
        }

        public T Get()
        {
            T item = _pool.Count > 0 ? _pool.Pop() : _createFunc();
            _onGet?.Invoke(item);
            return item;
        }

        public void Release(T item)
        {
            if (item == null) return;

            _onRelease?.Invoke(item);

            if (_pool.Count < _maxSize)
            {
                _pool.Push(item);
            }
            else
            {
                _onDestroy?.Invoke(item);
            }
        }

        public void Clear()
        {
            if (_onDestroy != null)
            {
                foreach (var item in _pool)
                {
                    _onDestroy(item);
                }
            }
            _pool.Clear();
        }
    }
} 
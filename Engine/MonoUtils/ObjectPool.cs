using System.Collections.Generic;

namespace MonoEngine.MonoUtils
{
    /// <summary>
    /// A generic object pool that recycles instances via Stack&lt;T&gt;, with optional max capacity and preload support.
    /// </summary>
    /// <typeparam name="T">The type of object being pooled.</typeparam>
    public abstract class ObjectPool<T>
    {
        private readonly Stack<T> pool = new Stack<T>();
        private readonly int maxCapacity;

        /// <summary>
        /// Initializes the pool with an optional maximum capacity.
        /// </summary>
        /// <param name="maxCapacity">Maximum number of inactive objects retained; excess releases are destroyed. Defaults to unlimited.</param>
        protected ObjectPool(int maxCapacity = int.MaxValue)
        {
            this.maxCapacity = maxCapacity;
        }

        /// <summary>
        /// Creates a new object instance when the pool is empty.
        /// </summary>
        protected abstract T OnCreate();

        /// <summary>
        /// Called when an object is retrieved from the pool via Get.
        /// </summary>
        protected abstract void OnGet(T obj);

        /// <summary>
        /// Called when an object is returned to the pool via Release.
        /// </summary>
        protected abstract void OnRelease(T obj);

        /// <summary>
        /// Called when an object is permanently discarded (capacity reached or pool cleared).
        /// </summary>
        protected abstract void OnDestroy(T obj);

        /// <summary>
        /// Retrieves an object from the pool, creating a new one if empty, and invokes OnGet.
        /// </summary>
        public T Get()
        {
            T item;

            if (pool.Count > 0)
            {
                item = pool.Pop();
            }
            else
            {
                item = OnCreate();
            }

            OnGet(item);
            return item;
        }

        /// <summary>
        /// Returns an object to the pool, or destroys it if the pool is at max capacity.
        /// </summary>
        /// <param name="item">The object to release. Null values are ignored.</param>
        public void Release(T item)
        {
            if (item == null)
            {
                return;
            }

            if (pool.Count < maxCapacity)
            {
                OnRelease(item);
                pool.Push(item);
            }
            else
            {
                OnDestroy(item);
            }
        }

        /// <summary>
        /// Pre-instantiates a number of objects and pushes them into the pool.
        /// </summary>
        /// <param name="count">The number of objects to create and store.</param>
        public void Preload(int count)
        {
            for (int i = 0; i < count; i++)
            {
                T item = OnCreate();
                OnRelease(item);
                pool.Push(item);
            }
        }

        /// <summary>
        /// Destroys all inactive objects currently held in the pool.
        /// </summary>
        public void Clear()
        {
            foreach (T item in pool)
            {
                OnDestroy(item);
            }

            pool.Clear();
        }

        /// <summary>
        /// Gets the number of inactive objects currently available in the pool.
        /// </summary>
        public int CountInactive => pool.Count;
    }
}
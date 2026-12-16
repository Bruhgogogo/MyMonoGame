namespace MonoEngine.Class
{
    public class MonoObject
    {
        public bool Destroyed = false;

        public void Destroy()
        {
            if (Destroyed)
            {
                return;
            }

            Destroyed = true;
            OnDestroy();
        }

        /// <summary>
        /// Called by the engine when the object is destroyed. Override to release resources or references.
        /// </summary>
        protected virtual void OnDestroy()
        {
        }

        /// <summary>
        /// Implicitly converts the object to a bool, returning false if the object is null or has been destroyed.
        /// </summary>
        public static implicit operator bool(MonoObject obj)
        {
            return obj != null && !obj.Destroyed;
        }

        /// <summary>
        /// Schedules the object for destruction after the specified delay in seconds.
        /// </summary>
        public static void DestroyObject(MonoObject obj, float lifeTime)
        {
            GCObject gcObject = new GCObject(obj, lifeTime);
            MonoEngine.PendingGCList.Add(gcObject);
        }
    }
}
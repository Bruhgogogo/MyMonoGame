using System;

namespace MonoEngine.Class
{
    public sealed class GCObject
    {
        private readonly MonoObject objectToGC;

        private readonly DateTime timeStamp;

        private readonly float lifeTime;       

        public GCObject(MonoObject monoObject, float life)
        {
            objectToGC = monoObject;
            timeStamp = DateTime.Now;
            lifeTime = life;
        }

        public bool ShouldDestroy()
        {
            return (DateTime.Now - timeStamp).TotalSeconds >= lifeTime;
        }

        public bool IsObjectDestroyed()
        {
            return objectToGC.Destroyed;
        }

        public void Destroy()
        {
            objectToGC.Destroy();
        }
    }
}

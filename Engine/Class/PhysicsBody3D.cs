using Microsoft.Xna.Framework;

namespace MonoEngine.Class
{
    public class PhysicsBody3D : Component
    {
        public Vector2 Velocity = Vector2.Zero;

        public Transform transform;
        public ColliderBox colliderBox;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
            colliderBox = GetOrAddComponent<ColliderBox>();
            colliderBox.IsStatic = false;
        }
    }
}

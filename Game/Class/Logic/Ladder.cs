using Microsoft.Xna.Framework;
using MonoEngine.Class;


namespace MyMonoGame.Class
{
    public class Ladder : Component
    {
        public Transform transform;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
        }

        public Vector2 GetLadderDirection()
        {
            return transform.Up;
        }
    }
}
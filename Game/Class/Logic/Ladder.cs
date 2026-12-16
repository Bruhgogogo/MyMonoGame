using Microsoft.Xna.Framework;

using MonoEngine.Class;

namespace MyMonoGame.Class
{
    public class Ladder : Component
    {
        public bool CanClimb = true;

        public Transform transform;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
        }
        
        public Vector2 GetLadderDirection()
        {
            return transform.Up;
        }

        public bool CanClimbLadder()
        {
            return CanClimb;
        }
    }
}
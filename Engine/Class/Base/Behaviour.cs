using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace MonoEngine.Class
{
    /// <summary>
    /// Base class for gameplay components, providing engine-driven lifecycle and collision callbacks.
    /// </summary>
    public class Behaviour : Component
    {
        /// <summary>
        /// Whether Start has already been invoked for this Behaviour.
        /// </summary>
        public bool Started = false;

        public Behaviour()
        {
            MonoEngine.BehaviourList.Add(this);
        }

        /// <summary>
        /// Called once by the engine before the first Update.
        /// </summary>
        public virtual void Start() { }

        /// <summary>
        /// Called every frame by the engine.
        /// </summary>
        /// <param name="gameTime">Current frame timing information.</param>
        public virtual void Update(GameTime gameTime) { }

        /// <summary>
        /// Called by the engine on a fixed timestep, independent of frame rate.
        /// </summary>
        /// <param name="gameTime">Current fixed-step timing information.</param>
        public virtual void FixedUpdate(GameTime gameTime) { }

        /// <summary>
        /// Called by the engine when thisBehaviour's collider overlaps another object.
        /// </summary>
        /// <param name="collisionResult">Detailed contact information for the collision.</param>
        /// <param name="collisionGameObject">The GameObject that was hit.</param>
        /// <param name="collisionPhysicsBody3D">The physics body of the other object.</param>
        public virtual void OnCollision(CollisionResult2D collisionResult, GameObject collisionGameObject, PhysicsBody collisionPhysicsBody3D) { }
    }
}
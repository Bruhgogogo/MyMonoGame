using Microsoft.Xna.Framework;

namespace MonoEngine.Class
{
    /// <summary>
    /// Controls when the audio listener recalculates its velocity.
    /// </summary>
    public enum AudioVelocityUpdateMode
    {
        FixedUpdate,
        Update,
        Manual
    }

    /// <summary>
    /// A singleton-style audio listener that tracks positional velocity for spatial audio calculations.
    /// </summary>
    public sealed class AudioListener : Behaviour
    {
        /// <summary>
        /// The transform representing the listener position in world space.
        /// </summary>
        public Transform transform;

        /// <summary>
        /// The globally active listener instance, assigned automatically on Awake.
        /// </summary>
        public static AudioListener Main;

        /// <summary>
        /// Determines whether velocity is sampled during Update or FixedUpdate.
        /// </summary>
        public AudioVelocityUpdateMode Mode = AudioVelocityUpdateMode.Update;

        /// <summary>
        /// The current listener velocity in units per second.
        /// </summary>
        public Vector2 Velocity = Vector2.Zero;

        private Vector2 lastPosition = Vector2.Zero;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
            lastPosition = transform.Position;

            if (!Main)
            {
                Main = this;
            }
        }

        protected override void OnDestroy()
        {
            if (Main == this)
            {
                Main = null;
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (Mode == AudioVelocityUpdateMode.Update)
            {
                UpdateVelocity(gameTime);
            }
        }

        public override void FixedUpdate(GameTime gameTime)
        {
            if (Mode == AudioVelocityUpdateMode.FixedUpdate)
            {
                UpdateVelocity(gameTime);
            }
        }

        private void UpdateVelocity(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (deltaTime > 0f)
            {
                Velocity = (transform.Position - lastPosition) / deltaTime;
            }

            lastPosition = transform.Position;
        }
    }
}
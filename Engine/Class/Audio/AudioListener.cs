using Microsoft.Xna.Framework;

namespace MonoEngine.Class
{
    public enum AudioVelocityUpdateMode
    {
        FixedUpdate,
        Update,
        Manuel
    }

    public sealed class AudioListener : Behaviour
    {
        public Transform transform;

        public static AudioListener Main;

        public AudioVelocityUpdateMode Mode = AudioVelocityUpdateMode.Update;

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
using Microsoft.Xna.Framework.Graphics;

namespace MonoEngine.Class
{
    public abstract class Renderer : Component
    {
        public Transform transform;

        protected SpriteBatch spriteBatch;

        public Renderer()
        {
            spriteBatch = MonoEngine.SpriteBatch;
            MonoEngine.RendererList.Add(this);
        }

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
        }

        public abstract void Draw();
        public abstract bool IsVisible();
    }
}
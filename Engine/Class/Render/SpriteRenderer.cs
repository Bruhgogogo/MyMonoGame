using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace MonoEngine.Class
{
    public sealed class SpriteRenderer : Renderer
    {
        public Texture2D Texture;
        public Vector2 Origin = new Vector2(0.5f, 0.5f);
        public Color TextureColor = Color.White;
        public int SortingLayer = 0;
        public bool FlipX = false, FlipY = false, Visible = true;
        
        public override bool IsVisible()
        {
            return Visible && Texture != null && spriteBatch != null && TextureColor.A != 0;
        }

        public override void Draw()
        {
            Vector2 pixelSize = new Vector2(transform.Scale.X / Texture.Width, transform.Scale.Y / Texture.Height);
            Vector2 pixelOrigin = new Vector2(Origin.X * Texture.Width, Origin.Y * Texture.Height);
            Vector2 flippedPosition = new Vector2(transform.Position.X, -transform.Position.Y);

            spriteBatch.Draw(
                Texture,
                flippedPosition,
                null,
                TextureColor,
                -transform.Rotation,
                pixelOrigin,
                pixelSize,
                GetSpriteEffect(),
                SortingLayer
            );
        }

        private SpriteEffects GetSpriteEffect()
        {
            SpriteEffects flag = SpriteEffects.None;
            if (FlipX) flag |= SpriteEffects.FlipHorizontally;
            if (FlipY) flag |= SpriteEffects.FlipVertically;
            return flag;
        }
    }
}

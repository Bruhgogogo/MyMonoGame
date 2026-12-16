using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace MonoEngine.Class
{
    /// <summary>
    /// A renderer that draws a texture using the transform's position, rotation, and scale, with optional flipping.
    /// </summary>
    public sealed class SpriteRenderer : Renderer
    {
        /// <summary>
        /// The texture to draw.
        /// </summary>
        public Texture2D Texture;

        /// <summary>
        /// Normalized origin within the texture, where (0.5, 0.5) is centered.
        /// </summary>
        public Vector2 Origin = new Vector2(0.5f, 0.5f);

        /// <summary>
        /// Color tint applied to the texture. Alpha of 0 hides the renderer.
        /// </summary>
        public Color TextureColor = Color.White;

        /// <summary>
        /// The sorting layer used when drawing with the sprite batch.
        /// </summary>
        public int SortingLayer = 0;

        /// <summary>
        /// Whether the sprite is drawn horizontally flipped.
        /// </summary>
        public bool FlipX = false;

        /// <summary>
        /// Whether the sprite is drawn vertically flipped.
        /// </summary>
        public bool FlipY = false;

        /// <summary>
        /// Whether this renderer is visible.
        /// </summary>
        public bool Visible = true;

        /// <summary>
        /// Returns whether this renderer should draw.
        /// </summary>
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

            if (FlipX)
            {
                flag |= SpriteEffects.FlipHorizontally;
            }

            if (FlipY)
            {
                flag |= SpriteEffects.FlipVertically;
            }

            return flag;
        }
    }
}
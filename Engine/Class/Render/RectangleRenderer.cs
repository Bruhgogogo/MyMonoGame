using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace MonoEngine.Class
{
    /// <summary>
    /// A renderer that draws a textured rectangle using the transform's position, rotation, and scale.
    /// </summary>
    public sealed class RectangleRenderer : Renderer
    {
        /// <summary>
        /// The texture to draw. Defaults to the engine's white pixel and should not be change.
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
        /// Whether this renderer is visible.
        /// </summary>
        public bool Visible = true;

        public override void Awake()
        {
            Texture = MonoEngine.WhitePixel;
            base.Awake();
        }

        /// <summary>
        /// Returns whether this renderer should draw.
        /// </summary>
        public override bool IsVisible()
        {
            return Visible && spriteBatch != null && TextureColor.A != 0;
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
                SpriteEffects.None,
                SortingLayer
            );
        }
    }
}
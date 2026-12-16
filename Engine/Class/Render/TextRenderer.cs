using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace MonoEngine.Class
{
    /// <summary>
    /// A renderer that draws text with a SpriteFont using the transform's position, rotation, and scale.
    /// </summary>
    public sealed class TextRenderer : Renderer
    {
        /// <summary>
        /// The font used to draw the text.
        /// </summary>
        public SpriteFont Font;

        /// <summary>
        /// Normalized origin within the text bounds, where (0.5, 0.5) is centered.
        /// </summary>
        public Vector2 Origin = new Vector2(0.5f, 0.5f);

        /// <summary>
        /// Color tint applied to the text. Alpha of 0 hides the renderer.
        /// </summary>
        public Color TextColor = Color.White;

        /// <summary>
        /// The string to draw.
        /// </summary>
        public string Text = "";

        /// <summary>
        /// The sorting layer used when drawing with the sprite batch.
        /// </summary>
        public int SortingLayer = 0;

        /// <summary>
        /// Whether the text is drawn horizontally flipped.
        /// </summary>
        public bool FlipX = false;

        /// <summary>
        /// Whether the text is drawn vertically flipped.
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
            return Visible && Font != null && spriteBatch != null && !string.IsNullOrEmpty(Text) && TextColor.A != 0;
        }

        public override void Draw()
        {
            float biggestScale = MathF.Max(transform.Scale.X, transform.Scale.Y);
            Vector2 pixelOrigin = new Vector2(Origin.X * biggestScale, Origin.Y * biggestScale);
            Vector2 flippedPosition = new Vector2(transform.Position.X, -transform.Position.Y);

            spriteBatch.DrawString(
                Font,
                Text,
                flippedPosition,
                TextColor,
                -transform.Rotation,
                pixelOrigin,
                biggestScale,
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
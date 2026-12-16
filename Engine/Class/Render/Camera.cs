using Microsoft.Xna.Framework;

namespace MonoEngine.Class
{
    /// <summary>
    /// A camera component that builds a view matrix from its transform, with screen/world coordinate conversion.
    /// </summary>
    public sealed class Camera : Component
    {
        /// <summary>
        /// The globally active camera instance, assigned automatically on Awake.
        /// </summary>
        public static Camera Main;

        /// <summary>
        /// The transform used to derive the view matrix.
        /// </summary>
        public Transform transform;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();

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

        /// <summary>
        /// Builds the view matrix from the transform, applying meter-to-pixel scale and centering on the viewport.
        /// </summary>
        public Matrix GetViewMatrix()
        {
            return
                Matrix.CreateTranslation(-transform.Position.X, transform.Position.Y, 0.0f)
                * Matrix.CreateRotationZ(transform.Rotation)
                * Matrix.CreateScale(transform.Scale.X * MonoEngine.METER_TO_PIXEL, transform.Scale.Y * MonoEngine.METER_TO_PIXEL, 1.0f)
                * Matrix.CreateTranslation(new Vector3(MonoEngine.ViewportSize * 0.5f, 0.0f));
        }

        /// <summary>
        /// Converts a screen-space position to world space by inverting the view matrix.
        /// </summary>
        public Vector2 ScreenToWorld(Vector2 screenPos)
        {
            Matrix viewMatrix = GetViewMatrix();
            Matrix inverseView = Matrix.Invert(viewMatrix);

            Vector3 screenPos3 = new Vector3(screenPos, 0f);
            Vector3 worldPos = Vector3.Transform(screenPos3, inverseView);

            return new Vector2(worldPos.X, -worldPos.Y); // We're Y-Up, yeah that's why we need native it
        }

        /// <summary>
        /// Converts a world-space position to screen space using the view matrix.
        /// </summary>
        public Vector2 WorldToScreen(Vector2 worldPos)
        {
            Vector3 worldPos3 = new Vector3(worldPos.X, -worldPos.Y, 0f);

            Matrix viewMatrix = GetViewMatrix();
            Vector3 screenPos = Vector3.Transform(worldPos3, viewMatrix);

            return new Vector2(screenPos.X, screenPos.Y);
        }
    }
}
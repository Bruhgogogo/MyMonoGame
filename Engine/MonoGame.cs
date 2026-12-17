using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

using MonoEngine.Class;
using MonoEngine.MonoUtils;

using MyMonoGame.Class;

using System;
using System.Collections.Generic;

namespace MonoEngine
{
    public sealed class MonoTime
    {
        private float time = 0.0f;
        private float unscaledTime = 0.0f;

        public float TimeScale = 1.0f;

        /// <summary>
        /// The scaled engine time elapsed since startup, advanced by TimeScale.
        /// </summary>
        public float CurrentTime => time;

        /// <summary>
        /// The unscaled engine time elapsed since startup, unaffected by TimeScale.
        /// </summary>
        public float CurrentUnscaledTime => unscaledTime;

        public void AddTime(float deltaTime)
        {
            time += deltaTime * TimeScale;
            unscaledTime += deltaTime;
        }
    }

    public sealed class MonoEngine : Game
    {
        static public SpriteBatch SpriteBatch { get; private set; }
        static public Texture2D WhitePixel { get; private set; }

        /// <summary>
        /// Gets or sets the viewport size in pixels. Setting it resizes the back buffer.
        /// </summary>
        static public Vector2 ViewportSize
        {
            get
            {
                return new Vector2(graphics.GraphicsDevice.Viewport.Width, graphics.GraphicsDevice.Viewport.Height);
            }
            set
            {
                graphics.PreferredBackBufferWidth = (int)value.X;
                graphics.PreferredBackBufferHeight = (int)value.Y;
                graphics.ApplyChanges();
            }
        }

        /// <summary>
        /// Gets or sets whether the game window can be resized by the user.
        /// </summary>
        static public bool WindowResizable
        {
            get
            {
                return mainGameInstance.Window.AllowUserResizing;
            }
            set
            {
                mainGameInstance.Window.AllowUserResizing = value;
            }
        }

        /// <summary>
        /// Gets or sets whether the game runs in full-screen mode.
        /// </summary>
        static public bool IsFullScreen
        {
            get
            {
                return graphics.IsFullScreen;
            }
            set
            {
                graphics.IsFullScreen = value;
                graphics.ApplyChanges();
            }
        }

        /// <summary>
        /// Gets or sets the target update interval in milliseconds.
        /// </summary>
        static public int TargetElaspedTime
        {
            get
            {
                return mainGameInstance.TargetElapsedTime.Milliseconds;
            }
            set
            {
                mainGameInstance.TargetElapsedTime = TimeSpan.FromMilliseconds(value);
            }
        }

        static public List<Renderer> RendererList { get; private set; }
        static public List<Behaviour> BehaviourList { get; private set; }
        static public List<GCObject> PendingGCList { get; private set; }

        /// <summary>
        /// The content manager used for loading game resources.
        /// </summary>
        static public ContentManager ResourceManager { get; private set; }

        /// <summary>
        /// The engine time manager tracking scaled and unscaled time.
        /// </summary>
        static public MonoTime TimeManager { get; private set; }

        /// <summary>
        /// Shared MonoRandom instance.
        /// </summary>
        static public MonoRandom SharedMonoRandom { get; private set; }

        static private MonoEngine mainGameInstance;
        static private PhysicalEngine physicalEngine;
        static private GraphicsDeviceManager graphics;

        /// <summary>
        /// Conversion factor from meters to pixels.
        /// </summary>
        public const float METER_TO_PIXEL = 128.0f;

        /// <summary>
        /// Conversion factor from pixels to meters.
        /// </summary>
        public const float PIXEL_TO_METER = 1.0f / METER_TO_PIXEL;

        private const int DEFAULT_RENDERER_LIST_SIZE = 1024;
        private const int DEFAULT_BEHAVIOUR_LIST_SIZE = 1024;
        private const int DEFAULT_GC_LIST_SIZE = 512;

        private const int DEFAULT_WINDOW_WIDTH = 1280;
        private const int DEFAULT_WINDOW_HEIGHT = 720;
        private const string DEFAULT_WINDOW_TITLE = "My Test";

        public MonoEngine()
        {
            graphics = new GraphicsDeviceManager(this);

            physicalEngine = new PhysicalEngine();

            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            ResourceManager = Content;
            mainGameInstance = this;

            graphics.PreferredBackBufferHeight = DEFAULT_WINDOW_HEIGHT;
            graphics.PreferredBackBufferWidth = DEFAULT_WINDOW_WIDTH;
            graphics.SynchronizeWithVerticalRetrace = false;

            IsFixedTimeStep = true;
            TargetElapsedTime = TimeSpan.FromMilliseconds(1000 / 60);

            Window.AllowUserResizing = true;
            Window.Title = DEFAULT_WINDOW_TITLE;
        }

        protected override void LoadContent()
        {
            SpriteBatch = new SpriteBatch(GraphicsDevice);
            WhitePixel = new Texture2D(GraphicsDevice, 1, 1);
            WhitePixel.SetData(new[] { Color.White });

            RendererList = new List<Renderer>(DEFAULT_RENDERER_LIST_SIZE);
            BehaviourList = new List<Behaviour>(DEFAULT_BEHAVIOUR_LIST_SIZE);
            PendingGCList = new List<GCObject>(DEFAULT_GC_LIST_SIZE);

            TimeManager = new MonoTime();
            SharedMonoRandom = new MonoRandom();

            LoadScene();
        }

        protected override void Update(GameTime gameTime)
        {
            FixedUpdateWorld(gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            ClearScreen(Color.CornflowerBlue);

            UpdateGCObject();
            UpdateWorld(gameTime);

            BeginRenderPass();
            RenderWorld();
            EndRenderPass();

            base.Draw(gameTime);
        }

        private void BeginRenderPass()
        {
            Matrix viewMatrix = (Camera.Main && Camera.Main.Enabled) ? Camera.Main.GetViewMatrix() : Matrix.Identity;
            SpriteBatch.Begin(SpriteSortMode.Deferred, null, null, null, null, null, viewMatrix);
        }

        private void EndRenderPass()
        {
            SpriteBatch.End();
        }

        private void ClearScreen(Color clearColor)
        {
            GraphicsDevice.Clear(clearColor);
        }

        private void UpdateGCObject()
        {
            for (int i = PendingGCList.Count - 1; i >= 0; i--)
            {
                GCObject gcObj = PendingGCList[i];

                if (gcObj.IsObjectDestroyed())
                {
                    PendingGCList.SwapAndRemove(i);
                    continue;
                }

                if (gcObj.ShouldDestroy())
                {
                    gcObj.Destroy();
                    PendingGCList.SwapAndRemove(i);
                }
            }
        }

        private void FixedUpdateWorld(GameTime gameTime)
        {
            for (int i = 0; i < BehaviourList.Count; i++)
            {
                Behaviour behaviour = BehaviourList[i];

                if (!behaviour || !behaviour.Enabled)
                {
                    continue;
                }

                behaviour.FixedUpdate(gameTime);
            }

            physicalEngine.UpdatePhysics(gameTime);
        }

        private void UpdateWorld(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            TimeManager.AddTime(deltaTime);

            for (int i = BehaviourList.Count - 1; i >= 0; i--)
            {
                Behaviour behaviour = BehaviourList[i];

                if (!behaviour)
                {
                    BehaviourList.SwapAndRemove(i);
                    continue;
                }

                if (!behaviour.Enabled)
                {
                    continue;
                }

                if (!behaviour.Started)
                {
                    behaviour.Started = true;
                    behaviour.Start();
                }

                behaviour.Update(gameTime);
            }
        }

        private void RenderWorld()
        {
            for (int i = RendererList.Count - 1; i >= 0; i--)
            {
                Renderer renderer = RendererList[i];

                if (!renderer)
                {
                    RendererList.SwapAndRemove(i);
                    continue;
                }

                if (!renderer.IsVisible() || !renderer.Enabled)
                {
                    continue;
                }

                renderer.Draw();
            }
        }

        private void LoadScene()
        {
            GameObject playerObject = new GameObject("Player");
            PlayerScript player = playerObject.AddComponent<PlayerScript>();

            GameObject gunObject = new GameObject("Gun");
            MP5 weapon = gunObject.AddComponent<MP5>();
            gunObject.Parent = playerObject;

            player.DeployWeapon(weapon);

            GameObject cameraObject = new GameObject("Camera");
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();

            GameObject groundObject = new GameObject("Ground");

            Transform groundTransform = groundObject.AddComponent<Transform>();
            groundTransform.Position = new Vector2(25.0f, -2.0f);
            groundTransform.Scale = new Vector2(50.0f, 0.5f);

            RectangleRenderer groundRectangleRenderer = groundObject.AddComponent<RectangleRenderer>();

            groundObject.AddComponent<ColliderBox>();

            GameObject rightWallObject = new GameObject("RightWall");

            Transform rightWallTransform = rightWallObject.AddComponent<Transform>();
            rightWallTransform.Position = new Vector2(50.25f, 23.25f);
            rightWallTransform.Scale = new Vector2(0.5f, 50.0f);

            RectangleRenderer rightWallRenderer = rightWallObject.AddComponent<RectangleRenderer>();

            rightWallObject.AddComponent<ColliderBox>();
            rightWallObject.AddComponent<Ladder>();

            GameObject jumpTestWallObject = new GameObject("JumpTestWall");

            Transform jumpTestWallTransform = jumpTestWallObject.AddComponent<Transform>();
            jumpTestWallTransform.Position = new Vector2(48.25f, 23.75f);
            jumpTestWallTransform.Scale = new Vector2(0.5f, 49.0f);

            RectangleRenderer jumpTestWallRenderer = jumpTestWallObject.AddComponent<RectangleRenderer>();

            jumpTestWallObject.AddComponent<ColliderBox>();
        }
    }
}
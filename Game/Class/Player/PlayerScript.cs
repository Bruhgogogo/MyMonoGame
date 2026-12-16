using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using MonoEngine;
using MonoEngine.Class;
using MonoEngine.MonoUtils;

using Engine = MonoEngine.MonoEngine;

using System;
using System.Collections.Generic;

namespace MyMonoGame.Class
{
    public class PlayerScript : Behaviour
    {
        public float MaxSafeVerticalSpeed = 8.0f;
        public float MaxSafeHorizontalSpeed = 6.0f;

        public float VerticalVelocityDamageScale = 2.0f;
        public float HorizontalVelocityDamageScale = 1.0f;

        private float maxHealth = 100.0f;
        public float MaxHealth
        {
            get => maxHealth;
            set { maxHealth = value; health = MathF.Min(health, maxHealth); }
        }

        private float health = 100.0f;
        public float Health
        {
            get => health;
            set { health = MathF.Min(value, maxHealth); }
        }

        private SpriteRenderer spriteRenderer;
        private AudioSource audioSource;
        public Transform transform;
        private ColliderBox colliderBox;
        private MovementSystem movementSystem;
        private WeaponController weaponController;

        private Vector2 cameraVelocity = Vector2.Zero;

        private float damageInThisFrame = 0.0f;
        private bool wasCollision = false;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
            spriteRenderer = GetOrAddComponent<SpriteRenderer>();
            colliderBox = GetOrAddComponent<ColliderBox>();
            audioSource = GetOrAddComponent<AudioSource>();
            movementSystem = GetOrAddComponent<MovementSystem>();
            weaponController = GetOrAddComponent<WeaponController>();

            audioSource.Is3D = true;
        }

        public override void Start()
        {
            Texture2D playerTexture = Engine.ResourceManager.Load<Texture2D>("Models/Player/ExperimentPlushieConstruction");
            SoundEffect bgm = Engine.ResourceManager.Load<SoundEffect>("SFX/Ice");

            spriteRenderer.Texture = playerTexture;

            transform.Position = new Vector2(45.0f, 0.0f);
            transform.Scale = new Vector2(0.78f, 0.97f);

            colliderBox.ScaleOffset = new Vector2(0.8f, 0.9f);

            audioSource.Clip = bgm;
            audioSource.Loop = true;
            audioSource.Play();
        }

        public void DeployWeapon(BaseWeaponScript weapon)
        {
            weaponController.DeployWeapon(weapon);
        }

        public void HolsterWeapon()
        {
            weaponController.HolsterWeapon();
        }

        private bool IsAlive()
        {
            return health > 0.0f;
        }

        private Vector2 GetMouseWorldPos(MouseState mouseState)
        {
            Camera camera = Camera.Main;

            if (!camera)
            {
                return Vector2.Zero;
            }

            return camera.ScreenToWorld(new Vector2(mouseState.X, mouseState.Y));
        }

        private bool GetIsFacingRight(MouseState mouseState)
        {
            Vector2 worldMousePos = GetMouseWorldPos(mouseState);
            return worldMousePos.X > transform.Position.X;
        }

        private float GetWishDirection(KeyboardState keyboardState)
        {
            float wishDirection = 0.0f;
            if (keyboardState.IsKeyDown(Keys.A))
            {
                wishDirection -= 1.0f;
            }
            if (keyboardState.IsKeyDown(Keys.D))
            {
                wishDirection += 1.0f;
            }

            return wishDirection;
        }

        private bool GetJumpRequested(KeyboardState keyboardState)
        {
            if (keyboardState.IsKeyDown(Keys.Space))
            {
                return true;
            }

            return false;
        }

        private ButtonState GetPrimaryAttackState(MouseState mouseState)
        {
            return mouseState.LeftButton;
        }

        private bool GetReloadRequested(KeyboardState keyboardState)
        {
            if (keyboardState.IsKeyDown(Keys.R))
            {
                return true;
            }

            return false;
        }
        
        private void ProcessInput(KeyboardState keyboardState, MouseState mouseState, float deltaTime)
        {
            if (!IsAlive())
            {
                return;
            }

            bool isFacingRight = GetIsFacingRight(mouseState);

            MovementCommand movementCommand = new MovementCommand(GetWishDirection(keyboardState), GetJumpRequested(keyboardState), isFacingRight);
            movementSystem.Update(movementCommand, deltaTime);

            WeaponCommand weaponCommand = new WeaponCommand(GetMouseWorldPos(mouseState), GetPrimaryAttackState(mouseState), GetReloadRequested(keyboardState), isFacingRight);
            weaponController.Update(weaponCommand);

            spriteRenderer.FlipX = isFacingRight;
        }

        private void ApplyPhysicsDamage(List<OverlapResult> collisionResult)
        {
            bool collision = collisionResult.Count != 0;

            if (collision && !wasCollision && IsAlive())
            {
                foreach (OverlapResult result in collisionResult)
                {
                    Vector2 otherVelocity = Vector2.Zero;

                    PhysicsBody physicsBody = result.GameObject.GetComponent<PhysicsBody>();
                    if (physicsBody)
                        otherVelocity = physicsBody.Velocity;

                    Vector2 relativeVelocity = Vector2Ex.Abs(movementSystem.Velocity - otherVelocity);

                    float overbounceX = relativeVelocity.X - MaxSafeHorizontalSpeed;
                    if (overbounceX > 0)
                    {
                        damageInThisFrame += HorizontalVelocityDamageScale * (overbounceX * overbounceX);
                    }

                    float overbounceY = relativeVelocity.Y - MaxSafeVerticalSpeed;
                    if (overbounceY > 0)
                    {
                        damageInThisFrame += VerticalVelocityDamageScale * (overbounceY * overbounceY);
                    }
                }
            }

            wasCollision = collision;
        }

        private void MoveAndSlide(float deltaTime)
        {
            List<OverlapResult> collisionResult = PhysicalEngine.OverlapCollider(colliderBox.CollisionActor);

            ApplyPhysicsDamage(collisionResult);

            movementSystem.MoveAndSlide(collisionResult, deltaTime);
        }

        private void ApplyDamage()
        {
            if (damageInThisFrame == 0.0f)
            {
                return;
            }

            Health -= damageInThisFrame;
            damageInThisFrame = 0.0f;
        }

        private void ProcessDeath(float deltaTime)
        {

        }

        private void CameraFollow(float deltaTime)
        {
            Camera camera = Camera.Main;
            if (!camera)
            {
                return;
            }

            camera.transform.Position = Vector2Ex.SmoothDamp(camera.transform.Position, transform.Position, ref cameraVelocity, 0.1f, deltaTime);
        }

        public override void Update(GameTime gameTime)
        {
            float deltaTime = MathF.Min((float)gameTime.ElapsedGameTime.TotalSeconds, 0.1f);

            ApplyDamage();

            if (!IsAlive())
            {
                ProcessDeath(deltaTime);
            }

            CameraFollow(deltaTime);
        }

        public override void FixedUpdate(GameTime gameTime)
        {
            float deltaTime = MathF.Min((float)gameTime.ElapsedGameTime.TotalSeconds, 0.1f);

            if (IsAlive())
            {
                MouseState mouseState = Mouse.GetState();
                KeyboardState keyboardState = Keyboard.GetState();

                ProcessInput(keyboardState, mouseState, deltaTime);
            }

            MoveAndSlide(deltaTime);
        }
    }
}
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
    public readonly struct MovementCommand
    {
        public readonly float MoveInput;
        public readonly bool JumpRequested;
        public readonly bool IsFacingRight;

        public MovementCommand(float moveInput, bool jumpRequested, bool isFacingRight)
        {
            MoveInput = moveInput;
            JumpRequested = jumpRequested;
            IsFacingRight = isFacingRight;
        }
    }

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
        private BaseWeaponScript weaponScript;
        private AudioSource audioSource;
        public Transform transform;
        private ColliderBox colliderBox;
        private MovementSystem movementSystem;

        private Vector2 cameraVelocity = Vector2.Zero;

        private float damageInThisFrame = 0.0f;
        private float deathProgress = 0.0f;
        private bool wasCollision = false;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
            spriteRenderer = GetOrAddComponent<SpriteRenderer>();
            colliderBox = GetOrAddComponent<ColliderBox>();
            audioSource = GetOrAddComponent<AudioSource>();
            movementSystem = GetOrAddComponent<MovementSystem>();

            audioSource.Is3D = true;
        }

        public override void Start()
        {
            Texture2D playerTexture = Engine.ResourceManager.Load<Texture2D>("Models/Player/ExperimentPlushieConstruction");
            SoundEffect bgm = Engine.ResourceManager.Load<SoundEffect>("SFX/Ice");

            spriteRenderer.Texture = playerTexture;
            spriteRenderer.Origin = new Vector2(0.5f, 0.5f);

            transform.Position = new Vector2(45.0f, 0.0f);
            transform.Scale = new Vector2(0.78f, 0.97f);

            colliderBox.ScaleOffset = new Vector2(0.8f, 0.9f);

            audioSource.Clip = bgm;
            audioSource.Loop = true;
            audioSource.Play();
        }

        public void DeployWeapon(BaseWeaponScript weapon)
        {
            if (weaponScript == weapon) return;

            weaponScript = weapon;
            weaponScript.Deploy();
        }

        public void HolsterWeapon()
        {
            if (!weaponScript) return;

            weaponScript.Holster();
            weaponScript = null;
        }

        private bool IsAlive() => health > 0;

        private Vector2 GetMouseWorldPos(in MouseState mouseState)
        {
            Camera camera = Camera.Main;

            if (!camera) return Vector2.Zero;

            return camera.ScreenToWorld(new Vector2(mouseState.X, mouseState.Y));
        }

        private void ProcessLook(in Vector2 mouseWorldPos)
        {
            if (!weaponScript) return;

            //weaponScript.Flip = GetIsFacingRight();

            float angle = Vector2Ex.Angle(transform.Position, mouseWorldPos);
            weaponScript.transform.LocalRotation = angle;
            weaponScript.transform.LocalPosition = Vector2.Rotate(weaponScript.WeaponOffset, angle);
        }

        private void ProcessWeapon(in KeyboardState keyboardState, in MouseState mouseState)
        {
            if (!weaponScript) return;

            if (mouseState.LeftButton == ButtonState.Pressed)
                weaponScript.PrimaryAttackHold();
            else if (mouseState.LeftButton == ButtonState.Released)
                weaponScript.PrimaryAttackRelease();

            if (keyboardState.IsKeyDown(Keys.R))
                weaponScript.Reload();
        }

        private bool GetIsFacingRight(in MouseState mouseState)
        {
            Vector2 worldMousePos = GetMouseWorldPos(mouseState);
            return worldMousePos.X > transform.Position.X;
        }

        private float GetMoveInput(in KeyboardState keyboardState)
        {
            float moveInput = 0.0f;
            if (keyboardState.IsKeyDown(Keys.A))
                moveInput -= 1.0f;
            else if (keyboardState.IsKeyDown(Keys.D))
                moveInput += 1.0f;

            return moveInput;
        }

        private bool GetJumpRequested(in KeyboardState keyboardState)
        {
            if (keyboardState.IsKeyDown(Keys.Space)) return true;

            return false;
        }

        private void ProcessInput(in KeyboardState keyboardState, in MouseState mouseState, float deltaTime)
        {
            if (!IsAlive()) return;

            MovementCommand command = new MovementCommand(GetMoveInput(keyboardState), GetJumpRequested(keyboardState), GetIsFacingRight(mouseState));
            movementSystem.Update(command, deltaTime);

            ProcessLook(GetMouseWorldPos(mouseState));
            ProcessWeapon(keyboardState, mouseState);
        }

        private void ApplyPhysicsDamage(List<OverlapResult> collisionResult)
        {
            bool collision = collisionResult.Count != 0;

            if (collision && !wasCollision && IsAlive())
            {
                Vector2 collisionVelocity = Vector2.Zero;
                foreach (OverlapResult result in collisionResult)
                {
                    PhysicsBody physicsBody = result.GameObject.GetComponent<PhysicsBody>();

                    if (physicsBody)
                        collisionVelocity += physicsBody.Velocity;
                }

                Vector2 relativeVelocity = Vector2Ex.Abs(movementSystem.Velocity - collisionVelocity);

                float overbounceX = relativeVelocity.X - MaxSafeHorizontalSpeed;
                if (overbounceX > 0)
                    damageInThisFrame += HorizontalVelocityDamageScale * (overbounceX * overbounceX);

                float overbounceY = relativeVelocity.Y - MaxSafeVerticalSpeed;
                if (overbounceY > 0)
                    damageInThisFrame += VerticalVelocityDamageScale * (overbounceY * overbounceY);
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
            if (!IsAlive()) return;

            Health -= damageInThisFrame;
            damageInThisFrame = 0.0f;
        }

        private void ProcessDeath(float deltaTime)
        {
            if (IsAlive()) return;

            deathProgress = MathF.Min(deathProgress + 2.0f * deltaTime, 1.0f);

            float smoothedProgress = MathFEx.EaseSineOut(deathProgress);
            float rotation = 90.0f * smoothedProgress * MathFEx.Deg2Rad;

            //transform.Rotation = movementSystem.IsFacingRight ? rotation : -rotation;
        }

        private void CameraFollow(float deltaTime)
        {
            Camera camera = Camera.Main;
            if (!camera) return;

            camera.transform.Position = Vector2Ex.SmoothDamp(camera.transform.Position, transform.Position, ref cameraVelocity, 0.1f, deltaTime);
        }

        public override void Update(GameTime gameTime)
        {
            float deltaTime = MathF.Min((float)gameTime.ElapsedGameTime.TotalSeconds, 0.1f);

            ApplyDamage();

            ProcessDeath(deltaTime);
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
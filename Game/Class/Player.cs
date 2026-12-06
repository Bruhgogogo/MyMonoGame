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
        public float Speed = 6.0f;
        public float MoveBackwardPenaltyFactor = 0.7f;

        public float GroundAccel = 6.0f;
        public float AirAccel = 1.0f;

        public float GroundFric = 10.0f;
        public float AirFric = 0.5f;

        public float Gravity = 9.8f;
        public float WallSlideGravity = 3.0f;
        public float JumpForce = 4.0f;

        public float MaxSafeVerticalSpeed = 8.0f;
        public float MaxSafeHorizontalSpeed = 6.0f;

        public float VerticalVelocityDamageScale = 2.0f;
        public float HorizontalVelocityDamageScale = 1.0f;

        public bool IsWallSliding { get; private set; }
        public bool IsFacingRight { get; private set; }
        public bool IsGrounded => controller.IsGrounded;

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

        private float maxWallSlidingThreshold = MathF.Cos(15.0f * MathFEx.Deg2Rad);
        public float MaxWallSlidingThreshold
        {
            get => MathF.Acos(maxWallSlidingThreshold);
            set => maxWallSlidingThreshold = MathF.Cos(value);
        }

        private SpriteRenderer spriteRenderer;
        private BaseWeaponScript weaponScript;
        private AudioSource audioSource;
        public Transform transform;
        private ColliderBox colliderBox;
        private CharacterController controller;

        private Vector2 cameraVelocity = Vector2.Zero;

        private float JumpNormalX = 0.0f;
        private float damageInThisFrame = 0.0f;
        private float deathProgress = 0.0f;
        private float moveInput = 0.0f;
        private bool jumpRequested = false;
        private bool wasCollision = false;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
            spriteRenderer = GetOrAddComponent<SpriteRenderer>();
            colliderBox = GetOrAddComponent<ColliderBox>();
            controller = GetOrAddComponent<CharacterController>();
            audioSource = GetOrAddComponent<AudioSource>();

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

            IsWallSliding = false;
            IsFacingRight = false;
        }

        public void DeployWeapon(BaseWeaponScript weapon)
        {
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

        private Vector2 GetMouseWorldPos(MouseState mouseState)
        {
            Camera camera = Camera.Main;

            if (!camera) return Vector2.Zero;

            return camera.ScreenToWorld(new Vector2(mouseState.X, mouseState.Y));
        }

        private void ProcessMove(KeyboardState keyboardState)
        {
            moveInput = 0.0f;

            if (keyboardState.IsKeyDown(Keys.A)) 
                moveInput -= 1.0f;
            else if (keyboardState.IsKeyDown(Keys.D)) 
                moveInput += 1.0f;

            if (keyboardState.IsKeyDown(Keys.Space)) jumpRequested = true;
        }

        private void ProcessLook(Vector2 mouseWorldPos)
        {
            IsFacingRight = mouseWorldPos.X > transform.Position.X;
            spriteRenderer.FlipX = IsFacingRight;

            if (!weaponScript) return;

            weaponScript.Flip = IsFacingRight;

            float angle = Vector2Ex.Angle(transform.Position, mouseWorldPos);
            weaponScript.transform.LocalRotation = angle;
            weaponScript.transform.LocalPosition = Vector2.Rotate(weaponScript.WeaponOffset, angle);
        }

        private void ProcessWeapon(KeyboardState keyboardState, MouseState mouseState)
        {
            if (!weaponScript) return;

            if (mouseState.LeftButton == ButtonState.Pressed)
                weaponScript.PrimaryAttackHold();
            else if (mouseState.LeftButton == ButtonState.Released)
                weaponScript.PrimaryAttackRelease();

            if (keyboardState.IsKeyDown(Keys.R))
                weaponScript.Reload();
        }

        private void ProcessInput(KeyboardState keyboardState, MouseState mouseState)
        {
            if (!IsAlive()) return;

            ProcessLook(GetMouseWorldPos(mouseState));
            ProcessWeapon(keyboardState, mouseState);
            ProcessMove(keyboardState);
        }

        private void ProcessInputVelocity(float deltaTime)
        {
            bool isMovingBackward = ((IsFacingRight && moveInput < 0) || (!IsFacingRight && moveInput > 0)) && IsGrounded;
            float speed = Speed * (isMovingBackward ? MoveBackwardPenaltyFactor : 1.0f);
            float accel = IsGrounded ? GroundAccel : AirAccel;
            controller.Velocity.X += moveInput * speed * accel * deltaTime;
        }

        private void ProcessJumpRequest()
        {
            if (!jumpRequested) return;

            jumpRequested = false;

            if (!IsGrounded && !IsWallSliding) return;

            Vector2 jumpForce = Vector2.Zero;

            if (IsGrounded) 
                jumpForce.Y = JumpForce;

            if (IsWallSliding)
            {
                jumpForce.X = JumpNormalX * JumpForce * 0.2f;
                jumpForce.Y = JumpForce * 0.8f;
            }

            controller.Velocity.X += jumpForce.X;
            controller.Velocity.Y = jumpForce.Y;
        }

        private void ApplyFriction(float deltaTime)
        {
            float fric = IsGrounded ? GroundFric : AirFric;
            controller.Velocity.X *= MathF.Exp(-fric * deltaTime);
        }

        private void ApplyGravity(float deltaTime)
        {
            if (IsWallSliding)
            {
                controller.Velocity.Y = MathFEx.MoveTowards(controller.Velocity.Y, -WallSlideGravity, 5.0f * deltaTime);
                return;
            }

            if (!IsGrounded)
                controller.Velocity.Y -= Gravity * deltaTime;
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

                    if (physicsBody != null)
                        collisionVelocity += physicsBody.Velocity;
                }

                Vector2 relativeVelocity = Vector2Ex.Abs(controller.Velocity - collisionVelocity);

                float overbounceX = relativeVelocity.X - MaxSafeHorizontalSpeed;
                if (overbounceX > 0)
                    damageInThisFrame += HorizontalVelocityDamageScale * (overbounceX * overbounceX);

                float overbounceY = relativeVelocity.Y - MaxSafeVerticalSpeed;
                if (overbounceY > 0)
                    damageInThisFrame += VerticalVelocityDamageScale * (overbounceY * overbounceY);
            }

            wasCollision = collision;
        }

        private void ProcessWallSlide(List<OverlapResult> results)
        {
            IsWallSliding = false;
            JumpNormalX = 0.0f;

            if (IsGrounded) return;

            foreach (var result in results)
            {
                float wallNormalDot = Vector2.Dot(result.Normal, Vector2Ex.Foward);

                if (MathF.Abs(wallNormalDot) < maxWallSlidingThreshold) continue;

                JumpNormalX = result.Normal.X;
                IsWallSliding = true;
            }
        }

        private void MoveAndSlide(float deltaTime)
        {
            List<OverlapResult> collisionResult = PhysicalEngine.OverlapCollider(colliderBox.CollisionActor);

            ApplyPhysicsDamage(collisionResult);

            controller.MoveAndSlide(collisionResult, deltaTime);

            ProcessWallSlide(collisionResult);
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

            transform.Rotation = IsFacingRight ? rotation : -rotation;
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

            MouseState mouseState = Mouse.GetState();
            KeyboardState keyboardState = Keyboard.GetState();
            ProcessInput(keyboardState, mouseState);

            ApplyDamage();

            ProcessDeath(deltaTime);
            CameraFollow(deltaTime);
        }

        public override void FixedUpdate(GameTime gameTime)
        {
            float deltaTime = MathF.Min((float)gameTime.ElapsedGameTime.TotalSeconds, 0.1f);

            if (IsAlive())
            {
                ProcessInputVelocity(deltaTime);
                ProcessJumpRequest();
            }

            ApplyGravity(deltaTime);
            ApplyFriction(deltaTime);
            MoveAndSlide(deltaTime);
        }
    }
}
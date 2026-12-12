using Microsoft.Xna.Framework;

using MonoEngine;
using MonoEngine.Class;
using MonoEngine.MonoUtils;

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

    public class MovementSystem : Component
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

        public Vector2 Velocity => controller.Velocity;

        public bool IsWallSliding { get; private set; }
        public bool IsGrounded => controller.IsGrounded;

        private float maxWallSlidingThreshold = MathF.Cos(15.0f * MathFEx.Deg2Rad);
        public float MaxWallSlidingThreshold
        {
            get => MathF.Acos(maxWallSlidingThreshold);
            set => maxWallSlidingThreshold = MathF.Cos(value);
        }

        private CharacterController controller;
        private SpriteRenderer spriteRenderer;
        public Transform transform;

        private float JumpNormalX = 0.0f;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
            spriteRenderer = GetOrAddComponent<SpriteRenderer>();
            controller = GetOrAddComponent<CharacterController>();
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

        public void MoveAndSlide(List<OverlapResult> results, float deltaTime)
        {
            controller.MoveAndSlide(results, deltaTime);

            ProcessWallSlide(results);
            ApplyFraction(deltaTime);
            ApplyGravity(deltaTime);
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

        private void ProcessMove(float moveInput, bool isFacingRight, float deltaTime)
        {
            bool isMovingBackward = ((isFacingRight && moveInput < 0) || (!isFacingRight && moveInput > 0)) && IsGrounded;
            float speed = Speed * (isMovingBackward ? MoveBackwardPenaltyFactor : 1.0f);
            float accel = IsGrounded ? GroundAccel : AirAccel;

            controller.Velocity.X += moveInput * speed * accel * deltaTime;
        }

        private void ApplyFraction(float deltaTime)
        {
            float fric = IsGrounded ? GroundFric : AirFric;
            controller.Velocity.X *= MathF.Exp(-fric * deltaTime);
        }

        private void ProcessLook(bool isFacingRight)
        {
            spriteRenderer.FlipX = isFacingRight;
        }

        private void ProcessJumpRequest()
        {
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

        public void Update(in MovementCommand command, float deltaTime)
        {
            ProcessMove(command.MoveInput, command.IsFacingRight, deltaTime);
            ProcessLook(command.IsFacingRight);

            if (command.JumpRequested)
                ProcessJumpRequest();
        }
    }
}

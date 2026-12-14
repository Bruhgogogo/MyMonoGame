using Microsoft.Xna.Framework;

using MonoEngine;
using MonoEngine.Class;
using MonoEngine.MonoUtils;

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace MyMonoGame.Class
{
    public readonly struct MovementCommand
    {
        public readonly float WishDirection;
        public readonly bool JumpRequested;
        public readonly bool IsFacingRight;

        public MovementCommand(float wishDirection, bool jumpRequested, bool isFacingRight)
        {
            WishDirection = wishDirection;
            JumpRequested = jumpRequested;
            IsFacingRight = isFacingRight;
        }
    }

    public enum MovementStates : uint
    {
        MOVEMENT_DEFAULT,
        MOVEMENT_WALL_SLIDING,
        MOVEMENT_LADDER
    }

    public class MovementSystem : Component
    {
        public float Speed = 3.0f;
        public float LadderSpeed = 2.0f;

        public float MoveBackwardPenaltyFactor = 0.7f;

        public float GroundAccel = 12.0f;
        public float AirAccel = 4.0f;
        public float LadderAccel = 24.0f;

        public float GroundFric = 8.0f;
        public float AirFric = 0.0f;
        public float LadderFric = 24.0f;

        public float Gravity = 9.8f;
        public float WallSlideGravity = 2.0f;
        public float JumpForce = 4.0f;

        public Ladder CurrentLadder { get; private set; }

        public Vector2 Velocity => controller.Velocity;

        public MovementStates MovementState { get; private set; }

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

        private Vector2 JumpNormal = Vector2.Zero;
        private Vector2 JumpLadderNormal = Vector2.Zero;

        private bool wasOnLadder = false;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
            spriteRenderer = GetOrAddComponent<SpriteRenderer>();
            controller = GetOrAddComponent<CharacterController>();
        }

        private void EnterLadder(Ladder ladder, Vector2 normal)
        {
            CurrentLadder = ladder;
            JumpLadderNormal = normal;
            MovementState = MovementStates.MOVEMENT_LADDER;
        }

        private void ExitLadder()
        {
            CurrentLadder = null;
            JumpLadderNormal = Vector2.Zero;
            MovementState = MovementStates.MOVEMENT_DEFAULT;
        }

        private void ProcessLadder(List<OverlapResult> results)
        {
            bool isOnLadder = false;
            foreach (var result in results)
            {
                Ladder ladder = result.GameObject.GetComponent<Ladder>();
                if (!ladder || !ladder.CanClimbLadder())
                {
                    continue;
                }

                isOnLadder = true;
                EnterLadder(ladder, result.Normal);

                break;
            }

            MovementState = isOnLadder ? MovementStates.MOVEMENT_LADDER : MovementStates.MOVEMENT_DEFAULT;

            if (!isOnLadder)
            {
                ExitLadder();
                wasOnLadder = false;
                return;
            }

            if (wasOnLadder && IsGrounded)
            {
                ExitLadder();
            }

            wasOnLadder = true;
        }

        private void ProcessWallSlide(List<OverlapResult> results)
        {
            JumpNormal = Vector2.Zero;

            if (MovementState == MovementStates.MOVEMENT_LADDER)
            {
                return;
            }

            bool isOnWall = false;
            if (!IsGrounded)
            {
                foreach (var result in results)
                {
                    float wallNormalDot = Vector2.Dot(result.Normal, Vector2Ex.Foward);
                    if (MathF.Abs(wallNormalDot) < maxWallSlidingThreshold)
                    {
                        continue;
                    }

                    JumpNormal = result.Normal;
                    isOnWall = true;

                    break;
                }
            }

            MovementState = isOnWall ? MovementStates.MOVEMENT_WALL_SLIDING : MovementStates.MOVEMENT_DEFAULT;
        }

        public void MoveAndSlide(List<OverlapResult> results, float deltaTime)
        {
            controller.MoveAndSlide(results, deltaTime);

            ProcessLadder(results);
            ProcessWallSlide(results);
            ApplyFriction(deltaTime);
            ApplyGravity(deltaTime);
        }

        private void ApplyGravity(float deltaTime)
        {
            if (MovementState == MovementStates.MOVEMENT_LADDER)
            {
                return;
            }

            if (MovementState == MovementStates.MOVEMENT_WALL_SLIDING)
            {
                controller.Velocity.Y = MathFEx.MoveTowards(controller.Velocity.Y, -WallSlideGravity, 5.0f * deltaTime);
                return;
            }

            if (!IsGrounded)
            {
                controller.Velocity.Y -= Gravity * deltaTime;
            }
        }

        private float GetWishSpeed(Vector2 wishDirection, bool isFacingRight)
        {
            if (MovementState == MovementStates.MOVEMENT_LADDER)
            {
                return LadderSpeed;
            }

            bool isMovingBackward = false;
            if (IsGrounded)
            {
                float wishDirectionDotFoward = Vector2.Dot(wishDirection, Vector2Ex.Foward);

                if (isFacingRight && wishDirectionDotFoward < 0)
                {
                    isMovingBackward = true;
                }

                if (!isFacingRight && wishDirectionDotFoward > 0)
                {
                    isMovingBackward = true;
                }
            }

            return Speed * (isMovingBackward ? MoveBackwardPenaltyFactor : 1.0f);
        }

        private float GetAccelerate()
        {
            if (MovementState == MovementStates.MOVEMENT_LADDER)
            {
                return LadderAccel;
            }

            if (!IsGrounded)
            {
                return AirAccel;
            }

            return GroundAccel;
        }

        private Vector2 PreProcessWishDirection(Vector2 wishDirection)
        {
            if (MovementState == MovementStates.MOVEMENT_LADDER && CurrentLadder)
            {
                Vector2 ladderDirection = CurrentLadder.GetLadderDirection();

                float wishDirectionDotFoward = Vector2.Dot(wishDirection, Vector2Ex.Foward);

                return ladderDirection * wishDirectionDotFoward;
            }

            return wishDirection;
        }

        private void ProcessMove(Vector2 wishDirection, bool isFacingRight, float deltaTime)
        {
            float wishSpeed = GetWishSpeed(wishDirection, isFacingRight);
            float currentSpeed = Vector2.Dot(controller.Velocity, wishDirection);

            float addSpeed = wishSpeed - currentSpeed;
            if (addSpeed < 0.0f)
            {
                return;
            }

            float accel = GetAccelerate();
            float accelSpeed = wishSpeed * accel * deltaTime;
            if (accelSpeed > addSpeed)
            {
                accelSpeed = addSpeed;
            }

            controller.Velocity += wishDirection * accelSpeed;
        }

        private void ApplyFriction(float deltaTime)
        {
            if (MovementState == MovementStates.MOVEMENT_LADDER)
            {
                controller.Velocity *= MathF.Exp(-LadderFric * deltaTime);
                return;
            }

            float fric = IsGrounded ? GroundFric : AirFric;
            controller.Velocity.X *= MathF.Exp(-fric * deltaTime);
        }

        private void ProcessLook(bool isFacingRight)
        {
            spriteRenderer.FlipX = isFacingRight;
        }

        private void ProcessJumpRequest()
        {
            if (MovementState == MovementStates.MOVEMENT_LADDER && CurrentLadder)
            {
                controller.Velocity.X = JumpLadderNormal.X * JumpForce * 0.4f;
                controller.Velocity.Y = JumpForce * 0.8f;
                ExitLadder();
                return;
            }

            if (!IsGrounded && MovementState != MovementStates.MOVEMENT_WALL_SLIDING) return;

            Vector2 jumpForce = Vector2.Zero;

            if (IsGrounded)
            {
                jumpForce.Y = JumpForce;
            }
                

            if (MovementState == MovementStates.MOVEMENT_WALL_SLIDING)
            {
                jumpForce.X = JumpNormal.X * JumpForce * 0.4f;
                jumpForce.Y = JumpForce * 0.8f;
            }

            controller.Velocity.X += jumpForce.X;
            controller.Velocity.Y = jumpForce.Y;
        }

        public void Update(MovementCommand command, float deltaTime)
        {
            Vector2 wishDirectionVector = PreProcessWishDirection(new Vector2(command.WishDirection, 0.0f));

            ProcessMove(wishDirectionVector, command.IsFacingRight, deltaTime);
            ProcessLook(command.IsFacingRight);

            if (command.JumpRequested)
            {
                ProcessJumpRequest();
            }
        }
    }
}

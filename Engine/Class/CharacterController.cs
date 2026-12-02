using Microsoft.Xna.Framework;

using MonoEngine;
using MonoEngine.Class;
using MonoEngine.MonoUtils;

using System;
using System.Collections.Generic;

namespace MyMonoGame.Class
{
    public class CharacterController : Component
    {
        public bool IsGrounded { get; private set; }

        public Transform transform;
        public ColliderBox colliderBox;

        private float maxSlopeAngle = MathF.Cos(45.0f * MathFEx.Deg2Rad);
        public float MaxSlopeAngle
        {
            get
            {
                return MathF.Acos(maxSlopeAngle);
            }
            set
            {
                maxSlopeAngle = MathF.Cos(value);
            }
        }

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
            colliderBox = GetOrAddComponent<ColliderBox>();
            colliderBox.IsStatic = false;
        }

        public void MoveAndSlide(List<OverlapResult> overlapResults, ref Vector2 velocity, float deltaTime)
        {
            transform.Translate(velocity * deltaTime);

            ResolveCollision(overlapResults);
            ClipVelocity(overlapResults, ref velocity);
        }

        private void ResolveCollision(List<OverlapResult> results)
        {
            IsGrounded = false;

            if (results.Count == 0) return;

            foreach (var result in results)
            {
                transform.Position += result.MinimumTranslationVector;

                if (Vector2.Dot(result.Normal, Vector2Ex.Up) > maxSlopeAngle)
                    IsGrounded = true;
            }
        }

        private void ClipVelocity(List<OverlapResult> results, ref Vector2 velocity)
        {
            if (results.Count == 0) return;

            Vector2 copyVelocity = velocity;

            for (int i = 0; i < 4; i++)
            {
                foreach (var result in results)
                {
                    float normalVelocity = Vector2.Dot(copyVelocity, result.Normal);
                    if (normalVelocity >= 0f) continue;

                    copyVelocity -= result.Normal * normalVelocity;

                    float adjust = Vector2.Dot(copyVelocity, result.Normal);
                    if (adjust < 0f)
                        copyVelocity -= result.Normal * adjust;
                }
            }

            Vector2Ex.ApplyDeadZoneRef(ref copyVelocity, 1e-3f);
            velocity = copyVelocity;
        }
    }
}
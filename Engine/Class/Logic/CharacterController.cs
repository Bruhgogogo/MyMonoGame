using Microsoft.Xna.Framework;

using MonoEngine.MonoUtils;
using System;
using System.Collections.Generic;

namespace MonoEngine.Class
{
    public sealed class CharacterController : PhysicsBody
    {
        public bool IsGrounded { get; private set; }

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

        public void MoveAndSlide(List<OverlapResult> overlapResults, float deltaTime)
        {
            transform.Translate(Velocity * deltaTime);

            ResolveCollision(overlapResults);
            ClipVelocity(overlapResults);
        }

        private void ResolveCollision(List<OverlapResult> results)
        {
            IsGrounded = false;

            if (results.Count == 0)
            {
                return;
            } 
                

            foreach (var result in results)
            {
                transform.Position += result.MinimumTranslationVector;

                if (Vector2.Dot(result.Normal, Vector2Ex.Up) > maxSlopeAngle)
                {
                    IsGrounded = true;
                }
            }
        }

        private void ClipVelocity(List<OverlapResult> results)
        {
            if (results.Count == 0) return;

            Vector2 copyVelocity = Velocity;

            for (int i = 0; i < 4; i++)
            {
                foreach (var result in results)
                {
                    float normalVelocity = Vector2.Dot(copyVelocity, result.Normal);
                    if (normalVelocity >= 0f)
                    {
                        continue;
                    }

                    copyVelocity -= result.Normal * normalVelocity;

                    float adjust = Vector2.Dot(copyVelocity, result.Normal);
                    if (adjust < 0f)
                    {
                        copyVelocity -= result.Normal * adjust;
                    }
                }
            }

            Vector2Ex.ApplyDeadZoneRef(ref copyVelocity, 1e-3f);
            Velocity = copyVelocity;
        }
    }
}
using Microsoft.Xna.Framework;

using MonoEngine;
using MonoEngine.Class;
using MonoEngine.MonoUtils;

using Engine = MonoEngine.MonoEngine;

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace MyMonoGame.Class
{
    public static class BulletManager
    {
        public const float MOA2Rad = 0.00029088821f;
        public const float Rad2MOA = 3437.7468f;

        [Flags]
        private enum OnHitOperations : uint
        {
            NO_OPERATION = 0,
            DESTROY_BULLET = 1 << 0,
            STOP_RELFECTION = 1 << 1,
        }

        public static int MAX_REFLECTIONS = 3;
        public static float REFLECTION_DISTANCE_DECAY = 0.7f;

        public static float REFLECT_COS_THRESHOLD = MathF.Cos(60.0f * MathFEx.Deg2Rad);
        public static float REFLECT_CHANCE_SHARPNESS = 1.0f;

        private static HashSet<MonoCollisionActor> filter = new HashSet<MonoCollisionActor>();

        private static float ComputeRandomFactor()
        {
            return MathFEx.Remap(0.0f, 1.0f, -1.0f, 1.0f, Engine.SharedMonoRandom.NextFloat());
        }

        private static float ComputeHalfAngle(float MOA)
        {
            return MOA * MOA2Rad * 0.5f;
        }

        private static float ComputeReflectChance(Vector2 incomingDir, Vector2 normal)
        {
            float cos = MathFEx.Clamp(-Vector2.Dot(incomingDir, normal), 0f, 1f);
            
            if (cos >= REFLECT_COS_THRESHOLD)
            {
                return 0f;
            }

            float t = (REFLECT_COS_THRESHOLD - cos) / REFLECT_COS_THRESHOLD;
            return MathFEx.Clamp(MathF.Pow(t, REFLECT_CHANCE_SHARPNESS), 0f, 1f);
        }

        private static OnHitOperations OnHit(RaycastResult raycastResult)
        {
            Debug.WriteLine(raycastResult.ContactPoint);

            return OnHitOperations.NO_OPERATION;
        }

        public static void FireBullet(Vector2 origin, Vector2 direction, float maxDistance, float MOA, int numOfBullets)
        {
            for (int i = 0; i < numOfBullets; i++)
            {
                float randomFactor = ComputeRandomFactor();
                float halfAngle = ComputeHalfAngle(MOA);

                float nextDistance = maxDistance;
                Vector2 nextOrigin = origin;
                Vector2 nextDirection = Vector2Ex.Rotate(direction, halfAngle * randomFactor);

                filter.Clear();
                RaycastParams raycastParams = new RaycastParams(filter, PhysicsFilter.Exclude, PhysicsBroadphaseFilter.All);

                for (int j = 0; j < MAX_REFLECTIONS; j++)
                {
                    RaycastResult raycastResult = PhysicalEngine.Raycast(nextOrigin, nextDirection * nextDistance, raycastParams);
                    if (!raycastResult.Hit)
                    {
                        continue;
                    }

                    OnHitOperations hitResult = OnHit(raycastResult);

                    if (hitResult.HasFlag(OnHitOperations.DESTROY_BULLET))
                    {
                        continue;
                    }

                    if (!hitResult.HasFlag(OnHitOperations.STOP_RELFECTION))
                    {
                        float chance = ComputeReflectChance(nextDirection, raycastResult.Normal);
                        if (!Engine.SharedMonoRandom.Chance(chance))
                        {
                            continue;
                        }

                        nextOrigin = raycastResult.ContactPoint;
                        nextDirection = Vector2Ex.Reflect(nextDirection, raycastResult.Normal);
                        nextDistance = nextDistance * REFLECTION_DISTANCE_DECAY;

                        filter.Clear();
                        filter.Add(raycastResult.MonoCollisionActor);
                    }
                }
            }
        }
    }
}
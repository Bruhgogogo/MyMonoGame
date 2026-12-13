using Microsoft.Xna.Framework;

using MonoEngine;
using MonoEngine.Class;
using MonoEngine.MonoUtils;

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace MyMonoGame.Class
{
    public class BulletManager
    {
        const float MOA2Rad = 0.00029088821f;
        const float Rad2MOA = 3437.7468f;

        public static void FireBullet(Vector2 origin, Vector2 direction, float maxDistance, float MOA, int numOfBullets)
        {
            for (int i = 0; i < numOfBullets; i++)
            {
                float randomFactor = Random.Shared.NextSingle() * 2.0f - 1.0f;
                float halfAngle = MOA * MOA2Rad * 0.5f;

                float nextDistance = maxDistance;
                Vector2 nextOrigin = origin;
                Vector2 nextDirection = Vector2Ex.Rotate(direction, halfAngle * randomFactor);

                HashSet<MonoCollisionActor> filter = new HashSet<MonoCollisionActor>();
                RaycastParams raycastParams = new RaycastParams(filter, PhysicsFilter.Exclude, PhysicsBroadphaseFilter.All);

                for (int j = 0; j < 3; j++)
                {
                    RaycastResult raycastResult = PhysicalEngine.Raycast(nextOrigin, nextDirection * nextDistance, raycastParams);
                    if (!raycastResult.Hit) return;

                    nextOrigin = raycastResult.ContactPoint;
                    nextDirection = Vector2Ex.Reflect(nextDirection, raycastResult.Normal);
                    nextDistance = nextDistance * 0.7f;

                    filter.Clear();
                    filter.Add(raycastResult.MonoCollisionActor);

                    Debug.WriteLine(raycastResult.ContactPoint);
                }
            }
        }
    }
}

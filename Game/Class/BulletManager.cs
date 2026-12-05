using Microsoft.Xna.Framework;

using MonoEngine;
using MonoEngine.MonoUtils;

using System;
using System.Diagnostics;

namespace MyMonoGame.Class
{
    public class BulletManager
    {
        const float MOA2Rad = 0.00029088821f;
        const float Rad2MOA = 3437.7468f;

        public static void FireBullet(Vector2 origin, Vector2 direction, float maxDistance, float MOA, int numOfBullets, RaycastParams raycastParams)
        {
            for (int i = 0; i < numOfBullets; i++)
            {
                float randomFactor = Random.Shared.NextSingle() * 2.0f - 1.0f;
                float halfAngle = MOA * MOA2Rad * 0.5f;
                Vector2 randomedDirection = Vector2Ex.Rotate(direction, halfAngle * randomFactor);

                RaycastResult raycastResult = PhysicalEngine.Raycast(origin, randomedDirection * maxDistance, raycastParams);
                if (!raycastResult.Hit) return;

                Debug.WriteLine(raycastResult.ContactPoint);
            }
        }
    }
}

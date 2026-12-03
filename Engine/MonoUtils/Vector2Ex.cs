using Microsoft.Xna.Framework;
using MonoEngine.Class;
using System;

namespace MonoEngine.MonoUtils
{
    public static class Vector2Ex
    {
        public static readonly Vector2 Up = new Vector2(0.0f, 1.0f);
        public static readonly Vector2 Foward = new Vector2(1.0f, 0.0f);

        public static Vector2 ApplyDeadZone(Vector2 input, float deadZone)
        {
            return new Vector2(
                MathF.Abs(input.X) <= deadZone ? 0f : input.X,
                MathF.Abs(input.Y) <= deadZone ? 0f : input.Y
            );
        }

        public static void ApplyDeadZoneRef(ref Vector2 input, float deadZone)
        {
            input.X = MathF.Abs(input.X) <= deadZone ? 0f : input.X;
            input.Y = MathF.Abs(input.Y) <= deadZone ? 0f : input.Y;
        }

        public static Vector2 MoveToward(Vector2 current, Vector2 target, float maxDistanceDelta)
        {
            Vector2 direction = target - current;
            float distance = direction.Length();

            if (distance <= maxDistanceDelta || distance == 0f)
                return target;

            return current + direction / distance * maxDistanceDelta;
        }

        public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
        {
            float omega = 2f / smoothTime;
            float x = omega * deltaTime;
            float exp = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x);

            Vector2 change = current - target;
            Vector2 originalTo = target;

            if (change.LengthSquared() < 1e-5f)
            {
                currentVelocity = Vector2.Zero;
                return target;
            }

            float maxChange = maxSpeed * smoothTime;
            float changeLength = change.Length();
            if (changeLength > maxChange)
            {
                change = change / changeLength * maxChange;
            }

            target = current - change;
            Vector2 temp = (currentVelocity + omega * change) * deltaTime;
            currentVelocity = (currentVelocity - omega * temp) * exp;
            Vector2 output = target + (change + temp) * exp;

            if (Vector2.Dot(originalTo - current, output - originalTo) > 0f)
            {
                output = originalTo;
                currentVelocity = Vector2.Zero;
            }

            if (Approximately(output, originalTo, 1e-5f))
            {
                output = originalTo;
                currentVelocity = Vector2.Zero;
            }

            return output;
        }

        public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float deltaTime)
        {
            return SmoothDamp(current, target, ref currentVelocity, smoothTime, float.PositiveInfinity, deltaTime);
        }

        public static Vector2 ScreenToWorld(Vector2 screenPos, Camera camera)
        {
            Vector2 offset = screenPos - MonoEngine.ViewportSize * 0.5f;
            return camera.transform.Position + offset / camera.transform.Scale;
        }

        public static Vector2 Lerp(Vector2 a, Vector2 b, float t)
        {
            t = MathHelper.Clamp(t, 0f, 1f);
            return new Vector2(
                a.X + (b.X - a.X) * t,
                a.Y + (b.Y - a.Y) * t
            );
        }

        public static Vector2 InverseLerp(Vector2 a, Vector2 b, Vector2 value)
        {
            Vector2 result = Vector2.Zero;
            if (b.X != a.X)
                result.X = MathHelper.Clamp((value.X - a.X) / (b.X - a.X), 0f, 1f);
            if (b.Y != a.Y)
                result.Y = MathHelper.Clamp((value.Y - a.Y) / (b.Y - a.Y), 0f, 1f);
            return result;
        }

        public static Vector2 Reflect(Vector2 direction, Vector2 normal)
        {
            return direction - 2f * Vector2.Dot(direction, normal) * normal;
        }

        public static Vector2 Rotate(Vector2 vector, float angleRadians)
        {
            float cos = MathF.Cos(angleRadians);
            float sin = MathF.Sin(angleRadians);
            return new Vector2(
                vector.X * cos - vector.Y * sin,
                vector.X * sin + vector.Y * cos
            );
        }

        public static Vector2 RotateAround(Vector2 point, Vector2 pivot, float angleRadians)
        {
            Vector2 dir = point - pivot;
            float cos = MathF.Cos(angleRadians);
            float sin = MathF.Sin(angleRadians);
            return new Vector2(
                pivot.X + dir.X * cos - dir.Y * sin,
                pivot.Y + dir.X * sin + dir.Y * cos
            );
        }

        public static float Angle(Vector2 from, Vector2 to)
        {
            return MathF.Atan2(to.Y - from.Y, to.X - from.X);
        }

        public static float SignedAngle(Vector2 from, Vector2 to)
        {
            return MathF.Atan2(
                from.X * to.Y - from.Y * to.X,
                from.X * to.X + from.Y * to.Y
            );
        }

        public static Vector2 DirectionTo(Vector2 from, Vector2 to)
        {
            Vector2 dir = to - from;
            if (dir != Vector2.Zero)
                dir.Normalize();
            return dir;
        }

        public static Vector2 ClampMagnitude(Vector2 vector, float maxLength)
        {
            float sqrMag = vector.LengthSquared();
            if (sqrMag > maxLength * maxLength)
            {
                float mag = MathF.Sqrt(sqrMag);
                return vector / mag * maxLength;
            }
            return vector;
        }

        public static Vector2 PerpendicularClockwise(Vector2 vector)
        {
            return new Vector2(-vector.Y, vector.X);
        }

        public static Vector2 PerpendicularCounterClockwise(Vector2 vector)
        {
            return new Vector2(vector.Y, -vector.X);
        }

        public static Vector2 Project(Vector2 vector, Vector2 onto)
        {
            float dot = Vector2.Dot(vector, onto);
            float ontoLenSq = onto.LengthSquared();
            if (ontoLenSq == 0f) return Vector2.Zero;
            return onto * (dot / ontoLenSq);
        }

        public static Vector2 Reject(Vector2 vector, Vector2 onto)
        {
            return vector - Project(vector, onto);
        }

        public static Vector2 Midpoint(Vector2 a, Vector2 b)
        {
            return (a + b) * 0.5f;
        }

        public static bool Approximately(Vector2 a, Vector2 b, float tolerance = 1e-5f)
        {
            return Vector2.DistanceSquared(a, b) <= tolerance * tolerance;
        }

        public static Vector2 SmoothStep(Vector2 a, Vector2 b, float t)
        {
            t = MathHelper.Clamp(t, 0f, 1f);
            t = t * t * (3f - 2f * t);
            return new Vector2(
                a.X + (b.X - a.X) * t,
                a.Y + (b.Y - a.Y) * t
            );
        }

        public static Vector2 Abs(Vector2 vector)
        {
            return new Vector2(MathF.Abs(vector.X), MathF.Abs(vector.Y));
        }
    }
}
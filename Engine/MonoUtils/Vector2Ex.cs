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
            {
                return target;
            }

            return current + direction / distance * maxDistanceDelta;
        }

        public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
        {
            float omega = 2f / smoothTime;
            float x = omega * deltaTime;
            float exp = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x);

            Vector2 change = current - target;
            Vector2 originalTo = target;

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
                currentVelocity = (output - originalTo) / deltaTime;
            }

            return output;
        }

        public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float deltaTime)
        {
            return SmoothDamp(current, target, ref currentVelocity, smoothTime, float.PositiveInfinity, deltaTime);
        }

        public static Vector2 Lerp(Vector2 a, Vector2 b, float t)
        {
            return new Vector2(
                a.X + (b.X - a.X) * t,
                a.Y + (b.Y - a.Y) * t
            );
        }

        public static Vector2 InverseLerp(Vector2 a, Vector2 b, Vector2 value)
        {
            Vector2 result = Vector2.Zero;

            if (b.X != a.X)
            {
                result.X = (value.X - a.X) / (b.X - a.X);
            }

            if (b.Y != a.Y)
            {
                result.Y = (value.Y - a.Y) / (b.Y - a.Y);
            }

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
            {
                dir.Normalize();
            }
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
            if (ontoLenSq == 0f)
            {
                return Vector2.Zero;
            }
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

        public static bool Approximately(Vector2 a, Vector2 b, float tolerance = 0.001f)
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

        public static Vector2 EaseSquareIn(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseSquareIn(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseSquareOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseSquareOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseSquareInOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseSquareInOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseQuadIn(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseQuadIn(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseQuadOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseQuadOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseQuadInOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseQuadInOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseCubicIn(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseCubicIn(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseCubicOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseCubicOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseCubicInOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseCubicInOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseSineIn(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseSineIn(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseSineOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseSineOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseSineInOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseSineInOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseBounceIn(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseBounceIn(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseBounceOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseBounceOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseBounceInOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseBounceInOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseElasticIn(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseElasticIn(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseElasticOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseElasticOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 EaseElasticInOut(Vector2 a, Vector2 b, float t)
        {
            {
                t = MathFEx.EaseElasticInOut(t);
                return Lerp(a, b, t);
            }
        }

        public static Vector2 CubicHermite(Vector2 p0, Vector2 p1, Vector2 v0, Vector2 v1, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;

            float h00 = 2f * t3 - 3f * t2 + 1f;
            float h10 = t3 - 2f * t2 + t;
            float h01 = -2f * t3 + 3f * t2;
            float h11 = t3 - t2;

            return h00 * p0 + h10 * v0 + h01 * p1 + h11 * v1;
        }

        public static float PathDuration(Vector2 p0, Vector2 p1, Vector2 v0, Vector2 v1)
        {
            float distance = Vector2.Distance(p0, p1);
            float speedSum = v0.Length() + v1.Length();

            if (speedSum <= 0f)
            {
                return 0f;
            }

            return 2f * distance / speedSum;
        }
    }
}
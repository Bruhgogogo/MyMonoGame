using Microsoft.Xna.Framework;
using MonoEngine.Class;
using System;
using System.Runtime.CompilerServices;

namespace MonoEngine.MonoUtils
{
    /// <summary>
    /// Extension-style math utilities for Vector2, covering dead zones, movement, easing, rotation, and projection helpers.
    /// </summary>
    public static class Vector2Ex
    {
        /// <summary>
        /// A unit vector pointing up (0, 1).
        /// </summary>
        public static readonly Vector2 Up = new Vector2(0.0f, 1.0f);

        /// <summary>
        /// A unit vector pointing forward (1, 0).
        /// </summary>
        public static readonly Vector2 Foward = new Vector2(1.0f, 0.0f);

        /// <summary>
        /// Returns a new vector with each axis snapped to zero when within the specified dead zone.
        /// </summary>
        public static Vector2 ApplyDeadZone(Vector2 input, float deadZone)
        {
            return new Vector2(
                MathF.Abs(input.X) <= deadZone ? 0f : input.X,
                MathF.Abs(input.Y) <= deadZone ? 0f : input.Y
            );
        }

        /// <summary>
        /// Applies the dead zone in-place to the referenced vector.
        /// </summary>
        public static void ApplyDeadZoneRef(ref Vector2 input, float deadZone)
        {
            input.X = MathF.Abs(input.X) <= deadZone ? 0f : input.X;
            input.Y = MathF.Abs(input.Y) <= deadZone ? 0f : input.Y;
        }

        /// <summary>
        /// Moves a vector towards a target by a maximum distance delta.
        /// </summary>
        public static Vector2 MoveToward(Vector2 current, Vector2 target, float maxDistanceDelta)
        {
            Vector2 direction = target - current;
            float distance = direction.Length();

            if (distance <= maxDistanceDelta || distance == 0.0f)
            {
                return target;
            }

            return current + direction / distance * maxDistanceDelta;
        }

        /// <summary>
        /// Smoothly damps a vector towards a target using a spring-damper model.
        /// </summary>
        public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
        {
            float omega = 2.0f / smoothTime;
            float x = omega * deltaTime;
            float exp = 1.0f / (1.0f + x + 0.48f * x * x + 0.235f * x * x * x);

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

            if (Vector2.Dot(originalTo - current, output - originalTo) > 0.0f)
            {
                output = originalTo;
                currentVelocity = (output - originalTo) / deltaTime;
            }

            return output;
        }

        /// <summary>
        /// Smoothly damps a vector towards a target with no maximum speed.
        /// </summary>
        public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float deltaTime)
        {
            return SmoothDamp(current, target, ref currentVelocity, smoothTime, float.PositiveInfinity, deltaTime);
        }

        /// <summary>
        /// Linearly interpolates between two vectors component-wise.
        /// </summary>
        public static Vector2 Lerp(Vector2 a, Vector2 b, float t)
        {
            return new Vector2(
                a.X + (b.X - a.X) * t,
                a.Y + (b.Y - a.Y) * t
            );
        }

        /// <summary>
        /// Returns the normalized interpolation factor of a value between two vectors, per axis.
        /// </summary>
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

        /// <summary>
        /// Reflects a direction vector across a given normal.
        /// </summary>
        public static Vector2 Reflect(Vector2 direction, Vector2 normal)
        {
            return direction - 2.0f * Vector2.Dot(direction, normal) * normal;
        }

        /// <summary>
        /// Rotates a vector by an angle in radians around the origin.
        /// </summary>
        public static Vector2 Rotate(Vector2 vector, float angleRadians)
        {
            float cos = MathF.Cos(angleRadians);
            float sin = MathF.Sin(angleRadians);

            return new Vector2(
                vector.X * cos - vector.Y * sin,
                vector.X * sin + vector.Y * cos
            );
        }

        /// <summary>
        /// Rotates a point around a pivot by an angle in radians.
        /// </summary>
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

        /// <summary>
        /// Returns the angle in radians between two points.
        /// </summary>
        public static float Angle(Vector2 from, Vector2 to)
        {
            return MathF.Atan2(to.Y - from.Y, to.X - from.X);
        }

        /// <summary>
        /// Returns the signed angle in radians from one vector to another.
        /// </summary>
        public static float SignedAngle(Vector2 from, Vector2 to)
        {
            return MathF.Atan2(
                from.X * to.Y - from.Y * to.X,
                from.X * to.X + from.Y * to.Y
            );
        }

        /// <summary>
        /// Returns a normalized direction vector pointing from one position to another.
        /// </summary>
        public static Vector2 DirectionTo(Vector2 from, Vector2 to)
        {
            Vector2 dir = to - from;

            if (dir != Vector2.Zero)
            {
                dir.Normalize();
            }

            return dir;
        }

        /// <summary>
        /// Clamps the magnitude of a vector to a maximum length.
        /// </summary>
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

        /// <summary>
        /// Returns a vector perpendicular to the input, rotated clockwise.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 PerpendicularClockwise(Vector2 vector)
        {
            return new Vector2(-vector.Y, vector.X);
        }

        /// <summary>
        /// Returns a vector perpendicular to the input, rotated counter-clockwise.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 PerpendicularCounterClockwise(Vector2 vector)
        {
            return new Vector2(vector.Y, -vector.X);
        }

        /// <summary>
        /// Projects a vector onto another vector.
        /// </summary>
        public static Vector2 Project(Vector2 vector, Vector2 onto)
        {
            float dot = Vector2.Dot(vector, onto);
            float ontoLenSq = onto.LengthSquared();

            if (ontoLenSq == 0.0f)
            {
                return Vector2.Zero;
            }

            return onto * (dot / ontoLenSq);
        }

        /// <summary>
        /// Returns the rejection component of a vector relative to another vector.
        /// </summary>
        public static Vector2 Reject(Vector2 vector, Vector2 onto)
        {
            return vector - Project(vector, onto);
        }

        /// <summary>
        /// Returns the midpoint between two vectors.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Midpoint(Vector2 a, Vector2 b)
        {
            return (a + b) * 0.5f;
        }

        /// <summary>
        /// Checks whether two vectors are approximately equal within a tolerance.
        /// </summary>
        public static bool Approximately(Vector2 a, Vector2 b, float tolerance = 0.001f)
        {
            return Vector2.DistanceSquared(a, b) <= tolerance * tolerance;
        }

        /// <summary>
        /// Interpolates between two vectors using smooth step easing.
        /// </summary>
        public static Vector2 SmoothStep(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.SmoothStep(t);

            return new Vector2(
                a.X + (b.X - a.X) * t,
                a.Y + (b.Y - a.Y) * t
            );
        }

        /// <summary>
        /// Returns a vector with each component set to its absolute value.
        /// </summary>
        public static Vector2 Abs(Vector2 vector)
        {
            return new Vector2(MathF.Abs(vector.X), MathF.Abs(vector.Y));
        }

        /// <summary>
        /// Interpolates between two vectors using square ease-in.
        /// </summary>
        public static Vector2 EaseSquareIn(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseSquareIn(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using square ease-out.
        /// </summary>
        public static Vector2 EaseSquareOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseSquareOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using square ease-in-out.
        /// </summary>
        public static Vector2 EaseSquareInOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseSquareInOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using quadratic ease-in.
        /// </summary>
        public static Vector2 EaseQuadIn(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseQuadIn(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using quadratic ease-out.
        /// </summary>
        public static Vector2 EaseQuadOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseQuadOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using quadratic ease-in-out.
        /// </summary>
        public static Vector2 EaseQuadInOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseQuadInOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using cubic ease-in.
        /// </summary>
        public static Vector2 EaseCubicIn(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseCubicIn(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using cubic ease-out.
        /// </summary>
        public static Vector2 EaseCubicOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseCubicOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using cubic ease-in-out.
        /// </summary>
        public static Vector2 EaseCubicInOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseCubicInOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using sine ease-in.
        /// </summary>
        public static Vector2 EaseSineIn(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseSineIn(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using sine ease-out.
        /// </summary>
        public static Vector2 EaseSineOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseSineOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using sine ease-in-out.
        /// </summary>
        public static Vector2 EaseSineInOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseSineInOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using bounce ease-in.
        /// </summary>
        public static Vector2 EaseBounceIn(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseBounceIn(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using bounce ease-out.
        /// </summary>
        public static Vector2 EaseBounceOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseBounceOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using bounce ease-in-out.
        /// </summary>
        public static Vector2 EaseBounceInOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseBounceInOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using elastic ease-in.
        /// </summary>
        public static Vector2 EaseElasticIn(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseElasticIn(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using elastic ease-out.
        /// </summary>
        public static Vector2 EaseElasticOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseElasticOut(t);
            return Lerp(a, b, t);
        }

        /// <summary>
        /// Interpolates between two vectors using elastic ease-in-out.
        /// </summary>
        public static Vector2 EaseElasticInOut(Vector2 a, Vector2 b, float t)
        {
            t = MathFEx.EaseElasticInOut(t);
            return Lerp(a, b, t);
        }
    }
}
using System;
using System.Runtime.CompilerServices;

namespace MonoEngine.MonoUtils
{
    /// <summary>
    /// A collection of high-performance float-based math utilities, including clamping, interpolation, easing, and angle helpers.
    /// </summary>
    public static class MathFEx
    {
        /// <summary>
        /// Half of PI, useful for trigonometric shortcuts.
        /// </summary>
        public const float HalfPi = MathF.PI * 0.5f;

        /// <summary>
        /// Degrees-to-radians conversion factor.
        /// </summary>
        public const float Deg2Rad = MathF.PI / 180.0f;

        /// <summary>
        /// Radians-to-degrees conversion factor.
        /// </summary>
        public const float Rad2Deg = 180.0f / MathF.PI;

        /// <summary>
        /// Clamps a value between 0 and 1.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Clamp01(float value)
        {
            return value < 0f ? 0f : (value > 1f ? 1f : value);
        }

        /// <summary>
        /// Clamps a value between the specified minimum and maximum.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Clamp(float value, float min, float max)
        {
            return value < min ? min : (value > max ? max : value);
        }

        /// <summary>
        /// Repeats a value within a specified length, wrapping around like modulo.
        /// </summary>
        public static float Repeat(float t, float length)
        {
            return Clamp(t - (float)Math.Floor(t / length) * length, 0f, length);
        }

        /// <summary>
        /// Moves a value towards a target by a maximum delta.
        /// </summary>
        public static float MoveTowards(float current, float target, float maxDelta)
        {
            if (MathF.Abs(target - current) <= maxDelta)
            {
                return target;
            }

            return current + MathF.Sign(target - current) * maxDelta;
        }

        /// <summary>
        /// Smoothly damps a value towards a target using a spring-damper model.
        /// </summary>
        public static float SmoothDamp(float current, float target, ref float velocity, float smoothTime, float maxSpeed, float deltaTime)
        {
            smoothTime = MathF.Max(0.0001f, smoothTime);
            float omega = 2f / smoothTime;
            float x = omega * deltaTime;
            float exp = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x);
            float change = current - target;
            float maxChange = maxSpeed * smoothTime;
            change = Clamp(change, -maxChange, maxChange);
            float tempTarget = current - change;
            float temp = (velocity + omega * change) * deltaTime;
            velocity = (velocity - omega * temp) * exp;
            float output = tempTarget + (change + temp) * exp;

            if (target - current > 0f == output > target)
            {
                output = target;
                velocity = (output - target) / deltaTime;
            }

            return output;
        }

        /// <summary>
        /// Smoothly damps a value towards a target with no maximum speed.
        /// </summary>
        public static float SmoothDamp(float current, float target, ref float velocity, float smoothTime, float deltaTime)
        {
            return SmoothDamp(current, target, ref velocity, smoothTime, float.PositiveInfinity, deltaTime);
        }

        /// <summary>
        /// Checks if two values are approximately equal within a tolerance.
        /// </summary>
        public static bool Approximately(float a, float b, float epsilon = 1e-5f)
        {
            return MathF.Abs(a - b) < epsilon;
        }

        /// <summary>
        /// Linearly interpolates between two values.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }

        /// <summary>
        /// Returns the normalized position of a value between two bounds.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float InverseLerp(float a, float b, float value)
        {
            if (a != b)
            {
                return (value - a) / (b - a);
            }

            return 0f;
        }

        /// <summary>
        /// Remaps a value from one range to another.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Remap(float iMin, float iMax, float oMin, float oMax, float value)
        {
            float t = (value - iMin) / (iMax - iMin);
            return oMin + (oMax - oMin) * t;
        }

        /// <summary>
        /// Ping-pongs a value between 0 and a specified length.
        /// </summary>
        public static float PingPong(float t, float length)
        {
            t = Repeat(t, length * 2f);
            return length - MathF.Abs(t - length);
        }

        /// <summary>
        /// Quadratic ease-in.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float EaseQuadIn(float t)
        {
            return t * t;
        }

        /// <summary>
        /// Quadratic ease-out.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float EaseQuadOut(float t)
        {
            return t * (2f - t);
        }

        /// <summary>
        /// Quadratic ease-in-out.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float EaseQuadInOut(float t)
        {
            if (t < 0.5f)
            {
                return 2f * t * t;
            }

            return -1f + (4f - 2f * t) * t;
        }

        /// <summary>
        /// Cubic ease-in.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float EaseCubicIn(float t)
        {
            return t * t * t;
        }

        /// <summary>
        /// Cubic ease-out.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float EaseCubicOut(float t)
        {
            float f = t - 1f;
            return f * f * f + 1f;
        }

        /// <summary>
        /// Cubic ease-in-out.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float EaseCubicInOut(float t)
        {
            if (t < 0.5f)
            {
                return 4f * t * t * t;
            }

            float f = 2f * t - 2f;
            return 0.5f * f * f * f + 1f;
        }

        /// <summary>
        /// Sine ease-in.
        /// </summary>
        public static float EaseSineIn(float t)
        {
            return 1f - MathF.Cos(t * HalfPi);
        }

        /// <summary>
        /// Sine ease-out.
        /// </summary>
        public static float EaseSineOut(float t)
        {
            return MathF.Sin(t * HalfPi);
        }

        /// <summary>
        /// Sine ease-in-out.
        /// </summary>
        public static float EaseSineInOut(float t)
        {
            return 0.5f * (1f - MathF.Cos(MathF.PI * t));
        }

        /// <summary>
        /// Bounce ease-in.
        /// </summary>
        public static float EaseBounceIn(float t)
        {
            return 1f - EaseBounceOut(1f - t);
        }

        /// <summary>
        /// Bounce ease-out.
        /// </summary>
        public static float EaseBounceOut(float t)
        {
            if (t < 1f / 2.75f)
            {
                return 7.5625f * t * t;
            }
            else if (t < 2f / 2.75f)
            {
                t -= 1.5f / 2.75f;
                return 7.5625f * t * t + 0.75f;
            }
            else if (t < 2.5f / 2.75f)
            {
                t -= 2.25f / 2.75f;
                return 7.5625f * t * t + 0.9375f;
            }
            else
            {
                t -= 2.625f / 2.75f;
                return 7.5625f * t * t + 0.984375f;
            }
        }

        /// <summary>
        /// Bounce ease-in-out.
        /// </summary>
        public static float EaseBounceInOut(float t)
        {
            if (t < 0.5f)
            {
                return EaseBounceIn(t * 2f) * 0.5f;
            }

            return EaseBounceOut(t * 2f - 1f) * 0.5f + 0.5f;
        }

        /// <summary>
        /// Elastic ease-in.
        /// </summary>
        public static float EaseElasticIn(float t)
        {
            if (t == 0f || t == 1f)
            {
                return t;
            }

            return -MathF.Pow(2f, 10f * (t - 1f)) * MathF.Sin((t - 1.075f) * MathF.Tau / 0.3f);
        }

        /// <summary>
        /// Elastic ease-out.
        /// </summary>
        public static float EaseElasticOut(float t)
        {
            if (t == 0f || t == 1f)
            {
                return t;
            }

            return MathF.Pow(2f, -10f * t) * MathF.Sin((t - 0.075f) * MathF.Tau / 0.3f) + 1f;
        }

        /// <summary>
        /// Elastic ease-in-out.
        /// </summary>
        public static float EaseElasticInOut(float t)
        {
            if (t == 0f || t == 1f)
            {
                return t;
            }

            if (t < 0.5f)
            {
                return -0.5f * MathF.Pow(2f, 20f * t - 10f) * MathF.Sin((20f * t - 11.125f) * MathF.Tau / 0.45f);
            }

            return 0.5f * MathF.Pow(2f, -20f * t + 10f) * MathF.Sin((20f * t - 11.125f) * MathF.Tau / 0.45f) + 1f;
        }

        /// <summary>
        /// Square ease-in (alias of QuadIn).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float EaseSquareIn(float t)
        {
            return t * t;
        }

        /// <summary>
        /// Square ease-out (alias of QuadOut).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float EaseSquareOut(float t)
        {
            return t * (2f - t);
        }

        /// <summary>
        /// Square ease-in-out (alias of QuadInOut).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float EaseSquareInOut(float t)
        {
            if (t < 0.5f)
            {
                return 2f * t * t;
            }

            return -1f + (4f - 2f * t) * t;
        }

        /// <summary>
        /// Smooth step interpolation.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float SmoothStep(float t)
        {
            return t * t * (3f - 2f * t);
        }

        /// <summary>
        /// Alias for SmoothDamp, providing a simpler name for damping.
        /// </summary>
        public static float Damp(float current, float target, ref float velocity, float smoothTime, float deltaTime)
        {
            return SmoothDamp(current, target, ref velocity, smoothTime, deltaTime);
        }

        /// <summary>
        /// Returns the shortest delta angle between two angles in degrees.
        /// </summary>
        public static float DeltaAngle(float from, float to)
        {
            float delta = (to - from) % 360f;

            if (delta > 180f)
            {
                delta -= 360f;
            }
            else if (delta < -180f)
            {
                delta += 360f;
            }

            return delta;
        }

        /// <summary>
        /// Linearly interpolates between two angles in degrees.
        /// </summary>
        public static float AngleLerp(float from, float to, float t)
        {
            float delta = DeltaAngle(from, to);
            return from + delta * t;
        }

        /// <summary>
        /// Moves an angle towards a target angle by a maximum delta.
        /// </summary>
        public static float MoveTowardsAngle(float current, float target, float maxDelta)
        {
            float delta = DeltaAngle(current, target);

            if (MathF.Abs(delta) <= maxDelta)
            {
                return current + delta;
            }

            return current + MathF.Sign(delta) * maxDelta;
        }
    }

    /// <summary>
    /// A double-precision counterpart to MathFEx, providing equivalent math utilities for double-based workflows.
    /// </summary>
    public static class MathEx
    {
        /// <summary>
        /// Half of PI.
        /// </summary>
        public const double HalfPi = Math.PI * 0.5;

        /// <summary>
        /// Degrees-to-radians conversion factor.
        /// </summary>
        public const double Deg2Rad = Math.PI / 180.0;

        /// <summary>
        /// Radians-to-degrees conversion factor.
        /// </summary>
        public const double Rad2Deg = 180.0 / Math.PI;

        /// <summary>
        /// Clamps a value between 0 and 1.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Clamp01(double value)
        {
            return value < 0.0 ? 0.0 : (value > 1.0 ? 1.0 : value);
        }

        /// <summary>
        /// Clamps a value between the specified minimum and maximum.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Clamp(double value, double min, double max)
        {
            return value < min ? min : (value > max ? max : value);
        }

        /// <summary>
        /// Repeats a value within a specified length, wrapping around like modulo.
        /// </summary>
        public static double Repeat(double t, double length)
        {
            return Clamp(t - Math.Floor(t / length) * length, 0.0, length);
        }

        /// <summary>
        /// Moves a value towards a target by a maximum delta.
        /// </summary>
        public static double MoveTowards(double current, double target, double maxDelta)
        {
            if (Math.Abs(target - current) <= maxDelta)
            {
                return target;
            }

            return current + Math.Sign(target - current) * maxDelta;
        }

        /// <summary>
        /// Smoothly damps a value towards a target using a spring-damper model.
        /// </summary>
        public static double SmoothDamp(double current, double target, ref double velocity, double smoothTime, double maxSpeed, double deltaTime)
        {
            smoothTime = Math.Max(0.0001, smoothTime);
            double omega = 2.0 / smoothTime;
            double x = omega * deltaTime;
            double exp = 1.0 / (1.0 + x + 0.48 * x * x + 0.235 * x * x * x);
            double change = current - target;
            double maxChange = maxSpeed * smoothTime;
            change = Clamp(change, -maxChange, maxChange);
            double tempTarget = current - change;
            double temp = (velocity + omega * change) * deltaTime;
            velocity = (velocity - omega * temp) * exp;
            double output = tempTarget + (change + temp) * exp;

            if ((target - current > 0.0) == (output > target))
            {
                output = target;
                velocity = 0.0;
            }

            if (Approximately(output, target, 1e-5))
            {
                output = target;
                velocity = 0.0;
            }

            return output;
        }

        /// <summary>
        /// Smoothly damps a value towards a target with no maximum speed.
        /// </summary>
        public static double SmoothDamp(double current, double target, ref double velocity, double smoothTime, double deltaTime)
        {
            return SmoothDamp(current, target, ref velocity, smoothTime, double.PositiveInfinity, deltaTime);
        }

        /// <summary>
        /// Alias for SmoothDamp, providing a simpler name for damping.
        /// </summary>
        public static double Damp(double current, double target, ref double velocity, double smoothTime, double deltaTime)
        {
            return SmoothDamp(current, target, ref velocity, smoothTime, deltaTime);
        }

        /// <summary>
        /// Checks if two values are approximately equal within a tolerance.
        /// </summary>
        public static bool Approximately(double a, double b, double epsilon = 1e-5)
        {
            return Math.Abs(a - b) < epsilon;
        }

        /// <summary>
        /// Linearly interpolates between two values.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Lerp(double a, double b, double t)
        {
            return a + (b - a) * t;
        }

        /// <summary>
        /// Returns the normalized position of a value between two bounds.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double InverseLerp(double a, double b, double value)
        {
            if (a != b)
            {
                return (value - a) / (b - a);
            }

            return 0.0;
        }

        /// <summary>
        /// Remaps a value from one range to another.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Remap(double iMin, double iMax, double oMin, double oMax, double value)
        {
            double t = (value - iMin) / (iMax - iMin);
            return oMin + (oMax - oMin) * t;
        }

        /// <summary>
        /// Ping-pongs a value between 0 and a specified length.
        /// </summary>
        public static double PingPong(double t, double length)
        {
            t = Repeat(t, length * 2.0);
            return length - Math.Abs(t - length);
        }
        
        /// <summary>
        /// Quadratic ease-in.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double EaseQuadIn(double t)
        {
            return t * t;
        }

        /// <summary>
        /// Quadratic ease-out.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double EaseQuadOut(double t)
        {
            return t * (2.0 - t);
        }

        /// <summary>
        /// Quadratic ease-in-out.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double EaseQuadInOut(double t)
        {
            if (t < 0.5)
            {
                return 2.0 * t * t;
            }

            return -1.0 + (4.0 - 2.0 * t) * t;
        }

        /// <summary>
        /// Cubic ease-in.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double EaseCubicIn(double t)
        {
            return t * t * t;
        }

        /// <summary>
        /// Cubic ease-out.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double EaseCubicOut(double t)
        {
            double f = t - 1.0;
            return f * f * f + 1.0;
        }

        /// <summary>
        /// Cubic ease-in-out.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double EaseCubicInOut(double t)
        {
            if (t < 0.5)
            {
                return 4.0 * t * t * t;
            }

            double f = 2.0 * t - 2.0;
            return 0.5 * f * f * f + 1.0;
        }

        /// <summary>
        /// Sine ease-in.
        /// </summary>
        public static double EaseSineIn(double t)
        {
            return 1.0 - Math.Cos(t * HalfPi);
        }

        /// <summary>
        /// Sine ease-out.
        /// </summary>
        public static double EaseSineOut(double t)
        {
            return Math.Sin(t * HalfPi);
        }

        /// <summary>
        /// Sine ease-in-out.
        /// </summary>
        public static double EaseSineInOut(double t)
        {
            return 0.5 * (1.0 - Math.Cos(Math.PI * t));
        }

        /// <summary>
        /// Bounce ease-in.
        /// </summary>
        public static double EaseBounceIn(double t)
        {
            return 1.0 - EaseBounceOut(1.0 - t);
        }

        /// <summary>
        /// Bounce ease-out.
        /// </summary>
        public static double EaseBounceOut(double t)
        {
            if (t < 1.0 / 2.75)
            {
                return 7.5625 * t * t;
            }
            else if (t < 2.0 / 2.75)
            {
                t -= 1.5 / 2.75;
                return 7.5625 * t * t + 0.75;
            }
            else if (t < 2.5 / 2.75)
            {
                t -= 2.25 / 2.75;
                return 7.5625 * t * t + 0.9375;
            }
            else
            {
                t -= 2.625 / 2.75;
                return 7.5625 * t * t + 0.984375;
            }
        }

        /// <summary>
        /// Bounce ease-in-out.
        /// </summary>
        public static double EaseBounceInOut(double t)
        {
            if (t < 0.5)
            {
                return EaseBounceIn(t * 2.0) * 0.5;
            }

            return EaseBounceOut(t * 2.0 - 1.0) * 0.5 + 0.5;
        }

        /// <summary>
        /// Elastic ease-in.
        /// </summary>
        public static double EaseElasticIn(double t)
        {
            if (t == 0.0 || t == 1.0)
            {
                return t;
            }

            return -Math.Pow(2.0, 10.0 * (t - 1.0)) * Math.Sin((t - 1.075) * Math.Tau / 0.3);
        }

        /// <summary>
        /// Elastic ease-out.
        /// </summary>
        public static double EaseElasticOut(double t)
        {
            if (t == 0.0 || t == 1.0)
            {
                return t;
            }

            return Math.Pow(2.0, -10.0 * t) * Math.Sin((t - 0.075) * Math.Tau / 0.3) + 1.0;
        }

        /// <summary>
        /// Elastic ease-in-out.
        /// </summary>
        public static double EaseElasticInOut(double t)
        {
            if (t == 0.0 || t == 1.0)
            {
                return t;
            }

            if (t < 0.5)
            {
                return -0.5 * Math.Pow(2.0, 20.0 * t - 10.0) * Math.Sin((20.0 * t - 11.125) * Math.Tau / 0.45);
            }

            return 0.5 * Math.Pow(2.0, -20.0 * t + 10.0) * Math.Sin((20.0 * t - 11.125) * Math.Tau / 0.45) + 1.0;
        }

        /// <summary>
        /// Square ease-in (alias of QuadIn).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double EaseSquareIn(double t)
        {
            return t * t;
        }

        /// <summary>
        /// Square ease-out (alias of QuadOut).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double EaseSquareOut(double t)
        {
            return t * (2.0 - t);
        }

        /// <summary>
        /// Square ease-in-out (alias of QuadInOut).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double EaseSquareInOut(double t)
        {
            if (t < 0.5)
            {
                return 2.0 * t * t;
            }

            return -1.0 + (4.0 - 2.0 * t) * t;
        }

        /// <summary>
        /// Smooth step interpolation.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double SmoothStep(double t)
        {
            return t * t * (3.0 - 2.0 * t);
        }

        /// <summary>
        /// Returns the shortest delta angle between two angles in degrees.
        /// </summary>
        public static double DeltaAngle(double from, double to)
        {
            double delta = (to - from) % 360.0;

            if (delta > 180.0)
            {
                delta -= 360.0;
            }
            else if (delta < -180.0)
            {
                delta += 360.0;
            }

            return delta;
        }

        /// <summary>
        /// Linearly interpolates between two angles in degrees.
        /// </summary>
        public static double AngleLerp(double from, double to, double t)
        {
            double delta = DeltaAngle(from, to);
            return from + delta * t;
        }

        /// <summary>
        /// Moves an angle towards a target angle by a maximum delta.
        /// </summary>
        public static double MoveTowardsAngle(double current, double target, double maxDelta)
        {
            double delta = DeltaAngle(current, target);

            if (Math.Abs(delta) <= maxDelta)
            {
                return current + delta;
            }

            return current + Math.Sign(delta) * maxDelta;
        }
    }
}
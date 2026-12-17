using Microsoft.Xna.Framework;

using MonoGame.Extended;

using System;

namespace MonoEngine.MonoUtils
{
    /// <summary>
    /// A seeded random utility wrapper providing common random value generators for MonoGame.
    /// </summary>
    public sealed class MonoRandom
    {
        private Random random;

        /// <summary>
        /// Gets the seed used to initialize this random instance.
        /// </summary>
        public int seed { get; private set; }

        private static int MixSeed(int seed)
        {
            unchecked
            {
                uint x = (uint)seed;
                x ^= x >> 16;
                x *= 0x7feb352d;
                x ^= x >> 15;
                x *= 0x846ca68b;
                x ^= x >> 16;
                return (int)x;
            }
        }

        /// <summary>
        /// Creates a new MonoRandom instance using a time-based seed with a simple mix compute.
        /// </summary>
        public MonoRandom()
        {
            seed = MixSeed(Environment.TickCount);
            random = new Random(seed);
        }

        /// <summary>
        /// Creates a new MonoRandom instance using the specified seed.
        /// </summary>
        /// <param name="seed">The seed value.</param>
        public MonoRandom(int seed)
        {
            this.seed = seed;
            random = new Random(seed);
        }

        /// <summary>
        /// Creates a copy of this MonoRandom instance with the same seed. Not include the Random's internel state.
        /// </summary>
        public MonoRandom Fork()
        {
            return new MonoRandom(seed);
        }

        /// <summary>
        /// Returns a random float between 0.0 and 1.0.
        /// </summary>
        public float NextFloat()
        {
            return random.NextSingle();
        }

        /// <summary>
        /// Returns a random float in the specified range.
        /// </summary>
        public float NextFloat(float min, float max)
        {
            if (min > max)
            {
                (min, max) = (max, min);
            }

            return MathFEx.Remap(0.0f, 1.0f, min, max, random.NextSingle());
        }

        /// <summary>
        /// Returns a random double between 0.0 and 1.0.
        /// </summary>
        public double NextDouble()
        {
            return random.NextDouble();
        }

        /// <summary>
        /// Returns a random double in the specified range.
        /// </summary>
        public double NextDouble(double min, double max)
        {
            if (min > max)
            {
                (min, max) = (max, min);
            }

            return MathEx.Remap(0.0, 1.0, min, max, random.NextDouble());
        }

        /// <summary>
        /// Returns a random integer in the specified range. [min-max] INCLUDE MAX!
        /// </summary>
        public int NextInteger(int min, int max)
        {
            if (min > max)
            {
                (min, max) = (max, min);
            }

            return random.Next(min, max + 1);
        }

        /// <summary>
        /// Returns a random boolean value, has 50% chance to be true or false, use random float inside.
        /// </summary>
        public bool NextBool()
        {
            return random.NextSingle() < 0.5f;
        }

        /// <summary>
        /// Returns a random boolean value, has 50% chance to be true or false, use random double inside.
        /// </summary>
        public bool NextBoolDouble()
        {
            return random.NextDouble() < 0.5;
        }

        /// <summary>
        /// Returns true with the specified probability (0.0–1.0).
        /// </summary>
        public bool Chance(float probability)
        {
            return random.NextSingle() < probability;
        }

        /// <summary>
        /// Returns true with the specified probability (0.0–1.0).
        /// </summary>
        public bool Chance(double probability)
        {
            return random.NextDouble() < probability;
        }

        /// <summary>
        /// Returns a random normalized 2D vector.
        /// </summary>
        public Vector2 NextUnitVector()
        {
            random.NextUnitVector(out Vector2 unitVector);
            return unitVector;
        }
    }
}
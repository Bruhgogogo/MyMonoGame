using Microsoft.Xna.Framework;

using MonoGame.Extended;

using System;

namespace MonoEngine.MonoUtils
{
    public sealed class MonoRandom
    {
        private Random random;

        public int seed { get; private set; }

        public MonoRandom()
        {
            seed = Environment.TickCount;
            random = new Random(seed);
        }

        public MonoRandom(int seed)
        {
            this.seed = seed;
            random = new Random(seed);
        }

        public MonoRandom Clone()
        {
            return new MonoRandom(seed);
        }

        public float NextFloat()
        {
            return random.NextSingle();
        }

        public float NextFloat(float min, float max)
        {
            return MathFEx.Remap(0.0f, 1.0f, min, max, random.NextSingle());
        }

        public double NextDouble()
        {
            return random.NextDouble();
        }

        public double NextDouble(double min, double max)
        {
            return MathEx.Remap(0.0, 1.0, min, max, random.NextDouble());
        }

        public int NextInteger(int min, int max)
        {
            return random.Next(min, max);
        }

        public bool NextBool()
        {
            return random.NextDouble() < 0.5;
        }

        public bool Chance(float probability)
        {
            return random.NextSingle() <= probability;
        }

        public bool Chance(double probability)
        {
            return random.NextDouble() <= probability;
        }

        public Vector2 NextUnitVector()
        {
            random.NextUnitVector(out Vector2 unitVector);
            return unitVector;
        }
    }
}
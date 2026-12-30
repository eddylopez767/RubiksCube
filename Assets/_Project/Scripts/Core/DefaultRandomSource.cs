using System;

namespace RubiksCube.Core
{
    public sealed class DefaultRandomSource : IRandomSource
    {
        private readonly Random _random;

        public DefaultRandomSource() => _random = new Random();
        public DefaultRandomSource(int seed) => _random = new Random(seed);

        public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
    }
}
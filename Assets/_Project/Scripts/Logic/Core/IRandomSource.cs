using System;

namespace NostaljiKapisi.Logic
{
    /// <summary>Injectable randomness so game rules are deterministic in tests.</summary>
    public interface IRandomSource
    {
        /// <summary>Returns an integer in [0, maxExclusive).</summary>
        int Next(int maxExclusive);

        /// <summary>Returns a value in [0, 1).</summary>
        double NextDouble();
    }

    public sealed class SystemRandomSource : IRandomSource
    {
        readonly Random _random;

        public SystemRandomSource() { _random = new Random(); }
        public SystemRandomSource(int seed) { _random = new Random(seed); }

        public int Next(int maxExclusive) => _random.Next(maxExclusive);
        public double NextDouble() => _random.NextDouble();
    }
}

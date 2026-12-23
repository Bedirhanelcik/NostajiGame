using NostaljiKapisi.Logic;

namespace NostaljiKapisi.Tests
{
    /// <summary>Random source that replays a fixed sequence (wrapping), for deterministic tests.</summary>
    public sealed class SequenceRandom : IRandomSource
    {
        readonly int[] _values;
        int _index;

        public SequenceRandom(params int[] values) { _values = values.Length == 0 ? new[] { 0 } : values; }

        public int Next(int maxExclusive)
        {
            int v = _values[_index++ % _values.Length];
            return ((v % maxExclusive) + maxExclusive) % maxExclusive;
        }

        public double NextDouble() => Next(1000) / 1000.0;
    }
}

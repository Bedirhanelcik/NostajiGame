using System;
using System.Collections.Generic;

namespace NostaljiKapisi.Logic.Runner
{
    public enum ObstacleKind
    {
        None,
        /// <summary>Low barrier: jump over it.</summary>
        Low,
        /// <summary>Overhead beam: slide under it.</summary>
        High,
        /// <summary>Full block (data tower debris, giant key): must change lane.</summary>
        Block,
    }

    public sealed class RunnerRow
    {
        public readonly ObstacleKind[] Lanes;
        public RunnerRow(ObstacleKind[] lanes) { Lanes = lanes; }
        public bool IsPassable(int lane) => Lanes[lane] != ObstacleKind.Block;
    }

    /// <summary>
    /// Produces obstacle rows for the pooled road segments. Rows are spaced so the player can
    /// move at most one lane between consecutive rows; every row keeps a passable lane that is
    /// reachable from the previous row, so every sequence has a guaranteed route.
    /// </summary>
    public sealed class RunnerPatternGenerator
    {
        readonly int _laneCount;
        readonly IRandomSource _random;
        bool[] _reachable;

        public RunnerPatternGenerator(int laneCount, IRandomSource random)
        {
            if (laneCount < 1) throw new ArgumentOutOfRangeException(nameof(laneCount));
            _laneCount = laneCount;
            _random = random ?? throw new ArgumentNullException(nameof(random));
            Reset();
        }

        /// <summary>Call when the player respawns; all lanes become reachable again.</summary>
        public void Reset()
        {
            _reachable = new bool[_laneCount];
            for (int i = 0; i < _laneCount; i++) _reachable[i] = true;
        }

        /// <param name="density">Chance (0..1) that a lane gets an obstacle.</param>
        public RunnerRow Next(float density)
        {
            var lanes = new ObstacleKind[_laneCount];
            for (int i = 0; i < _laneCount; i++)
            {
                if (_random.NextDouble() >= density) continue;
                int kind = _random.Next(3);
                lanes[i] = kind == 0 ? ObstacleKind.Low : kind == 1 ? ObstacleKind.High : ObstacleKind.Block;
            }

            var candidates = ReachableFrom(_reachable);
            bool ok = false;
            foreach (int lane in candidates)
                if (lanes[lane] != ObstacleKind.Block) { ok = true; break; }

            if (!ok)
            {
                int open = candidates[_random.Next(candidates.Count)];
                lanes[open] = _random.Next(2) == 0 ? ObstacleKind.None : ObstacleKind.Low;
            }

            var next = new bool[_laneCount];
            foreach (int lane in candidates) next[lane] = lanes[lane] != ObstacleKind.Block;
            _reachable = next;
            return new RunnerRow(lanes);
        }

        List<int> ReachableFrom(bool[] reachable)
        {
            var result = new List<int>();
            for (int lane = 0; lane < _laneCount; lane++)
            {
                bool r = reachable[lane]
                         || (lane > 0 && reachable[lane - 1])
                         || (lane < _laneCount - 1 && reachable[lane + 1]);
                if (r) result.Add(lane);
            }
            return result;
        }
    }
}

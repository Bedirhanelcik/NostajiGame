using System;
using System.Collections.Generic;

namespace NostaljiKapisi.Logic.BlockPuzzle
{
    /// <summary>Deals a new hand of pieces. Guarantees at least one piece fits the current grid.</summary>
    public sealed class PieceGenerator
    {
        readonly IReadOnlyList<BlockShape> _shapes;
        readonly IRandomSource _random;

        public PieceGenerator(IReadOnlyList<BlockShape> shapes, IRandomSource random)
        {
            if (shapes == null || shapes.Count == 0) throw new ArgumentException("No shapes", nameof(shapes));
            _shapes = shapes;
            _random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public BlockShape[] Deal(BlockGrid grid, int count)
        {
            var hand = new BlockShape[count];
            bool anyFits = false;
            for (int i = 0; i < count; i++)
            {
                hand[i] = PickWeighted(_shapes);
                anyFits |= grid.CanPlaceAnywhere(hand[i]);
            }
            if (anyFits) return hand;

            var fitting = new List<BlockShape>();
            foreach (var s in _shapes)
                if (grid.CanPlaceAnywhere(s)) fitting.Add(s);
            if (fitting.Count == 0)
                throw new InvalidOperationException("No shape in the library fits the grid.");

            hand[_random.Next(count)] = PickWeighted(fitting);
            return hand;
        }

        BlockShape PickWeighted(IReadOnlyList<BlockShape> pool)
        {
            int total = 0;
            foreach (var s in pool) total += s.Weight;
            int roll = _random.Next(total);
            foreach (var s in pool)
            {
                if (roll < s.Weight) return s;
                roll -= s.Weight;
            }
            return pool[pool.Count - 1];
        }
    }
}

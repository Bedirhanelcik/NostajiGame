using System;
using System.Collections.Generic;

namespace NostaljiKapisi.Logic.BlockPuzzle
{
    /// <summary>
    /// An immutable polyomino. Pieces cannot be rotated, so every orientation is its own shape.
    /// Cells are normalised so the top-left of the bounding box is (0,0).
    /// </summary>
    public sealed class BlockShape
    {
        public string Id { get; }
        public IReadOnlyList<GridPos> Cells { get; }
        public int Width { get; }
        public int Height { get; }
        /// <summary>Relative spawn weight used by the piece generator.</summary>
        public int Weight { get; }

        public BlockShape(string id, IEnumerable<GridPos> cells, int weight = 1)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("Shape id required", nameof(id));
            if (weight <= 0) throw new ArgumentOutOfRangeException(nameof(weight));

            var list = new List<GridPos>(cells);
            if (list.Count == 0) throw new ArgumentException("Shape needs at least one cell", nameof(cells));

            int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
            foreach (var c in list)
            {
                minX = Math.Min(minX, c.X); minY = Math.Min(minY, c.Y);
                maxX = Math.Max(maxX, c.X); maxY = Math.Max(maxY, c.Y);
            }

            var normalised = new List<GridPos>(list.Count);
            var seen = new HashSet<GridPos>();
            foreach (var c in list)
            {
                var n = new GridPos(c.X - minX, c.Y - minY);
                if (!seen.Add(n)) throw new ArgumentException("Duplicate cell " + n + " in shape " + id);
                normalised.Add(n);
            }

            Id = id;
            Cells = normalised;
            Width = maxX - minX + 1;
            Height = maxY - minY + 1;
            Weight = weight;
        }

        /// <summary>
        /// Builds a shape from rows of text: 'X' (or '#') is a filled cell, anything else is empty.
        /// Rows are separated by '/' or newlines, e.g. "XX/X.".
        /// </summary>
        public static BlockShape Parse(string id, string pattern, int weight = 1)
        {
            var rows = pattern.Replace("\r", "").Split(new[] { '/', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var cells = new List<GridPos>();
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                    if (rows[y][x] == 'X' || rows[y][x] == '#')
                        cells.Add(new GridPos(x, y));
            return new BlockShape(id, cells, weight);
        }

        public override string ToString() => Id;
    }
}

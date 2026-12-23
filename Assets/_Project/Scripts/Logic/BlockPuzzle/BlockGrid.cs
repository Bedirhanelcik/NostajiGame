using System;
using System.Collections.Generic;

namespace NostaljiKapisi.Logic.BlockPuzzle
{
    /// <summary>Rows and columns that a placement completes.</summary>
    public sealed class LineClear
    {
        public static readonly LineClear None = new LineClear(Array.Empty<int>(), Array.Empty<int>());

        public IReadOnlyList<int> Rows { get; }
        public IReadOnlyList<int> Columns { get; }
        public int LineCount => Rows.Count + Columns.Count;

        public LineClear(IReadOnlyList<int> rows, IReadOnlyList<int> columns)
        {
            Rows = rows;
            Columns = columns;
        }
    }

    /// <summary>Square occupancy grid. Full rows AND columns are cleared simultaneously.</summary>
    public sealed class BlockGrid
    {
        readonly bool[] _cells;

        public int Size { get; }

        public BlockGrid(int size)
        {
            if (size <= 0) throw new ArgumentOutOfRangeException(nameof(size));
            Size = size;
            _cells = new bool[size * size];
        }

        public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Size && y < Size;

        public bool IsFilled(int x, int y)
        {
            if (!InBounds(x, y)) throw new ArgumentOutOfRangeException("(" + x + "," + y + ")");
            return _cells[y * Size + x];
        }

        public void SetFilled(int x, int y, bool filled)
        {
            if (!InBounds(x, y)) throw new ArgumentOutOfRangeException("(" + x + "," + y + ")");
            _cells[y * Size + x] = filled;
        }

        public int FilledCount
        {
            get
            {
                int n = 0;
                foreach (var c in _cells) if (c) n++;
                return n;
            }
        }

        public void Clear() { Array.Clear(_cells, 0, _cells.Length); }

        /// <summary>True when every cell of the shape lands inside the grid on an empty cell.</summary>
        public bool CanPlace(BlockShape shape, GridPos origin)
        {
            foreach (var c in shape.Cells)
            {
                int x = origin.X + c.X, y = origin.Y + c.Y;
                if (!InBounds(x, y) || _cells[y * Size + x]) return false;
            }
            return true;
        }

        public bool CanPlaceAnywhere(BlockShape shape)
        {
            for (int y = 0; y <= Size - shape.Height; y++)
                for (int x = 0; x <= Size - shape.Width; x++)
                    if (CanPlace(shape, new GridPos(x, y))) return true;
            return false;
        }

        /// <summary>Lines that would be completed by this placement (for the drag preview glow). Does not mutate.</summary>
        public LineClear PredictClears(BlockShape shape, GridPos origin)
        {
            if (!CanPlace(shape, origin)) return LineClear.None;
            var added = new HashSet<int>();
            foreach (var c in shape.Cells) added.Add((origin.Y + c.Y) * Size + origin.X + c.X);
            return FindFullLines(i => _cells[i] || added.Contains(i));
        }

        /// <summary>Places the shape and clears completed lines. Throws if the placement is invalid.</summary>
        public LineClear Place(BlockShape shape, GridPos origin)
        {
            if (!CanPlace(shape, origin))
                throw new InvalidOperationException("Cannot place " + shape.Id + " at " + origin);

            foreach (var c in shape.Cells)
                _cells[(origin.Y + c.Y) * Size + origin.X + c.X] = true;

            var clear = FindFullLines(i => _cells[i]);
            foreach (int row in clear.Rows)
                for (int x = 0; x < Size; x++) _cells[row * Size + x] = false;
            foreach (int col in clear.Columns)
                for (int y = 0; y < Size; y++) _cells[y * Size + col] = false;
            return clear;
        }

        LineClear FindFullLines(Func<int, bool> filled)
        {
            var rows = new List<int>();
            var cols = new List<int>();
            for (int y = 0; y < Size; y++)
            {
                bool full = true;
                for (int x = 0; x < Size && full; x++) full = filled(y * Size + x);
                if (full) rows.Add(y);
            }
            for (int x = 0; x < Size; x++)
            {
                bool full = true;
                for (int y = 0; y < Size && full; y++) full = filled(y * Size + x);
                if (full) cols.Add(x);
            }
            return rows.Count == 0 && cols.Count == 0 ? LineClear.None : new LineClear(rows, cols);
        }
    }
}

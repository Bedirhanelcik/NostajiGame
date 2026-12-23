using System;
using System.Collections.Generic;

namespace NostaljiKapisi.Logic.BlockPuzzle
{
    /// <summary>What happened on a successful placement — drives score popups, particles and sounds.</summary>
    public sealed class PlacementOutcome
    {
        public int CellsPlaced;
        public LineClear Cleared;
        public int Streak;
        public float Multiplier;
        public int PointsGained;
        public bool HandRefilled;
        public MiniGameState StateAfter;
    }

    /// <summary>Full Block Universe rules: hand of pieces, scoring with combo streaks, win/lose.</summary>
    public sealed class BlockPuzzleGame
    {
        readonly BlockPuzzleRules _rules;
        readonly PieceGenerator _generator;
        readonly BlockShape[] _hand;

        public BlockGrid Grid { get; }
        public int Score { get; private set; }
        public int Streak { get; private set; }
        public MiniGameState State { get; private set; }
        public BlockPuzzleRules Rules => _rules;
        public IReadOnlyList<BlockShape> Hand => _hand;

        /// <summary>0..1 progress toward the target score (for the top progress bar).</summary>
        public float Progress => Math.Min(1f, Score / (float)_rules.TargetScore);

        public BlockPuzzleGame(BlockPuzzleRules rules, IRandomSource random, IReadOnlyList<BlockShape> shapes = null)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _generator = new PieceGenerator(shapes ?? ShapeLibrary.Default, random);
            _hand = new BlockShape[rules.HandSize];
            Grid = new BlockGrid(rules.GridSize);
            Restart();
        }

        public void Restart()
        {
            Grid.Clear();
            Score = 0;
            Streak = 0;
            State = MiniGameState.Playing;
            DealHand();
        }

        public bool CanPlace(int handIndex, GridPos origin)
        {
            if (State != MiniGameState.Playing) return false;
            if (handIndex < 0 || handIndex >= _hand.Length || _hand[handIndex] == null) return false;
            return Grid.CanPlace(_hand[handIndex], origin);
        }

        public LineClear PreviewClears(int handIndex, GridPos origin) =>
            CanPlace(handIndex, origin) ? Grid.PredictClears(_hand[handIndex], origin) : LineClear.None;

        /// <summary>Returns null when the placement is not allowed.</summary>
        public PlacementOutcome TryPlace(int handIndex, GridPos origin)
        {
            if (!CanPlace(handIndex, origin)) return null;

            var shape = _hand[handIndex];
            _hand[handIndex] = null;
            var cleared = Grid.Place(shape, origin);

            int lines = cleared.LineCount;
            Streak = lines > 0 ? Streak + 1 : 0;
            float multiplier = lines > 0 ? _rules.ComboMultiplier(Streak) : 1f;
            int linePoints = (int)Math.Round(_rules.LinePoints(lines) * multiplier, MidpointRounding.AwayFromZero);
            int gained = shape.Cells.Count * _rules.PointsPerCell + linePoints;
            Score += gained;

            bool refilled = false;
            if (Score >= _rules.TargetScore)
            {
                State = MiniGameState.Won;
            }
            else
            {
                if (IsHandEmpty())
                {
                    DealHand();
                    refilled = true;
                }
                if (!AnyHandPieceFits()) State = MiniGameState.Lost;
            }

            return new PlacementOutcome
            {
                CellsPlaced = shape.Cells.Count,
                Cleared = cleared,
                Streak = Streak,
                Multiplier = multiplier,
                PointsGained = gained,
                HandRefilled = refilled,
                StateAfter = State,
            };
        }

        void DealHand()
        {
            var dealt = _generator.Deal(Grid, _hand.Length);
            Array.Copy(dealt, _hand, _hand.Length);
        }

        bool IsHandEmpty()
        {
            foreach (var s in _hand) if (s != null) return false;
            return true;
        }

        bool AnyHandPieceFits()
        {
            foreach (var s in _hand)
                if (s != null && Grid.CanPlaceAnywhere(s)) return true;
            return false;
        }
    }
}

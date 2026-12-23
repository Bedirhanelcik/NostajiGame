using NUnit.Framework;
using NostaljiKapisi.Logic;
using NostaljiKapisi.Logic.BlockPuzzle;

namespace NostaljiKapisi.Tests
{
    public class BlockGridTests
    {
        static readonly BlockShape Dot = BlockShape.Parse("dot", "X");
        static readonly BlockShape Line8 = BlockShape.Parse("line8", "XXXXXXXX");

        [Test]
        public void Parse_NormalisesAndMeasuresShape()
        {
            var s = BlockShape.Parse("corner", ".X/XX");
            Assert.AreEqual(2, s.Width);
            Assert.AreEqual(2, s.Height);
            Assert.AreEqual(3, s.Cells.Count);
        }

        [Test]
        public void CanPlace_RejectsOutOfBoundsAndOverlap()
        {
            var grid = new BlockGrid(8);
            var sq = BlockShape.Parse("sq", "XX/XX");
            Assert.IsTrue(grid.CanPlace(sq, new GridPos(6, 6)));
            Assert.IsFalse(grid.CanPlace(sq, new GridPos(7, 6)));
            Assert.IsFalse(grid.CanPlace(sq, new GridPos(-1, 0)));
            grid.SetFilled(7, 7, true);
            Assert.IsFalse(grid.CanPlace(sq, new GridPos(6, 6)));
        }

        [Test]
        public void Place_FullRowIsCleared()
        {
            var grid = new BlockGrid(8);
            var clear = grid.Place(Line8, new GridPos(0, 3));
            Assert.AreEqual(1, clear.LineCount);
            Assert.AreEqual(3, clear.Rows[0]);
            Assert.AreEqual(0, grid.FilledCount);
        }

        [Test]
        public void Place_RowAndColumnClearedTogetherIncludingSharedCell()
        {
            var grid = new BlockGrid(8);
            for (int i = 0; i < 8; i++)
            {
                if (i != 4) grid.SetFilled(i, 2, true); // row 2 missing (4,2)
                if (i != 2) grid.SetFilled(4, i, true); // column 4 missing (4,2)
            }
            grid.SetFilled(0, 0, true); // unrelated cell survives

            var clear = grid.Place(Dot, new GridPos(4, 2));

            Assert.AreEqual(2, clear.LineCount);
            Assert.AreEqual(1, grid.FilledCount);
            Assert.IsTrue(grid.IsFilled(0, 0));
        }

        [Test]
        public void PredictClears_DoesNotMutate()
        {
            var grid = new BlockGrid(8);
            for (int x = 0; x < 7; x++) grid.SetFilled(x, 0, true);
            var prediction = grid.PredictClears(Dot, new GridPos(7, 0));
            Assert.AreEqual(1, prediction.LineCount);
            Assert.AreEqual(7, grid.FilledCount);
            Assert.AreEqual(0, grid.PredictClears(Dot, new GridPos(0, 0)).LineCount, "occupied => no prediction");
        }

        [Test]
        public void CanPlaceAnywhere_FalseWhenNoRoom()
        {
            var grid = new BlockGrid(8);
            // Checkerboard leaves no 2 adjacent empty cells.
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    grid.SetFilled(x, y, (x + y) % 2 == 0);
            Assert.IsFalse(grid.CanPlaceAnywhere(BlockShape.Parse("l2", "XX")));
            Assert.IsTrue(grid.CanPlaceAnywhere(Dot));
        }
    }

    public class BlockScoringTests
    {
        [TestCase(0, 0)]
        [TestCase(1, 100)]
        [TestCase(2, 300)]
        [TestCase(3, 600)]
        [TestCase(4, 1000)]
        [TestCase(5, 1400)]
        public void LinePoints_FollowTable(int lines, int expected)
        {
            Assert.AreEqual(expected, new BlockPuzzleRules().LinePoints(lines));
        }

        [TestCase(1, 1.0)]
        [TestCase(2, 1.5)]
        [TestCase(3, 2.0)]
        [TestCase(4, 2.5)]
        [TestCase(5, 3.0)]
        [TestCase(12, 3.0)]
        public void ComboMultiplier_CapsAtThree(int streak, double expected)
        {
            Assert.AreEqual(expected, new BlockPuzzleRules().ComboMultiplier(streak), 0.0001);
        }
    }

    public class BlockPuzzleGameTests
    {
        static readonly BlockShape Line4 = BlockShape.Parse("line4", "XXXX");

        static BlockPuzzleGame NewGame(BlockPuzzleRules rules = null) =>
            new BlockPuzzleGame(rules ?? new BlockPuzzleRules(), new SequenceRandom(0), new[] { Line4 });

        [Test]
        public void PlacingScoresOnePointPerCell()
        {
            var game = NewGame();
            var outcome = game.TryPlace(0, new GridPos(0, 0));
            Assert.IsNotNull(outcome);
            Assert.AreEqual(4, outcome.PointsGained);
            Assert.AreEqual(4, game.Score);
            Assert.IsNull(game.Hand[0]);
        }

        [Test]
        public void InvalidPlacementReturnsNullAndKeepsPiece()
        {
            var game = NewGame();
            Assert.IsNull(game.TryPlace(0, new GridPos(5, 0)));
            Assert.IsNotNull(game.Hand[0]);
            Assert.AreEqual(0, game.Score);
        }

        [Test]
        public void UsedSlotCannotBePlacedAgain()
        {
            var game = NewGame();
            game.TryPlace(0, new GridPos(0, 0));
            Assert.IsNull(game.TryPlace(0, new GridPos(0, 1)));
        }

        [Test]
        public void HandRefillsWhenAllThreeUsed()
        {
            var game = NewGame();
            game.TryPlace(0, new GridPos(0, 0));
            game.TryPlace(1, new GridPos(0, 1));
            var outcome = game.TryPlace(2, new GridPos(0, 2));
            Assert.IsTrue(outcome.HandRefilled);
            Assert.IsNotNull(game.Hand[0]);
            Assert.IsNotNull(game.Hand[1]);
            Assert.IsNotNull(game.Hand[2]);
        }

        [Test]
        public void ConsecutiveClearsApplyComboAndNonClearResetsIt()
        {
            var game = NewGame();
            // Clear row 0: two line4s -> second one clears (4 + 4 + 100).
            game.TryPlace(0, new GridPos(0, 0));
            var first = game.TryPlace(1, new GridPos(4, 0));
            Assert.AreEqual(1, first.Cleared.LineCount);
            Assert.AreEqual(1, first.Streak);
            Assert.AreEqual(4 + 100, first.PointsGained);

            // A placement that clears nothing resets the streak.
            var reset = game.TryPlace(2, new GridPos(0, 1));
            Assert.AreEqual(0, reset.Streak);

            var again = game.TryPlace(0, new GridPos(4, 1));
            Assert.AreEqual(1, again.Streak, "streak restarted after a non-clearing placement");
        }

        [Test]
        public void SecondClearInARowGetsOnePointFiveMultiplier()
        {
            var game = NewGame();
            // Pre-fill rows 0 and 1 except their last 4 cells, so each Line4 clears immediately.
            for (int x = 0; x < 4; x++) { game.Grid.SetFilled(x, 0, true); game.Grid.SetFilled(x, 1, true); }
            var a = game.TryPlace(0, new GridPos(4, 0));
            var b = game.TryPlace(1, new GridPos(4, 1));
            Assert.AreEqual(4 + 100, a.PointsGained);
            Assert.AreEqual(2, b.Streak);
            Assert.AreEqual(4 + 150, b.PointsGained);
        }

        [Test]
        public void ReachingTargetWins()
        {
            var game = NewGame(new BlockPuzzleRules { TargetScore = 8 });
            game.TryPlace(0, new GridPos(0, 0));
            Assert.AreEqual(MiniGameState.Playing, game.State);
            game.TryPlace(1, new GridPos(0, 1));
            Assert.AreEqual(MiniGameState.Won, game.State);
            Assert.AreEqual(1f, game.Progress);
        }

        [Test]
        public void NoFittingPieceLoses()
        {
            var game = NewGame();
            // Checkerboard plus one 4-wide gap: after filling the gap no Line4 fits anywhere.
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    game.Grid.SetFilled(x, y, (x + y) % 2 == 0);
            for (int x = 0; x < 4; x++) game.Grid.SetFilled(x, 0, false);
            var outcome = game.TryPlace(0, new GridPos(0, 0));
            Assert.AreEqual(MiniGameState.Lost, outcome.StateAfter);
            Assert.IsNull(game.TryPlace(1, new GridPos(0, 0)), "no moves after losing");
        }

        [Test]
        public void RestartClearsEverything()
        {
            var game = NewGame();
            game.TryPlace(0, new GridPos(0, 0));
            game.Restart();
            Assert.AreEqual(0, game.Score);
            Assert.AreEqual(0, game.Grid.FilledCount);
            Assert.AreEqual(MiniGameState.Playing, game.State);
        }
    }

    public class PieceGeneratorTests
    {
        [Test]
        public void DealAlwaysContainsAFittingPiece()
        {
            var random = new SystemRandomSource(1234);
            var generator = new PieceGenerator(ShapeLibrary.Default, random);
            var grid = new BlockGrid(8);

            for (int trial = 0; trial < 500; trial++)
            {
                grid.Clear();
                // Random dense board; may leave only tiny holes.
                for (int y = 0; y < 8; y++)
                    for (int x = 0; x < 8; x++)
                        grid.SetFilled(x, y, random.NextDouble() < 0.8);
                if (grid.FilledCount == 64) grid.SetFilled(3, 3, false);

                var hand = generator.Deal(grid, 3);
                bool fits = false;
                foreach (var s in hand) fits |= grid.CanPlaceAnywhere(s);
                Assert.IsTrue(fits, "trial " + trial);
            }
        }

        [Test]
        public void LibraryHasNoDuplicateIds()
        {
            var ids = new System.Collections.Generic.HashSet<string>();
            foreach (var s in ShapeLibrary.Default) Assert.IsTrue(ids.Add(s.Id), s.Id);
        }
    }
}

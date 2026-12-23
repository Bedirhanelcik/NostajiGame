using System.Linq;
using NUnit.Framework;
using NostaljiKapisi.Logic;
using NostaljiKapisi.Logic.Snake;

namespace NostaljiKapisi.Tests
{
    public class SnakeTests
    {
        SnakeRules _rules;
        SnakeGame _game;

        [SetUp]
        public void SetUp()
        {
            _rules = new SnakeRules { Width = 10, Height = 8, StartLength = 3 };
            _game = new SnakeGame(_rules, new SequenceRandom(0));
            _game.SetFood(new GridPos(0, 0)); // out of the way unless a test moves it
        }

        [Test]
        public void StartsCentredHeadingRight()
        {
            Assert.AreEqual(new GridPos(5, 4), _game.Head);
            Assert.AreEqual(3, _game.Length);
            Assert.AreEqual(Direction.Right, _game.Heading);
        }

        [Test]
        public void StepMovesOneCellWithoutGrowing()
        {
            var e = _game.Step();
            Assert.IsTrue((e & SnakeEvents.Moved) != 0);
            Assert.AreEqual(new GridPos(6, 4), _game.Head);
            Assert.AreEqual(3, _game.Length);
        }

        [Test]
        public void ReverseDirectionIsIgnored()
        {
            Assert.IsFalse(_game.QueueDirection(Direction.Left));
            _game.Step();
            Assert.AreEqual(Direction.Right, _game.Heading);
        }

        [Test]
        public void QuickTurnsAreQueuedInOrder()
        {
            Assert.IsTrue(_game.QueueDirection(Direction.Up));
            Assert.IsTrue(_game.QueueDirection(Direction.Left)); // legal relative to queued Up
            _game.Step();
            Assert.AreEqual(new GridPos(5, 3), _game.Head);
            _game.Step();
            Assert.AreEqual(new GridPos(4, 3), _game.Head);
        }

        [Test]
        public void QueueIsBounded()
        {
            Assert.IsTrue(_game.QueueDirection(Direction.Up));
            Assert.IsTrue(_game.QueueDirection(Direction.Right));
            Assert.IsTrue(_game.QueueDirection(Direction.Down));
            Assert.IsFalse(_game.QueueDirection(Direction.Left), "4th input over a size-3 queue");
        }

        [Test]
        public void EatingFoodGrowsScoresAndSpeedsUp()
        {
            float before = _game.StepInterval;
            _game.SetFood(new GridPos(6, 4));
            var e = _game.Step();
            Assert.IsTrue((e & SnakeEvents.AteFood) != 0);
            Assert.AreEqual(4, _game.Length);
            Assert.AreEqual(10, _game.Score);
            Assert.Less(_game.StepInterval, before);
            Assert.IsFalse(_game.Body.Contains(_game.Food), "new food not on snake");
        }

        [Test]
        public void HittingWallLoses()
        {
            for (int i = 0; i < 4; i++) _game.Step(); // head x: 6,7,8,9
            Assert.AreEqual(MiniGameState.Playing, _game.State);
            var e = _game.Step();
            Assert.IsTrue((e & SnakeEvents.Died) != 0);
            Assert.AreEqual(MiniGameState.Lost, _game.State);
        }

        [Test]
        public void HittingSelfLoses()
        {
            // Grow to 5, then turn in a tight square into the body.
            _game.SetFood(new GridPos(6, 4)); _game.Step();
            _game.SetFood(new GridPos(7, 4)); _game.Step();
            _game.SetFood(new GridPos(0, 0));
            _game.QueueDirection(Direction.Down); _game.Step();
            _game.QueueDirection(Direction.Left); _game.Step();
            _game.QueueDirection(Direction.Up);
            var e = _game.Step();
            Assert.IsTrue((e & SnakeEvents.Died) != 0);
        }

        [Test]
        public void MovingIntoVacatingTailIsAllowed()
        {
            var rules = new SnakeRules { Width = 10, Height = 8, StartLength = 4 };
            var game = new SnakeGame(rules, new SequenceRandom(0));
            game.SetFood(new GridPos(0, 0));
            // Length 4 loop: down, left, up returns the head onto the cell the tail just left.
            game.QueueDirection(Direction.Down); game.Step();
            game.QueueDirection(Direction.Left); game.Step();
            game.QueueDirection(Direction.Up);
            var e = game.Step();
            Assert.IsTrue((e & SnakeEvents.Died) == 0);
            Assert.AreEqual(MiniGameState.Playing, game.State);
        }

        [Test]
        public void BonusSpawnsAfterNFoodsAndExpires()
        {
            _rules.BonusEveryNFoods = 1;
            _game.SetFood(new GridPos(6, 4));
            var e = _game.Step();
            Assert.IsTrue((e & SnakeEvents.BonusSpawned) != 0);
            Assert.IsTrue(_game.HasBonus);
            Assert.AreNotEqual(_game.Food, _game.Bonus);

            var expired = _game.Update(_rules.BonusLifetime + 0.01f);
            Assert.IsTrue((expired & SnakeEvents.BonusExpired) != 0);
            Assert.IsFalse(_game.HasBonus);
        }

        [Test]
        public void ReachingTargetWins()
        {
            _rules.TargetScore = 20;
            _game.SetFood(new GridPos(6, 4)); _game.Step();
            Assert.AreEqual(MiniGameState.Playing, _game.State);
            _game.SetFood(new GridPos(7, 4));
            var e = _game.Step();
            Assert.IsTrue((e & SnakeEvents.Won) != 0);
            Assert.AreEqual(MiniGameState.Won, _game.State);
        }

        [Test]
        public void UpdateStepsAccordingToInterval()
        {
            _game.Update(_game.StepInterval * 0.5f);
            Assert.AreEqual(new GridPos(5, 4), _game.Head);
            _game.Update(_game.StepInterval * 0.6f);
            Assert.AreEqual(new GridPos(6, 4), _game.Head);
        }

        [Test]
        public void SpeedIsCapped()
        {
            Assert.AreEqual(_rules.MinStepInterval, _rules.StepIntervalFor(10000), 0.0001);
        }

        [Test]
        public void RestartResets()
        {
            _game.SetFood(new GridPos(6, 4)); _game.Step();
            _game.Restart();
            Assert.AreEqual(0, _game.Score);
            Assert.AreEqual(3, _game.Length);
            Assert.AreEqual(MiniGameState.Playing, _game.State);
        }
    }
}

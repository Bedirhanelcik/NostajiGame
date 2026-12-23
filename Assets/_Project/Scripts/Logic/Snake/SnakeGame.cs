using System;
using System.Collections.Generic;

namespace NostaljiKapisi.Logic.Snake
{
    public enum Direction { Up, Down, Left, Right }

    /// <summary>Things that happened during a step/update, for sounds and effects.</summary>
    [Flags]
    public enum SnakeEvents
    {
        None = 0,
        Moved = 1,
        AteFood = 2,
        AteBonus = 4,
        BonusSpawned = 8,
        BonusExpired = 16,
        Died = 32,
        Won = 64,
    }

    /// <summary>Grid-based snake. y grows downward. Head is Body[0].</summary>
    public sealed class SnakeGame
    {
        readonly SnakeRules _rules;
        readonly IRandomSource _random;
        readonly LinkedList<GridPos> _body = new LinkedList<GridPos>();
        readonly HashSet<GridPos> _occupied = new HashSet<GridPos>();
        readonly Queue<Direction> _inputQueue = new Queue<Direction>();
        float _accumulator;

        public SnakeRules Rules => _rules;
        public Direction Heading { get; private set; }
        public int Score { get; private set; }
        public int FoodsEaten { get; private set; }
        public MiniGameState State { get; private set; }
        public GridPos Food { get; private set; }
        public bool HasBonus { get; private set; }
        public GridPos Bonus { get; private set; }
        public float BonusTimeLeft { get; private set; }
        public float StepInterval => _rules.StepIntervalFor(FoodsEaten);
        public IEnumerable<GridPos> Body => _body;
        public GridPos Head => _body.First.Value;
        public int Length => _body.Count;
        public float Progress => Math.Min(1f, Score / (float)_rules.TargetScore);

        public SnakeGame(SnakeRules rules, IRandomSource random)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            if (rules.StartLength < 1 || rules.StartLength >= rules.Width / 2)
                throw new ArgumentException("StartLength must fit in half the board width");
            Restart();
        }

        public void Restart()
        {
            _body.Clear();
            _occupied.Clear();
            _inputQueue.Clear();
            _accumulator = 0f;
            Score = 0;
            FoodsEaten = 0;
            State = MiniGameState.Playing;
            HasBonus = false;
            BonusTimeLeft = 0f;
            Heading = Direction.Right;

            int y = _rules.Height / 2;
            int headX = _rules.Width / 2;
            for (int i = 0; i < _rules.StartLength; i++)
            {
                var p = new GridPos(headX - i, y);
                _body.AddLast(p);
                _occupied.Add(p);
            }
            Food = RandomFreeCell(out _);
        }

        /// <summary>
        /// Buffers a turn. Turns are compared with the last buffered direction so quick
        /// "up, left" presses both register, while 180° reversals and repeats are ignored.
        /// </summary>
        public bool QueueDirection(Direction dir)
        {
            if (State != MiniGameState.Playing) return false;
            var last = Heading;
            foreach (var d in _inputQueue) last = d;
            if (dir == last || IsOpposite(dir, last)) return false;
            if (_inputQueue.Count >= _rules.InputQueueSize) return false;
            _inputQueue.Enqueue(dir);
            return true;
        }

        /// <summary>Advances real time; performs as many steps as the current speed allows.</summary>
        public SnakeEvents Update(float deltaTime)
        {
            if (State != MiniGameState.Playing) return SnakeEvents.None;
            var events = SnakeEvents.None;

            if (HasBonus)
            {
                BonusTimeLeft -= deltaTime;
                if (BonusTimeLeft <= 0f)
                {
                    HasBonus = false;
                    BonusTimeLeft = 0f;
                    events |= SnakeEvents.BonusExpired;
                }
            }

            _accumulator += deltaTime;
            while (_accumulator >= StepInterval && State == MiniGameState.Playing)
            {
                _accumulator -= StepInterval;
                events |= Step();
            }
            return events;
        }

        /// <summary>Moves exactly one cell.</summary>
        public SnakeEvents Step()
        {
            if (State != MiniGameState.Playing) return SnakeEvents.None;
            if (_inputQueue.Count > 0) Heading = _inputQueue.Dequeue();

            var next = Head + Delta(Heading);
            bool eatsFood = next == Food;
            bool eatsBonus = HasBonus && next == Bonus;
            bool grows = eatsFood || eatsBonus;

            bool hitsWall = next.X < 0 || next.Y < 0 || next.X >= _rules.Width || next.Y >= _rules.Height;
            // The tail cell is vacated this step unless we grow, so moving into it is legal.
            bool hitsSelf = _occupied.Contains(next) && (grows || next != _body.Last.Value);
            if (hitsWall || hitsSelf)
            {
                State = MiniGameState.Lost;
                return SnakeEvents.Died;
            }

            if (!grows)
            {
                _occupied.Remove(_body.Last.Value);
                _body.RemoveLast();
            }
            _body.AddFirst(next);
            _occupied.Add(next);

            var events = SnakeEvents.Moved;
            if (eatsFood)
            {
                Score += _rules.NormalFoodPoints;
                FoodsEaten++;
                events |= SnakeEvents.AteFood;
                if (_rules.BonusEveryNFoods > 0 && FoodsEaten % _rules.BonusEveryNFoods == 0 && !HasBonus)
                {
                    Bonus = RandomFreeCell(out bool found, Food);
                    if (found)
                    {
                        HasBonus = true;
                        BonusTimeLeft = _rules.BonusLifetime;
                        events |= SnakeEvents.BonusSpawned;
                    }
                }
                Food = RandomFreeCell(out bool foodFound, HasBonus ? Bonus : next);
                if (!foodFound) State = MiniGameState.Won; // board full: nothing left to eat
            }
            if (eatsBonus)
            {
                Score += _rules.BonusFoodPoints;
                HasBonus = false;
                BonusTimeLeft = 0f;
                events |= SnakeEvents.AteBonus;
            }

            if (Score >= _rules.TargetScore) State = MiniGameState.Won;
            if (State == MiniGameState.Won) events |= SnakeEvents.Won;
            return events;
        }

        /// <summary>Test/dev hook: place food at an exact cell.</summary>
        public void SetFood(GridPos pos) { Food = pos; }

        GridPos RandomFreeCell(out bool found, GridPos? alsoExclude = null)
        {
            var free = new List<GridPos>();
            for (int y = 0; y < _rules.Height; y++)
                for (int x = 0; x < _rules.Width; x++)
                {
                    var p = new GridPos(x, y);
                    if (_occupied.Contains(p)) continue;
                    if (alsoExclude.HasValue && alsoExclude.Value == p) continue;
                    free.Add(p);
                }
            found = free.Count > 0;
            return found ? free[_random.Next(free.Count)] : default;
        }

        public static GridPos Delta(Direction d)
        {
            switch (d)
            {
                case Direction.Up: return new GridPos(0, -1);
                case Direction.Down: return new GridPos(0, 1);
                case Direction.Left: return new GridPos(-1, 0);
                default: return new GridPos(1, 0);
            }
        }

        public static bool IsOpposite(Direction a, Direction b) =>
            (a == Direction.Up && b == Direction.Down) || (a == Direction.Down && b == Direction.Up) ||
            (a == Direction.Left && b == Direction.Right) || (a == Direction.Right && b == Direction.Left);
    }
}

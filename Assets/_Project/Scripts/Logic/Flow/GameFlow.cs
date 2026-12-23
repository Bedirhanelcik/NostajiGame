using System;

namespace NostaljiKapisi.Logic.Flow
{
    /// <summary>Every stop on the Part 1 story path, in play order.</summary>
    public enum GameStage
    {
        IntroCinematic = 0,
        WorldA1 = 1,
        WorldA2 = 2,
        WorldA3 = 3,
        BlockUniverse = 4,
        WorldB1 = 5,
        WorldB2 = 6,
        WorldB3 = 7,
        LcdUniverse = 8,
        CreatureCinematic = 9,
        Escape = 10,
        Finale = 11,
        Credits = 12,
    }

    /// <summary>
    /// Story state machine. Pure logic: knows the order of stages and which ones are
    /// skippable cinematics; the Unity GameManager maps stages to scenes.
    /// </summary>
    public sealed class GameFlow
    {
        public const GameStage FirstStage = GameStage.IntroCinematic;
        public const GameStage LastStage = GameStage.Credits;

        public GameStage Current { get; private set; }
        public bool IsFinished { get; private set; }

        public event Action<GameStage, GameStage> StageChanged;

        public GameFlow() : this(FirstStage) { }

        public GameFlow(GameStage start)
        {
            if (!Enum.IsDefined(typeof(GameStage), start))
                throw new ArgumentOutOfRangeException(nameof(start));
            Current = start;
        }

        /// <summary>Moves to the next stage. Returns false once the story is over.</summary>
        public bool Advance()
        {
            if (IsFinished) return false;
            if (Current == LastStage)
            {
                IsFinished = true;
                return false;
            }
            var previous = Current;
            Current = Current + 1;
            StageChanged?.Invoke(previous, Current);
            return true;
        }

        /// <summary>Developer shortcut / continue-from-save. Does not mark the story finished.</summary>
        public void JumpTo(GameStage stage)
        {
            if (!Enum.IsDefined(typeof(GameStage), stage))
                throw new ArgumentOutOfRangeException(nameof(stage));
            var previous = Current;
            Current = stage;
            IsFinished = false;
            if (previous != stage) StageChanged?.Invoke(previous, stage);
        }

        public static bool IsCinematic(GameStage stage) =>
            stage == GameStage.IntroCinematic ||
            stage == GameStage.CreatureCinematic ||
            stage == GameStage.Finale ||
            stage == GameStage.Credits;

        public static bool IsPlatformerLevel(GameStage stage) =>
            (stage >= GameStage.WorldA1 && stage <= GameStage.WorldA3) ||
            (stage >= GameStage.WorldB1 && stage <= GameStage.WorldB3);

        public static bool IsMiniGame(GameStage stage) =>
            stage == GameStage.BlockUniverse || stage == GameStage.LcdUniverse || stage == GameStage.Escape;

        /// <summary>The sword is found at the start of World B and kept afterwards.</summary>
        public static bool HasSword(GameStage stage) => stage >= GameStage.WorldB1;

        /// <summary>Credits are never a resume point; a finished save resumes at the finale.</summary>
        public static GameStage ResumeStageFor(GameStage stage) =>
            stage == GameStage.Credits ? GameStage.Finale : stage;
    }
}

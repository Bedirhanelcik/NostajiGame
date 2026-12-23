using System;

namespace NostaljiKapisi.Logic.Snake
{
    /// <summary>Balance values for the LCD Universe (filled from a ScriptableObject in Unity).</summary>
    [Serializable]
    public sealed class SnakeRules
    {
        public int Width = 20;
        public int Height = 14;
        public int StartLength = 3;

        /// <summary>Seconds per step at the start; shrinks by IntervalDecreasePerFood down to MinStepInterval.</summary>
        public float StartStepInterval = 0.18f;
        public float MinStepInterval = 0.075f;
        public float IntervalDecreasePerFood = 0.005f;

        public int NormalFoodPoints = 10;
        public int BonusFoodPoints = 30;
        /// <summary>A bonus appears after every N normal foods eaten.</summary>
        public int BonusEveryNFoods = 5;
        public float BonusLifetime = 5f;

        public int InputQueueSize = 3;
        public int TargetScore = 300;

        public float StepIntervalFor(int foodsEaten) =>
            Math.Max(MinStepInterval, StartStepInterval - foodsEaten * IntervalDecreasePerFood);
    }
}

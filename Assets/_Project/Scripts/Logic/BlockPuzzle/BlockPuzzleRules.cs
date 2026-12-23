using System;

namespace NostaljiKapisi.Logic.BlockPuzzle
{
    /// <summary>
    /// Balance values for the Block Universe. The Unity side fills this from a ScriptableObject
    /// (BlockPuzzleConfig) so designers can tune it without touching code.
    /// </summary>
    [Serializable]
    public sealed class BlockPuzzleRules
    {
        public int GridSize = 8;
        public int HandSize = 3;
        public int PointsPerCell = 1;

        /// <summary>Points for clearing 1, 2, 3 lines in one placement.</summary>
        public int[] LineClearPoints = { 100, 300, 600 };

        /// <summary>Added for every line beyond the table above (4 lines = 600 + 400).</summary>
        public int ExtraLinePoints = 400;

        /// <summary>
        /// Multiplier by consecutive clearing placements: 1st clear x1, 2nd in a row x1.5, ...
        /// The last entry is the cap. A placement that clears nothing resets the streak.
        /// </summary>
        public float[] ComboMultipliers = { 1f, 1.5f, 2f, 2.5f, 3f };

        public int TargetScore = 5000;

        public int LinePoints(int lines)
        {
            if (lines <= 0) return 0;
            if (lines <= LineClearPoints.Length) return LineClearPoints[lines - 1];
            return LineClearPoints[LineClearPoints.Length - 1] + (lines - LineClearPoints.Length) * ExtraLinePoints;
        }

        /// <param name="streak">Number of consecutive clearing placements, including this one (1 = first).</param>
        public float ComboMultiplier(int streak)
        {
            if (streak <= 0) return 1f;
            int index = Math.Min(streak - 1, ComboMultipliers.Length - 1);
            return ComboMultipliers[index];
        }
    }
}

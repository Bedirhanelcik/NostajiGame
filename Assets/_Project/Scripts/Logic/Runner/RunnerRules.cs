using System;

namespace NostaljiKapisi.Logic.Runner
{
    public enum RunnerPhase { Warmup, Accelerate, Climax, Sprint, Finished }

    /// <summary>Balance values for the 3D escape (filled from a ScriptableObject in Unity).</summary>
    [Serializable]
    public sealed class RunnerRules
    {
        public int LaneCount = 3;

        // Phase boundaries in seconds (design: 0-25 warmup, 25-50 accelerate, 50-65 climax, 65-90 sprint).
        public float AccelerateStart = 25f;
        public float ClimaxStart = 50f;
        public float SprintStart = 65f;
        public float Duration = 90f;
        public float CheckpointTime = 45f;

        // Forward speed (units/second) at the start of each phase; interpolated in between.
        public float WarmupSpeed = 11f;
        public float AccelerateEndSpeed = 17f;
        public float ClimaxSpeed = 18f;
        public float SprintSpeed = 21f;

        // Chase: distance between player and Bozgun, in "danger" units (0 = caught).
        public float NormalGap = 10f;
        public float ClimaxGap = 4f;
        public float HitGap = 2f;
        public float SprintGap = 14f;
        public float GapLerpPerSecond = 1.5f;
        /// <summary>A second hit within this many seconds of the first one is a catch.</summary>
        public float HitGraceWindow = 6f;

        // Claw attacks during the climax.
        public float ClawInterval = 3f;
        public float ClawWarningTime = 1.2f;

        // Obstacle density per lane, by phase (0..1). A full block forces a lane change.
        public float WarmupDensity = 0.25f;
        public float AccelerateDensity = 0.4f;
        public float ClimaxDensity = 0.45f;
        public float SprintDensity = 0.5f;

        public RunnerPhase PhaseAt(float t)
        {
            if (t >= Duration) return RunnerPhase.Finished;
            if (t >= SprintStart) return RunnerPhase.Sprint;
            if (t >= ClimaxStart) return RunnerPhase.Climax;
            if (t >= AccelerateStart) return RunnerPhase.Accelerate;
            return RunnerPhase.Warmup;
        }

        public float SpeedAt(float t)
        {
            switch (PhaseAt(t))
            {
                case RunnerPhase.Warmup: return WarmupSpeed;
                case RunnerPhase.Accelerate:
                    float k = (t - AccelerateStart) / (ClimaxStart - AccelerateStart);
                    return WarmupSpeed + (AccelerateEndSpeed - WarmupSpeed) * k;
                case RunnerPhase.Climax: return ClimaxSpeed;
                default: return SprintSpeed;
            }
        }

        public float DensityAt(float t)
        {
            switch (PhaseAt(t))
            {
                case RunnerPhase.Warmup: return WarmupDensity;
                case RunnerPhase.Accelerate: return AccelerateDensity;
                case RunnerPhase.Climax: return ClimaxDensity;
                default: return SprintDensity;
            }
        }

        public float TargetGapAt(float t)
        {
            switch (PhaseAt(t))
            {
                case RunnerPhase.Climax: return ClimaxGap;
                case RunnerPhase.Sprint:
                case RunnerPhase.Finished: return SprintGap;
                default: return NormalGap;
            }
        }
    }
}

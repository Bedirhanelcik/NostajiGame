using System;

namespace NostaljiKapisi.Logic.Runner
{
    [Flags]
    public enum ChaseEvents
    {
        None = 0,
        PhaseChanged = 1,
        CheckpointReached = 2,
        ClawWarning = 4,
        ClawStrike = 8,
        Stumbled = 16,
        Caught = 32,
        Escaped = 64,
    }

    /// <summary>
    /// Timeline of the escape run: phases, speed, Bozgun's distance, claw attacks, hits,
    /// checkpoint and win. Obstacle collisions are reported in by the Unity side via Hit().
    /// </summary>
    public sealed class RunnerChase
    {
        readonly RunnerRules _rules;
        readonly IRandomSource _random;
        float _lastHitTime = float.NegativeInfinity;
        float _nextClawTime;

        public float Elapsed { get; private set; }
        public float Gap { get; private set; }
        public RunnerPhase Phase { get; private set; }
        public MiniGameState State { get; private set; }
        public bool CheckpointReached { get; private set; }
        /// <summary>Lane the next claw will hit, or -1 when no claw is telegraphed.</summary>
        public int ClawLane { get; private set; } = -1;
        public float ClawTimeLeft { get; private set; }
        public float Speed => _rules.SpeedAt(Elapsed);
        /// <summary>0 (safe) .. 1 (Bozgun right behind) — drives heartbeat, red vignette, camera shake and music layer.</summary>
        public float Danger => Clamp01(1f - Gap / _rules.NormalGap);
        public bool InHitGrace => Elapsed - _lastHitTime < _rules.HitGraceWindow;

        public RunnerChase(RunnerRules rules, IRandomSource random)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            RestartFromBeginning();
        }

        public void RestartFromBeginning() => ResetTo(0f, false);

        /// <summary>Restart after being caught: from the checkpoint if it was reached.</summary>
        public void RestartFromCheckpoint() => ResetTo(CheckpointReached ? _rules.CheckpointTime : 0f, CheckpointReached);

        void ResetTo(float time, bool checkpoint)
        {
            Elapsed = time;
            CheckpointReached = checkpoint;
            Phase = _rules.PhaseAt(time);
            Gap = _rules.TargetGapAt(time);
            State = MiniGameState.Playing;
            _lastHitTime = float.NegativeInfinity;
            ClawLane = -1;
            ClawTimeLeft = 0f;
            _nextClawTime = Math.Max(time, _rules.ClimaxStart);
        }

        public ChaseEvents Update(float deltaTime, int playerLane)
        {
            if (State != MiniGameState.Playing) return ChaseEvents.None;
            var events = ChaseEvents.None;

            Elapsed += deltaTime;

            var phase = _rules.PhaseAt(Elapsed);
            if (phase != Phase)
            {
                Phase = phase;
                events |= ChaseEvents.PhaseChanged;
            }

            if (!CheckpointReached && Elapsed >= _rules.CheckpointTime)
            {
                CheckpointReached = true;
                events |= ChaseEvents.CheckpointReached;
            }

            if (Phase == RunnerPhase.Finished)
            {
                State = MiniGameState.Won;
                ClawLane = -1;
                return events | ChaseEvents.Escaped;
            }

            // Gap eases toward the phase target; right after a hit it is pinned close.
            float target = InHitGrace ? Math.Min(_rules.HitGap, _rules.TargetGapAt(Elapsed)) : _rules.TargetGapAt(Elapsed);
            float step = _rules.GapLerpPerSecond * deltaTime;
            Gap = Math.Abs(target - Gap) <= step ? target : Gap + Math.Sign(target - Gap) * step;

            // Claws: telegraph a lane, then strike it.
            if (Phase == RunnerPhase.Climax)
            {
                if (ClawLane < 0 && Elapsed >= _nextClawTime)
                {
                    ClawLane = _random.Next(_rules.LaneCount);
                    ClawTimeLeft = _rules.ClawWarningTime;
                    events |= ChaseEvents.ClawWarning;
                }
                else if (ClawLane >= 0)
                {
                    ClawTimeLeft -= deltaTime;
                    if (ClawTimeLeft <= 0f)
                    {
                        events |= ChaseEvents.ClawStrike;
                        int struck = ClawLane;
                        ClawLane = -1;
                        _nextClawTime = Elapsed + _rules.ClawInterval;
                        if (struck == playerLane) events |= Hit();
                    }
                }
            }
            else if (ClawLane >= 0)
            {
                ClawLane = -1; // phase ended mid-telegraph: cancel
            }

            return events;
        }

        /// <summary>Player collided with an obstacle or a claw. First hit: Bozgun closes in. Second within the grace window: caught.</summary>
        public ChaseEvents Hit()
        {
            if (State != MiniGameState.Playing) return ChaseEvents.None;
            if (InHitGrace)
            {
                State = MiniGameState.Lost;
                Gap = 0f;
                return ChaseEvents.Caught;
            }
            _lastHitTime = Elapsed;
            Gap = Math.Min(Gap, _rules.HitGap);
            return ChaseEvents.Stumbled;
        }

        static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}

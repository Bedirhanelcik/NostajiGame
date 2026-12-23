using System.Collections.Generic;
using NUnit.Framework;
using NostaljiKapisi.Logic;
using NostaljiKapisi.Logic.Runner;

namespace NostaljiKapisi.Tests
{
    public class RunnerPatternTests
    {
        [TestCase(0.25f)]
        [TestCase(0.5f)]
        [TestCase(1.0f)]
        public void EverySequenceHasAPassableRoute(float density)
        {
            var generator = new RunnerPatternGenerator(3, new SystemRandomSource(42));
            var reachable = new HashSet<int> { 0, 1, 2 };

            for (int row = 0; row < 3000; row++)
            {
                var r = generator.Next(density);
                var next = new HashSet<int>();
                foreach (int lane in reachable)
                    for (int d = -1; d <= 1; d++)
                    {
                        int target = lane + d;
                        if (target >= 0 && target < 3 && r.IsPassable(target)) next.Add(target);
                    }
                Assert.Greater(next.Count, 0, "dead end at row " + row);
                reachable = next;
            }
        }

        [Test]
        public void ZeroDensityGivesEmptyRows()
        {
            var generator = new RunnerPatternGenerator(3, new SystemRandomSource(1));
            for (int i = 0; i < 50; i++)
                foreach (var kind in generator.Next(0f).Lanes)
                    Assert.AreEqual(ObstacleKind.None, kind);
        }
    }

    public class RunnerChaseTests
    {
        RunnerRules _rules;
        RunnerChase _chase;

        [SetUp]
        public void SetUp()
        {
            _rules = new RunnerRules();
            _chase = new RunnerChase(_rules, new SequenceRandom(1));
        }

        void Run(float seconds, int lane = 1, float dt = 0.02f)
        {
            for (float t = 0; t < seconds - 1e-4f; t += dt) _chase.Update(dt, lane);
        }

        [Test]
        public void PhasesFollowDesignTimeline()
        {
            Assert.AreEqual(RunnerPhase.Warmup, _rules.PhaseAt(10));
            Assert.AreEqual(RunnerPhase.Accelerate, _rules.PhaseAt(30));
            Assert.AreEqual(RunnerPhase.Climax, _rules.PhaseAt(55));
            Assert.AreEqual(RunnerPhase.Sprint, _rules.PhaseAt(70));
            Assert.AreEqual(RunnerPhase.Finished, _rules.PhaseAt(90));
        }

        [Test]
        public void SpeedRampsDuringAcceleration()
        {
            Assert.AreEqual(_rules.WarmupSpeed, _rules.SpeedAt(0), 0.001);
            Assert.Greater(_rules.SpeedAt(40), _rules.SpeedAt(30));
            Assert.AreEqual(_rules.SprintSpeed, _rules.SpeedAt(80), 0.001);
        }

        [Test]
        public void SingleHitStumblesSecondQuickHitCatches()
        {
            Run(5);
            Assert.AreEqual(ChaseEvents.Stumbled, _chase.Hit());
            Assert.AreEqual(_rules.HitGap, _chase.Gap, 0.001);
            Run(1);
            Assert.AreEqual(ChaseEvents.Caught, _chase.Hit());
            Assert.AreEqual(MiniGameState.Lost, _chase.State);
        }

        [Test]
        public void HitsFarApartDoNotCatch()
        {
            Run(5);
            _chase.Hit();
            Run(_rules.HitGraceWindow + 0.5f);
            Assert.AreEqual(ChaseEvents.Stumbled, _chase.Hit());
            Assert.AreEqual(MiniGameState.Playing, _chase.State);
        }

        [Test]
        public void GapRecoversAfterGraceWindow()
        {
            Run(5);
            _chase.Hit();
            Run(_rules.HitGraceWindow + 10f);
            Assert.AreEqual(_rules.NormalGap, _chase.Gap, 0.01);
        }

        [Test]
        public void CheckpointAndRestartFromIt()
        {
            Run(46);
            Assert.IsTrue(_chase.CheckpointReached);
            _chase.Hit();
            _chase.Hit();
            Assert.AreEqual(MiniGameState.Lost, _chase.State);
            _chase.RestartFromCheckpoint();
            Assert.AreEqual(MiniGameState.Playing, _chase.State);
            Assert.AreEqual(_rules.CheckpointTime, _chase.Elapsed, 0.001);
        }

        [Test]
        public void RestartBeforeCheckpointGoesToStart()
        {
            Run(10);
            _chase.Hit(); _chase.Hit();
            _chase.RestartFromCheckpoint();
            Assert.AreEqual(0f, _chase.Elapsed, 0.001);
        }

        [Test]
        public void ClimaxTelegraphsClawsAndStrikesThatLane()
        {
            bool warned = false, struck = false;
            int warnedLane = -1;
            for (float t = 0; t < 60f; t += 0.02f)
            {
                // Stand in the warned lane on purpose to verify the strike lands.
                var e = _chase.Update(0.02f, warnedLane < 0 ? 0 : warnedLane);
                if ((e & ChaseEvents.ClawWarning) != 0) { warned = true; warnedLane = _chase.ClawLane; }
                if ((e & ChaseEvents.ClawStrike) != 0) { struck = true; break; }
            }
            Assert.IsTrue(warned);
            Assert.IsTrue(struck);
            Assert.IsTrue(_chase.InHitGrace, "standing in the claw lane counts as a hit");
        }

        [Test]
        public void DodgingClawIsSafe()
        {
            int clawLane = -1;
            for (float t = 0; t < 60f; t += 0.02f)
            {
                int safeLane = clawLane < 0 ? 1 : (clawLane + 1) % 3;
                var e = _chase.Update(0.02f, safeLane);
                if ((e & ChaseEvents.ClawWarning) != 0) clawLane = _chase.ClawLane;
                if ((e & ChaseEvents.ClawStrike) != 0) { clawLane = -1; Assert.IsFalse(_chase.InHitGrace); }
            }
            Assert.AreEqual(MiniGameState.Playing, _chase.State);
        }

        [Test]
        public void SurvivingNinetySecondsEscapes()
        {
            int clawLane = -1;
            ChaseEvents all = ChaseEvents.None;
            for (float t = 0; t < 91f; t += 0.02f)
            {
                var e = _chase.Update(0.02f, clawLane < 0 ? 1 : (clawLane + 1) % 3);
                all |= e;
                if ((e & ChaseEvents.ClawWarning) != 0) clawLane = _chase.ClawLane;
                if ((e & ChaseEvents.ClawStrike) != 0) clawLane = -1;
            }
            Assert.IsTrue((all & ChaseEvents.Escaped) != 0);
            Assert.AreEqual(MiniGameState.Won, _chase.State);
        }

        [Test]
        public void DangerRisesInClimax()
        {
            Run(20);
            float calm = _chase.Danger;
            Run(40); // t = 60, climax
            Assert.Greater(_chase.Danger, calm);
        }
    }
}

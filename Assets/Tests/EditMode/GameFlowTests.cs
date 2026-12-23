using NUnit.Framework;
using NostaljiKapisi.Logic.Flow;

namespace NostaljiKapisi.Tests
{
    public class GameFlowTests
    {
        [Test]
        public void StartsAtIntroAndWalksTheWholeStory()
        {
            var flow = new GameFlow();
            Assert.AreEqual(GameStage.IntroCinematic, flow.Current);
            int steps = 0;
            while (flow.Advance()) steps++;
            Assert.AreEqual(12, steps);
            Assert.AreEqual(GameStage.Credits, flow.Current);
            Assert.IsTrue(flow.IsFinished);
            Assert.IsFalse(flow.Advance());
        }

        [Test]
        public void StoryOrderMatchesDesign()
        {
            var flow = new GameFlow();
            var expected = new[]
            {
                GameStage.WorldA1, GameStage.WorldA2, GameStage.WorldA3, GameStage.BlockUniverse,
                GameStage.WorldB1, GameStage.WorldB2, GameStage.WorldB3, GameStage.LcdUniverse,
                GameStage.CreatureCinematic, GameStage.Escape, GameStage.Finale, GameStage.Credits,
            };
            foreach (var stage in expected)
            {
                flow.Advance();
                Assert.AreEqual(stage, flow.Current);
            }
        }

        [Test]
        public void StageChangedEventFires()
        {
            var flow = new GameFlow();
            GameStage from = GameStage.Credits, to = GameStage.Credits;
            flow.StageChanged += (a, b) => { from = a; to = b; };
            flow.Advance();
            Assert.AreEqual(GameStage.IntroCinematic, from);
            Assert.AreEqual(GameStage.WorldA1, to);
        }

        [Test]
        public void JumpToResetsFinished()
        {
            var flow = new GameFlow(GameStage.Credits);
            flow.Advance();
            Assert.IsTrue(flow.IsFinished);
            flow.JumpTo(GameStage.LcdUniverse);
            Assert.IsFalse(flow.IsFinished);
            Assert.AreEqual(GameStage.LcdUniverse, flow.Current);
        }

        [Test]
        public void Classification()
        {
            Assert.IsTrue(GameFlow.IsPlatformerLevel(GameStage.WorldB2));
            Assert.IsFalse(GameFlow.IsPlatformerLevel(GameStage.BlockUniverse));
            Assert.IsTrue(GameFlow.IsMiniGame(GameStage.Escape));
            Assert.IsTrue(GameFlow.IsCinematic(GameStage.CreatureCinematic));
            Assert.IsFalse(GameFlow.HasSword(GameStage.WorldA3));
            Assert.IsTrue(GameFlow.HasSword(GameStage.WorldB1));
            Assert.AreEqual(GameStage.Finale, GameFlow.ResumeStageFor(GameStage.Credits));
        }
    }
}

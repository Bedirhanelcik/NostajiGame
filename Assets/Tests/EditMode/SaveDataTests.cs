using NUnit.Framework;
using NostaljiKapisi.Logic.Flow;
using NostaljiKapisi.Logic.Save;

namespace NostaljiKapisi.Tests
{
    public class SaveDataTests
    {
        [Test]
        public void CassettesAreCountedOnce()
        {
            var save = new SaveData();
            Assert.IsTrue(save.CollectCassette(GameStage.WorldA1, 0));
            Assert.IsFalse(save.CollectCassette(GameStage.WorldA1, 0));
            save.CollectCassette(GameStage.WorldA1, 2);
            save.CollectCassette(GameStage.WorldB3, 1);
            Assert.AreEqual(3, save.TotalCassettes);
            Assert.IsTrue(save.HasCassette(GameStage.WorldA1, 2));
            Assert.IsFalse(save.HasCassette(GameStage.WorldA1, 1));
        }

        [Test]
        public void ShardsKeepBest()
        {
            var save = new SaveData();
            save.RecordShards(GameStage.WorldA2, 12);
            save.RecordShards(GameStage.WorldA2, 7);
            Assert.AreEqual(12, save.GetLevel(GameStage.WorldA2).MemoryShards);
        }

        [Test]
        public void SanitizeRepairsCorruptData()
        {
            var save = new SaveData { Stage = 999, Levels = null };
            save.Sanitize();
            Assert.AreEqual(GameStage.IntroCinematic, save.CurrentStage);
            Assert.IsNotNull(save.Levels);

            var save2 = new SaveData();
            save2.Levels.Add(new LevelProgress { Stage = 500 });
            save2.Levels.Add(new LevelProgress { Stage = (int)GameStage.WorldA1, MemoryShards = -4, CassetteMask = 0xFF });
            save2.Sanitize();
            Assert.AreEqual(1, save2.Levels.Count);
            Assert.AreEqual(0, save2.Levels[0].MemoryShards);
            Assert.AreEqual(3, save2.TotalCassettes);
        }

        [Test]
        public void CreditsResumeAtFinale()
        {
            var save = new SaveData { CurrentStage = GameStage.Credits };
            save.Sanitize();
            Assert.AreEqual(GameStage.Finale, save.CurrentStage);
        }

        [Test]
        public void SettingsSanitizeClampsValues()
        {
            var s = new SettingsData { MusicVolume = 3f, SfxVolume = -1f, Language = "xx", WindowMode = 7 };
            s.Sanitize();
            Assert.AreEqual(1f, s.MusicVolume, 0.0001);
            Assert.AreEqual(0f, s.SfxVolume, 0.0001);
            Assert.AreEqual("tr", s.Language);
            Assert.AreEqual(0, s.WindowMode);
        }
    }
}

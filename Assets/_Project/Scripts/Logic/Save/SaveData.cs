using System;
using System.Collections.Generic;
using NostaljiKapisi.Logic.Flow;

namespace NostaljiKapisi.Logic.Save
{
    /// <summary>Per-level collectibles. Lists instead of dictionaries so Unity's JsonUtility can serialise it.</summary>
    [Serializable]
    public sealed class LevelProgress
    {
        public int Stage;
        public int MemoryShards;
        /// <summary>Bit i set = cassette i found (3 hidden cassettes per level).</summary>
        public int CassetteMask;
    }

    [Serializable]
    public sealed class SettingsData
    {
        public float MusicVolume = 0.8f;
        public float SfxVolume = 0.8f;
        public string Language = "tr";
        public int ResolutionWidth;
        public int ResolutionHeight;
        /// <summary>0 = fullscreen, 1 = borderless, 2 = windowed.</summary>
        public int WindowMode;

        public void Sanitize()
        {
            MusicVolume = Clamp01(MusicVolume);
            SfxVolume = Clamp01(SfxVolume);
            if (Language != "tr" && Language != "en") Language = "tr";
            if (WindowMode < 0 || WindowMode > 2) WindowMode = 0;
            if (ResolutionWidth < 0 || ResolutionHeight < 0) { ResolutionWidth = 0; ResolutionHeight = 0; }
        }

        static float Clamp01(float v) => float.IsNaN(v) ? 0.8f : v < 0f ? 0f : v > 1f ? 1f : v;
    }

    /// <summary>Story progress written to JSON by the SaveManager.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;
        public const int CassettesPerLevel = 3;

        public int Version = CurrentVersion;
        public int Stage = (int)GameStage.IntroCinematic;
        public bool HasStarted;
        public List<LevelProgress> Levels = new List<LevelProgress>();

        public GameStage CurrentStage
        {
            get => Enum.IsDefined(typeof(GameStage), Stage) ? (GameStage)Stage : GameStage.IntroCinematic;
            set => Stage = (int)value;
        }

        public LevelProgress GetLevel(GameStage stage)
        {
            foreach (var l in Levels) if (l.Stage == (int)stage) return l;
            var created = new LevelProgress { Stage = (int)stage };
            Levels.Add(created);
            return created;
        }

        /// <summary>Returns true if this cassette was not already collected.</summary>
        public bool CollectCassette(GameStage stage, int index)
        {
            if (index < 0 || index >= CassettesPerLevel) throw new ArgumentOutOfRangeException(nameof(index));
            var level = GetLevel(stage);
            int bit = 1 << index;
            if ((level.CassetteMask & bit) != 0) return false;
            level.CassetteMask |= bit;
            return true;
        }

        public bool HasCassette(GameStage stage, int index)
        {
            foreach (var l in Levels)
                if (l.Stage == (int)stage) return (l.CassetteMask & (1 << index)) != 0;
            return false;
        }

        /// <summary>Keeps the best shard count reached in a level.</summary>
        public void RecordShards(GameStage stage, int shards)
        {
            var level = GetLevel(stage);
            if (shards > level.MemoryShards) level.MemoryShards = shards;
        }

        public int TotalCassettes
        {
            get
            {
                int total = 0;
                foreach (var l in Levels)
                    for (int i = 0; i < CassettesPerLevel; i++)
                        if ((l.CassetteMask & (1 << i)) != 0) total++;
                return total;
            }
        }

        /// <summary>Repairs a loaded file (corrupt values, older versions, nulls).</summary>
        public void Sanitize()
        {
            if (Levels == null) Levels = new List<LevelProgress>();
            Levels.RemoveAll(l => l == null || !Enum.IsDefined(typeof(GameStage), l.Stage));
            foreach (var l in Levels)
            {
                if (l.MemoryShards < 0) l.MemoryShards = 0;
                l.CassetteMask &= (1 << CassettesPerLevel) - 1;
            }
            if (!Enum.IsDefined(typeof(GameStage), Stage)) Stage = (int)GameStage.IntroCinematic;
            Stage = (int)GameFlow.ResumeStageFor(CurrentStage);
            Version = CurrentVersion;
        }
    }
}

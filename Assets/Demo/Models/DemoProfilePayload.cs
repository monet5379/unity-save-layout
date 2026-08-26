using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SaveLayout.Demo
{
    /// <summary>
    /// Playground Profile Main payload — not a shipping title schema.
    /// Serialize only via <see cref="DemoPayloadCodec"/>.
    /// </summary>
    public sealed class DemoProfilePayload
    {
        [JsonProperty(DemoSaveConfig.KeyDisplayName)]
        public string DisplayName { get; set; }

        [JsonProperty(DemoSaveConfig.KeyCreatedUtcTicks)]
        public long CreatedUtcTicks { get; set; }

        [JsonProperty(DemoSaveConfig.KeyLastSavedUtcTicks)]
        public long LastSavedUtcTicks { get; set; }

        [JsonProperty(DemoSaveConfig.KeyCharacter)]
        public DemoCharacterPayload Character { get; set; }

        [JsonProperty(DemoSaveConfig.KeyDifficulty)]
        public string Difficulty { get; set; }

        [JsonProperty(DemoSaveConfig.KeyMaxDifficulty)]
        public string MaxDifficulty { get; set; }

        [JsonProperty(DemoSaveConfig.KeyCurrency)]
        public DemoCurrencyPayload Currency { get; set; }

        [JsonProperty(DemoSaveConfig.KeyProgress)]
        public DemoProgressPayload Progress { get; set; }

        [JsonProperty(DemoSaveConfig.KeyStats)]
        public DemoStatsPayload Stats { get; set; }

        [JsonProperty(DemoSaveConfig.KeyLoadout)]
        public DemoLoadoutPayload Loadout { get; set; }

        public int CharacterLevel =>
            Character?.Level ?? DemoSaveConfig.DefaultCharacterLevel;

        public int Gold => Currency?.Gold ?? 0;

        public int PlayCount => Stats?.PlayCount ?? 0;

        public int DeathCount => Stats?.DeathCount ?? 0;

        public string HighestStageId =>
            Progress?.HighestStageId ?? "-";

        public string DisplayNameOrFallback =>
            string.IsNullOrWhiteSpace(DisplayName) ? "(unnamed)" : DisplayName;

        /// <summary>New-game Main payload (empty hub progress).</summary>
        public static DemoProfilePayload CreateNew(string displayName)
        {
            var now = DateTime.UtcNow.Ticks;
            return new DemoProfilePayload
            {
                DisplayName = displayName ?? string.Empty,
                CreatedUtcTicks = now,
                LastSavedUtcTicks = now,
                Character = new DemoCharacterPayload
                {
                    Id = DemoSaveConfig.DefaultCharacterId,
                    Level = DemoSaveConfig.DefaultCharacterLevel,
                    Exp = DemoSaveConfig.DefaultCharacterExp
                },
                Difficulty = DemoSaveConfig.DifficultyAdventure,
                MaxDifficulty = DemoSaveConfig.DifficultyAdventure,
                Currency = new DemoCurrencyPayload(),
                Progress = new DemoProgressPayload
                {
                    UnlockedAreas = new List<string>(DemoSaveConfig.NewGameUnlockedAreas),
                    HighestStageId = DemoSaveConfig.StageHub,
                    Flags = new List<string>()
                },
                Stats = new DemoStatsPayload(),
                Loadout = new DemoLoadoutPayload
                {
                    EquippedItemIds = new List<string>(),
                    BagItemCount = 0
                }
            };
        }

        /// <summary>F1 / scenario sample with mid-campaign numbers.</summary>
        public static DemoProfilePayload CreateSample(string displayName, int playCount = 1)
        {
            var now = DateTime.UtcNow.Ticks;
            return new DemoProfilePayload
            {
                DisplayName = displayName ?? string.Empty,
                CreatedUtcTicks = now,
                LastSavedUtcTicks = now,
                Character = new DemoCharacterPayload
                {
                    Id = DemoSaveConfig.DefaultCharacterId,
                    Level = DemoSaveConfig.SampleCharacterLevel,
                    Exp = DemoSaveConfig.SampleCharacterExp
                },
                Difficulty = DemoSaveConfig.DifficultyAdventure,
                MaxDifficulty = DemoSaveConfig.DifficultyNightmare,
                Currency = new DemoCurrencyPayload
                {
                    Gold = DemoSaveConfig.SampleGold,
                    SoulShard = DemoSaveConfig.SampleSoulShard
                },
                Progress = new DemoProgressPayload
                {
                    UnlockedAreas = new List<string>(DemoSaveConfig.SampleUnlockedAreas),
                    HighestStageId = DemoSaveConfig.StageForest03,
                    Flags = new List<string>(DemoSaveConfig.SampleFlags)
                },
                Stats = new DemoStatsPayload
                {
                    PlayCount = playCount,
                    DeathCount = DemoSaveConfig.SampleDeathCount,
                    TotalPlaySeconds = DemoSaveConfig.SampleTotalPlaySeconds
                },
                Loadout = new DemoLoadoutPayload
                {
                    EquippedItemIds = new List<string>(DemoSaveConfig.SampleEquippedItemIds),
                    BagItemCount = DemoSaveConfig.SampleBagItemCount
                }
            };
        }

        /// <summary>Compatibility shim — prefer <see cref="CreateNew"/> / <see cref="CreateSample"/>.</summary>
        public static DemoProfilePayload Create(string displayName, int playCount = 0)
        {
            return playCount <= 0
                ? CreateNew(displayName)
                : CreateSample(displayName, playCount);
        }

        void EnsureNested()
        {
            Character ??= new DemoCharacterPayload
            {
                Id = DemoSaveConfig.DefaultCharacterId,
                Level = DemoSaveConfig.DefaultCharacterLevel
            };
            Currency ??= new DemoCurrencyPayload();
            Progress ??= new DemoProgressPayload
            {
                UnlockedAreas = new List<string>(),
                HighestStageId = DemoSaveConfig.StageHub,
                Flags = new List<string>()
            };
            Stats ??= new DemoStatsPayload();
            Loadout ??= new DemoLoadoutPayload
            {
                EquippedItemIds = new List<string>()
            };
        }

        /// <summary>Add to currency.gold; touch lastSaved.</summary>
        public DemoProfilePayload AddGold(int amount)
        {
            EnsureNested();
            Currency.Gold += amount;
            LastSavedUtcTicks = DateTime.UtcNow.Ticks;
            return this;
        }

        /// <summary>Bump stats.deathCount; touch lastSaved.</summary>
        public DemoProfilePayload BumpDeathCount()
        {
            EnsureNested();
            Stats.DeathCount += 1;
            LastSavedUtcTicks = DateTime.UtcNow.Ticks;
            return this;
        }

        /// <summary>Increment playCount and refresh lastSaved.</summary>
        public DemoProfilePayload BumpPlayAndTouch()
        {
            EnsureNested();
            Stats.PlayCount += 1;
            LastSavedUtcTicks = DateTime.UtcNow.Ticks;
            return this;
        }

        public static bool IsEmpty(DemoProfilePayload payload)
        {
            if (payload == null)
                return true;
            return string.IsNullOrWhiteSpace(payload.DisplayName);
        }

        public static bool IsEmpty(ProfileData profile)
        {
            if (profile == null)
                return true;
            return IsEmpty(DemoPayloadCodec.FromProfile(profile));
        }

        public static string FormatSummary(DemoProfilePayload payload)
        {
            if (IsEmpty(payload))
                return SaveLayoutLocale.T("title.new_game");

            return SaveLayoutLocale.T(
                "title.slot_summary",
                payload.DisplayNameOrFallback,
                payload.CharacterLevel,
                payload.PlayCount);
        }

        public static string FormatSummary(ProfileData profile)
        {
            return FormatSummary(DemoPayloadCodec.FromProfile(profile));
        }

        /// <summary>Entered screen: Main fields + optional Side line.</summary>
        public static string FormatEnteredDetail(
            DemoProfilePayload payload,
            SideData side = null)
        {
            var sideLine = DemoSidePayload.FormatSummaryLine(side);
            if (payload == null)
            {
                return SaveLayoutLocale.T(
                    "title.entered_detail",
                    "(null)",
                    DemoSaveConfig.DefaultCharacterLevel,
                    0,
                    0,
                    "-",
                    sideLine);
            }

            return SaveLayoutLocale.T(
                "title.entered_detail",
                payload.DisplayNameOrFallback,
                payload.CharacterLevel,
                payload.Gold,
                payload.PlayCount,
                payload.HighestStageId,
                sideLine);
        }

        public static string FormatEnteredDetail(ProfileData profile, SideData side = null)
        {
            return FormatEnteredDetail(DemoPayloadCodec.FromProfile(profile), side);
        }
    }

    public sealed class DemoCharacterPayload
    {
        [JsonProperty(DemoSaveConfig.KeyCharacterId)]
        public string Id { get; set; }

        [JsonProperty(DemoSaveConfig.KeyCharacterLevel)]
        public int Level { get; set; }

        [JsonProperty(DemoSaveConfig.KeyCharacterExp)]
        public int Exp { get; set; }
    }

    public sealed class DemoCurrencyPayload
    {
        [JsonProperty(DemoSaveConfig.KeyGold)]
        public int Gold { get; set; }

        [JsonProperty(DemoSaveConfig.KeySoulShard)]
        public int SoulShard { get; set; }
    }

    public sealed class DemoProgressPayload
    {
        [JsonProperty(DemoSaveConfig.KeyUnlockedAreas)]
        public List<string> UnlockedAreas { get; set; }

        [JsonProperty(DemoSaveConfig.KeyHighestStageId)]
        public string HighestStageId { get; set; }

        [JsonProperty(DemoSaveConfig.KeyFlags)]
        public List<string> Flags { get; set; }
    }

    public sealed class DemoStatsPayload
    {
        [JsonProperty(DemoSaveConfig.KeyPlayCount)]
        public int PlayCount { get; set; }

        [JsonProperty(DemoSaveConfig.KeyDeathCount)]
        public int DeathCount { get; set; }

        [JsonProperty(DemoSaveConfig.KeyTotalPlaySeconds)]
        public int TotalPlaySeconds { get; set; }
    }

    public sealed class DemoLoadoutPayload
    {
        [JsonProperty(DemoSaveConfig.KeyEquippedItemIds)]
        public List<string> EquippedItemIds { get; set; }

        [JsonProperty(DemoSaveConfig.KeyBagItemCount)]
        public int BagItemCount { get; set; }
    }
}

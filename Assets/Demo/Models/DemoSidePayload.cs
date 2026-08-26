using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SaveLayout.Demo
{
    /// <summary>
    /// Playground Side (session / run) payload — not a shipping title schema.
    /// Layout <c>valid</c> lives on <see cref="SideData"/>, not inside this JSON.
    /// Serialize only via <see cref="DemoPayloadCodec"/>.
    /// </summary>
    public sealed class DemoSidePayload
    {
        [JsonProperty(DemoSaveConfig.KeyRunId)]
        public string RunId { get; set; }

        [JsonProperty(DemoSaveConfig.KeyAttempt)]
        public int Attempt { get; set; }

        [JsonProperty(DemoSaveConfig.KeyStage)]
        public DemoSideStagePayload Stage { get; set; }

        [JsonProperty(DemoSaveConfig.KeyRuntime)]
        public DemoSideRuntimePayload Runtime { get; set; }

        [JsonProperty(DemoSaveConfig.KeyTimer)]
        public DemoSideTimerPayload Timer { get; set; }

        public string StageId => Stage?.StageId ?? "-";

        public int GoldInRun => Runtime?.GoldInRun ?? 0;

        /// <summary>Fresh dungeon enter for the selected slot.</summary>
        public static DemoSidePayload CreateSession(int slotIndex, int attempt = 1)
        {
            var now = DateTime.UtcNow.Ticks;
            return new DemoSidePayload
            {
                RunId = $"r_{slotIndex}_{now}",
                Attempt = Math.Max(1, attempt),
                Stage = new DemoSideStagePayload
                {
                    AreaId = DemoSaveConfig.AreaForest,
                    StageId = DemoSaveConfig.StageForest01,
                    CheckpointId = DemoSaveConfig.CheckpointGate
                },
                Runtime = new DemoSideRuntimePayload
                {
                    GoldInRun = 0,
                    Hp = DemoSaveConfig.DefaultMaxHp,
                    MaxHp = DemoSaveConfig.DefaultMaxHp,
                    BagItemIds = new List<string>()
                },
                Timer = new DemoSideTimerPayload
                {
                    ChallengeStartUtcTicks = now,
                    GameplaySeconds = 0d
                }
            };
        }

        /// <summary>F1 sample mid-run Side.</summary>
        public static DemoSidePayload CreateSample(int slotIndex)
        {
            var now = DateTime.UtcNow.Ticks;
            return new DemoSidePayload
            {
                RunId = $"r_sample_{slotIndex}",
                Attempt = DemoSaveConfig.SampleAttempt,
                Stage = new DemoSideStagePayload
                {
                    AreaId = DemoSaveConfig.AreaForest,
                    StageId = DemoSaveConfig.StageForest02,
                    CheckpointId = DemoSaveConfig.CheckpointBridge
                },
                Runtime = new DemoSideRuntimePayload
                {
                    GoldInRun = DemoSaveConfig.SampleGoldInRun,
                    Hp = DemoSaveConfig.SampleHp,
                    MaxHp = DemoSaveConfig.DefaultMaxHp,
                    BagItemIds = new List<string>(DemoSaveConfig.SampleRunBagItemIds)
                },
                Timer = new DemoSideTimerPayload
                {
                    ChallengeStartUtcTicks = now,
                    GameplaySeconds = DemoSaveConfig.SampleGameplaySeconds
                }
            };
        }

        /// <summary>Add to runtime.goldInRun.</summary>
        public DemoSidePayload AddGoldInRun(int amount)
        {
            Runtime ??= new DemoSideRuntimePayload
            {
                BagItemIds = new List<string>()
            };
            Runtime.GoldInRun += amount;
            return this;
        }

        /// <summary>One-line Side status for Entered / diagnose UI.</summary>
        public static string FormatSummaryLine(SideData side)
        {
            if (side == null)
                return SaveLayoutLocale.T("title.side_none");

            var payload = DemoPayloadCodec.FromSide(side);
            if (!side.Valid)
                return SaveLayoutLocale.T("title.side_invalid", payload?.StageId ?? "-");

            return SaveLayoutLocale.T(
                "title.side_valid",
                payload?.StageId ?? "-",
                payload?.GoldInRun ?? 0);
        }
    }

    public sealed class DemoSideStagePayload
    {
        [JsonProperty(DemoSaveConfig.KeyAreaId)]
        public string AreaId { get; set; }

        [JsonProperty(DemoSaveConfig.KeyStageId)]
        public string StageId { get; set; }

        [JsonProperty(DemoSaveConfig.KeyCheckpointId)]
        public string CheckpointId { get; set; }
    }

    public sealed class DemoSideRuntimePayload
    {
        [JsonProperty(DemoSaveConfig.KeyGoldInRun)]
        public int GoldInRun { get; set; }

        [JsonProperty(DemoSaveConfig.KeyHp)]
        public int Hp { get; set; }

        [JsonProperty(DemoSaveConfig.KeyMaxHp)]
        public int MaxHp { get; set; }

        [JsonProperty(DemoSaveConfig.KeyBagItemIds)]
        public List<string> BagItemIds { get; set; }
    }

    public sealed class DemoSideTimerPayload
    {
        [JsonProperty(DemoSaveConfig.KeyChallengeStartUtcTicks)]
        public long ChallengeStartUtcTicks { get; set; }

        [JsonProperty(DemoSaveConfig.KeyGameplaySeconds)]
        public double GameplaySeconds { get; set; }
    }
}

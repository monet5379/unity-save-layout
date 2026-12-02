namespace SaveLayout.Demo
{
    /// <summary>
    /// Playground save-payload configuration (not a shipping title schema).
    /// Maps hub (persistent) vs run (session) axes onto Profile Main / Side / Meta shells.
    /// </summary>
    public static class DemoSaveConfig
    {
        // --- JSON keys: Profile Main payload ---

        public const string KeyDisplayName = "displayName";
        public const string KeyCreatedUtcTicks = "createdUtcTicks";
        public const string KeyLastSavedUtcTicks = "lastSavedUtcTicks";

        public const string KeyCharacter = "character";
        public const string KeyCharacterId = "id";
        public const string KeyCharacterLevel = "level";
        public const string KeyCharacterExp = "exp";

        public const string KeyDifficulty = "difficulty";
        public const string KeyMaxDifficulty = "maxDifficulty";

        public const string KeyCurrency = "currency";
        public const string KeyGold = "gold";
        public const string KeySoulShard = "soulShard";

        public const string KeyProgress = "progress";
        public const string KeyUnlockedAreas = "unlockedAreas";
        public const string KeyHighestStageId = "highestStageId";
        public const string KeyFlags = "flags";

        public const string KeyStats = "stats";
        public const string KeyPlayCount = "playCount";
        public const string KeyDeathCount = "deathCount";
        public const string KeyTotalPlaySeconds = "totalPlaySeconds";

        public const string KeyLoadout = "loadout";
        public const string KeyEquippedItemIds = "equippedItemIds";
        public const string KeyBagItemCount = "bagItemCount";

        /// <summary>Legacy root playCount (pre-nested stats). Readers fall back to this.</summary>
        public const string KeyLegacyPlayCount = "playCount";

        // --- JSON keys: Side payload ---

        public const string KeyRunId = "runId";
        public const string KeyAttempt = "attempt";

        public const string KeyStage = "stage";
        public const string KeyAreaId = "areaId";
        public const string KeyStageId = "stageId";
        public const string KeyCheckpointId = "checkpointId";

        public const string KeyRuntime = "runtime";
        public const string KeyGoldInRun = "goldInRun";
        public const string KeyHp = "hp";
        public const string KeyMaxHp = "maxHp";
        public const string KeyBagItemIds = "bagItemIds";

        public const string KeyTimer = "timer";
        public const string KeyChallengeStartUtcTicks = "challengeStartUtcTicks";
        public const string KeyGameplaySeconds = "gameplaySeconds";

        // --- Defaults (new game / empty hub progress) ---

        public const string DefaultCharacterId = "adventurer";
        public const int DefaultCharacterLevel = 1;
        public const int DefaultCharacterExp = 0;

        public const string DifficultyAdventure = "Adventure";
        public const string DifficultyNightmare = "Nightmare";

        public const string AreaHub = "Hub";
        public const string AreaForest = "Forest";
        public const string AreaCave = "Cave";

        public const string StageHub = "Hub_01";
        public const string StageForest01 = "Forest_01";
        public const string StageForest02 = "Forest_02";
        public const string StageForest03 = "Forest_03";
        public const string StageCave01 = "Cave_01";

        public const string CheckpointBridge = "cp_bridge";
        public const string CheckpointGate = "cp_gate";

        public const string FlagTutorialDone = "tutorial_done";
        public const string FlagBossForestCleared = "boss_forest_cleared";

        public const string ItemSword01 = "sword_01";
        public const string ItemRingCommon = "ring_common";
        public const string ItemPotion = "potion";
        public const string ItemScrap = "scrap";

        public const int DefaultMaxHp = 100;
        public const int SampleCharacterLevel = 12;
        public const int SampleCharacterExp = 340;
        public const int SampleGold = 1500;
        public const int SampleSoulShard = 3;
        public const int SampleDeathCount = 11;
        public const int SampleTotalPlaySeconds = 18640;
        public const int SampleBagItemCount = 8;
        public const int SampleGoldInRun = 420;
        public const int SampleHp = 72;
        public const float SampleGameplaySeconds = 612.5f;
        public const int SampleAttempt = 3;

        /// <summary>Areas unlocked on a fresh profile (hub only).</summary>
        public static readonly string[] NewGameUnlockedAreas = { AreaHub };

        /// <summary>Sample mid-campaign unlocks for F1 inject.</summary>
        public static readonly string[] SampleUnlockedAreas = { AreaHub, AreaForest };

        public static readonly string[] SampleFlags = { FlagTutorialDone, FlagBossForestCleared };

        public static readonly string[] SampleEquippedItemIds = { ItemSword01, ItemRingCommon };

        public static readonly string[] SampleRunBagItemIds = { ItemPotion, ItemScrap };
    }
}

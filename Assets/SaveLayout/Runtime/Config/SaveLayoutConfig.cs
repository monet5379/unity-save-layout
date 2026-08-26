namespace SaveLayout
{
    /// <summary>
    /// Product name, slot count, and save cooldown. Call Configure before load/save.
    /// </summary>
    public static class SaveLayoutConfig
    {
        public const int DefaultSlotCount = 3;
        public const float DefaultSaveCooldownSeconds = 0.5f;

        public static string ProductName { get; private set; } = "SaveLayout";
        public static int SlotCount { get; private set; } = DefaultSlotCount;
        public static float SaveCooldownSeconds { get; private set; } = DefaultSaveCooldownSeconds;

        public static bool UseDevSuffix
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                return true;
#else
                return false;
#endif
            }
        }

        public static void Configure(
            string productName,
            int slotCount = DefaultSlotCount,
            float saveCooldownSeconds = DefaultSaveCooldownSeconds)
        {
            if (string.IsNullOrWhiteSpace(productName))
                productName = "SaveLayout";

            ProductName = productName.Trim();
            SlotCount = slotCount < 1 ? DefaultSlotCount : slotCount;
            SaveCooldownSeconds = saveCooldownSeconds < 0f ? 0f : saveCooldownSeconds;
        }
    }
}

using Newtonsoft.Json;

namespace SaveLayout
{
    public sealed class MetaData
    {
        [JsonProperty("selectedProfileIndex")]
        public int SelectedProfileIndex { get; set; }

        [JsonProperty("metaSequence")]
        public long MetaSequence { get; set; }

        public static MetaData CreateDefault()
        {
            return new MetaData
            {
                SelectedProfileIndex = 0,
                MetaSequence = 0
            };
        }

        public void ClampSelectedIndex(int slotCount)
        {
            if (slotCount <= 0)
            {
                SelectedProfileIndex = 0;
                return;
            }

            if (SelectedProfileIndex < 0)
                SelectedProfileIndex = 0;
            else if (SelectedProfileIndex >= slotCount)
                SelectedProfileIndex = slotCount - 1;
        }
    }
}

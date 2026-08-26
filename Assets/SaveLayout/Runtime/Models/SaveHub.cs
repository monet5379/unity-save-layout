namespace SaveLayout
{
    /// <summary>
    /// In-memory hub assembled from Meta + Profile0..N. Disk truth is the profile files.
    /// </summary>
    public sealed class SaveHub
    {
        public MetaData Meta { get; set; } = MetaData.CreateDefault();

        /// <summary>Nullable slots; corrupt/empty load yields null for that index only.</summary>
        public ProfileData[] Profiles { get; set; }

        public SaveHub()
        {
            Profiles = new ProfileData[SaveLayoutConfig.SlotCount];
        }

        public SaveHub(int slotCount)
        {
            Profiles = new ProfileData[slotCount];
        }

        public int SelectedIndex => Meta != null ? Meta.SelectedProfileIndex : 0;

        public ProfileData SelectedProfile
        {
            get
            {
                var i = SelectedIndex;
                if (Profiles == null || i < 0 || i >= Profiles.Length)
                    return null;
                return Profiles[i];
            }
        }

        public static SaveHub CreateDefault(int slotCount)
        {
            var hub = new SaveHub(slotCount)
            {
                Meta = MetaData.CreateDefault()
            };
            for (var i = 0; i < slotCount; i++)
                hub.Profiles[i] = ProfileData.CreateDefault();
            return hub;
        }
    }
}

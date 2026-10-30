namespace SaveLayout
{
    public enum SlotDiskStatus
    {
        Missing,
        Ok,
        Empty,
        Corrupt,
        NullInMemory
    }

    public sealed class SlotStatus
    {
        public int Index { get; set; }
        public SlotDiskStatus Status { get; set; }
        public string Path { get; set; }
        public bool FileExists { get; set; }

        public string SidePath { get; set; }
        public bool SideExists { get; set; }
        public SlotDiskStatus SideStatus { get; set; }
        public bool SideValid { get; set; }
    }

    public sealed class SlotReport
    {
        public string MetaPath { get; set; }
        public bool MetaExists { get; set; }
        public SlotDiskStatus MetaStatus { get; set; }
        public int SelectedProfileIndex { get; set; }
        public SlotStatus[] Slots { get; set; }
        public string Summary { get; set; }
    }
}

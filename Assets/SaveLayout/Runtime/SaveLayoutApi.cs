using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;

namespace SaveLayout
{
    /// <summary>
    /// Host-facing facade: configure, load with recovery, pending save, diagnose.
    /// </summary>
    public sealed class SaveLayoutApi
    {
        readonly SaveService _save = new SaveService();

        public SaveHub Hub => _save.Hub;
        public bool HasPendingSave => _save.HasPendingSave;

        public void Configure(
            string productName,
            int slotCount = SaveLayoutConfig.DefaultSlotCount,
            float saveCooldownSeconds = SaveLayoutConfig.DefaultSaveCooldownSeconds)
        {
            SaveLayoutConfig.Configure(productName, slotCount, saveCooldownSeconds);
        }

        public SaveHub LoadWithRecovery()
        {
            return RecoveryService.LoadWithRecovery(_save);
        }

        public SlotReport Diagnose()
        {
            return RecoveryService.Diagnose(_save.Hub);
        }

        public void SelectSlot(int index) => _save.SelectSlot(index);

        public void SetProfilePayload(int index, JObject payload) =>
            _save.SetProfilePayload(index, payload);

        public void EnsureSelectedProfileSeeded() => _save.EnsureSelectedProfileExists();

        public void ClearProfileSlot(int index) => _save.ClearProfileSlot(index);

        public void SaveSide(int slotIndex, JObject payload = null)
        {
            var side = SideData.CreateDefault();
            side.Valid = true;
            side.Payload = payload ?? new JObject();
            _save.WriteSide(slotIndex, side);
        }

        public bool TryGetSide(int slotIndex, out SideData side) =>
            _save.TryReadSide(slotIndex, out side);

        public bool IsSideValid(int slotIndex) => _save.IsSideValid(slotIndex);

        public void InvalidateSide(int slotIndex) => _save.InvalidateSide(slotIndex);

        public void ClearSide(int slotIndex) => _save.ClearSide(slotIndex);

        public void Save() => _save.Save();

        public void ProcessPendingSave() => _save.ProcessPendingSave();

        public void FlushNow() => _save.FlushNow();

        public IReadOnlyList<string> GetCanonicalPaths() => SavePaths.GetCanonicalPaths();

        public void DeleteCanonicalFiles(bool includeBackupFolder)
        {
            foreach (var path in SavePaths.GetCanonicalPaths())
                AtomicFile.DeleteIfExists(path);

            // Also clear leftover temps next to canonicals
            foreach (var path in SavePaths.GetCanonicalPaths())
                AtomicFile.DeleteIfExists(path + ".tmp");

            if (includeBackupFolder && Directory.Exists(SavePaths.BackupDirectory))
            {
                try
                {
                    Directory.Delete(SavePaths.BackupDirectory, recursive: true);
                }
                catch (IOException)
                {
                    // best effort
                }
            }
        }

        /// <summary>Demo/Editor: write raw text to a profile path (scenario inject).</summary>
        public void InjectProfileFile(int slotIndex, string contents)
        {
            AtomicFile.Write(SavePaths.ProfilePath(slotIndex), contents ?? string.Empty);
        }

        public void InjectEmptyProfile(int slotIndex)
        {
            AtomicFile.Write(SavePaths.ProfilePath(slotIndex), string.Empty);
        }

        public void InjectCorruptProfile(int slotIndex)
        {
            AtomicFile.Write(SavePaths.ProfilePath(slotIndex), "{ not valid json");
        }

        public void InjectSide(int slotIndex, SideData data)
        {
            _save.WriteSide(slotIndex, data ?? SideData.CreateDefault());
        }

        public void InjectEmptySide(int slotIndex)
        {
            AtomicFile.Write(SavePaths.SidePath(slotIndex), string.Empty);
        }

        public void InjectCorruptSide(int slotIndex)
        {
            AtomicFile.Write(SavePaths.SidePath(slotIndex), "{ not valid json");
        }

        public void InjectInvalidSide(int slotIndex, JObject payload = null)
        {
            var side = SideData.CreateDefault();
            side.Valid = false;
            side.Payload = payload ?? new JObject();
            _save.WriteSide(slotIndex, side);
        }

        public void InjectMetaOnly()
        {
            DeleteCanonicalFiles(includeBackupFolder: false);
            var meta = MetaData.CreateDefault();
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(meta, Newtonsoft.Json.Formatting.Indented);
            AtomicFile.Write(SavePaths.MetaPath, json);
        }

        public void InjectNothing()
        {
            DeleteCanonicalFiles(includeBackupFolder: true);
        }
    }
}

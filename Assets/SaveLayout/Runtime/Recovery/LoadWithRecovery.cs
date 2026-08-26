using System.IO;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

namespace SaveLayout
{
    public static class RecoveryService
    {
        public static SaveHub LoadWithRecovery(SaveService saveService)
        {
            if (SavePaths.AnyLayoutFileExists())
            {
                var hub = LoadService.LoadAssemble(isolateFailures: true);
                saveService.SetHub(hub);
                return hub;
            }

            var defaults = SaveHub.CreateDefault(SaveLayoutConfig.SlotCount);
            saveService.FlushEntireLayout(defaults);
            Debug.Log("[SaveLayout] No disk data; created default hub.");
            return defaults;
        }

        public static SlotReport Diagnose(SaveHub hub)
        {
            var report = new SlotReport
            {
                MetaPath = SavePaths.MetaPath,
                MetaExists = File.Exists(SavePaths.MetaPath),
                SelectedProfileIndex = hub?.Meta?.SelectedProfileIndex ?? 0,
                Slots = new SlotStatus[SaveLayoutConfig.SlotCount]
            };

            report.MetaStatus = ClassifyMeta(report.MetaPath, report.MetaExists);

            for (var i = 0; i < SaveLayoutConfig.SlotCount; i++)
            {
                var path = SavePaths.ProfilePath(i);
                var exists = File.Exists(path);
                var status = ClassifyProfile(path, exists, hub?.Profiles != null && i < hub.Profiles.Length ? hub.Profiles[i] : null);
                report.Slots[i] = new SlotStatus
                {
                    Index = i,
                    Path = path,
                    FileExists = exists,
                    Status = status
                };
            }

            var sb = new StringBuilder();
            sb.Append($"Meta={report.MetaStatus} selected={report.SelectedProfileIndex}");
            for (var i = 0; i < report.Slots.Length; i++)
                sb.Append($" | P{i}={report.Slots[i].Status}");
            report.Summary = sb.ToString();
            return report;
        }

        static SlotDiskStatus ClassifyMeta(string path, bool exists)
        {
            if (!exists)
                return SlotDiskStatus.Missing;
            if (SlotFailureHandler.IsEmptyFile(path))
                return SlotDiskStatus.Empty;
            try
            {
                var json = AtomicFile.TryReadAllText(path);
                var meta = JsonConvert.DeserializeObject<MetaData>(json);
                return meta == null ? SlotDiskStatus.Corrupt : SlotDiskStatus.Ok;
            }
            catch
            {
                return SlotDiskStatus.Corrupt;
            }
        }

        static SlotDiskStatus ClassifyProfile(string path, bool exists, ProfileData inMemory)
        {
            if (inMemory == null && exists)
            {
                // Disk present but memory null after isolation
            }

            if (!exists)
                return inMemory == null ? SlotDiskStatus.Missing : SlotDiskStatus.Ok;

            if (SlotFailureHandler.IsEmptyFile(path))
                return SlotDiskStatus.Empty;

            try
            {
                var json = AtomicFile.TryReadAllText(path);
                var profile = SlotFailureHandler.TryDeserializeProfile(json, out _);
                if (profile == null)
                    return SlotDiskStatus.Corrupt;
                if (inMemory == null)
                    return SlotDiskStatus.NullInMemory;
                return SlotDiskStatus.Ok;
            }
            catch
            {
                return SlotDiskStatus.Corrupt;
            }
        }
    }
}

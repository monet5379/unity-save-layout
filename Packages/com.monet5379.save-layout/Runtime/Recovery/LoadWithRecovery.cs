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
            Debug.Log(SaveLayoutLocale.T("log.no_disk_data"));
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
                var sidePath = SavePaths.SidePath(i);
                var sideExists = File.Exists(sidePath);
                var sideStatus = ClassifySide(sidePath, sideExists, out var sideValid);
                report.Slots[i] = new SlotStatus
                {
                    Index = i,
                    Path = path,
                    FileExists = exists,
                    Status = status,
                    SidePath = sidePath,
                    SideExists = sideExists,
                    SideStatus = sideStatus,
                    SideValid = sideValid
                };
            }

            var sb = new StringBuilder();
            sb.Append(SaveLayoutLocale.T(
                "diagnose.summary_meta",
                SaveLayoutLocale.FormatDiskStatus(report.MetaStatus),
                report.SelectedProfileIndex));
            for (var i = 0; i < report.Slots.Length; i++)
            {
                var s = report.Slots[i];
                var sideStatusText = SaveLayoutLocale.FormatDiskStatus(s.SideStatus);
                var sidePart = s.SideStatus == SlotDiskStatus.Ok
                    ? SaveLayoutLocale.T("diagnose.side_ok", sideStatusText, s.SideValid ? 1 : 0)
                    : SaveLayoutLocale.T("diagnose.side_other", sideStatusText);
                sb.Append(SaveLayoutLocale.T(
                    "diagnose.summary_slot",
                    i,
                    SaveLayoutLocale.FormatDiskStatus(s.Status),
                    sidePart));
            }

            report.Summary = sb.ToString();
            return report;
        }

        static SlotDiskStatus ClassifySide(string path, bool exists, out bool sideValid)
        {
            sideValid = false;
            if (!exists)
                return SlotDiskStatus.Missing;
            if (SlotFailureHandler.IsEmptyFile(path))
                return SlotDiskStatus.Empty;

            try
            {
                var json = AtomicFile.TryReadAllText(path);
                var side = SlotFailureHandler.TryDeserializeSide(json, out _);
                if (side == null)
                    return SlotDiskStatus.Corrupt;
                sideValid = side.Valid;
                return SlotDiskStatus.Ok;
            }
            catch
            {
                return SlotDiskStatus.Corrupt;
            }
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

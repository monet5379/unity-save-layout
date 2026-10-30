using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace SaveLayout
{
    public static class SlotFailureHandler
    {
        /// <summary>
        /// Empty and corrupt share one policy: timestamp backup then slot null.
        /// </summary>
        public static ProfileData HandleBadProfile(int slotIndex, string path, string reason)
        {
            Debug.LogWarning(SaveLayoutLocale.T(
                "log.profile_bad",
                slotIndex,
                SaveLayoutLocale.FormatFailureReason(reason)));
            try
            {
                BackupStore.BackupProfile(slotIndex, path);
            }
            catch (Exception e)
            {
                Debug.LogError(SaveLayoutLocale.T("log.profile_backup_failed", slotIndex, e.Message));
                AtomicFile.DeleteIfExists(path);
            }

            return null;
        }

        public static bool IsEmptyFile(string path)
        {
            if (!File.Exists(path))
                return false;
            var info = new FileInfo(path);
            return info.Length == 0;
        }

        public static ProfileData TryDeserializeProfile(string json, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                error = "empty content";
                return null;
            }

            try
            {
                var profile = JsonConvert.DeserializeObject<ProfileData>(json);
                if (profile == null)
                {
                    error = "null deserialize";
                    return null;
                }

                if (profile.Payload == null)
                    profile.Payload = new Newtonsoft.Json.Linq.JObject();

                return profile;
            }
            catch (Exception e)
            {
                error = e.Message;
                return null;
            }
        }

        /// <summary>
        /// Empty and corrupt Side share one policy: timestamp backup then treat as missing.
        /// </summary>
        public static SideData HandleBadSide(int slotIndex, string path, string reason)
        {
            Debug.LogWarning(SaveLayoutLocale.T(
                "log.side_bad",
                slotIndex,
                SaveLayoutLocale.FormatFailureReason(reason)));
            try
            {
                BackupStore.BackupSide(slotIndex, path);
            }
            catch (Exception e)
            {
                Debug.LogError(SaveLayoutLocale.T("log.side_backup_failed", slotIndex, e.Message));
                AtomicFile.DeleteIfExists(path);
            }

            return null;
        }

        public static SideData TryDeserializeSide(string json, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                error = "empty content";
                return null;
            }

            try
            {
                var side = JsonConvert.DeserializeObject<SideData>(json);
                if (side == null)
                {
                    error = "null deserialize";
                    return null;
                }

                if (side.Payload == null)
                    side.Payload = new Newtonsoft.Json.Linq.JObject();

                return side;
            }
            catch (Exception e)
            {
                error = e.Message;
                return null;
            }
        }
    }
}

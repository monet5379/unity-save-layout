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
            Debug.LogWarning($"[SaveLayout] Profile {slotIndex} {reason}; backing up and nulling slot.");
            try
            {
                BackupStore.BackupProfile(slotIndex, path);
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveLayout] Backup failed for profile {slotIndex}: {e.Message}");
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
    }
}

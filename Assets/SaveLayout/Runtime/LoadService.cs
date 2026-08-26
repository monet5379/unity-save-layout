using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace SaveLayout
{
    public static class LoadService
    {
        public static SaveHub LoadAssemble(bool isolateFailures = true)
        {
            var slotCount = SaveLayoutConfig.SlotCount;
            var hub = new SaveHub(slotCount)
            {
                Meta = LoadMeta(isolateFailures)
            };
            hub.Meta.ClampSelectedIndex(slotCount);

            for (var i = 0; i < slotCount; i++)
                hub.Profiles[i] = LoadProfileSlot(i, isolateFailures);

            return hub;
        }

        public static MetaData LoadMeta(bool isolateFailures)
        {
            _ = isolateFailures;
            var path = SavePaths.MetaPath;
            if (!File.Exists(path))
                return MetaData.CreateDefault();

            if (SlotFailureHandler.IsEmptyFile(path))
            {
                Debug.LogWarning("[SaveLayout] Meta file empty; rewriting defaults (profiles untouched).");
                return RewriteDefaultMeta(path);
            }

            try
            {
                var json = AtomicFile.TryReadAllText(path);
                var meta = JsonConvert.DeserializeObject<MetaData>(json);
                if (meta == null)
                {
                    Debug.LogWarning("[SaveLayout] Meta deserialize null; rewriting defaults.");
                    return RewriteDefaultMeta(path);
                }

                return meta;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveLayout] Meta corrupt ({e.Message}); rewriting defaults.");
                return RewriteDefaultMeta(path);
            }
        }

        static MetaData RewriteDefaultMeta(string path)
        {
            var meta = MetaData.CreateDefault();
            try
            {
                var json = JsonConvert.SerializeObject(meta, Formatting.Indented);
                AtomicFile.Write(path, json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveLayout] Failed to rewrite Meta defaults: {e.Message}");
            }

            return meta;
        }

        public static ProfileData LoadProfileSlot(int slotIndex, bool isolateFailures)
        {
            var path = SavePaths.ProfilePath(slotIndex);
            if (!File.Exists(path))
                return null;

            if (SlotFailureHandler.IsEmptyFile(path))
            {
                if (isolateFailures)
                    return SlotFailureHandler.HandleBadProfile(slotIndex, path, "empty");
                return null;
            }

            string json;
            try
            {
                json = AtomicFile.TryReadAllText(path);
            }
            catch (Exception e)
            {
                if (isolateFailures)
                    return SlotFailureHandler.HandleBadProfile(slotIndex, path, $"read failed: {e.Message}");
                return null;
            }

            var profile = SlotFailureHandler.TryDeserializeProfile(json, out var error);
            if (profile == null)
            {
                if (isolateFailures)
                    return SlotFailureHandler.HandleBadProfile(slotIndex, path, $"corrupt: {error}");
                return null;
            }

            return profile;
        }
    }
}

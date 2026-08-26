using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace SaveLayout
{
    public sealed class SaveService
    {
        readonly JsonSerializerSettings _jsonSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore
        };

        SaveHub _hub;
        bool _pending;
        float _lastFlushUnscaledTime = -999f;

        public SaveHub Hub => _hub;
        public bool HasPendingSave => _pending;

        public void SetHub(SaveHub hub)
        {
            _hub = hub ?? SaveHub.CreateDefault(SaveLayoutConfig.SlotCount);
        }

        public void SelectSlot(int index)
        {
            EnsureHub();
            if (index < 0 || index >= SaveLayoutConfig.SlotCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            _hub.Meta.SelectedProfileIndex = index;
        }

        public void SetProfilePayload(int index, JObject payload)
        {
            EnsureHub();
            if (index < 0 || index >= SaveLayoutConfig.SlotCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (_hub.Profiles[index] == null)
                _hub.Profiles[index] = ProfileData.CreateDefault();

            _hub.Profiles[index].Payload = payload ?? new JObject();
        }

        public void EnsureSelectedProfileExists()
        {
            EnsureHub();
            var i = _hub.Meta.SelectedProfileIndex;
            if (_hub.Profiles[i] == null)
                _hub.Profiles[i] = ProfileData.CreateDefault();
        }

        /// <summary>
        /// Intentional clear: delete profile file and null the hub slot. Does not touch Meta.
        /// Avoids the empty-file → backup failure path used for corrupt recovery.
        /// </summary>
        public void ClearProfileSlot(int index)
        {
            EnsureHub();
            if (index < 0 || index >= SaveLayoutConfig.SlotCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            AtomicFile.DeleteIfExists(SavePaths.ProfilePath(index));
            AtomicFile.DeleteIfExists(SavePaths.ProfilePath(index) + ".tmp");
            _hub.Profiles[index] = null;
        }

        /// <summary>May only set pending; call ProcessPendingSave from host Update.</summary>
        public void Save()
        {
            EnsureHub();
            _pending = true;
        }

        public void ProcessPendingSave()
        {
            if (!_pending)
                return;

            var cooldown = SaveLayoutConfig.SaveCooldownSeconds;
            var now = Time.unscaledTime;
            if (now - _lastFlushUnscaledTime < cooldown)
                return;

            FlushSelectedSlot();
            _pending = false;
            _lastFlushUnscaledTime = now;
        }

        /// <summary>Immediate flush (Editor / Demo inject). Still writes selected slot only.</summary>
        public void FlushNow()
        {
            EnsureHub();
            FlushSelectedSlot();
            _pending = false;
            _lastFlushUnscaledTime = Time.unscaledTime;
        }

        void FlushSelectedSlot()
        {
            EnsureHub();
            _hub.Meta.ClampSelectedIndex(SaveLayoutConfig.SlotCount);
            var index = _hub.Meta.SelectedProfileIndex;

            if (_hub.Profiles[index] == null)
                _hub.Profiles[index] = ProfileData.CreateDefault();

            _hub.Meta.MetaSequence++;

            var profileJson = JsonConvert.SerializeObject(_hub.Profiles[index], _jsonSettings);
            AtomicFile.Write(SavePaths.ProfilePath(index), profileJson);

            var metaJson = JsonConvert.SerializeObject(_hub.Meta, _jsonSettings);
            AtomicFile.Write(SavePaths.MetaPath, metaJson);
        }

        /// <summary>Write Meta + every non-null profile (initial default hub).</summary>
        public void FlushEntireLayout(SaveHub hub)
        {
            _hub = hub ?? SaveHub.CreateDefault(SaveLayoutConfig.SlotCount);
            _hub.Meta.ClampSelectedIndex(SaveLayoutConfig.SlotCount);

            for (var i = 0; i < SaveLayoutConfig.SlotCount; i++)
            {
                if (_hub.Profiles[i] == null)
                    continue;

                var profileJson = JsonConvert.SerializeObject(_hub.Profiles[i], _jsonSettings);
                AtomicFile.Write(SavePaths.ProfilePath(i), profileJson);
            }

            var metaJson = JsonConvert.SerializeObject(_hub.Meta, _jsonSettings);
            AtomicFile.Write(SavePaths.MetaPath, metaJson);
            _lastFlushUnscaledTime = Time.unscaledTime;
            _pending = false;
        }

        void EnsureHub()
        {
            if (_hub == null)
                _hub = SaveHub.CreateDefault(SaveLayoutConfig.SlotCount);
            if (_hub.Meta == null)
                _hub.Meta = MetaData.CreateDefault();
            if (_hub.Profiles == null || _hub.Profiles.Length != SaveLayoutConfig.SlotCount)
            {
                var resized = new ProfileData[SaveLayoutConfig.SlotCount];
                if (_hub.Profiles != null)
                {
                    for (var i = 0; i < Math.Min(_hub.Profiles.Length, resized.Length); i++)
                        resized[i] = _hub.Profiles[i];
                }

                _hub.Profiles = resized;
            }
        }
    }
}

using System;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace SaveLayout.Demo
{
    /// <summary>
    /// Wraps SaveLayoutApi for title / slot select UI.
    /// </summary>
    public sealed class TitleSaveBridge
    {
        readonly DemoHost _host;

        public TitleSaveBridge(DemoHost host)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
        }

        public SaveLayoutApi Api => _host.Api;

        public SaveHub Hub => Api?.Hub;

        public int SlotCount => SaveLayoutConfig.SlotCount;

        public int SelectedIndex => Hub?.SelectedIndex ?? 0;

        public void Reload()
        {
            Api.LoadWithRecovery();
        }

        public ProfileData GetProfile(int index)
        {
            var hub = Hub;
            if (hub?.Profiles == null || index < 0 || index >= hub.Profiles.Length)
                return null;
            return hub.Profiles[index];
        }

        public bool IsSlotEmpty(int index) => DemoProfileStub.IsEmpty(GetProfile(index));

        /// <summary>Select slot, seed new game payload if empty, flush Meta+Profile.</summary>
        public void EnterSlot(int index)
        {
            Api.SelectSlot(index);
            if (IsSlotEmpty(index))
            {
                var name = $"Profile {index + 1}";
                Api.SetProfilePayload(index, DemoProfileStub.Create(name, playCount: 0));
            }
            else
            {
                var profile = GetProfile(index);
                var name = DemoProfileStub.GetDisplayName(profile?.Payload);
                var playCount = (profile?.Payload?.Value<int?>("playCount") ?? 0) + 1;
                Api.SetProfilePayload(index, DemoProfileStub.Create(name, playCount));
            }

            Api.EnsureSelectedProfileSeeded();
            Api.FlushNow();
        }

        public void ClearSlot(int index)
        {
            Api.ClearProfileSlot(index);
        }
    }
}

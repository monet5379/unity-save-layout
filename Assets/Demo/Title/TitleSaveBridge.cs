using System;

namespace SaveLayout.Demo
{
    /// <summary>
    /// Wraps SaveLayoutApi for title / slot select UI.
    /// Demo code stays typed; JObject only at <see cref="DemoPayloadCodec"/> boundary.
    /// </summary>
    public sealed class TitleSaveBridge
    {
        public const int LootGoldPerTick = 100;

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

        public bool TryGetMain(int index, out DemoProfilePayload payload)
        {
            payload = DemoPayloadCodec.FromProfile(GetProfile(index));
            return payload != null;
        }

        public bool IsSlotEmpty(int index) => DemoProfilePayload.IsEmpty(GetProfile(index));

        /// <summary>Select slot, seed new game payload if empty, flush Meta+Profile.</summary>
        public void EnterSlot(int index)
        {
            Api.SelectSlot(index);
            if (IsSlotEmpty(index))
            {
                SetMain(index, DemoProfilePayload.CreateNew($"Profile {index + 1}"));
            }
            else
            {
                TryGetMain(index, out var main);
                if (main == null)
                    main = DemoProfilePayload.CreateNew($"Profile {index + 1}");
                else
                    main.BumpPlayAndTouch();
                SetMain(index, main);
            }

            Api.EnsureSelectedProfileSeeded();
            Api.FlushNow();
        }

        public void ClearSlot(int index)
        {
            Api.ClearProfileSlot(index);
        }

        public bool TryGetSide(int index, out SideData side)
        {
            side = null;
            return Api != null && Api.TryGetSide(index, out side);
        }

        public bool TryGetSidePayload(int index, out DemoSidePayload payload)
        {
            payload = null;
            if (!TryGetSide(index, out var side))
                return false;
            payload = DemoPayloadCodec.FromSide(side);
            return payload != null;
        }

        public bool IsSideContinueable(int index)
        {
            return TryGetSide(index, out var side) && side != null && side.Valid;
        }

        /// <summary>Start a fresh Side session unless one is already valid.</summary>
        /// <returns>true if a new session was written.</returns>
        public bool StartRun(int index)
        {
            if (Api == null)
                return false;
            if (IsSideContinueable(index))
                return false;

            var attempt = 1;
            if (TryGetSidePayload(index, out var previous))
                attempt = previous.Attempt + 1;

            Api.SelectSlot(index);
            SetSide(index, DemoSidePayload.CreateSession(index, attempt));
            return true;
        }

        /// <summary>Add gold to Side runtime only (Main unchanged).</summary>
        /// <returns>true if Side was valid and updated.</returns>
        public bool LootTick(int index, int amount = LootGoldPerTick)
        {
            if (Api == null || !IsSideContinueable(index))
                return false;

            if (!TryGetSidePayload(index, out var side) || side == null)
                return false;

            side.AddGoldInRun(amount);
            Api.SelectSlot(index);
            SetSide(index, side);
            return true;
        }

        public void GiveUp(int index)
        {
            EndRun(index, bumpDeath: false);
        }

        /// <summary>Die: bank run gold into Main, bump deathCount, clear Side (hub again).</summary>
        public bool Die(int index)
        {
            return EndRun(index, bumpDeath: true);
        }

        /// <summary>
        /// Hades-style run end: keep meta loot on Main, clear Side.
        /// Give Up and Death both return to hub this way; Death also increments deathCount.
        /// </summary>
        bool EndRun(int index, bool bumpDeath)
        {
            if (Api == null || !IsSideContinueable(index))
                return false;

            TryGetSidePayload(index, out var side);
            var loot = side?.GoldInRun ?? 0;

            if (!TryGetMain(index, out var main) || main == null)
                main = DemoProfilePayload.CreateNew("(unnamed)");

            main.AddGold(loot);
            if (bumpDeath)
                main.BumpDeathCount();

            Api.SelectSlot(index);
            SetMain(index, main);
            Api.EnsureSelectedProfileSeeded();
            Api.FlushNow();
            Api.ClearSide(index);
            return true;
        }

        void SetMain(int index, DemoProfilePayload payload)
        {
            Api.SetProfilePayload(index, DemoPayloadCodec.ToJObject(payload));
        }

        void SetSide(int index, DemoSidePayload payload)
        {
            Api.SaveSide(index, DemoPayloadCodec.ToJObject(payload));
        }
    }
}

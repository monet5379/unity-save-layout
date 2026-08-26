using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SaveLayout.Demo
{
    /// <summary>
    /// Demo title boundary: package shells keep <see cref="JObject"/> payloads;
    /// Demo code uses typed <see cref="DemoProfilePayload"/> / <see cref="DemoSidePayload"/>.
    /// </summary>
    public static class DemoPayloadCodec
    {
        static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public static DemoProfilePayload FromProfile(ProfileData profile)
        {
            if (profile?.Payload == null || !profile.Payload.HasValues)
                return null;

            return FromJObject(profile.Payload);
        }

        public static DemoProfilePayload FromJObject(JObject payload)
        {
            if (payload == null || !payload.HasValues)
                return null;

            ApplyLegacyPlayCount(payload);

            var typed = payload.ToObject<DemoProfilePayload>(JsonSerializer.Create(Settings));
            if (typed == null)
                return null;

            typed.Character ??= new DemoCharacterPayload
            {
                Id = DemoSaveConfig.DefaultCharacterId,
                Level = DemoSaveConfig.DefaultCharacterLevel
            };
            typed.Currency ??= new DemoCurrencyPayload();
            typed.Progress ??= new DemoProgressPayload();
            typed.Stats ??= new DemoStatsPayload();
            typed.Loadout ??= new DemoLoadoutPayload();
            return typed;
        }

        public static JObject ToJObject(DemoProfilePayload payload)
        {
            if (payload == null)
                return new JObject();

            var token = JToken.FromObject(payload, JsonSerializer.Create(Settings));
            var obj = token as JObject ?? new JObject();
            obj.Remove(DemoSaveConfig.KeyLegacyPlayCount);
            return obj;
        }

        public static DemoSidePayload FromSide(SideData side)
        {
            if (side?.Payload == null || !side.Payload.HasValues)
                return null;

            return FromSideJObject(side.Payload);
        }

        public static DemoSidePayload FromSideJObject(JObject payload)
        {
            if (payload == null || !payload.HasValues)
                return null;

            var typed = payload.ToObject<DemoSidePayload>(JsonSerializer.Create(Settings));
            if (typed == null)
                return null;

            typed.Stage ??= new DemoSideStagePayload();
            typed.Runtime ??= new DemoSideRuntimePayload();
            typed.Timer ??= new DemoSideTimerPayload();
            return typed;
        }

        public static JObject ToJObject(DemoSidePayload payload)
        {
            if (payload == null)
                return new JObject();

            var token = JToken.FromObject(payload, JsonSerializer.Create(Settings));
            return token as JObject ?? new JObject();
        }

        /// <summary>
        /// Legacy root playCount (pre-nested stats) → stats.playCount before ToObject.
        /// </summary>
        static void ApplyLegacyPlayCount(JObject payload)
        {
            var stats = payload[DemoSaveConfig.KeyStats] as JObject;
            if (stats != null && stats[DemoSaveConfig.KeyPlayCount] != null)
                return;

            var legacy = payload.Value<int?>(DemoSaveConfig.KeyLegacyPlayCount);
            if (!legacy.HasValue)
                return;

            if (stats == null)
            {
                stats = new JObject();
                payload[DemoSaveConfig.KeyStats] = stats;
            }

            stats[DemoSaveConfig.KeyPlayCount] = legacy.Value;
            payload.Remove(DemoSaveConfig.KeyLegacyPlayCount);
        }
    }
}

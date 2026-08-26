using Newtonsoft.Json.Linq;

namespace SaveLayout.Demo
{
    /// <summary>
    /// Playground payload only — not a shipping title schema.
    /// </summary>
    public static class DemoProfileStub
    {
        public static JObject Create(string displayName, int playCount = 0)
        {
            return new JObject
            {
                ["displayName"] = displayName,
                ["playCount"] = playCount
            };
        }

        public static string GetDisplayName(JObject payload)
        {
            if (payload == null)
                return "(null)";
            return payload.Value<string>("displayName") ?? "(unnamed)";
        }

        public static bool IsEmpty(ProfileData profile)
        {
            if (profile == null)
                return true;
            var payload = profile.Payload;
            if (payload == null || !payload.HasValues)
                return true;
            var name = payload.Value<string>("displayName");
            return string.IsNullOrWhiteSpace(name);
        }

        public static string FormatSummary(ProfileData profile)
        {
            if (IsEmpty(profile))
                return SaveLayoutLocale.T("title.new_game");

            var name = GetDisplayName(profile.Payload);
            var playCount = profile.Payload.Value<int?>("playCount") ?? 0;
            return SaveLayoutLocale.T("title.slot_summary", name, playCount);
        }
    }
}

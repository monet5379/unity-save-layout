using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SaveLayout
{
    /// <summary>
    /// Package-owned profile shell. Title-specific fields live in Payload.
    /// </summary>
    public sealed class ProfileData
    {
        public const int CurrentSchemaVersion = 1;

        [JsonProperty("schemaVersion")]
        public int SchemaVersion { get; set; } = CurrentSchemaVersion;

        [JsonProperty("payload")]
        public JObject Payload { get; set; } = new JObject();

        public static ProfileData CreateDefault()
        {
            return new ProfileData
            {
                SchemaVersion = CurrentSchemaVersion,
                Payload = new JObject()
            };
        }
    }
}

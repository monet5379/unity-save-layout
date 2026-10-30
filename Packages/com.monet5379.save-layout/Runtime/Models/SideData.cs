using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SaveLayout
{
    /// <summary>
    /// Per-slot companion lane shell. Genre policy (session vs autosave) is title-owned.
    /// </summary>
    public sealed class SideData
    {
        public const int CurrentSchemaVersion = 1;

        [JsonProperty("schemaVersion")]
        public int SchemaVersion { get; set; } = CurrentSchemaVersion;

        [JsonProperty("valid")]
        public bool Valid { get; set; } = true;

        [JsonProperty("payload")]
        public JObject Payload { get; set; } = new JObject();

        public static SideData CreateDefault()
        {
            return new SideData
            {
                SchemaVersion = CurrentSchemaVersion,
                Valid = true,
                Payload = new JObject()
            };
        }
    }
}

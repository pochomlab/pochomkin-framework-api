using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class VersionInfo
    {
        [JsonProperty("version")]
        public string Version { get; set; } = "";

        [JsonProperty("build")]
        public string Build { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";
    }
}

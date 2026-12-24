using Newtonsoft.Json;
using PochomLab.PochomkinFrameworkApi.Models;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class GetVersionResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("data")]
        public VersionInfo Data { get; set; } = new();
    }
}

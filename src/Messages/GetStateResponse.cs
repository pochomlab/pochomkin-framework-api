#nullable enable
using Newtonsoft.Json;
using PochomLab.PochomkinFrameworkApi.Models;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class GetStateResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("loaded")]
        public bool Loaded { get; set; }

        [JsonProperty("status")]
        public StandardStatus? Status { get; set; }

        [JsonProperty("temperature")]
        public string Temperature { get; set; } = "";
    }
}

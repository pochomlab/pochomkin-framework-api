using Newtonsoft.Json;
using PochomLab.PochomkinFrameworkApi.Models;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class ExternalEatActionRequest
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; } = "";

        [JsonProperty("label")]
        public string Label { get; set; } = "";

        [JsonProperty("eat_count")]
        public int EatCount { get; set; }

        [JsonProperty("fullness_recovery")]
        public MinMaxParam FullnessRecovery { get; set; } = new();
    }
}

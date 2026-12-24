using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class GrowthStage
    {
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("label")]
        public string Label { get; set; } = "";

        [JsonProperty("value")]
        public double Value { get; set; }
    }
}

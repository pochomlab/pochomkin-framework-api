#nullable enable
using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class RequiredParam
    {
        [JsonProperty("path")]
        public string Path { get; set; } = "";

        [JsonProperty("label")]
        public string Label { get; set; } = "";

        [JsonProperty("description")]
        public string Description { get; set; } = "";

        [JsonProperty("type")]
        public string Type { get; set; } = "";

        [JsonProperty("min")]
        public double? Min { get; set; }

        [JsonProperty("max")]
        public double? Max { get; set; }

        [JsonProperty("value")]
        public object? Value { get; set; }
    }
}

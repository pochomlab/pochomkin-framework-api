using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class PlayedInfo
    {
        [JsonProperty("label")]
        public string Label { get; set; } = "";

        [JsonProperty("first_date")]
        public string FirstDate { get; set; } = "";

        [JsonProperty("last_date")]
        public string LastDate { get; set; } = "";
    }
}

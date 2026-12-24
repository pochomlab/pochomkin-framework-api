using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class EmotionStatus
    {
        [JsonProperty("stress")]
        public double Stress { get; set; }

        [JsonProperty("trust")]
        public double Trust { get; set; }

        [JsonProperty("heat")]
        public double Heat { get; set; }
    }
}

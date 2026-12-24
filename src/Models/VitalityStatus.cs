using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class VitalityStatus
    {
        [JsonProperty("stamina")]
        public double Stamina { get; set; }

        [JsonProperty("fullness")]
        public double Fullness { get; set; }

        [JsonProperty("activity")]
        public double Activity { get; set; }
    }
}

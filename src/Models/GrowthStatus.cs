using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class GrowthStatus
    {
        [JsonProperty("mycelial_link")]
        public double MycelialLink { get; set; }

        [JsonProperty("growth_stage")]
        public string GrowthStage { get; set; } = "";
    }
}

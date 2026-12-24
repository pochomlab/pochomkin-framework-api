using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class StandardStatus
    {
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("lineage")]
        public string Lineage { get; set; } = "";

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; } = "";

        [JsonProperty("alive_seconds")]
        public long AliveSeconds { get; set; }

        [JsonProperty("vitality")]
        public VitalityStatus Vitality { get; set; } = new();

        [JsonProperty("emotion")]
        public EmotionStatus Emotion { get; set; } = new();

        [JsonProperty("growth")]
        public GrowthStatus Growth { get; set; } = new();

        [JsonProperty("state")]
        public string State { get; set; } = "";

        [JsonProperty("mood")]
        public string Mood { get; set; } = "";
    }
}

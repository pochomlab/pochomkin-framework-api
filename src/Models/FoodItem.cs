using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public class FoodItem
    {
        [JsonProperty("label")]
        public string Label { get; set; } = "";

        [JsonProperty("eat_count")]
        public int EatCount { get; set; } = 0;

        [JsonProperty("fullness_recovery")]
        public MinMaxParam FullnessRecovery { get; set; } = new MinMaxParam();
    }
}

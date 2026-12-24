using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class GetGrowthRequest
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; } = "";
    }
}

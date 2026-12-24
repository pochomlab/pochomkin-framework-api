using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class CheckReadyResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("mode")]
        public string Mode { get; set; } = "";
    }
}

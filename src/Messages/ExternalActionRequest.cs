using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class ExternalActionRequest
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; } = "";
    }
}

using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class CreateLlmJobRequest
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; } = "";

        [JsonProperty("prompt")]
        public string Prompt { get; set; } = "";
    }
}

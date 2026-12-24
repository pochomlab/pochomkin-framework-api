using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class GetLlmJobResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("job_id")]
        public string JobId { get; set; } = "";

        [JsonProperty("status")]
        public string Status { get; set; } = "";

        [JsonProperty("content")]
        public string Content { get; set; } = "";

        [JsonProperty("error")]
        public string Error { get; set; } = "";
    }
}

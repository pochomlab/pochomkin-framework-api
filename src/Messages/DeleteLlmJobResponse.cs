using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class DeleteLlmJobResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("job_id")]
        public string JobId { get; set; } = "";

        [JsonProperty("error")]
        public string Error { get; set; } = "";
    }
}

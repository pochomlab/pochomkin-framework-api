using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class ExternalEventPageResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }
    }
}

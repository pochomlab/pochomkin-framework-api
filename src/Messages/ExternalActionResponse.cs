using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class ExternalActionResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }
    }
}

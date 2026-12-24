using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class QuitCoreResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }
    }
}

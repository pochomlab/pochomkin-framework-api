using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class LoadPlaySaveResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }
    }
}

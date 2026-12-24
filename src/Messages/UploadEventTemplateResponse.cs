using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class UploadEventTemplateResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }
    }
}

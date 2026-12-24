using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class EventImage
    {
        [JsonProperty("file_name")]
        public string FileName { get; set; } = "";

        [JsonProperty("content_type")]
        public string ContentType { get; set; } = "image/png";

        [JsonProperty("data")]
        public string Data { get; set; } = "";
    }
}

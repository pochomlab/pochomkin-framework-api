using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class CheckStatusResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("loaded")]
        public bool Loaded { get; set; }

        [JsonProperty("book_path")]
        public string BookPath { get; set; } = "";
    }
}

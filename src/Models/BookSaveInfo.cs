using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class BookSaveInfo
    {
        [JsonProperty("filename")]
        public string Filename { get; set; } = "";

        [JsonProperty("path")]
        public string Path { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";
    }
}

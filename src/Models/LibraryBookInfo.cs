using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class LibraryBookInfo
    {
        [JsonProperty("book_id")]
        public string BookId { get; set; } = "";

        [JsonProperty("filename")]
        public string Filename { get; set; } = "";

        [JsonProperty("path")]
        public string Path { get; set; } = "";
    }
}

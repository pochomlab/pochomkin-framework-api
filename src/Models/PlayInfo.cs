using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class PlayInfo
    {
        [JsonProperty("book_id")]
        public string BookId { get; set; } = "";

        [JsonProperty("save_path")]
        public string SavePath { get; set; } = "";

        [JsonProperty("book_path")]
        public string BookPath { get; set; } = "";
    }
}

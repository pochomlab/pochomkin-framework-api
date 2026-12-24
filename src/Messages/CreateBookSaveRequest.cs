using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class CreateBookSaveRequest
    {
        [JsonProperty("book_id")]
        public string BookId { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";
    }
}

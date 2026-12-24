using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class EventText
    {
        [JsonProperty("message")]
        public string Message { get; set; } = "";
    }
}

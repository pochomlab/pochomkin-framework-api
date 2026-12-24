#nullable enable
using Newtonsoft.Json;
using PochomLab.PochomkinFrameworkApi.Models;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class ExternalEventPageRequest
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; } = "";

        [JsonProperty("event_id")]
        public string EventId { get; set; } = "";

        [JsonProperty("template_id")]
        public string TemplateId { get; set; } = "default";

        [JsonProperty("background")]
        public EventImage? Background { get; set; }
    }
}

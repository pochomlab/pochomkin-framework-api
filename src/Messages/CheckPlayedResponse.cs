#nullable enable
using Newtonsoft.Json;
using PochomLab.PochomkinFrameworkApi.Models;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class CheckPlayedResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("played")]
        public PlayedInfo? Played { get; set; }
    }
}
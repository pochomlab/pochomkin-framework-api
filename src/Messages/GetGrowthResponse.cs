#nullable enable
using Newtonsoft.Json;
using PochomLab.PochomkinFrameworkApi.Models;

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
#endif

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class GetGrowthResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("growth")]
        public GrowthStatus? Growth { get; set; }

        [JsonProperty("stages")]
        public List<GrowthStage> Stages { get; set; } = new();
    }
}

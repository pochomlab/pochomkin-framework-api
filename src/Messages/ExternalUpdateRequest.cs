#nullable enable
using Newtonsoft.Json;

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
#endif

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class ExternalUpdateRequest
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; } = "";

        [JsonProperty("values")]
        public Dictionary<string, object?> Values { get; set; } = new();
    }
}

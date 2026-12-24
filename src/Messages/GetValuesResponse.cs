using Newtonsoft.Json;
using PochomLab.PochomkinFrameworkApi.Models;

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
#endif

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class GetValuesResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("values")]
        public Dictionary<string, ValueItem> Values { get; set; } = new();
    }
}

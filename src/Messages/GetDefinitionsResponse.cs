using Newtonsoft.Json;
using PochomLab.PochomkinFrameworkApi.Models;

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
#endif

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class GetDefinitionsResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("definitions")]
        public Dictionary<string, DefinitionItem> Definitions { get; set; } = new();
    }
}

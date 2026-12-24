using Newtonsoft.Json;

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
#endif

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class PrepareSessionResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("conflicted")]
        public List<string> Conflicted { get; set; } = new();
    }
}

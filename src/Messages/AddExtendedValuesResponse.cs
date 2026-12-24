using Newtonsoft.Json;

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
#endif

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class AddExtendedValuesResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("missing_paths")]
        public List<string> MissingPaths { get; set; } = new();
    }
}

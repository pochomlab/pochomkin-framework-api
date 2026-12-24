using Newtonsoft.Json;

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
#endif

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class GetEventTemplatesResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("template_ids")]
        public List<string> TemplateIDs { get; set; } = new();
    }
}

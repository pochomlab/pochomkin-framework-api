using Newtonsoft.Json;

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
#endif

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class ResumeSessionRequest
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; } = "";

        [JsonProperty("app_name")]
        public string AppName { get; set; } = "";

        [JsonProperty("paths")]
        public List<string> Paths { get; set; } = new();
    }
}

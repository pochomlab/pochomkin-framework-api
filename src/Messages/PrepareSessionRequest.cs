using Newtonsoft.Json;
using PochomLab.PochomkinFrameworkApi.Models;

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
#endif

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class PrepareSessionRequest
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; } = "";

        [JsonProperty("app_name")]
        public string AppName { get; set; } = "";

        [JsonProperty("required_params")]
        public List<RequiredParam> RequiredParams { get; set; } = new();
    }
}

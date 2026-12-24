using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class LoadPlaySaveRequest
    {
        [JsonProperty("save_path")]
        public string SavePath { get; set; } = "";
    }
}

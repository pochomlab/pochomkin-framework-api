using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Messages
{
    public sealed class ExportPlayDataResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("filename")]
        public string Filename { get; set; } = "";

        [JsonProperty("download_url")]
        public string DownloadUrl { get; set; } = "";

        [JsonProperty("output_path")]
        public string OutputPath { get; set; } = "";
    }
}

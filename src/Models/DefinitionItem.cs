using Newtonsoft.Json;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class DefinitionItem
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; } = "";

        [JsonProperty("description")]
        public string Description { get; set; } = "";

        [JsonProperty("type")]
        public string Type { get; set; } = "";

        [JsonProperty("min")]
        public double? Min { get; set; }

        [JsonProperty("max")]
        public double? Max { get; set; }

        public bool IsString => Type is "string";
        public bool IsDatetime => Type is "datetime";
        public bool IsBool => Type is "bool";
        public bool IsNumeric => Type is "int" or "float";
        public bool HasRange => IsNumeric && Min.HasValue && Max.HasValue;
    }
}

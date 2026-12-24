#nullable enable
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PochomLab.PochomkinFrameworkApi.Models
{
    public sealed class ValueItem
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("value")]
        public JToken? Value { get; set; }

        public bool IsString => Value != null && Value.Type == JTokenType.String;
        public bool IsInteger => Value != null && Value.Type == JTokenType.Integer;
        public bool IsFloat => Value != null && Value.Type == JTokenType.Float;
        public bool IsBoolean => Value != null && Value.Type == JTokenType.Boolean;
        public bool IsNull => Value == null || Value.Type == JTokenType.Null;
        public bool IsNone => Value == null || Value.Type == JTokenType.None;

        public string GetStringValue()
        {
            if (Value is null)
                return "";

            return Value.Type switch
            {
                JTokenType.String => Value.ToString(),
                JTokenType.Integer => Value.ToString(),
                JTokenType.Float => Value.ToString(),
                JTokenType.Boolean => Value.ToString().ToLower(), // "True" -> "true" の小文字化対策
                JTokenType.Null => "",
                JTokenType.None => "",
                _ => Value.ToString()
            };
        }

        public double? GetDoubleValue()
        {
            return Value?.Value<double?>();
        }

        public float? GetFloatValue()
        {
            return Value?.Value<float?>();
        }

        public long? GetLongValue()
        {
            return Value?.Value<long?>();
        }

        public int? GetIntValue()
        {
            return Value?.Value<int?>();
        }

        public bool? GetBoolValue()
        {
            return Value?.Value<bool?>();
        }
    }
}

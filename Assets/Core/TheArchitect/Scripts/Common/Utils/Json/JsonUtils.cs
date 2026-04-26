using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

using TheArchitect.Json;

namespace TheArchitect.Utils
{
    public static class JsonUtils
    {
        private static Regex _regex = new Regex("\\\\u(?<Value>[a-zA-Z0-9]{4})", RegexOptions.Compiled);
        
        public static byte[] CompressJson(string json, CompressType type = CompressType.Gzip, int compressLevel = 0) => CompressUtils.CompressString(json);

        public static string DecompressJson(byte[] sourceData, CompressType type = CompressType.Gzip) => CompressUtils.DecompressString(sourceData, type);

        public static JsonObject Deserialize(string json) => JsonObject.Deserialise(json);

        public static T Deserialize<T>(string json, JsonOption jsonParams = null) => JsonObject.Deserialise<T>(json, jsonParams);

        public static object Deserialize(string json, Type type, JsonOption jsonParams = null) => new Deserializer(jsonParams).ToObject(json, type);

        public static T Deserialize<T>(Dictionary<string, object> dict) => JsonUtils.Deserialize<T>(dict.ToJson());

        public static string Serialize(object obj, JsonOption jsonParams = null)
        {
            string str = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(JsonObject.Serialise(obj, jsonParams), "<(\\w+)>k__BackingField", "$1"), "(\\\\+)\"", "\""), "\"\\{", "{"), "\\}\"", "}");
            while (str.IndexOf("\\\\\\", StringComparison.CurrentCulture) >= 0)
                str = str.Replace("\\\\\\", "\\\\");
            return str;
        }

        public static string JsonUnicodeToUTF8(string value)
        {
            string input = value;
            while (input.IndexOf("\\\\", StringComparison.CurrentCulture) >= 0)
                input = input.Replace("\\\\", "\\");
            return JsonUtils._regex.Replace(input, m => ((char)int.Parse(m.Groups["Value"].Value, NumberStyles.HexNumber)).ToString());
        }

        public static string SerializeFormat(object obj, JsonOption jsonOption = null) => obj is string v ? JsonHelper.FormatJson(v) : JsonHelper.FormatJson(Serialize(obj, jsonOption));

        public static void RegisterCustomType(
            Type type,
            Serialize serializer,
            Deserialize deserializer)
        {
            JsonObject.RegisterCustomType(type, serializer, deserializer);
        }
    }
}

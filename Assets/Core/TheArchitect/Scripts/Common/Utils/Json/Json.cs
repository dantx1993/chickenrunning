namespace TheArchitect.Json
{
    internal static class Json
    {
        public static string ToJson(object obj) => ToJson(obj, JsonOption.Default);

        public static string ToJson(object obj, JsonOption param) => obj == null ? "null" : new JsonSerializer(param).ConvertToJson(obj);

        public static object Parse(string json) => new JsonParser(json).Decode();

        public static T ToObject<T>(string json, JsonOption param) => new Deserializer(param).ToObject<T>(json);

        internal static long CreateLong(string s, int index, int count)
        {
            long num1 = 0;
            bool flag = false;
            int num2 = 0;
            while (num2 < count)
            {
                char ch = s[index];
                switch (ch)
                {
                    case '+':
                        flag = false;
                        break;
                    case '-':
                        flag = true;
                        break;
                    default:
                        num1 = num1 * 10L + (long)((int)ch - 48);
                        break;
                }
                ++num2;
                ++index;
            }
            if (flag)
                num1 = -num1;
            return num1;
        }
    }
}

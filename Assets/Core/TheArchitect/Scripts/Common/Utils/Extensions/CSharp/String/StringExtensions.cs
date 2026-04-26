using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

using TheArchitect.Utils;

namespace TheArchitect.Extensions
{
    public static class StringExtensions
    {
        public static string FirstCharToUpper(this string input)
        {
            return input switch
            {
                "" => throw new ArgumentException("input cannot be empty", nameof(input)),
                null => throw new ArgumentNullException(nameof(input)),
                _ => input.First().ToString().ToUpper() + input.Substring(1),
            };
        }

        public static string RemoveWhitespace(this string input) => string.Join("", input.Split((string[])null, StringSplitOptions.RemoveEmptyEntries));

        public static IEnumerable<T> SplitTo<T>(this string str, params char[] separator) where T : IConvertible
        {
            string[] strArray = str.Split(separator, StringSplitOptions.None);
            for (int index = 0; index < strArray.Length; ++index)
            {
                string s = strArray[index];
                yield return (T)Convert.ChangeType(s, typeof(T));
                s = null;
            }
            strArray = null;
        }

        public static void EachLine(this string str, Action<string> doAction)
        {
            using (StringReader stringReader = new StringReader(str))
            {
                for (string str1 = stringReader.ReadLine(); str1 != null; str1 = stringReader.ReadLine())
                {
                    doAction?.Invoke(str1);
                }
            }
        }

        public static string FormatFileSize(this long fileSize, int decimalPlaces = 1) => Utilities.SizeSuffix(fileSize, decimalPlaces);

        public static T Parse<T>(this string value)
        {
            T obj = default;
            if (!string.IsNullOrEmpty(value))
                obj = (T)TypeDescriptor.GetConverter(typeof(T)).ConvertFrom(value);
            return obj;
        }

        public static string ToProperCase(this string text) => Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(text);

        public static T ToEnum<T>(this string value) where T : struct => (T)Enum.Parse(typeof(T), value, true);

        public static string Truncate(this string text, int maxLength)
        {
            string str = text;
            if (maxLength <= 0)
                return str;
            int length = maxLength - "...".Length;
            return length <= 0 || text == null || text.Length <= maxLength ? str : text.Substring(0, length).TrimEnd() + "...";
        }

        public static string WithVar<T>(this string str, T arg) where T : class
        {
            foreach (MemberInfo member in typeof(T).GetMembers(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if ((member as FieldInfo) != null || member is PropertyInfo)
                {
                    string pattern = "\\{" + member.Name + "(\\:.*?)?\\}";
                    HashSet<string> stringSet = new HashSet<string>();
                    foreach (Match match in Regex.Matches(str, pattern))
                    {
                        if (!stringSet.Contains(match.Value))
                        {
                            stringSet.Add(match.Value);
                            string oldValue = match.Value;
                            string newValue = null;
                            string str1 = "{0" + match.Groups[1].Value + "}";
                            if (member is FieldInfo fieldInfo)
                                newValue = str1.With(fieldInfo.GetValue(arg));
                            if (member is PropertyInfo propertyInfo)
                                newValue = str1.With(propertyInfo.GetValue(arg));
                            if (newValue != null)
                                str = str.Replace(oldValue, newValue);
                        }
                    }
                }
            }
            return str;
        }

        private static string With(this string str, params object[] param) => string.Format(str, param);

        public static string CamelCaseToHumanCase(this string source) => string.Join(" ", source.SplitCamelCase());

        private static IEnumerable<string> SplitCamelCase(this string source)
        {
            MatchCollection matches = Regex.Matches(source, "[A-Z][a-z]*|[a-z]+|\\d+");
            foreach (Match match in matches)
                yield return match.Value;
        }

        public static string ToUnderscoreCase(this string str) => string.Concat(str.Select((x, i) => i <= 0 || !char.IsUpper(x) ? x.ToString() : "_" + x.ToString())).ToLower();

        public static string Snip(this string text, int startIndex, int endIndex)
        {
            if (startIndex < 0)
                throw new ArgumentException("startIndex must not be less than 0");
            if (endIndex < 0)
                throw new ArgumentException("endIndex must not be less than 0");
            if (endIndex < startIndex)
                throw new ArgumentException("endIndex must not be less than startIndex");
            if (startIndex >= text.Length)
                throw new ArgumentOutOfRangeException("startIndex is outside the range of the string!");
            if (endIndex >= text.Length)
                throw new ArgumentOutOfRangeException("endIndex is outside the range of the string!");
            int length = endIndex - startIndex + 1;
            return text.Substring(startIndex, length);
        }

        public static string[] SplitIntoLines(this string s) => s.Replace("\r\n", "\n").Split('\n');

        public static IEnumerator<string> ReadLineByLine(this string s)
        {
            using (StringReader sr = new StringReader(s))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                    yield return line;
                line = null;
            }
        }

        public static string Recover(this string target) => target ?? string.Empty;

        public static bool IsNullOrEmpty(this string value) => string.IsNullOrEmpty(value);

        public static bool IsNullOrWhiteSpace(this string value) => string.IsNullOrWhiteSpace(value);

        public static bool IsNotNullAndNotEmpty(this string target) => !string.IsNullOrEmpty(target);

        public static string ReplaceFirst(
          this string text,
          string search,
          string replace,
          int startIndex = 0)
        {
            int length = text.IndexOf(search, startIndex);
            return length < 0 ? text : text.Substring(0, length) + replace + text.Substring(length + search.Length);
        }

        public static string ReplaceAny(this string text, char[] search, char replace, int startIndex = 0)
        {
            StringBuilder builder = new StringBuilder(text);
            builder.ReplaceAny(search, replace, startIndex);
            return builder.ToString();
        }
    }
}

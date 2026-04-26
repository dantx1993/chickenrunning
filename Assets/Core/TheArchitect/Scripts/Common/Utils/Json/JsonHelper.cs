using System;
using System.Linq;
using System.Text;

using TheArchitect.Extensions;

namespace TheArchitect.Utils
{
    internal static class JsonHelper
    {
        private const string INDENT_STRING = "    ";

        public static string FormatJson(string str)
        {
            int count = 0;
            bool flag1 = false;
            StringBuilder sb = new StringBuilder();
            for (int index = 0; index < str.Length; ++index)
            {
                char ch = str[index];
                switch (ch)
                {
                    case '"':
                        sb.Append(ch);
                        bool flag2 = false;
                        int num = index;
                        while (num > 0 && str[--num] == '\\')
                            flag2 = !flag2;
                        if (!flag2)
                        {
                            flag1 = !flag1;
                            break;
                        }
                        break;
                    case ',':
                        sb.Append(ch);
                        if (!flag1)
                        {
                            sb.AppendLine();
                            Enumerable.Range(0, count).ForEach(item => sb.Append("    "));
                            break;
                        }
                        break;
                    case ':':
                        sb.Append(ch);
                        if (!flag1)
                        {
                            sb.Append(" ");
                            break;
                        }
                        break;
                    case '[':
                    case '{':
                        sb.Append(ch);
                        if (!flag1)
                        {
                            sb.AppendLine();
                            Enumerable.Range(0, ++count).ForEach(item => sb.Append("    "));
                            break;
                        }
                        break;
                    case ']':
                    case '}':
                        if (!flag1)
                        {
                            sb.AppendLine();
                            Enumerable.Range(0, --count).ForEach(item => sb.Append("    "));
                        }
                        sb.Append(ch);
                        break;
                    default:
                        sb.Append(ch);
                        break;
                }
            }
            return sb.ToString();
        }
    }
}

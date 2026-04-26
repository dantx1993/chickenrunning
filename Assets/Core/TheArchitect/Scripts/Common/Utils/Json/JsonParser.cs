using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TheArchitect.Json
{
    internal sealed class JsonParser
    {
        private readonly string _json;
        private readonly StringBuilder s = new StringBuilder();
        private Token lookAheadToken = Token.None;
        private int index;

        internal JsonParser(string json) => _json = json;

        public object Decode() => ParseValue();

        private Dictionary<string, object> ParseObject()
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            ConsumeToken();
            while (true)
            {
                switch (LookAhead())
                {
                    case Token.Curly_Close:
                        goto label_2;
                    case Token.Comma:
                        ConsumeToken();
                        break;
                    default:
                        string key = ParseString();
                        if (NextToken() == Token.Colon)
                        {
                            object obj = ParseValue();
                            dictionary[key] = obj;
                            break;
                        }
                        goto label_4;
                }
            }
        label_2:
            ConsumeToken();
            return dictionary;
        label_4:
            throw new Exception("Expected colon at index " + index.ToString());
        }

        private List<object> ParseArray()
        {
            List<object> array = new List<object>();
            ConsumeToken();
            while (true)
            {
                switch (LookAhead())
                {
                    case Token.Squared_Close:
                        goto label_2;
                    case Token.Comma:
                        ConsumeToken();
                        break;
                    default:
                        array.Add(ParseValue());
                        break;
                }
            }
        label_2:
            ConsumeToken();
            return array;
        }

        private object ParseValue()
        {
            switch (LookAhead())
            {
                case Token.Curly_Open:
                    return ParseObject();
                case Token.Squared_Open:
                    return ParseArray();
                case Token.String:
                    return ParseString();
                case Token.Number:
                    return ParseNumber();
                case Token.True:
                    ConsumeToken();
                    return true;
                case Token.False:
                    ConsumeToken();
                    return false;
                case Token.Null:
                    ConsumeToken();
                    return null;
                default:
                    throw new Exception("Unrecognized token at index" + index.ToString());
            }
        }

        private string ParseString()
        {
            ConsumeToken();
            s.Length = 0;
            int startIndex = -1;
            int length = _json.Length;
            string json = _json;
            while (index < length)
            {
                switch (json[index++])
                {
                    case '"':
                        if (startIndex != -1)
                        {
                            if (s.Length == 0)
                                return json.Substring(startIndex, index - startIndex - 1);
                            s.Append(json, startIndex, index - startIndex - 1);
                        }
                        return s.ToString();
                    case '\\':
                        if (index != length)
                        {
                            if (startIndex != -1)
                            {
                                s.Append(json, startIndex, index - startIndex - 1);
                                startIndex = -1;
                            }
                            switch (json[index++])
                            {
                                case '"':
                                    s.Append('"');
                                    break;
                                case '/':
                                    s.Append('/');
                                    break;
                                case '\\':
                                    s.Append('\\');
                                    break;
                                case 'b':
                                    s.Append('\b');
                                    break;
                                case 'f':
                                    s.Append('\f');
                                    break;
                                case 'n':
                                    s.Append('\n');
                                    break;
                                case 'r':
                                    s.Append('\r');
                                    break;
                                case 't':
                                    s.Append('\t');
                                    break;
                                case 'u':
                                    if (length - index >= 4)
                                    {
                                        s.Append((char)ParseUnicode(json[index], json[index + 1], json[index + 2], json[index + 3]));
                                        index += 4;
                                        break;
                                    }
                                    break;
                            }
                            continue;
                        }
                        goto label_25;
                    default:
                        if (startIndex == -1)
                        {
                            startIndex = index - 1;
                            continue;
                        }
                        continue;
                }
            }
        label_25:
            throw new Exception("Unexpectedly reached end of string");
        }

        private uint ParseSingleChar(char c1, uint multipliyer)
        {
            uint singleChar = 0;
            if (c1 >= '0' && c1 <= '9')
                singleChar = (c1 - 48U) * multipliyer;
            else if (c1 >= 'A' && c1 <= 'F')
                singleChar = (uint)(c1 - 65 + 10) * multipliyer;
            else if (c1 >= 'a' && c1 <= 'f')
                singleChar = (uint)(c1 - 97 + 10) * multipliyer;
            return singleChar;
        }

        private uint ParseUnicode(char c1, char c2, char c3, char c4) => ParseSingleChar(c1, 4096U) + ParseSingleChar(c2, 256U) + ParseSingleChar(c3, 16U) + ParseSingleChar(c4, 1U);

        private object ParseNumber()
        {
            ConsumeToken();
            int num = index - 1;
            bool flag = false;
            while (index != _json.Length)
            {
                char ch = _json[index];
                if (ch >= '0' && ch <= '9' || ch == '.' || ch == '-' || ch == '+' || ch == 'e' || ch == 'E')
                {
                    if (ch == '.' || ch == 'e' || ch == 'E')
                        flag = true;
                    if (++index == _json.Length)
                        break;
                }
                else
                    break;
            }
            return flag ? (object)double.Parse(_json.Substring(num, index - num), (IFormatProvider)NumberFormatInfo.InvariantInfo) : Json.CreateLong(_json, num, index - num);
        }

        private Token LookAhead() => lookAheadToken != Token.None ? lookAheadToken : (lookAheadToken = NextTokenCore());

        private void ConsumeToken() => lookAheadToken = Token.None;

        private Token NextToken()
        {
            Token token = lookAheadToken != Token.None ? lookAheadToken : NextTokenCore();
            lookAheadToken = Token.None;
            return token;
        }

        private Token NextTokenCore()
        {
            char ch1;
            do
            {
                ch1 = _json[index];
                if (ch1 == '/' && _json[index + 1] == '/')
                {
                    ++index;
                    ++index;
                    do
                    {
                        ch1 = _json[index];
                    }
                    while (ch1 != '\r' && ch1 != '\n' && ++index < _json.Length);
                }
            }
            while (ch1 <= ' ' && (ch1 == ' ' || ch1 == '\t' || ch1 == '\n' || ch1 == '\r') && ++index < _json.Length);
            if (index == _json.Length)
                throw new Exception("Reached end of string unexpectedly");
            char ch2 = _json[index];
            ++index;
            switch (ch2)
            {
                case '"':
                    return Token.String;
                case '+':
                case '-':
                case '.':
                case '0':
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                    return Token.Number;
                case ',':
                    return Token.Comma;
                case ':':
                    return Token.Colon;
                case '[':
                    return Token.Squared_Open;
                case ']':
                    return Token.Squared_Close;
                case 'f':
                    if (_json.Length - index >= 4 && _json[index] == 'a' && _json[index + 1] == 'l' && _json[index + 2] == 's' && _json[index + 3] == 'e')
                    {
                        index += 4;
                        return Token.False;
                    }
                    break;
                case 'n':
                    if (_json.Length - index >= 3 && _json[index] == 'u' && _json[index + 1] == 'l' && _json[index + 2] == 'l')
                    {
                        index += 3;
                        return Token.Null;
                    }
                    break;
                case 't':
                    if (_json.Length - index >= 3 && _json[index] == 'r' && _json[index + 1] == 'u' && _json[index + 2] == 'e')
                    {
                        index += 3;
                        return Token.True;
                    }
                    break;
                case '{':
                    return Token.Curly_Open;
                case '}':
                    return Token.Curly_Close;
            }
            throw new Exception("Could not find token at index " + (--index).ToString());
        }

        private enum Token
        {
            None = -1, // 0xFFFFFFFF
            Curly_Open = 0,
            Curly_Close = 1,
            Squared_Open = 2,
            Squared_Close = 3,
            Colon = 4,
            Comma = 5,
            String = 6,
            Number = 7,
            True = 8,
            False = 9,
            Null = 10, // 0x0000000A
        }
    }
}

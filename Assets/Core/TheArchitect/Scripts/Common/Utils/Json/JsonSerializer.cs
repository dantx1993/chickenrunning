using TheArchitect.Model.Safe;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;

namespace TheArchitect.Json
{
    internal sealed class JsonSerializer
    {
        private int _currentDepth;
        private readonly Dictionary<object, int> _cirobj = new Dictionary<object, int>();
        private readonly StringBuilder _output = new StringBuilder();
        private readonly JsonOption _params;

        internal JsonSerializer(JsonOption param) => _params = param;

        internal string ConvertToJson(object obj)
        {
            WriteValue(obj);
            return _output.ToString();
        }

        private void WriteValue(object obj)
        {
            if (obj == null || obj is DBNull)
                _output.Append("null");
            else if (obj is string || obj is char)
            {
                WriteString(obj.ToString());
            }
            else
            {
                int num1;
                switch (obj)
                {
                    case Guid g:
                        WriteGuid(g);
                        return;
                    case bool flag:
                        _output.Append(flag ? "true" : "false");
                        return;
                    case int _:
                    case long _:
                    case decimal _:
                    case byte _:
                    case short _:
                    case sbyte _:
                    case ushort _:
                    case uint _:
                        num1 = 1;
                        break;
                    default:
                        num1 = obj is ulong ? 1 : 0;
                        break;
                }
                if (num1 != 0)
                {
                    _ = _output.Append(((IConvertible)obj).ToString(NumberFormatInfo.InvariantInfo));
                }
                else
                {
                    int num2;
                    switch (obj)
                    {
                        case double d1:
                            _output.Append(double.IsNaN(d1) ? "\"NaN\"" : ((IConvertible)obj).ToString(NumberFormatInfo.InvariantInfo));
                            return;
                        case float f:
                            _output.Append(float.IsNaN(f) ? "\"NaN\"" : ((IConvertible)obj).ToString(NumberFormatInfo.InvariantInfo));
                            return;
                        case DateTime dateTime:
                            WriteDateTime(dateTime);
                            return;
                        case DateTimeOffset d2:
                            WriteDateTimeOffset(d2);
                            return;
                        case IDictionary _:
                            if (obj.GetType().IsGenericType)
                            {
                                num2 = obj.GetType().GetGenericArguments()[0] == typeof(string) ? 1 : 0;
                                break;
                            }
                            goto default;
                        default:
                            num2 = 0;
                            break;
                    }
                    if (num2 != 0)
                    {
                        WriteStringDictionary((IEnumerable)obj);
                    }
                    else
                    {
                        switch (obj)
                        {
                            case IDictionary _:
                                WriteDictionary((IEnumerable)obj);
                                break;
                            case byte[] _:
                                WriteBytes((byte[])obj);
                                break;
                            case StringDictionary _:
                                WriteSd((IEnumerable)obj);
                                break;
                            case NameValueCollection _:
                                WriteNv((NameValueCollection)obj);
                                break;
                            case IEnumerable _:
                                WriteArray((IEnumerable)obj);
                                break;
                            case Enum _:
                                WriteEnum((Enum)obj);
                                break;
                            case SafeBool safeBool:
                                _output.Append(safeBool.GetValue() ? "true" : "false");
                                break;
                            case SafeByte safeByte:
                                _output.Append((safeByte.GetValue()).ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            case SafeDecimal safeDecimal:
                                _output.Append(safeDecimal.GetValue().ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            case SafeDouble safeDouble:
                                _output.Append(double.IsNaN(safeDouble.GetValue()) ? "\"NaN\"" : ((SafeDouble)obj).GetValue().ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            case SafeFloat safeFloat:
                                _output.Append(float.IsNaN(safeFloat.GetValue()) ? "\"NaN\"" : ((SafeFloat)obj).GetValue().ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            case SafeInt safeInt:
                                _output.Append(safeInt.GetValue().ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            case SafeLong safeLong:
                                _output.Append(safeLong.GetValue().ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            case SafeSByte safeSbyte:
                                _output.Append(safeSbyte.GetValue().ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            case SafeShort safeShort:
                                _output.Append(safeShort.GetValue().ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            case SafeString _:
                                WriteString(((SafeString)obj).GetValue().ToString());
                                break;
                            case SafeUInt safeUint:
                                _output.Append(safeUint.GetValue().ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            case SafeULong safeUlong:
                                _output.Append(safeUlong.GetValue().ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            case SafeUShort safeUshort:
                                _output.Append(safeUshort.GetValue().ToString(NumberFormatInfo.InvariantInfo));
                                break;
                            default:
                                if (Reflection.Instance.IsTypeRegistered(obj.GetType()))
                                {
                                    WriteCustom(obj);
                                    break;
                                }
                                WriteObject(obj);
                                break;
                        }
                    }
                }
            }
        }

        private void WriteDateTimeOffset(DateTimeOffset d)
        {
            Write_date_value(d.DateTime);
            _output.Append(" ");
            _output.Append(d.Offset.Hours > 0 ? "+" : "-");
            _output.Append(d.Offset.Hours.ToString("00", NumberFormatInfo.InvariantInfo));
            _output.Append(":");
            _output.Append(d.Offset.Minutes);
            _output.Append('"');
        }

        private void WriteNv(NameValueCollection nameValueCollection)
        {
            _output.Append('{');
            bool flag = false;
            foreach (string nameValue in (NameObjectCollectionBase)nameValueCollection)
            {
                if (flag)
                    _output.Append(',');
                WritePair(nameValue, (object)nameValueCollection[nameValue]);
                flag = true;
            }
            _output.Append('}');
        }

        private void WriteSd(IEnumerable stringDictionary)
        {
            _output.Append('{');
            bool flag = false;
            foreach (DictionaryEntry dictionaryEntry in stringDictionary)
            {
                if (flag)
                    _output.Append(',');
                WritePair((string)dictionaryEntry.Key, dictionaryEntry.Value);
                flag = true;
            }
            _output.Append('}');
        }

        private void WriteCustom(object obj)
        {
            Reflection.Instance.CustomSerializer.TryGetValue(obj.GetType(), out Serialize serialize);
            WriteStringFast(serialize(obj));
        }

        private void WriteEnum(Enum e) => WriteStringFast(e.ToString());

        private void WriteGuid(Guid g) => WriteBytes(g.ToByteArray());

        private void WriteBytes(byte[] bytes) => WriteStringFast(Convert.ToBase64String(bytes, 0, bytes.Length, Base64FormattingOptions.None));

        private void WriteDateTime(DateTime dateTime)
        {
            Write_date_value(dateTime.ToUniversalTime());
            _output.Append('Z');
            _output.Append('"');
        }

        private void Write_date_value(DateTime dt)
        {
            _output.Append('"');
            _output.Append(dt.Year.ToString("0000", NumberFormatInfo.InvariantInfo));
            _output.Append('-');
            _output.Append(dt.Month.ToString("00", NumberFormatInfo.InvariantInfo));
            _output.Append('-');
            _output.Append(dt.Day.ToString("00", NumberFormatInfo.InvariantInfo));
            _output.Append('T');
            _output.Append(dt.Hour.ToString("00", NumberFormatInfo.InvariantInfo));
            _output.Append(':');
            _output.Append(dt.Minute.ToString("00", NumberFormatInfo.InvariantInfo));
            _output.Append(':');
            _output.Append(dt.Second.ToString("00", NumberFormatInfo.InvariantInfo));
        }

        private void WriteObject(object obj)
        {
            if (!_cirobj.TryGetValue(obj, out int num))
                _cirobj.Add(obj, _cirobj.Count + 1);
            else if (_currentDepth > 0 && !_params.InlineCircularReferences)
            {
                _output.Append("{\"$i\":");
                _output.Append(num.ToString());
                _output.Append("}");
                return;
            }
            _output.Append('{');
            ++_currentDepth;
            if (_currentDepth > _params.MaxDepth)
                throw new Exception("Serializer encountered maximum depth of " + _params.MaxDepth.ToString());
            Getters[] getters = Reflection.Instance.GetGetters(obj.GetType(), _params);
            int length = getters.Length;
            for (int index = 0; index < length; ++index)
            {
                if (index > 0)
                    _output.Append(',');
                WritePair(getters[index].Name, getters[index].Getter(obj));
            }
            _output.Append('}');
            --_currentDepth;
        }

        private void WritePair(string name, object value)
        {
            WriteStringFast(name);
            _output.Append(':');
            WriteValue(value);
        }

        private void WriteArray(IEnumerable array)
        {
            _output.Append('[');
            bool flag = false;
            foreach (object obj in array)
            {
                if (flag)
                    _output.Append(',');
                WriteValue(obj);
                flag = true;
            }
            _output.Append(']');
        }

        private void WriteStringDictionary(IEnumerable dic)
        {
            _output.Append('{');
            bool flag = false;
            IDictionary dictionary = (IDictionary)dic;
            foreach (object key in (IEnumerable)dictionary.Keys)
            {
                if (flag)
                    _output.Append(',');
                WritePair((string)key, dictionary[key]);
                flag = true;
            }
            _output.Append('}');
        }

        private void WriteDictionary(IEnumerable dic)
        {
            _output.Append('[');
            bool flag = false;
            foreach (DictionaryEntry dictionaryEntry in (IDictionary)dic)
            {
                if (flag)
                    _output.Append(',');
                _output.Append('{');
                WritePair("k", dictionaryEntry.Key);
                _output.Append(",");
                WritePair("v", dictionaryEntry.Value);
                _output.Append('}');
                flag = true;
            }
            _output.Append(']');
        }

        private void WriteStringFast(string s) => _output.Append("\"" + s + "\"");

        private void WriteString(string s)
        {
            _output.Append('"');
            int startIndex = -1;
            int length = s.Length;
            for (int index = 0; index < length; ++index)
            {
                char ch = s[index];
                if (_params.UseUnicode)
                {
                    if (ch >= ' ' && ch < '\u0080' && ch != '"' && ch != '\\')
                    {
                        if (startIndex == -1)
                        {
                            startIndex = index;
                            continue;
                        }
                        continue;
                    }
                }
                else if (ch != '\t' && ch != '\n' && ch != '\r' && ch != '"' && ch != '\\')
                {
                    if (startIndex == -1)
                    {
                        startIndex = index;
                        continue;
                    }
                    continue;
                }
                if (startIndex != -1)
                {
                    _output.Append(s, startIndex, index - startIndex);
                    startIndex = -1;
                }
                switch (ch)
                {
                    case '\t':
                        _output.Append("\\t");
                        break;
                    case '\n':
                        _output.Append("\\n");
                        break;
                    case '\r':
                        _output.Append("\\r");
                        break;
                    case '"':
                    case '\\':
                        _output.Append('\\');
                        _output.Append(ch);
                        break;
                    default:
                        if (_params.UseUnicode)
                        {
                            _output.Append("\\u");
                            _output.Append(((int)ch).ToString("X4", NumberFormatInfo.InvariantInfo));
                            break;
                        }
                        _output.Append(ch);
                        break;
                }
            }
            if (startIndex != -1)
                _output.Append(s, startIndex, s.Length - startIndex);
            _output.Append('"');
        }
    }
}

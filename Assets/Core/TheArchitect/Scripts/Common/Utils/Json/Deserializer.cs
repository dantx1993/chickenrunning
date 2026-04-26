using TheArchitect.Model.Safe;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using TheArchitect.Common.Injection;

namespace TheArchitect.Json
{
    internal class Deserializer
    {
        private readonly JsonOption _params;

        public Deserializer(JsonOption param)
        {
            param ??= JsonOption.Default;
            _params = param;
        }

        public T ToObject<T>(string json)
        {
            Type type = typeof(T);
            object obj = ToObject(json, type);
            if (!type.IsArray)
                return (T)obj;
            if ((uint)((ICollection)obj).Count > 0U)
                return (T)obj;
            Type elementType = type.GetElementType();
            return elementType == null ? (T)obj : (T)(object)Array.CreateInstance(elementType, 0);
        }

        public object ToObject(string json, Type type = null)
        {
            Type type1 = null;
            if (type != null && type.IsGenericType)
                type1 = Reflection.Instance.GetGenericTypeDefinition(type);
            object obj = new JsonParser(json).Decode();
            switch (obj)
            {
                case null:
                    return null;
                case IDictionary _:
                    return type != null && type1 == typeof(Dictionary<,>) ? RootDictionary(obj, type, _params) : ParseDictionary(obj as Dictionary<string, object>, null, type, null, _params);
                case List<object> objectList:
                    if (type != (Type)null && type1 == typeof(Dictionary<,>))
                        return RootDictionary(objectList, type, _params);
                    if (type != (Type)null && type1 == typeof(List<>))
                        return RootList(objectList, type);
                    return type != null && type.IsArray ? RootArray(objectList, type) : (type == typeof(Hashtable) ? RootHashTable(objectList) : objectList.ToArray());
                default:
                    return type != null && obj.GetType() != type ? ChangeType(obj, type) : obj;
            }
        }

        private object RootHashTable(IEnumerable<object> o)
        {
            Hashtable hashtable = new Hashtable();
            foreach (Dictionary<string, object> dictionary1 in o)
            {
                object dictionary2 = dictionary1["k"];
                object dictionary3 = dictionary1["v"];
                if (dictionary2 is Dictionary<string, object> dictionary)
                    dictionary2 = ParseDictionary(dictionary, null, typeof(object), null, _params);
                if (dictionary3 is Dictionary<string, object> dictionary4)
                    dictionary3 = ParseDictionary(dictionary4, null, typeof(object), null, _params);
                hashtable.Add(dictionary2, dictionary3);
            }
            return hashtable;
        }

        public static object ChangeType(object value, Type conversionType)
        {
            if (conversionType == typeof(int))
                return value is not string s1 ? (int)(long)value : (object)CreateInteger(s1, 0, s1.Length);
            if (conversionType == typeof(long))
                return value is not string s2 ? (long)value : (object)Json.CreateLong(s2, 0, s2.Length);
            if (conversionType == typeof(string))
                return (string)value;
            if (conversionType.IsEnum)
                return CreateEnum(conversionType, value);
            if (conversionType == typeof(DateTime))
                return CreateDateTime((string)value);
            if (conversionType == typeof(DateTimeOffset))
                return CreateDateTimeOffset((string)value);
            if (Reflection.Instance.IsTypeRegistered(conversionType))
                return Reflection.Instance.CreateCustom((string)value, conversionType);
            if (IsNullable(conversionType))
            {
                if (value == null)
                    return null;
                conversionType = UnderlyingTypeOf(conversionType);
            }
            else
            {
                if (conversionType == typeof(Guid))
                    return CreateGuid((string)value);
                if (conversionType == typeof(SafeBool))
                    return new SafeBool((bool)value);
                if (conversionType == typeof(SafeByte))
                    return new SafeByte((byte)value);
                if (conversionType == typeof(SafeDecimal))
                    return new SafeDecimal(Convert.ToDecimal(value));
                if (conversionType == typeof(SafeDouble))
                    return new SafeDouble(Convert.ToDouble(value));
                if (conversionType == typeof(SafeFloat))
                    return new SafeFloat(Convert.ToSingle(value));
                if (conversionType == typeof(SafeInt))
                {
                    SafeInt safeInt = new SafeInt();
                    if (value is not string s3)
                        safeInt.SetValue((int)(long)value);
                    else
                        safeInt.SetValue(CreateInteger(s3, 0, s3.Length));
                    return safeInt;
                }
                if (conversionType == typeof(SafeLong))
                {
                    SafeLong safeLong = new SafeLong();
                    if (value is not string s4)
                        safeLong.SetValue((long)value);
                    else
                        safeLong.SetValue(Json.CreateLong(s4, 0, s4.Length));
                    return safeLong;
                }
                if (conversionType == typeof(SafeSByte))
                    return new SafeSByte(Convert.ToSByte(value));
                if (conversionType == typeof(SafeShort))
                    return new SafeShort(Convert.ToInt16(value));
                if (conversionType == typeof(SafeString))
                    return new SafeString((string)value);
                if (conversionType == typeof(SafeUInt))
                    return new SafeUInt(Convert.ToUInt32(value));
                if (conversionType == typeof(SafeULong))
                    return new SafeULong(Convert.ToUInt64(value));
                if (conversionType == typeof(SafeUShort))
                    return new SafeUShort(Convert.ToUInt16(value));
            }
            return conversionType == typeof(byte[]) ? Convert.FromBase64String((string)value) : Convert.ChangeType(value, conversionType, CultureInfo.InvariantCulture);
        }

        public static object CreateDateTimeOffset(string value)
        {
            int millisecond = 0;
            int integer1 = CreateInteger(value, 0, 4);
            int integer2 = CreateInteger(value, 5, 2);
            int integer3 = CreateInteger(value, 8, 2);
            int integer4 = CreateInteger(value, 11, 2);
            int integer5 = CreateInteger(value, 14, 2);
            int integer6 = CreateInteger(value, 17, 2);
            if (value.Length > 21 && value[19] == '.')
                millisecond = CreateInteger(value, 20, 3);
            int index = 20;
            if (millisecond > 0)
                index = 24;
            int hours = CreateInteger(value, index + 1, 2);
            int integer7 = CreateInteger(value, index + 1 + 2 + 1, 2);
            if (value[index] == '-')
                hours = -hours;
            return new DateTimeOffset(integer1, integer2, integer3, integer4, integer5, integer6, millisecond, new TimeSpan(hours, integer7, 0));
        }

        private static bool IsNullable(Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Nullable<>);

        private static Type UnderlyingTypeOf(Type t) => t.GetGenericArguments()[0];

        private object RootList(object parse, Type type)
        {
            Type[] genericArguments = Reflection.Instance.GetGenericArguments(type);
            IList list = (IList)Reflection.Instance.FastCreateList(type, ((ICollection)parse).Count);
            DoParseList(parse, genericArguments[0], list);
            return list;
        }

        private void DoParseList(object parse, Type elementType, IList o)
        {
            foreach (object obj1 in (IEnumerable)parse)
            {
                object obj2 = obj1 is not Dictionary<string, object> d ? ChangeType(obj1, elementType) : ParseDictionary(d, null, elementType, null, _params);
                o.Add(obj2);
            }
        }

        private object RootArray(object parse, Type type)
        {
            Type elementType = type.GetElementType();
            IList list = (IList)Reflection.Instance.FastCreateList(typeof(List<>).MakeGenericType(elementType), ((ICollection)parse).Count);
            DoParseList(parse, elementType, list);
            if (elementType == (Type)null)
                return null;
            Array instance = Array.CreateInstance(elementType, list.Count);
            list.CopyTo(instance, 0);
            return instance;
        }

        private static object RootDictionary(object parse, Type type, JsonOption _params)
        {
            Type[] genericArguments = Reflection.Instance.GetGenericArguments(type);
            Type type1 = null;
            Type type2 = null;
            if (genericArguments != null)
            {
                type1 = genericArguments[0];
                type2 = genericArguments[1];
            }
            if (type2 != null)
            {
                Type elementType = type2.GetElementType();
                if (parse is Dictionary<string, object> dictionary)
                {
                    IDictionary instance = (IDictionary)Reflection.Instance.FastCreateInstance(type);
                    foreach (KeyValuePair<string, object> keyValuePair in dictionary)
                    {
                        object key = ChangeType(keyValuePair.Key, type1);
                        object obj = keyValuePair.Value is not Dictionary<string, object> d ? (!type2.IsArray || !(type2 != typeof(byte[])) ? (keyValuePair.Value is not IList ? ChangeType(keyValuePair.Value, type2) : CreateGenericList((List<object>)keyValuePair.Value, type2, type1, null, _params)) : CreateArray((IList<object>)keyValuePair.Value, elementType, null, _params)) : ParseDictionary(d, null, type2, null, _params);
                        instance.Add(key, obj);
                    }
                    return instance;
                }
            }
            return parse is List<object> reader ? CreateDictionary(reader, type, genericArguments, null, _params) : null;
        }

        private static object ParseDictionary(
          Dictionary<string, object> d,
          Dictionary<string, object> globaltypes,
          Type type,
          object input,
          JsonOption _params)
        {
            if (type == typeof(NameValueCollection))
                return CreateNv(d);
            if (type == typeof(StringDictionary))
                return CreateSd(d);
            string typename = !(type == null) ? type.FullName : throw new Exception("Cannot determine type");
            object target = input ?? Reflection.Instance.FastCreateInstance(type);
            Dictionary<string, JsonMetadata> props = Reflection.Instance.Getproperties(type, typename, _params);
            foreach (KeyValuePair<string, object> keyValuePair in d)
            {
                string key1 = keyValuePair.Key;
                object obj1 = keyValuePair.Value;
                string key2 = Reflection.CleanUpName(key1);
                if (key2 == "$map")
                {
                    ProcessMap(target, props, (Dictionary<string, object>)d[key2]);
                }
                else
                {
                    if (props.TryGetValue(key2, out JsonMetadata jsonMetadata) && jsonMetadata.CanWrite && obj1 != null)
                    {
                        object obj2 = null;
                        switch (jsonMetadata.Type)
                        {
                            case JsonInfoType.Int:
                                obj2 = int.Parse(obj1.ToString());
                                break;
                            case JsonInfoType.Long:
                                obj2 = long.Parse(obj1.ToString());
                                break;
                            case JsonInfoType.String:
                                obj2 = obj1.ToString();
                                break;
                            case JsonInfoType.Bool:
                                obj2 = bool.Parse(obj1.ToString());
                                break;
                            case JsonInfoType.DateTime:
                                obj2 = CreateDateTime(obj1.ToString());
                                break;
                            case JsonInfoType.Enum:
                                obj2 = CreateEnum(jsonMetadata.Pt, obj1);
                                break;
                            case JsonInfoType.Guid:
                                obj2 = CreateGuid(obj1.ToString());
                                break;
                            case JsonInfoType.Float:
                                obj2 = (float)TryGetDoubleValue(obj1);
                                break;
                            case JsonInfoType.Char:
                                obj2 = ((string)obj1)[0];
                                break;
                            case JsonInfoType.Byte:
                                obj2 = (byte)(long)obj1;
                                break;
                            case JsonInfoType.Decimal:
                                obj2 = (decimal)TryGetDoubleValue(obj1);
                                break;
                            case JsonInfoType.Double:
                                obj2 = TryGetDoubleValue(obj1);
                                break;
                            case JsonInfoType.Short:
                                obj2 = (short)(long)obj1;
                                break;
                            case JsonInfoType.Array:
                                if (!jsonMetadata.IsValueType)
                                {
                                    obj2 = CreateArray((IList<object>)obj1, jsonMetadata.Bt, globaltypes, _params);
                                    break;
                                }
                                break;
                            case JsonInfoType.ByteArray:
                                obj2 = Convert.FromBase64String((string)obj1);
                                break;
                            case JsonInfoType.List:
                                obj2 = CreateGenericList((List<object>)obj1, jsonMetadata.Pt, jsonMetadata.Bt, globaltypes, _params);
                                break;
                            case JsonInfoType.Dictionary:
                            case JsonInfoType.Hashtable:
                                obj2 = CreateDictionary((IEnumerable<object>)obj1, jsonMetadata.Pt, jsonMetadata.GenericTypes, globaltypes, _params);
                                break;
                            case JsonInfoType.StringKeyDictionary:
                                obj2 = CreateStringKeyDictionary((Dictionary<string, object>)obj1, jsonMetadata.Pt, jsonMetadata.GenericTypes, globaltypes, _params);
                                break;
                            case JsonInfoType.NameValue:
                                obj2 = CreateNv((Dictionary<string, object>)obj1);
                                break;
                            case JsonInfoType.StringDictionary:
                                obj2 = CreateSd((Dictionary<string, object>)obj1);
                                break;
                            case JsonInfoType.Custom:
                                obj2 = Reflection.Instance.CreateCustom((string)obj1, jsonMetadata.Pt);
                                break;
                            case JsonInfoType.Vector2:
                            case JsonInfoType.Vector2Int:
                            case JsonInfoType.Vector3:
                            case JsonInfoType.Vector3Int:
                            case JsonInfoType.Vector4:
                            case JsonInfoType.Color:
                            case JsonInfoType.Color32:
                            case JsonInfoType.Rect:
                            case JsonInfoType.RectInt:
                            case JsonInfoType.Bounds:
                            case JsonInfoType.BoundsInt:
                            case JsonInfoType.Quaternion:
                            case JsonInfoType.Ray:
                            case JsonInfoType.Ray2D:
                                obj2 = TheArchitectInjection.Json.ConvertData((Dictionary<string, object>)obj1, jsonMetadata.Type);
                                break;
                            case JsonInfoType.SafeBool:
                                obj2 = new SafeBool((bool)obj1);
                                break;
                            case JsonInfoType.SafeByte:
                                obj2 = new SafeByte((byte)(long)obj1);
                                break;
                            case JsonInfoType.SafeDecimal:
                                obj2 = new SafeDecimal((Decimal)TryGetDoubleValue(obj1));
                                break;
                            case JsonInfoType.SafeDouble:
                                obj2 = new SafeDouble(TryGetDoubleValue(obj1));
                                break;
                            case JsonInfoType.SafeFloat:
                                obj2 = new SafeFloat((float)TryGetDoubleValue(obj1));
                                break;
                            case JsonInfoType.SafeInt:
                                obj2 = new SafeInt((int)(long)obj1);
                                break;
                            case JsonInfoType.SafeLong:
                                obj2 = new SafeLong((long)obj1);
                                break;
                            case JsonInfoType.SafeSByte:
                                obj2 = new SafeSByte(Convert.ToSByte(obj1));
                                break;
                            case JsonInfoType.SafeShort:
                                obj2 = new SafeShort(Convert.ToInt16(obj1));
                                break;
                            case JsonInfoType.SafeString:
                                obj2 = new SafeString((string)obj1);
                                break;
                            case JsonInfoType.SafeUInt:
                                obj2 = new SafeUInt(Convert.ToUInt32(obj1));
                                break;
                            case JsonInfoType.SafeULong:
                                obj2 = new SafeULong(Convert.ToUInt64(obj1));
                                break;
                            case JsonInfoType.SafeUShort:
                                obj2 = new SafeUShort(Convert.ToUInt16(obj1));
                                break;
                            default:
                                obj2 = !jsonMetadata.IsGenericType || jsonMetadata.IsValueType || !(obj1 is List<object>) ? (!jsonMetadata.IsClass && !jsonMetadata.IsStruct && !jsonMetadata.IsInterface || !(obj1 is Dictionary<string, object>) ? (!(obj1 is List<object>) ? (!jsonMetadata.IsValueType ? obj1 : ChangeType(obj1, jsonMetadata.ChangeType)) : CreateArray((IList<object>)obj1, typeof(object), globaltypes, _params)) : ParseDictionary((Dictionary<string, object>)obj1, globaltypes, jsonMetadata.Pt, jsonMetadata.Getter(target), _params)) : CreateGenericList((List<object>)obj1, jsonMetadata.Pt, jsonMetadata.Bt, globaltypes, _params);
                                break;
                        }
                        jsonMetadata.Setter(target, obj2);
                    }
                }
            }
            return target;
        }

        public static double TryGetDoubleValue(object v) => v.GetType() == typeof(long) ? (long)v : (double)v;

        public static StringDictionary CreateSd(Dictionary<string, object> d)
        {
            StringDictionary sd = new StringDictionary();
            foreach (KeyValuePair<string, object> keyValuePair in d)
                sd.Add(keyValuePair.Key, (string)keyValuePair.Value);
            return sd;
        }

        public static NameValueCollection CreateNv(Dictionary<string, object> d)
        {
            NameValueCollection nv = new NameValueCollection();
            foreach (KeyValuePair<string, object> keyValuePair in d)
                nv.Add(keyValuePair.Key, (string)keyValuePair.Value);
            return nv;
        }

        private static void ProcessMap(
          object obj,
          IDictionary<string, JsonMetadata> props,
          Dictionary<string, object> dic)
        {
            foreach (KeyValuePair<string, object> keyValuePair in dic)
            {
                JsonMetadata prop = props[keyValuePair.Key];
                object s = prop.Getter(obj);
                if (Type.GetType((string)keyValuePair.Value) == typeof(Guid))
                    prop.Setter(obj, CreateGuid((string)s));
            }
        }

        private static int CreateInteger(string s, int index, int count)
        {
            int integer = 0;
            bool flag = false;
            int num = 0;
            while (num < count)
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
                        integer = integer * 10 + (ch - 48);
                        break;
                }
                ++num;
                ++index;
            }
            if (flag)
                integer = -integer;
            return integer;
        }

        public static object CreateEnum(Type pt, object v) => Enum.Parse(pt, v.ToString());

        public static Guid CreateGuid(string s) => s.Length > 30 ? new Guid(s) : new Guid(Convert.FromBase64String(s));

        public static DateTime CreateDateTime(string value)
        {
            int millisecond = 0;
            int integer1 = CreateInteger(value, 0, 4);
            int integer2 = CreateInteger(value, 5, 2);
            int integer3 = CreateInteger(value, 8, 2);
            int integer4 = CreateInteger(value, 11, 2);
            int integer5 = CreateInteger(value, 14, 2);
            int integer6 = CreateInteger(value, 17, 2);
            if (value.Length > 21 && value[19] == '.')
                millisecond = CreateInteger(value, 20, 3);
            return new DateTime(integer1, integer2, integer3, integer4, integer5, integer6, millisecond, DateTimeKind.Utc).ToLocalTime();
        }

        public static object CreateArray(
          IList<object> data,
          Type bt,
          Dictionary<string, object> globalTypes,
          JsonOption _params)
        {
            if (bt == null)
                bt = typeof(object);
            Array instance = Array.CreateInstance(bt, data.Count);
            Type elementType = bt.GetElementType();
            for (int index = 0; index < data.Count; ++index)
            {
                object obj = data[index];
                switch (obj)
                {
                    case null:
                        continue;
                    case IDictionary _:
                        instance.SetValue(ParseDictionary((Dictionary<string, object>)obj, globalTypes, bt, (object)null, _params), index);
                        break;
                    case ICollection _:
                        instance.SetValue(CreateArray((IList<object>)obj, elementType, globalTypes, _params), index);
                        break;
                    default:
                        instance.SetValue(ChangeType(obj, bt), index);
                        break;
                }
            }
            return instance;
        }

        private static object CreateGenericList(
          List<object> data,
          Type pt,
          Type bt,
          Dictionary<string, object> globalTypes,
          JsonOption _params)
        {
            if (pt == typeof(object))
                return data;
            IList list = (IList)Reflection.Instance.FastCreateList(pt, data.Count);
            Type genericArgument = pt.GetGenericArguments()[0];
            foreach (object d in data)
            {
                switch (d)
                {
                    case IDictionary _:
                        list.Add(ParseDictionary((Dictionary<string, object>)d, globalTypes, bt, (object)null, _params));
                        break;
                    case List<object> _:
                        if (bt.IsGenericType)
                        {
                            list.Add((List<object>)d);
                            break;
                        }
                        list.Add(((List<object>)d).ToArray());
                        break;
                    default:
                        list.Add(ChangeType(d, genericArgument));
                        break;
                }
            }
            return list;
        }

        public static object CreateStringKeyDictionary(
          Dictionary<string, object> reader,
          Type pt,
          IList<Type> types,
          Dictionary<string, object> globalTypes,
          JsonOption _params)
        {
            IDictionary instance = (IDictionary)Reflection.Instance.FastCreateInstance(pt);
            Type type = null;
            if (types != null)
                type = types[1];
            Type bt = null;
            if (type != null)
            {
                Type[] genericArguments = type.GetGenericArguments();
                if ((uint)genericArguments.Length > 0U)
                    bt = genericArguments[0];
            }
            if (type == null)
                return instance;
            Type elementType = type.GetElementType();
            foreach (KeyValuePair<string, object> keyValuePair in reader)
            {
                string key = keyValuePair.Key;
                object obj = !(keyValuePair.Value is Dictionary<string, object> d) ? (!type.IsArray ? (!(keyValuePair.Value is IList) ? ChangeType(keyValuePair.Value, type) : CreateGenericList((List<object>)keyValuePair.Value, type, bt, globalTypes, _params)) : (keyValuePair.Value is Array ? keyValuePair.Value : CreateArray((IList<object>)keyValuePair.Value, elementType, globalTypes, _params))) : ParseDictionary(d, globalTypes, type, (object)null, _params);
                instance.Add(key, obj);
            }
            return instance;
        }

        public static object CreateDictionary(
          IEnumerable<object> reader,
          Type pt,
          IList<Type> types,
          Dictionary<string, object> globalTypes,
          JsonOption _params)
        {
            IDictionary instance = (IDictionary)Reflection.Instance.FastCreateInstance(pt);
            Type type1 = null;
            Type type2 = null;
            if (types != null)
            {
                type1 = types[0];
                type2 = types[1];
            }
            foreach (Dictionary<string, object> dictionary in reader)
            {
                object obj1 = dictionary["k"];
                object obj2 = dictionary["v"];
                object key = obj1 is Dictionary<string, object> d ? ParseDictionary(d, globalTypes, type1, null, _params) : ChangeType(obj1, type1);
                object obj3 = !typeof(IDictionary).IsAssignableFrom(type2) ? (!(obj2 is Dictionary<string, object>) ? ChangeType(obj2, type2) : ParseDictionary((Dictionary<string, object>)obj2, globalTypes, type2, null, _params)) : RootDictionary(obj2, type2, _params);
                instance.Add(key, obj3);
            }
            return instance;
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using TheArchitect.Common.Injection;

namespace TheArchitect.Json
{
    public static class JsonFactory
    {
        public static DateTime GetDateTime(string obj)
        {
            int millisecond = 0;
            int integer1 = CreateInteger(obj, 0, 4);
            int integer2 = CreateInteger(obj, 5, 2);
            int integer3 = CreateInteger(obj, 8, 2);
            int integer4 = CreateInteger(obj, 11, 2);
            int integer5 = CreateInteger(obj, 14, 2);
            int integer6 = CreateInteger(obj, 17, 2);
            if (obj.Length > 21 && obj[19] == '.')
                millisecond = CreateInteger(obj, 20, 3);
            return new DateTime(integer1, integer2, integer3, integer4, integer5, integer6, millisecond, DateTimeKind.Utc).ToLocalTime();
        }

        public static T GetEnumValue<T>(string obj) => (T)Enum.Parse(typeof(T), obj);

        public static Guid GetGuidValue(string obj) => obj.Length > 30 ? new Guid(obj) : new Guid(Convert.FromBase64String(obj));

        public static StringDictionary GetStringDictionaryValue(object obj)
        {
            Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
            StringDictionary stringDictionaryValue = new StringDictionary();
            foreach (KeyValuePair<string, object> keyValuePair in dictionary)
                stringDictionaryValue.Add(keyValuePair.Key, (string)keyValuePair.Value);
            return stringDictionaryValue;
        }

        public static Dictionary<string, string> GetDictionaryStringStringValue(object obj)
        {
            Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
            Dictionary<string, string> stringStringValue = new Dictionary<string, string>();
            foreach (KeyValuePair<string, object> keyValuePair in dictionary)
                stringStringValue.Add(keyValuePair.Key, (string)keyValuePair.Value);
            return stringStringValue;
        }

        public static NameValueCollection GetNameValueCollectionValue(object obj)
        {
            Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
            NameValueCollection valueCollectionValue = new NameValueCollection();
            foreach (KeyValuePair<string, object> keyValuePair in dictionary)
                valueCollectionValue.Add(keyValuePair.Key, (string)keyValuePair.Value);
            return valueCollectionValue;
        }

        public static Hashtable GetHashtableValue(object obj)
        {
            Hashtable hashtableValue = new Hashtable();
            foreach (Dictionary<string, object> dictionary in (List<object>)obj)
                hashtableValue.Add(dictionary["k"], dictionary["v"]);
            return hashtableValue;
        }

        public static Array GetArrayValue(object obj)
        {
            List<object> objectList = (List<object>)obj;
            Array instance = Array.CreateInstance(objectList.GetType().GetGenericArguments()[0], objectList.Count);
            for (int index = 0; index < objectList.Count; ++index)
                instance.SetValue(objectList[index], index);
            return instance;
        }

        public static byte[] GetByteArrayValue(string obj) => Convert.FromBase64String(obj);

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
                        integer = integer * 10 + ((int)ch - 48);
                        break;
                }
                ++num;
                ++index;
            }
            if (flag)
                integer = -integer;
            return integer;
        }

        public static object ParseCustomClass(object obj, Type type, JsonOption _params)
        {
            Type genericTypeDefinition = Reflection.Instance.GetGenericTypeDefinition(type);
            if (genericTypeDefinition == typeof(List<>))
                return CreateList(obj, type, _params);
            return genericTypeDefinition.IsArray ? CreateArray(obj, type.GetElementType(), _params) : CreateClassFromDic((Dictionary<string, object>)obj, type, null, _params);
        }

        private static IList CreateList(object obj, Type type, JsonOption _params)
        {
            Type genericArgument = Reflection.Instance.GetGenericArguments(type)[0];
            return CreateList(obj, type, genericArgument, _params);
        }

        private static IList CreateList(
          object obj,
          Type type,
          Type listElementType,
          JsonOption _params)
        {
            IList list = (IList)Reflection.Instance.FastCreateList(type, ((ICollection)obj).Count);
            foreach (Dictionary<string, object> dic in (IEnumerable)obj)
            {
                object classFromDic = CreateClassFromDic(dic, listElementType, null, _params);
                list.Add(classFromDic);
            }
            return list;
        }

        private static IList CreateArray(object obj, Type listElementType, JsonOption _params)
        {
            IList list = (IList)obj;
            int count = list.Count;
            Array instance = Array.CreateInstance(listElementType, count);
            for (int index = 0; index < count; ++index)
            {
                object dic = list[index];
                if (dic.GetType() == typeof(string))
                {
                    instance.SetValue(dic.ToString(), index);
                }
                else
                {
                    object classFromDic = CreateClassFromDic((Dictionary<string, object>)dic, listElementType, null, _params);
                    instance.SetValue(classFromDic, index);
                }
            }
            return (IList)instance;
        }

        private static object CreateClassFromDic(
          Dictionary<string, object> dic,
          Type type,
          object parent,
          JsonOption _params)
        {
            string fullName = type.FullName;
            object target = parent ?? Reflection.Instance.FastCreateInstance(type);
            Dictionary<string, JsonMetadata> dictionary = Reflection.Instance.Getproperties(type, fullName, _params);
            foreach (KeyValuePair<string, object> keyValuePair in dic)
            {
                string key = keyValuePair.Key;
                object obj1 = keyValuePair.Value;
                string lower = key.ToLower();
                if (dictionary.ContainsKey(lower))
                {
                    JsonMetadata jsonMetadata = dictionary[lower];
                    object obj2 = null;
                    switch (jsonMetadata.Type)
                    {
                        case JsonInfoType.Int:
                            obj2 = (int)(long)obj1;
                            break;
                        case JsonInfoType.Long:
                            obj2 = (long)obj1;
                            break;
                        case JsonInfoType.String:
                            obj2 = (string)obj1;
                            break;
                        case JsonInfoType.Bool:
                            obj2 = (bool)obj1;
                            break;
                        case JsonInfoType.DateTime:
                            obj2 = Deserializer.CreateDateTime((string)obj1);
                            break;
                        case JsonInfoType.Enum:
                            obj2 = Deserializer.CreateEnum(jsonMetadata.Pt, obj1);
                            break;
                        case JsonInfoType.Guid:
                            obj2 = Deserializer.CreateGuid((string)obj1);
                            break;
                        case JsonInfoType.Float:
                            obj2 = (float)Deserializer.TryGetDoubleValue(obj1);
                            break;
                        case JsonInfoType.Char:
                            obj2 = ((string)obj1)[0];
                            break;
                        case JsonInfoType.Byte:
                            obj2 = (byte)(long)obj1;
                            break;
                        case JsonInfoType.Decimal:
                            obj2 = (decimal)Deserializer.TryGetDoubleValue(obj1);
                            break;
                        case JsonInfoType.Double:
                            obj2 = Deserializer.TryGetDoubleValue(obj1);
                            break;
                        case JsonInfoType.Short:
                            obj2 = (short)(long)obj1;
                            break;
                        case JsonInfoType.Array:
                            obj2 = Deserializer.CreateArray((IList<object>)obj1, jsonMetadata.Bt, null, _params);
                            break;
                        case JsonInfoType.ByteArray:
                            obj2 = Convert.FromBase64String((string)obj1);
                            break;
                        case JsonInfoType.List:
                            obj2 = CreateList((List<object>)obj1, jsonMetadata.Pt, _params);
                            break;
                        case JsonInfoType.Dictionary:
                        case JsonInfoType.Hashtable:
                            obj2 = Deserializer.CreateDictionary((IEnumerable<object>)obj1, jsonMetadata.Pt, jsonMetadata.GenericTypes, null, _params);
                            break;
                        case JsonInfoType.StringKeyDictionary:
                            obj2 = Deserializer.CreateStringKeyDictionary((Dictionary<string, object>)obj1, jsonMetadata.Pt, (IList<Type>)jsonMetadata.GenericTypes, null, _params);
                            break;
                        case JsonInfoType.NameValue:
                            obj2 = Deserializer.CreateNv((Dictionary<string, object>)obj1);
                            break;
                        case JsonInfoType.StringDictionary:
                            obj2 = Deserializer.CreateSd((Dictionary<string, object>)obj1);
                            break;
                        case JsonInfoType.Custom:
                            obj2 = Reflection.Instance.CreateCustom((string)obj1, jsonMetadata.Pt);
                            break;
                        case JsonInfoType.Unknown:
                            Log.Error("Your class is unsupported: " + jsonMetadata.Pt?.ToString() + ". Pls register with JsonObject.RegisterCustomType().");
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
                        default:
                            obj2 = !jsonMetadata.IsGenericType || jsonMetadata.IsValueType || !(obj1 is List<object>) ? (!jsonMetadata.IsClass && !jsonMetadata.IsStruct && !jsonMetadata.IsInterface || !(obj1 is Dictionary<string, object>) ? (!(obj1 is List<object>) ? (!jsonMetadata.IsValueType ? obj1 : Deserializer.ChangeType(obj1, jsonMetadata.ChangeType)) : Deserializer.CreateArray((IList<object>)obj1, typeof(object), null, _params)) : CreateClassFromDic((Dictionary<string, object>)obj1, jsonMetadata.Pt, jsonMetadata.Getter(target), _params)) : CreateList((List<object>)obj1, jsonMetadata.Pt, _params);
                            break;
                    }
                    jsonMetadata.Setter(target, obj2);
                }
            }
            return target;
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using TheArchitect.Common.Injection;

namespace TheArchitect.Json
{
    [Serializable]
    public class JsonObject :
      IEnumerable<JsonObject>,
      IEnumerable,
      IEnumerable<KeyValuePair<string, JsonObject>>
    {
        internal static JsonOption LastParam = new JsonOption();
        private static bool _initialiseTypesMark;
        private Dictionary<string, JsonObject> _dic;
        private List<JsonObject> _list;
        private JsonNodeObject _nodeObject;
        private static Type _longType;
        private static Type _doubleType;
        private static Type _boolType;
        private static Type _stringType;
        private static Type _listType;
        private static Type _dictionaryType;

        public JsonObject this[string i]
        {
            get
            {
                if (_dic != null)
                    return _dic[i];
                Log.Warning("JsonObject is null");
                return new JsonObject();
            }
            set
            {
                SetDicValue(i, value);
                SetFinishObjNewValue(i, value);
            }
        }

        private void SetDicValue(string key, JsonObject obj)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));
            if (_dic == null)
                _dic = new Dictionary<string, JsonObject>();
            if (!_dic.ContainsKey(key))
                _dic.Add(key, obj);
            else
                _dic[key] = obj;
        }

        private void SetFinishObjNewValue(string key, JsonObject obj)
        {
            if (!_initialiseTypesMark)
                InitialiseTypes();
            if (_nodeObject.ElementType != JsonElementType.Dictionary)
                throw new ArgumentException("Pls change parent of this node to dictionary: " + _nodeObject.ElementType.ToString());
            object finishObj1 = obj._nodeObject.FinishObj;
            Dictionary<string, object> finishObj2 = (Dictionary<string, object>)_nodeObject.FinishObj;
            if (!finishObj2.ContainsKey(key))
                finishObj2.Add(key, finishObj1);
            else
                finishObj2[key] = finishObj1;
        }

        public JsonObject this[int i]
        {
            get
            {
                if (_list != null)
                    return _list[i];
                Log.Warning("JsonObject is null");
                return new JsonObject();
            }
            set
            {
                SetListValue(i, value);
                SetFinishObjNewValue(i, value);
            }
        }

        private void SetListValue(int key, JsonObject obj)
        {
            if (obj == null)
                throw new ArgumentNullException("value");
            if (_list == null)
                _list = new List<JsonObject>();
            _list.Insert(key, obj);
        }

        private void SetFinishObjNewValue(int key, JsonObject obj)
        {
            if (!_initialiseTypesMark)
                InitialiseTypes();
            if (_nodeObject.ElementType != JsonElementType.List)
                throw new ArgumentException("Pls change parent of this node to list: " + _nodeObject.ElementType.ToString());
            object finishObj = obj._nodeObject.FinishObj;
            ((List<object>)_nodeObject.FinishObj).Insert(key, finishObj);
        }

        public override string ToString()
        {
            object finishObj = _nodeObject.FinishObj;
            return _nodeObject.ElementType == JsonElementType.String ? finishObj.ToString() : (finishObj != null ? Json.ToJson(finishObj) : "null");
        }

        public T TryGetValue<T>()
        {
            Type type = typeof(T);
            if (_nodeObject.ElementType == JsonElementType.Long)
            {
                if (type == typeof(int))
                    return (T)Convert.ChangeType(_nodeObject.FinishObj, typeof(T));
                if (type == typeof(long))
                    return (T)_nodeObject.FinishObj;
            }
            else if (_nodeObject.ElementType == JsonElementType.Bool)
            {
                if (type == typeof(bool))
                    return (T)_nodeObject.FinishObj;
            }
            else
            {
                if (_nodeObject.ElementType == JsonElementType.Dictionary)
                {
                    if (type == typeof(Dictionary<string, object>))
                        return (T)_nodeObject.FinishObj;
                    if (type == typeof(StringDictionary))
                        return (T)Convert.ChangeType(JsonFactory.GetStringDictionaryValue(_nodeObject.FinishObj), typeof(T));
                    if (type == typeof(Dictionary<string, string>))
                        return (T)Convert.ChangeType(JsonFactory.GetDictionaryStringStringValue(_nodeObject.FinishObj), typeof(T));
                    if (type == typeof(NameValueCollection))
                        return (T)Convert.ChangeType(JsonFactory.GetNameValueCollectionValue(_nodeObject.FinishObj), typeof(T));
                    T obj;
                    return TheArchitectInjection.Json != null && TheArchitectInjection.Json.TryGetValue<T>((Dictionary<string, object>)_nodeObject.FinishObj, out obj) ? obj : (T)JsonFactory.ParseCustomClass(_nodeObject.FinishObj, type, LastParam);
                }
                if (_nodeObject.ElementType == JsonElementType.List)
                {
                    if (type == typeof(List<object>))
                        return (T)_nodeObject.FinishObj;
                    if (type == typeof(Hashtable))
                        return (T)Convert.ChangeType(JsonFactory.GetHashtableValue(_nodeObject.FinishObj), typeof(T));
                    return type == typeof(Array) ? (T)Convert.ChangeType(JsonFactory.GetArrayValue(_nodeObject.FinishObj), typeof(T)) : (T)JsonFactory.ParseCustomClass(_nodeObject.FinishObj, type, LastParam);
                }
                if (_nodeObject.ElementType != JsonElementType.String)
                    return default;
            }
            string finishObj = (string)_nodeObject.FinishObj;
            if (type == typeof(string))
                return (T)Convert.ChangeType(finishObj, typeof(T));
            if (type == typeof(DateTime))
                return (T)Convert.ChangeType(JsonFactory.GetDateTime(finishObj), typeof(T));
            if (type == typeof(Guid))
                return (T)Convert.ChangeType(JsonFactory.GetGuidValue(finishObj), typeof(T));
            if (type.IsEnum)
            {
                if (!(type == typeof(Enum)))
                    return JsonFactory.GetEnumValue<T>(finishObj);
                Log.Error("Please get concrete enum type, not abstract enum");
                return default;
            }
            return type == typeof(byte[]) ? (T)Convert.ChangeType(JsonFactory.GetByteArrayValue(finishObj), typeof(T)) : (T)JsonFactory.ParseCustomClass(_nodeObject.FinishObj, type, LastParam);
        }

        public IEnumerator GetEnumerator()
        {
            if (_list != null)
                return ((IEnumerable<JsonObject>)this).GetEnumerator();
            return _dic != null ? ((IEnumerable<KeyValuePair<string, JsonObject>>)this).GetEnumerator() : (IEnumerator)null;
        }

        internal JsonObject(long value) => _nodeObject = new JsonNodeObject(value);

        internal JsonObject(bool value) => _nodeObject = new JsonNodeObject(value);

        internal JsonObject(double value) => _nodeObject = new JsonNodeObject(value);

        internal JsonObject(string value) => _nodeObject = new JsonNodeObject(value);

        private static List<object> GetCopy(IEnumerable<object> source)
        {
            if (!_initialiseTypesMark)
                InitialiseTypes();
            List<object> copy = new List<object>();
            foreach (object obj in source)
            {
                object source1 = obj;
                Type type = source1.GetType();
                if (type == _dictionaryType)
                    source1 = GetCopy((Dictionary<string, object>)source1);
                else if (type == _listType)
                    source1 = GetCopy((IEnumerable<object>)source1);
                copy.Add(source1);
            }
            return copy;
        }

        private static Dictionary<string, object> GetCopy(Dictionary<string, object> source)
        {
            if (!_initialiseTypesMark)
                InitialiseTypes();
            Dictionary<string, object> copy1 = new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> keyValuePair in source)
            {
                string key = keyValuePair.Key;
                object copy2 = keyValuePair.Value;
                Type type = copy2.GetType();
                if (type == _dictionaryType)
                    copy2 = GetCopy((Dictionary<string, object>)copy2);
                else if (type == _listType)
                    copy2 = GetCopy((IEnumerable<object>)copy2);
                copy1[key] = copy2;
            }
            return copy1;
        }

        public JsonObject(JsonObject value)
        {
            switch (value._nodeObject.ElementType)
            {
                case JsonElementType.Long:
                case JsonElementType.Double:
                case JsonElementType.Bool:
                case JsonElementType.String:
                    _nodeObject = new JsonNodeObject(value._nodeObject);
                    break;
                case JsonElementType.List:
                    List<object> copy1 = GetCopy((IEnumerable<object>)value._nodeObject.FinishObj);
                    _list = value._list;
                    _nodeObject = new JsonNodeObject(copy1);
                    break;
                case JsonElementType.Dictionary:
                    Dictionary<string, object> copy2 = GetCopy((Dictionary<string, object>)value._nodeObject.FinishObj);
                    _dic = value._dic;
                    _nodeObject = new JsonNodeObject(copy2);
                    break;
                case JsonElementType.Null:
                    throw new ArgumentOutOfRangeException();
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private JsonObject()
        {
        }

        private void CreateListJsonObject(object jsonObj)
        {
            if (_list == null)
                _list = new List<JsonObject>();
            foreach (object jsonObj1 in (List<object>)jsonObj)
            {
                JsonObject jsonObject = new JsonObject();
                _list.Add(jsonObject);
                jsonObject.CreateJsonObject(jsonObj1);
            }
        }

        private void CreateDictionaryJsonObject(object jsonObj)
        {
            if (_dic == null)
                _dic = new Dictionary<string, JsonObject>(40, (IEqualityComparer<string>)StringComparer.Ordinal);
            foreach (KeyValuePair<string, object> keyValuePair in (Dictionary<string, object>)jsonObj)
            {
                JsonObject jsonObject = new JsonObject();
                _dic.Add(keyValuePair.Key, jsonObject);
                jsonObject.CreateJsonObject(keyValuePair.Value);
            }
        }

        private void CreateJsonObject(object jsonObj)
        {
            JsonElementType typeOfElement = GetTypeOfElement(jsonObj);
            JsonFinishNode jsonFinishNode = GetJsonFinishNode(typeOfElement);
            if (jsonFinishNode == JsonFinishNode.Null)
                return;
            _nodeObject = new JsonNodeObject()
            {
                FinishObj = jsonObj,
                ElementType = typeOfElement
            };
            switch (jsonFinishNode)
            {
                case JsonFinishNode.Finish:
                    break;
                case JsonFinishNode.List:
                    CreateListJsonObject(jsonObj);
                    break;
                case JsonFinishNode.Dict:
                    CreateDictionaryJsonObject(jsonObj);
                    break;
                case JsonFinishNode.Null:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private static void InitialiseTypes()
        {
            _longType = typeof(long);
            _doubleType = typeof(double);
            _boolType = typeof(bool);
            _stringType = typeof(string);
            _listType = typeof(List<object>);
            _dictionaryType = typeof(Dictionary<string, object>);
            _initialiseTypesMark = true;
        }

        private static JsonElementType GetTypeOfElement(object element) => element == null ? JsonElementType.Null : TypeToJsonType(element.GetType());

        private static JsonElementType TypeToJsonType(Type type)
        {
            if (!_initialiseTypesMark)
                InitialiseTypes();
            if (type == _longType)
                return JsonElementType.Long;
            if (type == _doubleType)
                return JsonElementType.Double;
            if (type == _boolType)
                return JsonElementType.Bool;
            if (type == _stringType)
                return JsonElementType.String;
            return type == _listType ? JsonElementType.List : (type == _dictionaryType ? JsonElementType.Dictionary : JsonElementType.Null);
        }

        private static JsonFinishNode GetJsonFinishNode(JsonElementType elem)
        {
            return elem switch
            {
                JsonElementType.Long => JsonFinishNode.Finish,
                JsonElementType.Double => JsonFinishNode.Finish,
                JsonElementType.Bool => JsonFinishNode.Finish,
                JsonElementType.String => JsonFinishNode.Finish,
                JsonElementType.List => JsonFinishNode.List,
                JsonElementType.Dictionary => JsonFinishNode.Dict,
                JsonElementType.Null => JsonFinishNode.Finish,
                _ => JsonFinishNode.Null,
            };
        }

        IEnumerator<JsonObject> IEnumerable<JsonObject>.GetEnumerator() => _list == null ? null : _list.GetEnumerator();

        IEnumerator<KeyValuePair<string, JsonObject>> IEnumerable<KeyValuePair<string, JsonObject>>.GetEnumerator() => _dic == null ? null : _dic.GetEnumerator();

        internal static string Serialise(object obj, JsonOption jsonParams)
        {
            if (jsonParams == null)
                jsonParams = JsonOption.Default;
            else if (LastParam != jsonParams)
                LastParam = jsonParams;
            return Json.ToJson(obj, jsonParams);
        }

        internal static string Serialise(object obj) => Json.ToJson(obj);

        internal static JsonObject Deserialise(string jsonString)
        {
            JsonObject jsonObject = new JsonObject();
            object jsonObj = Json.Parse(jsonString);
            jsonObject.CreateJsonObject(jsonObj);
            return jsonObject;
        }

        internal static T Deserialise<T>(string jsonString, JsonOption jsonParams = null) => Json.ToObject<T>(jsonString, jsonParams);

        public static void RegisterCustomType(
          Type type,
          Serialize serializer,
          Deserialize deserializer)
        {
            Reflection.Instance.RegisterCustomType(type, serializer, deserializer);
        }
    }
}

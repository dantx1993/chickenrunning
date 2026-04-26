using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using TheArchitect.Attributes;
using TheArchitect.Common.Injection;
using TheArchitect.Json;
using TheArchitect.Utils;

namespace TheArchitect.Extensions
{
    public static class TheArchitectExtensions
    {
        private static object ConvertToObject(Dictionary<string, object> dict, Type type)
        {
            object instance = Activator.CreateInstance(type);
            Type type1 = instance.GetType();
            foreach (string key in dict.Keys)
            {
                PropertyInfo property = type1.GetProperty(key, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy | BindingFlags.GetProperty);
                if (property == null)
                {
                    FieldInfo field = type1.GetField(key, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy | BindingFlags.GetField);
                    if (!(field == null))
                        field.SetValue(instance, ChangeDataType(dict[key], field.FieldType));
                }
                else
                    property.SetValue(instance, ChangeDataType(dict[key], property.PropertyType));
            }
            return instance;
        }

        public static Dictionary<string, object> ToFields(
            this object obj,
            BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy | BindingFlags.GetField)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>();
            foreach (FieldInfo field in obj.GetType().GetFields(bindingAttr))
            {
                if (!(field.Name == "BindingFlag") && CustomAttribute.GetCustomAttribute<NonSerializedAttribute>(field) == null && CustomAttribute.GetCustomAttribute<TheArchitectNonSerializedAttribute>(field) == null)
                {
                    MapToNameAttribute customAttribute = CustomAttribute.GetCustomAttribute<MapToNameAttribute>(field);
                    string key = customAttribute != null ? customAttribute.Name : field.Name;
                    try
                    {
                        fields.Add(key, field.GetValue(obj));
                    }
                    catch (Exception ex)
                    {
                        Log.Warning("[ToFields] Field '" + key + "' exception: " + ex.Message);
                    }
                }
            }
            return fields;
        }
        public static Dictionary<string, object> ToProperties(
            this object obj,
            BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy | BindingFlags.GetProperty)
        {
            Dictionary<string, object> properties = new Dictionary<string, object>();
            foreach (PropertyInfo property in obj.GetType().GetProperties(bindingAttr))
            {
                if (CustomAttribute.GetCustomAttribute<NonSerializedAttribute>(property) == null && CustomAttribute.GetCustomAttribute<TheArchitectNonSerializedAttribute>(property) == null)
                {
                    MapToNameAttribute customAttribute = CustomAttribute.GetCustomAttribute<MapToNameAttribute>(property);
                    string key = customAttribute != null ? customAttribute.Name : property.Name;
                    try
                    {
                        properties.Add(key, property.GetValue(obj, null));
                    }
                    catch (Exception ex)
                    {
                        Log.Warning("[ToProperties] Properties '" + key + "' exception: " + ex.Message);
                    }
                }
            }
            return properties;
        }
        public static Dictionary<string, object> ToFieldsExcept(
      this object obj,
      bool isKeyUnderScoreCase,
      params string[] exceptItems)
        {
            Dictionary<string, object> fieldsExcept = new Dictionary<string, object>();
            Dictionary<string, object> fields = obj.ToFields();
            foreach (string key in fields.Keys)
            {
                if (!((IEnumerable<string>)exceptItems).Contains<string>(key))
                    fieldsExcept[isKeyUnderScoreCase ? key.ToUnderscoreCase() : key] = fields[key];
            }
            return fieldsExcept;
        }

        public static Dictionary<string, object> ToPropertiesExcept(
            this object obj,
            bool isKeyUnderScoreCase,
            params string[] exceptItems)
        {
            Dictionary<string, object> propertiesExcept = new Dictionary<string, object>();
            Dictionary<string, object> properties = obj.ToProperties();
            foreach (string key in properties.Keys)
            {
                if (!exceptItems.Contains(key))
                    propertiesExcept[isKeyUnderScoreCase ? key.ToUnderscoreCase() : key] = properties[key];
            }
            return propertiesExcept;
        }

        public static List<Dictionary<string, object>> ToListPropertiesExcept<T>(
            this IList<T> list,
            bool isKeyUnderScoreCase,
            params string[] exceptItems)
        {
            return list.Select(p => p.ToPropertiesExcept(isKeyUnderScoreCase, exceptItems)).ToList();
        }

        public static List<Dictionary<string, object>> ToListFieldsExcept<T>(
            this IList<T> list,
            bool isKeyUnderScoreCase,
            params string[] exceptItems)
        {
            return list.Select(p => p.ToFieldsExcept(isKeyUnderScoreCase, exceptItems)).ToList();
        }

        public static List<Dictionary<string, object>> ToListDictionary<T>(
            this IList<T> list,
            Func<T, Dictionary<string, object>> func)
        {
            return list.Select(p => func(p)).ToList();
        }

        public static T GetModuleTA<T>(this Assembly assembly) where T : IInjection => (T)assembly.GetTypes().Where(t => t.GetInterfaces().Contains(typeof(T)) && t.GetConstructor(Type.EmptyTypes) != null).Select(t => Activator.CreateInstance(t)).FirstOrDefault();

        public static List<T> GetModulesTA<T>(this Assembly assembly) where T : IInjection => assembly.GetTypes().Where(t => t.GetInterfaces().Contains(typeof(T)) && t.GetConstructor(Type.EmptyTypes) != null).Select(t => (T)Activator.CreateInstance(t)).ToList();

        public static T FillDictionaryToData<T>(
          this T obj,
          Dictionary<string, object> dict,
          BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy | BindingFlags.GetField)
          where T : new()
        {
            foreach (FieldInfo field in obj.GetType().GetFields(bindingAttr))
            {
                if (dict.ContainsKey(field.Name))
                    field.SetValue(obj, dict[field.Name]);
            }
            foreach (PropertyInfo property in obj.GetType().GetProperties(bindingAttr))
            {
                if (dict.ContainsKey(property.Name))
                    property.SetValue(obj, dict[property.Name]);
            }
            return obj;
        }

        public static void PrintDebug(
          this object obj,
          string title = "",
          bool isPrintFields = true,
          bool isPrintPropertices = true)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            if (isPrintFields)
                dictionary.Add("Fields", obj.ToFields());
            if (isPrintPropertices)
                dictionary.Add("Property", obj.ToProperties());
            string str = JsonUtils.Serialize(isPrintFields || isPrintPropertices ? dictionary : obj);
            Log.Info(string.Format("PrintDebug - {0}{1}", string.IsNullOrEmpty(title) ? string.Empty : string.Format("[{0}] ", title), str));
        }

        public static object SerializeObject(object originObject)
        {
            object obj1;
            switch (originObject)
            {
                case IList _:
                    IList list = originObject as IList;
                    List<object> objectList = new List<object>();
                    foreach (object obj2 in (IEnumerable)list)
                    {
                        if (obj2 is AbstractData data)
                            objectList.Add(data.ToDictionary());
                        else
                            objectList.Add(obj2);
                    }
                    obj1 = objectList.ToArray();
                    break;
                case AbstractData _:
                    obj1 = ((AbstractData)originObject).ToDictionary();
                    break;
                case IDictionary _:
                    Dictionary<string, object> dictionary1 = new Dictionary<string, object>();
                    IDictionary dictionary2 = originObject as IDictionary;
                    foreach (object key in (IEnumerable)dictionary2.Keys)
                        dictionary1.Add(key.ToString(), SerializeObject(dictionary2[key]));
                    obj1 = dictionary1;
                    break;
                default:
                    obj1 = originObject;
                    break;
            }
            return obj1;
        }

        public static T ToObject<T>(this Dictionary<string, object> dict) => dict != null ? (T)ConvertToObject(dict, typeof(T)) : default;

        private static object ChangeDataType(object value, Type targetType)
        {
            object obj = value switch
            {
                Dictionary<string, object> _ => ConvertToObject(value as Dictionary<string, object>, targetType),
                List<object> _ => ConvertListToObject(value as List<object>, targetType),
                object[] _ => ConvertArrayToObject(value as object[], targetType),
                _ => !(targetType.BaseType.Name == "Enum") ? Convert.ChangeType(value, targetType) : Enum.Parse(targetType, value.ToString()),
            };
            return obj;
        }
        private static object ConvertListToObject(List<object> list, Type type)
        {
            if (type.IsGenericType)
            {
                Type targetType = type.GetGenericArguments().First();
                IList instance = (IList)Activator.CreateInstance(type);
                foreach (object obj in list)
                    instance.Add(ChangeDataType(obj, targetType));
                return instance;
            }
            if (!type.IsArray)
                return null;
            Type elementType = type.GetElementType();
            Array instance1 = Array.CreateInstance(elementType, list.Count);
            for (int index = 0; index < list.Count; ++index)
                instance1.SetValue(ChangeDataType(list[index], elementType), index);
            return instance1;
        }
        private static object ConvertArrayToObject(object[] arr, Type type)
        {
            if (type.IsGenericType)
            {
                Type targetType = type.GetGenericArguments().First();
                IList instance = (IList)Activator.CreateInstance(type);
                foreach (object obj in arr)
                    instance.Add(ChangeDataType(obj, targetType));
                return instance;
            }
            if (!type.IsArray)
                return null;
            Type elementType = type.GetElementType();
            Array instance1 = Array.CreateInstance(elementType, arr.Length);
            for (int index = 0; index < arr.Length; ++index)
                instance1.SetValue(ChangeDataType(arr[index], elementType), index);
            return instance1;
        }

        public static IEnumerable<Type> GetBaseClassesAndInterfaces(
            this Type type,
            bool includeSelf = false)
        {
            List<Type> classesAndInterfaces = new List<Type>();
            if (includeSelf)
                classesAndInterfaces.Add(type);
            if (type.BaseType == typeof(object))
                classesAndInterfaces.AddRange(type.GetInterfaces());
            else
                classesAndInterfaces.AddRange(Enumerable.Repeat(type.BaseType, 1).Concat(type.GetInterfaces()).Concat(type.BaseType.GetBaseClassesAndInterfaces()).Distinct());
            return classesAndInterfaces;
        }

        public static string JoinProperties(
            this object data,
            string separator,
            params string[] exceptItems)
        {
            return string.Join(separator, data.ToPropertiesExcept(false, exceptItems).Values);
        }

        public static T SplitToObject<T>(this string str, string split, object thisObject) where T : IDataInitialized
        {
            List<string> stringList = new List<string>();
            foreach (PropertyInfo property in ((T)Activator.CreateInstance(typeof(T))).GetType().GetProperties())
            {
                if (CustomAttribute.GetCustomAttribute<NonSerializedAttribute>(property) == null && CustomAttribute.GetCustomAttribute<TheArchitectNonSerializedAttribute>(property) == null)
                {
                    MapToNameAttribute customAttribute = CustomAttribute.GetCustomAttribute<MapToNameAttribute>(property);
                    string str1 = customAttribute != null ? customAttribute.Name : property.Name;
                    stringList.Add(str1);
                }
            }
            return str.SplitToDict(split, stringList.ToArray()).DictToObject<T>(thisObject);
        }

        public static Dictionary<string, string> SplitToDict(
          this string str,
          string split,
          params string[] titles)
        {
            string[] strArray = str.Split(split.ToArray(), StringSplitOptions.RemoveEmptyEntries);
            Dictionary<string, string> dict = new Dictionary<string, string>();
            for (int index = 0; index < titles.Length; ++index)
                dict.Add(titles[index], strArray[index]);
            return dict;
        }

        public static T DictToObject<T>(this Dictionary<string, string> dict, object thisObject) where T : IDataInitialized
        {
            T instance = (T)Activator.CreateInstance(typeof(T));
            foreach (PropertyInfo property in instance.GetType().GetProperties())
            {
                if (property.CanWrite && CustomAttribute.GetCustomAttribute<NonSerializedAttribute>(property) == null && CustomAttribute.GetCustomAttribute<TheArchitectNonSerializedAttribute>(property) == null)
                {
                    MapToNameAttribute customAttribute = CustomAttribute.GetCustomAttribute<MapToNameAttribute>(property);
                    string key = customAttribute != null ? customAttribute.Name : property.Name;
                    try
                    {
                        object obj = dict.ContainsKey(key) ? dict[key] : null;
                        if (obj != null)
                        {
                            if (property.PropertyType.IsEnum)
                            {
                                var num = obj switch
                                {
                                    sbyte _ or byte _ or short _ or ushort _ or int _ or uint _ or long _ => 1,
                                    _ => obj is ulong ? 1 : 0,
                                };
                                if (num != 0)
                                    property.SetValue(instance, Enum.ToObject(property.PropertyType, obj), null);
                                else
                                    property.SetValue(instance, Enum.Parse(property.PropertyType, obj.ToString(), true), null);
                            }
                            else if (string.IsNullOrWhiteSpace(obj.ToString()))
                                property.SetValue(instance, null, null);
                            else
                                property.SetValue(instance, Convert.ChangeType(obj, property.PropertyType), null);
                        }
                        else
                            property.SetValue(instance, null, null);
                    }
                    catch
                    {
                        throw new Exception("Can't mapping with : '" + key + "' with value: '" + dict[key] + "' to type: " + property.PropertyType.Name);
                    }
                }
            }
            instance.OnDataInitialized(thisObject);
            return instance;
        }

        public static string ToJsonTA(this object obj, JsonOption jsonOption = null) => JsonUtils.Serialize(obj, jsonOption);
        public static string ToJsonFormatTA(this object obj, JsonOption jsonOption = null) => JsonUtils.SerializeFormat(obj, jsonOption);
        public static T JsonToObjectTA<T>(this string json, JsonOption jsonOption = null) => JsonUtils.Deserialize<T>(json, jsonOption);
    }
}

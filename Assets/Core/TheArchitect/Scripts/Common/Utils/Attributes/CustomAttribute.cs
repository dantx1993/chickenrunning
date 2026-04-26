using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace TheArchitect.Attributes
{
    public static class CustomAttribute
    {
        public static List<T> GetCustomAttributes<T>(FieldInfo field) where T : Attribute
        {
            List<T> objList = new List<T>();
            T[] customAttributes = (T[])field.GetCustomAttributes(typeof(T), false);
            return customAttributes != null && (uint)customAttributes.Length > 0U ? customAttributes.ToList<T>() : objList;
        }

        public static T GetCustomAttribute<T>(FieldInfo field) where T : Attribute
        {
            T[] customAttributes = (T[])field.GetCustomAttributes(typeof(T), false);
            return customAttributes != null && (uint)customAttributes.Length > 0U ? customAttributes.FirstOrDefault<T>() : default;
        }

        public static T GetCustomAttribute<T>(PropertyInfo proper) where T : Attribute
        {
            T[] customAttributes = (T[])proper.GetCustomAttributes(typeof(T), false);
            return customAttributes != null && (uint)customAttributes.Length > 0U ? customAttributes.FirstOrDefault<T>() : default;
        }

        public static List<T> GetCustomAttributes<T>(Type type) where T : Attribute
        {
            List<T> objList = new List<T>();
            T[] customAttributes = (T[])type.GetCustomAttributes(typeof(T), false);
            return customAttributes != null && (uint)customAttributes.Length > 0U ? customAttributes.ToList<T>() : objList;
        }

        public static T GetCustomAttribute<T>(Type type) where T : Attribute
        {
            T[] customAttributes = (T[])type.GetCustomAttributes(typeof(T), false);
            return customAttributes != null && (uint)customAttributes.Length > 0U ? customAttributes.FirstOrDefault<T>() : default;
        }

        public static T GetCustomAttribute<T>(Enum e) where T : Attribute => CustomAttribute.GetCustomAttribute<T>(e.GetType().GetField(e.ToString()));
    }
}

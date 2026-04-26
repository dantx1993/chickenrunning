using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace TheArchitect.Model
{
    public static class ModelPool
    {
        private static IList<PropertyMap> GetMatchingProperties(
            Type targetType,
            Type sourceType)
        {
            PropertyInfo[] properties = sourceType.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            PropertyInfo[] targetProperties = targetType.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            return properties.SelectMany(s => targetProperties, (s, t) => new
            {
                s,
                t
            }).Where(_param1 => _param1.s.Name == _param1.t.Name && _param1.s.CanRead && _param1.t.CanWrite && _param1.s.PropertyType.IsPublic && _param1.t.PropertyType.IsPublic && _param1.s.PropertyType == _param1.t.PropertyType).Select(_param1 => new PropertyMap()
            {
                SourceProperty = _param1.s,
                TargetProperty = _param1.t
            }).ToList();
        }
        public static void CopyPropertiesFrom(
            this object target,
            object source,
            bool nullAble = true,
            Action<string> onAttributeChanged = null)
        {
            IList<PropertyMap> matchingProperties = GetMatchingProperties(target.GetType(), source.GetType());
            for (int index = 0; index < matchingProperties.Count; ++index)
            {
                PropertyMap propertyMap = matchingProperties[index];
                object obj = propertyMap.SourceProperty.GetValue(source, null);
                if (nullAble || obj != null)
                    propertyMap.TargetProperty.SetValue(target, obj, null);
                onAttributeChanged?.Invoke(propertyMap.TargetProperty.Name);
            }
        }
    }
}

using TheArchitect.Common.Injection;
using TheArchitect.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheArchitect.Unity.Injection
{
    public class UnityJsonInjection : ITheArchitectJsonInjection, IInjection
    {
        public bool TryGetPropType(Type t, out JsonInfoType dType)
        {
            dType = JsonInfoType.Unknown;
            if (t == typeof(Vector2))
                dType = JsonInfoType.Vector2;
            else if (t == typeof(Vector2Int))
                dType = JsonInfoType.Vector2Int;
            else if (t == typeof(Vector3))
                dType = JsonInfoType.Vector3;
            else if (t == typeof(Vector3Int))
                dType = JsonInfoType.Vector3Int;
            else if (t == typeof(Vector4))
                dType = JsonInfoType.Vector4;
            else if (t == typeof(Color))
                dType = JsonInfoType.Color;
            else if (t == typeof(Color32))
                dType = JsonInfoType.Color32;
            else if (t == typeof(Rect))
                dType = JsonInfoType.Rect;
            else if (t == typeof(RectInt))
                dType = JsonInfoType.RectInt;
            else if (t == typeof(Bounds))
                dType = JsonInfoType.Bounds;
            else if (t == typeof(BoundsInt))
                dType = JsonInfoType.BoundsInt;
            else if (t == typeof(Quaternion))
                dType = JsonInfoType.Quaternion;
            else if (t == typeof(Ray))
                dType = JsonInfoType.Ray;
            else if (t == typeof(Ray2D))
                dType = JsonInfoType.Ray2D;
            return dType != JsonInfoType.Unknown;
        }

        public bool TryGetValue<T>(Dictionary<string, object> nodeObject, out T value)
        {
            Type type = typeof(T);
            value = default;
            if (type == typeof(Vector2))
            {
                value = (T)(object)VectorFactory.CreateVector2(nodeObject);
                return true;
            }
            if (type == typeof(Vector2Int))
            {
                value = (T)(object)VectorFactory.CreateVector2Int(nodeObject);
                return true;
            }
            if (type == typeof(Vector3))
            {
                value = (T)(object)VectorFactory.CreateVector3(nodeObject);
                return true;
            }
            if (type == typeof(Vector3Int))
            {
                value = (T)(object)VectorFactory.CreateVector3Int(nodeObject);
                return true;
            }
            if (type == typeof(Vector4))
            {
                value = (T)(object)VectorFactory.CreateVector4(nodeObject);
                return true;
            }
            if (type == typeof(Color))
            {
                value = (T)(object)UnityClassesFactoryMain.CreateColor(nodeObject);
                return true;
            }
            if (type == typeof(Color32))
            {
                value = (T)(object)UnityClassesFactoryMain.CreateColor32(nodeObject);
                return true;
            }
            if (type == typeof(Rect))
            {
                value = (T)(object)UnityClassesFactoryMain.CreateRect(nodeObject);
                return true;
            }
            if (type == typeof(RectInt))
            {
                value = (T)(object)UnityClassesFactoryMain.CreateRectInt(nodeObject);
                return true;
            }
            if (type == typeof(Bounds))
            {
                value = (T)(object)UnityClassesFactoryMain.CreateBounds(nodeObject);
                return true;
            }
            if (type == typeof(BoundsInt))
            {
                value = (T)(object)UnityClassesFactoryMain.CreateBoundsInt(nodeObject);
                return true;
            }
            if (type == typeof(Ray))
            {
                value = (T)(object)UnityClassesFactoryMain.CreateRay(nodeObject);
                return true;
            }
            if (type == typeof(Ray2D))
            {
                value = (T)(object)UnityClassesFactoryMain.CreateRay2D(nodeObject);
                return true;
            }
            if (!(type == typeof(Quaternion)))
                return false;
            value = (T)(object)UnityClassesFactoryMain.CreateQuaternion(nodeObject);
            return true;
        }

        public object ConvertData(Dictionary<string, object> nodeObject, JsonInfoType type)
        {
            object obj = null;
            switch (type)
            {
                case JsonInfoType.Vector2:
                    obj = VectorFactory.CreateVector2(nodeObject);
                    break;
                case JsonInfoType.Vector2Int:
                    obj = VectorFactory.CreateVector2Int(nodeObject);
                    break;
                case JsonInfoType.Vector3:
                    obj = VectorFactory.CreateVector3(nodeObject);
                    break;
                case JsonInfoType.Vector3Int:
                    obj = VectorFactory.CreateVector3Int(nodeObject);
                    break;
                case JsonInfoType.Vector4:
                    obj = VectorFactory.CreateVector4(nodeObject);
                    break;
                case JsonInfoType.Color:
                    obj = UnityClassesFactoryMain.CreateColor(nodeObject);
                    break;
                case JsonInfoType.Color32:
                    obj = UnityClassesFactoryMain.CreateColor32(nodeObject);
                    break;
                case JsonInfoType.Rect:
                    obj = UnityClassesFactoryMain.CreateRect(nodeObject);
                    break;
                case JsonInfoType.RectInt:
                    obj = UnityClassesFactoryMain.CreateRectInt(nodeObject);
                    break;
                case JsonInfoType.Bounds:
                    obj = UnityClassesFactoryMain.CreateBounds(nodeObject);
                    break;
                case JsonInfoType.BoundsInt:
                    obj = UnityClassesFactoryMain.CreateBoundsInt(nodeObject);
                    break;
                case JsonInfoType.Quaternion:
                    obj = UnityClassesFactoryMain.CreateQuaternion(nodeObject);
                    break;
                case JsonInfoType.Ray:
                    obj = UnityClassesFactoryMain.CreateRay(nodeObject);
                    break;
                case JsonInfoType.Ray2D:
                    obj = UnityClassesFactoryMain.CreateRay2D(nodeObject);
                    break;
            }
            return obj;
        }
    }
}

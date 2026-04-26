using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheArchitect.Json
{
    public static class UnityClassesFactoryMain
    {
        public static Color CreateColor(Dictionary<string, object> v)
        {
            float num1 = 0.0f;
            float num2 = 0.0f;
            float num3 = 0.0f;
            float num4 = 0.0f;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object obj = keyValuePair.Value;
                string str = key;
                if (!(str == "r"))
                {
                    if (!(str == "g"))
                    {
                        if (!(str == "b"))
                        {
                            if (str == "a")
                                num4 = GetFloatFromObject(obj);
                        }
                        else
                            num3 = GetFloatFromObject(obj);
                    }
                    else
                        num2 = GetFloatFromObject(obj);
                }
                else
                    num1 = GetFloatFromObject(obj);
            }
            return new Color(num1, num2, num3, num4);
        }

        public static Color32 CreateColor32(Dictionary<string, object> v)
        {
            byte num1 = 0;
            byte num2 = 0;
            byte num3 = 0;
            byte num4 = 0;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object obj = keyValuePair.Value;
                string str = key;
                if (!(str == "r"))
                {
                    if (!(str == "g"))
                    {
                        if (!(str == "b"))
                        {
                            if (str == "a")
                                num4 = GetByteFromObject(obj);
                        }
                        else
                            num3 = GetByteFromObject(obj);
                    }
                    else
                        num2 = GetByteFromObject(obj);
                }
                else
                    num1 = GetByteFromObject(obj);
            }
            return new Color32(num1, num2, num3, num4);
        }

        public static Rect CreateRect(Dictionary<string, object> v)
        {
            float num1 = 0.0f;
            float num2 = 0.0f;
            float num3 = 0.0f;
            float num4 = 0.0f;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object obj = keyValuePair.Value;
                string str = key;
                if (!(str == "x"))
                {
                    if (!(str == "y"))
                    {
                        if (!(str == "width"))
                        {
                            if (str == "height")
                                num4 = GetFloatFromObject(obj);
                        }
                        else
                            num3 = GetFloatFromObject(obj);
                    }
                    else
                        num2 = GetFloatFromObject(obj);
                }
                else
                    num1 = GetFloatFromObject(obj);
            }
            return new Rect(num1, num2, num3, num4);
        }

        public static RectInt CreateRectInt(Dictionary<string, object> v)
        {
            int num1 = 0;
            int num2 = 0;
            int num3 = 0;
            int num4 = 0;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object obj = keyValuePair.Value;
                string str = key;
                if (!(str == "xMin"))
                {
                    if (!(str == "yMin"))
                    {
                        if (!(str == "width"))
                        {
                            if (str == "height")
                                num4 = GetIntFromObject(obj);
                        }
                        else
                            num3 = GetIntFromObject(obj);
                    }
                    else
                        num2 = GetIntFromObject(obj);
                }
                else
                    num1 = GetIntFromObject(obj);
            }
            return new RectInt(num1, num2, num3, num4);
        }

        public static Bounds CreateBounds(Dictionary<string, object> v)
        {
            Vector3 vector3_1 = Vector3.zero;
            Vector3 vector3_2 = Vector3.zero;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object v1 = keyValuePair.Value;
                string str = key;
                if (!(str == "center"))
                {
                    if (str == "size")
                        vector3_2 = VectorFactory.CreateVector3((Dictionary<string, object>)v1);
                }
                else
                    vector3_1 = VectorFactory.CreateVector3((Dictionary<string, object>)v1);
            }
            return new Bounds(vector3_1, vector3_2);
        }

        public static BoundsInt CreateBoundsInt(Dictionary<string, object> v)
        {
            Vector3Int vector3Int1 = Vector3Int.zero;
            Vector3Int vector3Int2 = Vector3Int.zero;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object v1 = keyValuePair.Value;
                string str = key;
                if (!(str == "position"))
                {
                    if (str == "size")
                        vector3Int2 = VectorFactory.CreateVector3Int((Dictionary<string, object>)v1);
                }
                else
                    vector3Int1 = VectorFactory.CreateVector3Int((Dictionary<string, object>)v1);
            }
            return new BoundsInt(vector3Int1, vector3Int2);
        }

        public static Ray CreateRay(Dictionary<string, object> v)
        {
            Vector3 vector3_1 = Vector3.zero;
            Vector3 vector3_2 = Vector3.zero;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object v1 = keyValuePair.Value;
                string str = key;
                if (!(str == "origin"))
                {
                    if (str == "direction")
                        vector3_2 = VectorFactory.CreateVector3((Dictionary<string, object>)v1);
                }
                else
                    vector3_1 = VectorFactory.CreateVector3((Dictionary<string, object>)v1);
            }
            return new Ray(vector3_1, vector3_2);
        }

        public static Ray2D CreateRay2D(Dictionary<string, object> v)
        {
            Vector2 vector2_1 = Vector2.zero;
            Vector2 vector2_2 = Vector2.zero;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object v1 = keyValuePair.Value;
                string str = key;
                if (!(str == "origin"))
                {
                    if (str == "direction")
                        vector2_2 = VectorFactory.CreateVector2((Dictionary<string, object>)v1);
                }
                else
                    vector2_1 = VectorFactory.CreateVector2((Dictionary<string, object>)v1);
            }
            return new Ray2D(vector2_1, vector2_2);
        }

        public static Quaternion CreateQuaternion(Dictionary<string, object> v)
        {
            float num1 = 0.0f;
            float num2 = 0.0f;
            float num3 = 0.0f;
            float num4 = 0.0f;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object obj = keyValuePair.Value;
                string str = key;
                if (!(str == "x"))
                {
                    if (!(str == "y"))
                    {
                        if (!(str == "z"))
                        {
                            if (str == "w")
                                num4 = GetFloatFromObject(obj);
                        }
                        else
                            num3 = GetFloatFromObject(obj);
                    }
                    else
                        num2 = GetFloatFromObject(obj);
                }
                else
                    num1 = GetFloatFromObject(obj);
            }
            return new Quaternion(num1, num2, num3, num4);
        }

        public static float GetFloatFromObject(object obj)
        {
            Type type = obj.GetType();
            if (type == typeof(long))
                return (long)obj;
            if (type == typeof(double))
                return (float)(double)obj;
            Log.Error("not supported this type: " + type?.ToString());
            return -1f;
        }

        public static int GetIntFromObject(object obj)
        {
            Type type = obj.GetType();
            if (type == typeof(long))
                return (int)(long)obj;
            Log.Error("not supported this type: " + type?.ToString());
            return -1;
        }

        public static byte GetByteFromObject(object obj)
        {
            Type type = obj.GetType();
            if (type == typeof(long))
                return (byte)(long)obj;
            Log.Error("not supported this type: " + type?.ToString());
            return 0;
        }
    }
}

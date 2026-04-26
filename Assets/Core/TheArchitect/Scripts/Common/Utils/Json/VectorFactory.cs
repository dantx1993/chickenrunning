using System.Collections.Generic;
using UnityEngine;

namespace TheArchitect.Json
{
    public class VectorFactory
    {
        public static Vector2 CreateVector2(Dictionary<string, object> v)
        {
            float num1 = 0.0f;
            float num2 = 0.0f;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object obj = keyValuePair.Value;
                string str = key;
                if (!(str == "x"))
                {
                    if (str == "y")
                        num2 = UnityClassesFactoryMain.GetFloatFromObject(obj);
                }
                else
                    num1 = UnityClassesFactoryMain.GetFloatFromObject(obj);
            }
            return new Vector2(num1, num2);
        }

        public static Vector2Int CreateVector2Int(Dictionary<string, object> v)
        {
            int num1 = 0;
            int num2 = 0;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object obj = keyValuePair.Value;
                string str = key;
                if (!(str == "x"))
                {
                    if (str == "y")
                        num2 = UnityClassesFactoryMain.GetIntFromObject(obj);
                }
                else
                    num1 = UnityClassesFactoryMain.GetIntFromObject(obj);
            }
            return new Vector2Int(num1, num2);
        }

        public static Vector3 CreateVector3(Dictionary<string, object> v)
        {
            float num1 = 0.0f;
            float num2 = 0.0f;
            float num3 = 0.0f;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object obj = keyValuePair.Value;
                string str = key;
                if (!(str == "x"))
                {
                    if (!(str == "y"))
                    {
                        if (str == "z")
                            num3 = UnityClassesFactoryMain.GetFloatFromObject(obj);
                    }
                    else
                        num2 = UnityClassesFactoryMain.GetFloatFromObject(obj);
                }
                else
                    num1 = UnityClassesFactoryMain.GetFloatFromObject(obj);
            }
            return new Vector3(num1, num2, num3);
        }

        public static Vector3Int CreateVector3Int(Dictionary<string, object> v)
        {
            int num1 = 0;
            int num2 = 0;
            int num3 = 0;
            foreach (KeyValuePair<string, object> keyValuePair in v)
            {
                string key = keyValuePair.Key;
                object obj = keyValuePair.Value;
                string str = key;
                if (!(str == "x"))
                {
                    if (!(str == "y"))
                    {
                        if (str == "z")
                            num3 = UnityClassesFactoryMain.GetIntFromObject(obj);
                    }
                    else
                        num2 = UnityClassesFactoryMain.GetIntFromObject(obj);
                }
                else
                    num1 = UnityClassesFactoryMain.GetIntFromObject(obj);
            }
            return new Vector3Int(num1, num2, num3);
        }

        public static Vector4 CreateVector4(Dictionary<string, object> v)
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
                                num4 = UnityClassesFactoryMain.GetFloatFromObject(obj);
                        }
                        else
                            num3 = UnityClassesFactoryMain.GetFloatFromObject(obj);
                    }
                    else
                        num2 = UnityClassesFactoryMain.GetFloatFromObject(obj);
                }
                else
                    num1 = UnityClassesFactoryMain.GetFloatFromObject(obj);
            }
            return new Vector4(num1, num2, num3, num4);
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace TheArchitect.Extensions
{
    
    public static class ColorExtensions
    {
        public static Color32 WithAlpha(this Color32 rgba, byte newAlpha) => new Color32(rgba.r, rgba.g, rgba.b, newAlpha);

        public static Color WithAlpha(this Color rgba, float newAlpha) => new Color(rgba.r, rgba.g, rgba.b, newAlpha);

        public static string ColorToHex(this Color color)
        {
            int num = (int)(color.r * (double)byte.MaxValue);
            string str1 = num.ToString("X2");
            num = (int)(color.g * (double)byte.MaxValue);
            string str2 = num.ToString("X2");
            num = (int)(color.b * (double)byte.MaxValue);
            string str3 = num.ToString("X2");
            return string.Format("#{0}{1}{2}", str1, str2, str3);
        }

        public static Color HexToColor(this string hex)
        {
            hex = hex.Replace("0x", "");
            hex = hex.Replace("#", "");
            if (hex.Length < 6 || hex.Length > 8)
                throw new Exception("Color not valid");
            byte maxValue = byte.MaxValue;
            byte num1 = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
            byte num2 = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
            byte num3 = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
            if (hex.Length == 8)
                maxValue = byte.Parse(hex.Substring(6, 2), NumberStyles.HexNumber);
            return new Color32(num1, num2, num3, maxValue);
        }
    }
}

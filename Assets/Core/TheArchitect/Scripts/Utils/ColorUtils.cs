using UnityEngine;

using TheArchitect.Extensions;

namespace TheArchitect.Utils
{
    public static class ColorUtils
    {
        public static string GetTextColor(Color color, string titleColor) => "<color=" + color.ColorToHex() + ">" + titleColor + "</color>";
    }
}

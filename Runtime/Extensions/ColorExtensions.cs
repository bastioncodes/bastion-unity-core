using UnityEngine;

namespace Bastion.Core.Extensions
{
    public static class ColorExtensions
    {
        /// <summary>
        /// Converts a hex string to a Unity Color.
        /// Supports: #RGB, #RRGGBB, #RRGGBBAA
        /// </summary>
        public static Color FromHex(this string hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
                return Color.white;

            hex = hex.TrimStart('#');

            if (hex.Length == 3) // RGB
            {
                hex = string.Concat(
                    hex[0], hex[0],
                    hex[1], hex[1],
                    hex[2], hex[2]
                );
            }

            if (hex.Length == 6)
                hex += "FF"; // opaque

            if (hex.Length != 8)
                return Color.white;

            byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
            byte a = byte.Parse(hex.Substring(6, 2), System.Globalization.NumberStyles.HexNumber);

            return new Color32(r, g, b, a);
        }
    }
}
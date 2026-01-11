using Bastion.Core.Extensions;

namespace Bastion.Core.Utilities
{
    public static class Color
    {
        public const string Red = "#ef4444";
        public const string Pink = "#db2777";
        public const string Violet = "#8b5cf6";
        public const string Amber = "#f59e0b";
        public const string Yellow = "#facc15";
        public const string Orange = "#f97316";
        public const string Blue = "#0ea5e9";
        public const string Sky = "#7dd3fc";
        public const string Green = "#22c55e";
        public const string Teal = "#14b8a6";
        public const string Lime = "#84cc16";
        public const string DarkGray = "#84858c";
        public const string LightGray = "#a6a6a6";
    }
    
    public static class UnityColor
    {
        public static UnityEngine.Color Red       => Color.Red.FromHex();
        public static UnityEngine.Color Pink      => Color.Pink.FromHex();
        public static UnityEngine.Color Violet    => Color.Violet.FromHex();
        public static UnityEngine.Color Amber     => Color.Amber.FromHex();
        public static UnityEngine.Color Yellow    => Color.Yellow.FromHex();
        public static UnityEngine.Color Orange    => Color.Orange.FromHex();
        public static UnityEngine.Color Blue      => Color.Blue.FromHex();
        public static UnityEngine.Color Sky       => Color.Sky.FromHex();
        public static UnityEngine.Color Green     => Color.Green.FromHex();
        public static UnityEngine.Color Teal      => Color.Teal.FromHex();
        public static UnityEngine.Color Lime      => Color.Lime.FromHex();
        public static UnityEngine.Color DarkGray  => Color.DarkGray.FromHex();
        public static UnityEngine.Color LightGray => Color.LightGray.FromHex();
    }
}
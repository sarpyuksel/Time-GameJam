using UnityEngine;

namespace Jam.Editor.Office3D
{
    /// <summary>ART_DIRECTION.md §2 ana paleti. Ofis materyal tonları yalnız buradan gelir.</summary>
    internal static class OfficePalette
    {
        public static readonly Color NightNavy = Hex(0x0E1420);
        public static readonly Color SteelGray = Hex(0x2A3644);
        public static readonly Color FluorescentBlue = Hex(0x6F8DA3);
        public static readonly Color PaleFluorescent = Hex(0xC9D7DE);
        public static readonly Color DarkWarmWood = Hex(0x3B2519);
        public static readonly Color Amber = Hex(0xF0A04B);
        public static readonly Color SunsetOrange = Hex(0xE2683C);
        public static readonly Color WarmCream = Hex(0xFFE6B8);

        public static Color Hex(int rgb) =>
            new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);

        public static Color Hdr(Color color, float intensity) =>
            new Color(color.r * intensity, color.g * intensity, color.b * intensity, 1f);
    }
}

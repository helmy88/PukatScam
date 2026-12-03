using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>Placeholder colour tokens. Change colours here, not in individual components.</summary>
    public static class Palette
    {
        public static readonly Color Sea = Hex(0x2E7D74);
        public static readonly Color SeaDark = Hex(0x1F5A53);
        public static readonly Color Sand = Hex(0xF3E6CC);
        public static readonly Color Red = Hex(0xE0644A);
        public static readonly Color Brown = Hex(0x7A5233);
        public static readonly Color Paper = Hex(0xFBF5EA);

        /// <summary>Main text on paper and sand.</summary>
        public static readonly Color Ink = Hex(0x3B2A1E);
        /// <summary>Secondary text on paper and sand.</summary>
        public static readonly Color InkSoft = Hex(0x7A6656);
        public static readonly Color Shadow = new Color(0f, 0f, 0f, 0.25f);
        public static readonly Color Dim = new Color(0.08f, 0.16f, 0.15f, 0.75f);

        public static Color Hex(int rgb) =>
            new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);

        public static Color WithAlpha(this Color c, float a) => new Color(c.r, c.g, c.b, a);
    }
}

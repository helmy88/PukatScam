using UnityEngine;

namespace PukatScam.Views
{
    /// <summary>
    /// Colour tokens from the Figma design ("Pukat Scam — Mobile"). Change colours here, not in individual components.
    /// </summary>
    public static class Palette
    {
        // Scene
        /// <summary>Sky and sand background behind everything.</summary>
        public static readonly Color Sky = Hex(0xF3E6CF);
        public static readonly Color Sea = Hex(0x2E7D78);
        /// <summary>The lighter strip where the sea meets the sky.</summary>
        public static readonly Color Horizon = Hex(0x4D958D);
        /// <summary>Mod Kanta background.</summary>
        public static readonly Color SeaDeep = Hex(0x1F5552);

        // Paper and ink
        public static readonly Color Paper = Hex(0xFBF5EA);
        /// <summary>Tan card fill: tide track, tip boxes, avatar.</summary>
        public static readonly Color Tan = Hex(0xEAD3AE);
        /// <summary>Main text.</summary>
        public static readonly Color Ink = Hex(0x2B2420);
        /// <summary>Secondary text (ink at 65%).</summary>
        public static readonly Color InkSoft = Ink.WithAlpha(0.65f);

        // Accents
        public static readonly Color Coral = Hex(0xE2674A);
        public static readonly Color Wood = Hex(0x8B5E3C);
        public static readonly Color WoodDark = Hex(0x5E3D26);
        /// <summary>Masking tape: #E3B04B at 75%.</summary>
        public static readonly Color Tape = Hex(0xE3B04B).WithAlpha(0.75f);

        // Effects
        /// <summary>Hard offset shadow under cards and buttons (no blur in the design).</summary>
        public static readonly Color Shadow = Hex(0x2B241F).WithAlpha(0.22f);
        /// <summary>Sign button border: dark wood at 45%.</summary>
        public static readonly Color SignBorder = WoodDark.WithAlpha(0.45f);
        /// <summary>Overlay that dims the scene behind Jeda and Taklimat.</summary>
        public static readonly Color Dim = Hex(0x1F5552).WithAlpha(0.72f);

        // Older names, kept so existing code reads naturally.
        public static Color Red => Coral;
        public static Color Brown => Wood;
        public static Color Sand => Sky;
        public static Color SeaDark => SeaDeep;

        public static Color Hex(int rgb) =>
            new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);

        public static Color WithAlpha(this Color c, float a) => new Color(c.r, c.g, c.b, a);
    }
}

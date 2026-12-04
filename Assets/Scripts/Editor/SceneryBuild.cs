using System.Collections.Generic;
using PukatScam.Views;
using TMPro;
using UnityEngine;
using static PukatScam.EditorTools.UiBuild;

namespace PukatScam.EditorTools
{
    /// <summary>
    /// The kampung jetty scenery and the paper message note, as drawn in the Figma frames.
    /// All numbers are Figma points (390 × 844 frame, origin top-left).
    /// </summary>
    public static class SceneryBuild
    {
        public enum RodPose { Splash, Jeti, Catch }

        /// <summary>Where things sit in one frame. Waves follow the horizon.</summary>
        public struct Layout
        {
            public float Horizon;          // top of the light horizon strip
            public Vector3 Sun;            // x, y, size
            public Vector2 Cloud, CloudSmall;
            public float KampungY;
            public float JettyY;
            public Vector2 PakMat;
            public RodPose Rod;
            public Vector2? Bobber;
        }

        public static readonly Layout Splash = new Layout
        {
            Horizon = 470, Sun = new Vector3(140, 415, 110), Cloud = new Vector2(30, 170), CloudSmall = new Vector2(262, 260),
            KampungY = 388, JettyY = 640, PakMat = new Vector2(206, 604), Rod = RodPose.Splash, Bobber = new Vector2(322, 540)
        };

        public static readonly Layout Jeti = new Layout
        {
            Horizon = 300, Sun = new Vector3(262, 258, 84), Cloud = new Vector2(30, 70), CloudSmall = new Vector2(262, 120),
            KampungY = 218, JettyY = 380, PakMat = new Vector2(150, 350), Rod = RodPose.Jeti, Bobber = new Vector2(284, 324)
        };

        public static readonly Layout Catch = new Layout
        {
            Horizon = 250, Sun = new Vector3(40, 210, 80), Cloud = new Vector2(30, 70), CloudSmall = new Vector2(262, 120),
            KampungY = 168, JettyY = 700, PakMat = new Vector2(206, 662), Rod = RodPose.Catch, Bobber = null
        };

        // Waves in the Splash frame (horizon 470); other frames shift them with the horizon.
        internal static readonly Vector2[] Waves =
        {
            new(136, 508), new(224, 515), new(49, 553), new(283, 554), new(78, 584), new(257, 588), new(122, 620), new(196, 622),
            new(81, 664), new(300, 661), new(6, 695), new(320, 695), new(96, 744), new(305, 743), new(101, 774), new(305, 781),
            new(71, 818), new(221, 815), new(57, 853), new(252, 848), new(108, 897), new(298, 886)
        };

        // Rod and line sprites are trimmed to their strokes: their bounds in the frame.
        internal static readonly Dictionary<RodPose, (Rect rod, Rect line)> RodBounds = new()
        {
            [RodPose.Splash] = (new Rect(249.5f, 469.5f, 87f, 185f), new Rect(333f, 471f, 10f, 82f)),
            [RodPose.Jeti] = (new Rect(193.5f, 259.5f, 105f, 141f), new Rect(295f, 261f, 10f, 76f)),
            [RodPose.Catch] = (new Rect(249.5f, 137.5f, 125f, 575f), new Rect(194f, 138f, 179f, 43f)),
        };

        /// <summary>Sky texture, sun, clouds, kampung, sea, waves, jetty and Pak Mat with his rod and line.</summary>
        public static RectTransform Build(RectTransform stage, Layout l, bool withJetty = true, bool animateWaves = false)
        {
            var root = Node("Scenery", stage);
            Stretch(root);

            // Sky down to the horizon (and above the frame, for tall screens), with the paper texture on top.
            Box(root, "Sky", Palette.Sky, 0, 0, -300, FrameW, l.Horizon + 300);
            Pic(root, "Texture", Art("Scene/PaperTexture"), 0, 0, FrameW, FrameH);
            Pic(root, "Sun", Art("Scene/Sun"), l.Sun.x, l.Sun.y, l.Sun.z, l.Sun.z);
            Pic(root, "Cloud", Art("Scene/Cloud"), l.Cloud.x, l.Cloud.y, 110, 53);
            Pic(root, "CloudSmall", Art("Scene/CloudSmall"), l.CloudSmall.x, l.CloudSmall.y, 76, 36);
            Pic(root, "Kampung", Art("Scene/Kampung"), -40, l.KampungY, 430, 83);

            Box(root, "Horizon", Palette.Horizon, 0, 0, l.Horizon, FrameW, 16);
            // The sea runs past the bottom of the frame so taller screens show sea, not sky.
            Box(root, "Sea", Palette.Sea, 0, 0, l.Horizon + 16, FrameW, FrameH - l.Horizon - 16 + 300);

            var wave = Art("Scene/Wave");
            float shift = l.Horizon - Splash.Horizon;
            int n = 0;
            foreach (var w in Waves)
            {
                float y = w.y + shift;
                if (y > FrameH - 12) continue;
                var w1 = Pic(root, $"Wave{++n}", wave, w.x, y, 40, 12);
                // Each wave drifts on its own phase so the sea shimmers rather than moving as one sheet.
                if (animateWaves) w1.gameObject.AddComponent<Bob>().Configure(new Vector2(5 * K, 1.5f * K), 0f, 3.2f + (n % 3) * 0.5f, (n * 0.37f) % 1f);
            }

            if (withJetty)
            {
                Pic(root, "Jetty", Art("Scene/Jetty"), 0, l.JettyY, FrameW, 224);
                Pic(root, "PakMat", Art("Scene/PakMat"), l.PakMat.x, l.PakMat.y, 64, 96);
                var (rod, line) = RodBounds[l.Rod];
                Pic(root, "Rod", Art($"Scene/Rod_{l.Rod}"), rod.x, rod.y, rod.width, rod.height);
                Pic(root, "Line", Art($"Scene/Line_{l.Rod}"), line.x, line.y, line.width, line.height);
                if (l.Bobber.HasValue)
                {
                    var bobber = Pic(root, "Bobber", Art("Scene/Bobber"), l.Bobber.Value.x, l.Bobber.Value.y, 40, 32, 0.01f);
                    bobber.gameObject.AddComponent<Bob>().Configure(new Vector2(0, 2.5f * K), 6f, 2.2f, 0f);
                }
            }
            return root;
        }

        /// <summary>Plain sky with the paper texture (screens without the sea).</summary>
        public static void SkyOnly(RectTransform stage)
        {
            var root = Node("Scenery", stage);
            Stretch(root);
            Pic(root, "Texture", Art("Scene/PaperTexture"), 0, 0, FrameW, FrameH);
        }

        // ---------- Message note ----------

        public struct Note
        {
            public RectTransform Root;
            public UnityEngine.UI.Image ChannelIcon;
            public TextMeshProUGUI Sender, Time, Body, Link;
            public NoteLayout Layout;
        }

        public const float NotePadTop = 22f, NotePadSide = 18f, NotePadBottom = 18f;
        public const float NoteBodyTop = 62.5f;

        /// <summary>
        /// A taped paper note (330 pt wide in the design): channel icon, sender, time, dashed divider, body in
        /// Courier Prime and the link underlined in sea green. It grows downwards from (x, y); with
        /// <paramref name="maxHeight"/> &gt; 0 it gets a <see cref="NoteLayout"/> that fits it to the message.
        /// </summary>
        public static Note BuildNote(RectTransform parent, string name, float x, float y, float w, float h, float rotationCw,
            float maxHeight, bool tape = true, bool hookHole = true)
        {
            var note = Node(name, parent);
            Place(note, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0.5f, 1),
                new Vector2((x + w * 0.5f) * K, -y * K), new Vector2(w * K, h * K));
            note.localRotation = Quaternion.Euler(0, 0, -rotationCw);
            var face = AddCardFace(note, Palette.Paper, 4, 5, 7, 0.22f);
            face.raycastTarget = true; // something to grab when swiping

            float inner = w - 2 * NotePadSide;
            var n = new Note { Root = note };
            n.ChannelIcon = Pic(note, "ChannelIcon", Art("Icons/IconPhone"), NotePadSide, NotePadTop, 18, 18);
            n.ChannelIcon.preserveAspect = true;
            // Text boxes are taller than the line so TMP never truncates the line away; they stay centred on the icon.
            n.Sender = T(note, "Sender", "", BodyFont, 15, Palette.Ink, TextAlignmentOptions.MidlineLeft, NotePadSide + 26, NotePadTop - 6, inner - 26 - 74, 30);
            n.Sender.overflowMode = TextOverflowModes.Truncate;
            n.Sender.textWrappingMode = TextWrappingModes.NoWrap;
            n.Time = T(note, "Time", "", BodyFont, 14, Palette.Ink.WithAlpha(0.55f), TextAlignmentOptions.MidlineRight, w - NotePadSide - 70, NotePadTop - 6, 70, 30);
            n.Time.textWrappingMode = TextWrappingModes.NoWrap;
            Pic(note, "Divider", Art("UI/DashedDivider"), NotePadSide, 51, inner, 1.5f);

            n.Body = T(note, "Body", "", MonoFont, 15, Palette.Ink, TextAlignmentOptions.TopLeft, NotePadSide, NoteBodyTop, inner, h - NoteBodyTop - NotePadBottom);
            n.Body.lineSpacing = 30f; // ~1.45 line height, as in the design
            AutoSize(n.Body, 11, 15);
            n.Link = T(note, "Link", "", MonoBoldFont, 14, Palette.Sea, TextAlignmentOptions.TopLeft, NotePadSide, h - 60, inner, 40);
            n.Link.fontStyle = FontStyles.Underline;
            n.Link.overflowMode = TextOverflowModes.Overflow;

            if (tape) Pic(note, "Tape", Art("UI/Tape"), -23.6f, -12.5f, 78, 24, -32f);
            if (hookHole) Pic(note, "HookHole", Art("UI/HookHole"), w * 0.5f - 5, 7, 10, 10);

            if (maxHeight > 0f)
            {
                n.Layout = note.gameObject.AddComponent<NoteLayout>();
                Set(n.Layout, "note", note);
                Set(n.Layout, "bodyText", n.Body);
                Set(n.Layout, "linkText", n.Link);
                SetFloat(n.Layout, "bodyTop", NoteBodyTop * K);
                SetFloat(n.Layout, "linkGap", 10 * K);
                SetFloat(n.Layout, "bottomPadding", NotePadBottom * K);
                SetFloat(n.Layout, "maxHeight", maxHeight * K);
            }
            return n;
        }

        /// <summary>Fills a note with sample text (onboarding illustrations).</summary>
        public static void FillNote(Note n, Sprite icon, string sender, string time, string body, string link)
        {
            n.ChannelIcon.sprite = icon;
            n.Sender.text = sender;
            n.Time.text = time;
            n.Body.text = body;
            n.Link.text = link ?? "";
            n.Link.gameObject.SetActive(!string.IsNullOrEmpty(link));
        }

        public static void WireNoteIcons(Object view)
        {
            Set(view, "smsIcon", Art("Icons/IconPhone"));
            Set(view, "whatsAppIcon", Art("Icons/IconChat"));
            Set(view, "emailIcon", Art("Icons/IconMail"));
        }
    }
}

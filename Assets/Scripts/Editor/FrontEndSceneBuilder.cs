using PukatScam.Data;
using PukatScam.Gameplay;
using PukatScam.Views;
using TMPro;
using UnityEditor;
using UnityEngine;
using static PukatScam.EditorTools.UiBuild;

namespace PukatScam.EditorTools
{
    /// <summary>
    /// Generates the front-end scenes from the Figma frames:
    /// Splash.unity ("01 · Splash" and the two onboarding cards) and Jeti.unity ("05 · Jeti Utama", Pilih Hari,
    /// Taklimat Hari, Dah Terkena Scam?). Running a build again rebuilds that scene from scratch.
    /// Numbers are Figma points (390 × 844 frame); see <see cref="UiBuild"/>.
    /// </summary>
    public static class FrontEndSceneBuilder
    {
        // ======================= Menu items =======================

        [MenuItem("Pukat Scam/Build All Scenes", priority = 0)]
        public static void BuildAll()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Pukat Scam: exit Play mode before building scenes.");
                return;
            }
            BuildSplash();
            BuildJeti();
            CatchSceneBuilder.Build();
            // Leave the first scene of the game open.
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene($"{ScenesFolder}/{SceneNames.Splash}.unity");
        }

        [MenuItem("Pukat Scam/Build Splash Scene")]
        public static void BuildSplash()
        {
            if (!BeginScene(SceneNames.Splash, out var scene)) return;
            CreateCamera();
            CreateEventSystem();
            var canvas = CreateCanvas(Palette.Sea);
            SkyTop(canvas.transform);

            var controller = new GameObject("Splash").AddComponent<SplashController>();
            var (splash, tap, hint) = BuildSplashScreen(canvas.transform);
            var card1 = BuildOnboardingCard(canvas.transform, 1,
                "Setiap hari, mesej\ndatang macam ikan.",
                "SMS, WhatsApp, e-mel — ada yang betul, ada yang nak tipu kau. Tugas kau: kenal yang mana satu.",
                "SETERUSNYA", BuildCatchIllustration);
            var card2 = BuildOnboardingCard(canvas.transform, 2,
                "Leret kiri, leret kanan.",
                "Leret ke kiri untuk lepaskan scam. Leret ke kanan untuk simpan mesej yang betul. Ragu-ragu? Tekan kanta dan periksa dulu.",
                "MULA", BuildSwipeIllustration);

            Set(controller, "splashScreen", splash);
            Set(controller, "tapToStartButton", tap);
            Set(controller, "tapHint", hint);
            SetArray(controller, "onboardingCards", new Object[] { card1.root, card2.root });
            SetArray(controller, "onboardingNextButtons", new Object[] { card1.next, card2.next });
            SetArray(controller, "onboardingSkipButtons", new Object[] { card1.skip, card2.skip });
            SaveScene(scene, SceneNames.Splash);
        }

        [MenuItem("Pukat Scam/Build Jeti Scene")]
        public static void BuildJeti()
        {
            if (!System.IO.File.Exists(SampleDayCreator.CatalogPath))
            {
                Debug.LogError($"Pukat Scam: {SampleDayCreator.CatalogPath} not found. Run Pukat Scam > Create Sample Day 1 first.");
                return;
            }
            if (!BeginScene(SceneNames.Jeti, out var scene)) return;
            var catalog = AssetDatabase.LoadAssetAtPath<DayCatalog>(SampleDayCreator.CatalogPath);

            CreateCamera();
            CreateEventSystem();
            var canvas = CreateCanvas(Palette.Paper);
            SkyTop(canvas.transform);
            // The jetty scene sits behind every screen; Taklimat dims it, the others cover it.
            SceneryBuild.Build(Stage(canvas.transform, "SceneryStage"), SceneryBuild.Jeti);

            var controller = new GameObject("Jeti").AddComponent<JetiController>();
            Set(controller, "catalog", catalog);
            BuildHome(canvas.transform, controller);
            BuildPilihHari(canvas.transform, controller, catalog.days.Count);
            BuildTaklimat(canvas.transform, controller);
            BuildHelp(canvas.transform, controller);
            SaveScene(scene, SceneNames.Jeti);
        }

        // ======================= Shared =======================

        /// <summary>Sky colour over the top half of the canvas, for screens taller than the design.</summary>
        private static void SkyTop(Transform canvas)
        {
            var sky = Node("SkyTop", canvas);
            Place(sky, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, Vector2.zero);
            Img(sky, Palette.Sky, null);
        }

        /// <summary>A full-screen screen root with an optional background, and the design stage inside it.</summary>
        private static (RectTransform root, RectTransform stage) MakeScreen(Transform canvas, string name, Color? background, bool texture)
        {
            var root = Node(name, canvas);
            Stretch(root);
            if (background.HasValue) Img(root, background.Value, null).raycastTarget = true;
            var stage = Stage(root);
            if (texture) Pic(stage, "Texture", Art("Scene/PaperTexture"), 0, 0, FrameW, FrameH);
            return (root, stage);
        }

        /// <summary>Round back button and a Caveat heading, as on Pilih Hari and Dah terkena scam?.</summary>
        private static UnityEngine.UI.Button Header(RectTransform stage, string title, string subtitle)
        {
            var back = IconButton(stage, "BackButton", Art("Icons/IconBack"), 18, 52, 44, 24);
            T(stage, "Title", title, TitleFont, 34, Palette.Ink, TextAlignmentOptions.MidlineLeft, 74, 46, 300, 42);
            if (subtitle != null)
                T(stage, "Subtitle", subtitle, BodyFont, 14, Palette.Ink.WithAlpha(0.65f), TextAlignmentOptions.TopLeft, 74, 88, 300, 20);
            return back;
        }

        // ======================= Splash =======================

        private static (GameObject, UnityEngine.UI.Button, TextMeshProUGUI) BuildSplashScreen(Transform canvas)
        {
            var (root, stage) = MakeScreen(canvas, "SplashScreen", null, false);

            // Tap anywhere: an invisible full-screen button under everything else.
            var tapRt = Node("TapToStart", root);
            Stretch(tapRt);
            tapRt.SetAsFirstSibling();
            Img(tapRt, new Color(0, 0, 0, 0), null).raycastTarget = true;
            var tap = tapRt.gameObject.AddComponent<UnityEngine.UI.Button>();
            tap.transition = UnityEngine.UI.Selectable.Transition.None;

            SceneryBuild.Build(stage, SceneryBuild.Splash);

            var title = T(stage, "Title", "Pukat Scam", TitleFont, 82, Palette.Ink, TextAlignmentOptions.Center, 0, 0, 0, 0);
            FigC(title.rectTransform, 22, 122, 346, 104, 4f);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            Pic(stage, "TitleUnderline", Art("Scene/TitleUnderline"), 58, 214, 250, 18);
            T(stage, "Tagline", "Pancing mesej. Lepaskan scam.", BodyFont, 22, Palette.Ink.WithAlpha(0.8f), TextAlignmentOptions.TopLeft, 62, 244, 300, 30);

            // "Tekan untuk mula" pill.
            var pill = Card(stage, "TapPill", Palette.Paper, 29.5f, 73, 756, 245, 59, 3, 4, 0.3f);
            Pic(pill, "HandIcon", Art("Icons/IconHand"), 22, 16.5f, 26, 26);
            var hint = T(pill, "TapHint", "Tekan untuk mula", TitleFont, 28, Palette.Ink, TextAlignmentOptions.MidlineLeft, 58, 8, 180, 42);
            hint.textWrappingMode = TextWrappingModes.NoWrap;

            T(stage, "Version", $"v{PlayerSettings.bundleVersion} · prototaip untuk kelas", BodyFont, 13, Palette.Paper.WithAlpha(0.75f),
                TextAlignmentOptions.Center, 0, 816, FrameW, 18);

            return (root.gameObject, tap, hint);
        }

        private delegate void Illustration(RectTransform stage);

        private static (GameObject root, UnityEngine.UI.Button next, UnityEngine.UI.Button skip) BuildOnboardingCard(
            Transform canvas, int step, string title, string body, string nextLabel, Illustration drawIllustration)
        {
            var (root, stage) = MakeScreen(canvas, $"Onboarding{step}", Palette.Sky, true);
            drawIllustration(stage);

            // Title from the top of the copy area; the body follows one or two title lines.
            var t = T(stage, "Title", title, TitleFont, 41, Palette.Ink, TextAlignmentOptions.TopLeft, 30, 560, 340, 100);
            t.lineSpacing = -12;
            bool twoLineTitle = title.Contains("\n");
            T(stage, "Body", body, BodyFont, 20, Palette.Ink, TextAlignmentOptions.TopLeft, 28, twoLineTitle ? 658 : 618, 334, 84);

            // Page dots: the current page is a coral dash.
            float dotX = 28;
            for (int i = 0; i < 2; i++)
            {
                bool on = i == step - 1;
                float w = on ? 26 : 8;
                Box(stage, $"Dot{i + 1}", on ? Palette.Coral : Palette.Ink.WithAlpha(0.2f), 4, dotX, 740, w, 8);
                dotX += w + 6;
            }

            var skip = TextButton(stage, "SkipButton", "Langkau", 17, Palette.Ink.WithAlpha(0.65f), TextAlignmentOptions.MidlineLeft, 30, 780, 100, 32);
            var next = SignButton(stage, "NextButton", nextLabel, Tone.Coral, 182, 770, 197);

            root.gameObject.SetActive(false);
            return (root.gameObject, next, skip);
        }

        /// <summary>Card 1: a message on a line hanging from the top, the sea underneath.</summary>
        private static void BuildCatchIllustration(RectTransform stage)
        {
            Box(stage, "Sea", Palette.Sea, 0, 0, 472, FrameW, 74);
            var wave = Art("Scene/Wave");
            Pic(stage, "Wave1", wave, 20, 492, 40, 12);
            Pic(stage, "Wave2", wave, 284, 488, 40, 12);
            Box(stage, "Line", Palette.Ink, 0, 199, 0, 1.5f, 165);

            var note = SceneryBuild.BuildNote(stage, "Note", 52, 162, 305, 172, -3f, 0f);
            SceneryBuild.FillNote(note, Art("Icons/IconPhone"), "+60 11-0000 4471", "10:42 pg",
                "POS LAJU: Bungkusan anda TERTAHAN. Bayar caj RM1.50 dalam 24 jam:", "poslaju-my.delivery-cek.com");
            note.Link.rectTransform.anchoredPosition = new Vector2(note.Link.rectTransform.anchoredPosition.x, -132 * K);
        }

        /// <summary>Card 2: LEPAS = scam to the left, SIMPAN = betul to the right, a hand in the middle.</summary>
        private static void BuildSwipeIllustration(RectTransform stage)
        {
            var lepas = T(stage, "LepasLabel", "LEPAS = scam", TitleFont, 30, Palette.Coral, TextAlignmentOptions.MidlineLeft, 0, 0, 0, 0);
            FigC(lepas.rectTransform, 14, 70, 190, 40, 5f);
            Pic(stage, "ArrowLeft", Art("Scene/ArrowLeft"), 10, 110, 120, 70);

            var note = SceneryBuild.BuildNote(stage, "Note", 68, 200, 252, 168, 2f, 0f);
            SceneryBuild.FillNote(note, Art("Icons/IconChat"), "+60 17-0000 0931", "9:15 pg",
                "Mak, ni adik. Nombor baru. Tolong bank in RM350 dulu, urgent sgt!", null);

            Pic(stage, "Hand", Art("Scene/SwipeHand"), 146, 420, 58, 58);
            Pic(stage, "ArrowRight", Art("Scene/ArrowRight"), 266, 420, 120, 70);
            var simpan = T(stage, "SimpanLabel", "SIMPAN = betul", TitleFont, 30, Palette.Wood, TextAlignmentOptions.MidlineRight, 0, 0, 0, 0);
            FigC(simpan.rectTransform, 186, 480, 196, 40, -5f);
        }

        // ======================= Jeti Utama =======================

        private static void BuildHome(Transform canvas, JetiController controller)
        {
            var (home, stage) = MakeScreen(canvas, "JetiUtama", null, false);

            // Player pill (top left) and the help pill (top right).
            var pill = Card(stage, "PlayerPill", Palette.Paper, 26, 18, 50, 168, 52, 3, 4, 0.25f);
            Box(pill, "Avatar", Palette.Tan, 20, 6, 6, 40, 40);
            Pic(pill, "Hat", Art("UI/HatAvatar"), 10, 18, 32, 17);
            T(pill, "Name", "Jeti Utama", TitleFont, 26, Palette.Ink, TextAlignmentOptions.MidlineLeft, 54, 6, 110, 40)
                .textWrappingMode = TextWrappingModes.NoWrap;

            var help = Card(stage, "HelpButton", Palette.Paper, 20, 214, 56, 158, 40, 3, 4, 0.25f);
            Pic(help, "Icon", Art("Icons/IconPhone"), 14, 11, 18, 18);
            T(help, "Label", "Dah terkena scam?", BodyFont, 16, Palette.Coral, TextAlignmentOptions.MidlineLeft, 38, 0, 116, 40)
                .textWrappingMode = TextWrappingModes.NoWrap;
            var helpButton = AsButton(help);

            // Bottom panel: what to do today, and the way in.
            var shadow = Box(stage, "PanelShadow", Palette.Shadow.WithAlpha(0.12f), 26, 0, 534, FrameW, 260);
            shadow.raycastTarget = false;
            Box(stage, "Panel", Palette.Paper, 26, 0, 538, FrameW, 260);
            T(stage, "PanelTitle", "Sedia memancing?", TitleFont, 28, Palette.Ink, TextAlignmentOptions.TopLeft, 22, 556, 346, 36);
            T(stage, "PanelBody", "Pilih hari, baca setiap mesej, dan lepaskan scam sebelum air surut.", BodyFont, 19,
                Palette.Ink.WithAlpha(0.85f), TextAlignmentOptions.TopLeft, 22, 598, 346, 52);
            var main = SignButton(stage, "MainButton", "MULA MEMANCING", Tone.Coral, 22, 670, 346);

            // Tab bar. Only Jeti works for now; the rest are "Akan datang".
            Box(stage, "TabBar", Palette.Paper, 0, 0, 756, FrameW, 88 + 300);
            Box(stage, "TabBarLine", Palette.Ink.WithAlpha(0.12f), 0, 0, 756, FrameW, 2);
            (string label, string icon)[] tabs = { ("Jeti", "IconHome"), ("Ensiklopedia", "IconBook"), ("Profil", "IconUser"), ("Tetapan", "IconGear") };
            float tabW = (FrameW - 52) / tabs.Length;
            for (int i = 0; i < tabs.Length; i++)
            {
                bool active = i == 0;
                var tab = Node($"Tab{tabs[i].label}", stage);
                Fig(tab, 26 + i * tabW, 766, tabW, 70);
                var icon = Pic(tab, "Icon", Art($"Icons/{tabs[i].icon}"), tabW / 2 - 13, 2, 26, 26);
                if (!active) icon.color = new Color(1, 1, 1, 0.55f);
                if (active)
                    T(tab, "Label", tabs[i].label, TitleFont, 20, Palette.Coral, TextAlignmentOptions.Top, 0, 30, tabW, 26);
                else
                {
                    T(tab, "Label", tabs[i].label, BodyFont, 15, Palette.Ink.WithAlpha(0.55f), TextAlignmentOptions.Top, 0, 31, tabW, 20)
                        .textWrappingMode = TextWrappingModes.NoWrap;
                    T(tab, "Soon", "Akan datang", BodyFont, 11, Palette.Ink.WithAlpha(0.45f), TextAlignmentOptions.Top, 0, 50, tabW, 16);
                }
            }

            Set(controller, "homeScreen", home.gameObject);
            Set(controller, "mainButton", main);
            Set(controller, "helpButton", helpButton);
        }

        /// <summary>Makes a card (with a Face child) clickable.</summary>
        private static UnityEngine.UI.Button AsButton(RectTransform card)
        {
            var face = card.Find("Face").GetComponent<UnityEngine.UI.Image>();
            face.raycastTarget = true;
            var button = card.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = face;
            button.colors = Tints();
            return button;
        }

        // ======================= Pilih Hari =======================

        private static void BuildPilihHari(Transform canvas, JetiController controller, int dayCount)
        {
            var (screen, stage) = MakeScreen(canvas, "PilihHari", Palette.Sky, true);
            var back = Header(stage, "Pilih Hari", "Satu hari, 10 tangkapan");

            var slots = new Object[dayCount];
            for (int i = 0; i < dayCount; i++)
            {
                var slot = Card(stage, $"Day{i + 1}", Palette.Paper, 8, 24, 130 + i * 96, 342, 80, 3, 5, 0.22f);
                var button = AsButton(slot);
                slot.gameObject.AddComponent<CanvasGroup>();

                // Numbered buoy, like the stops on the design's map.
                var ring = Box(slot, "NumberRing", Palette.Ink, 26, 14, 14, 52, 52).rectTransform;
                var face = Node("Face", ring);
                Stretch(face, 2.5f * K, 2.5f * K, 2.5f * K, 2.5f * K);
                Rounded(face, Palette.Sky, 23.5f);
                var number = Label(ring, "Number", (i + 1).ToString(), TitleFont, 28, Palette.Ink, TextAlignmentOptions.Center);
                Stretch(number.rectTransform);

                var title = T(slot, "Title", $"Hari {i + 1}", TitleFont, 28, Palette.Ink, TextAlignmentOptions.TopLeft, 80, 10, 200, 34);
                var detail = T(slot, "Detail", "Kuala Sepetang", BodyFont, 16, Palette.Ink.WithAlpha(0.65f), TextAlignmentOptions.TopLeft, 80, 46, 220, 22);
                detail.textWrappingMode = TextWrappingModes.NoWrap;
                var lockIcon = Pic(slot, "Lock", Art("Icons/IconLock"), 298, 28, 24, 24).gameObject;

                var view = slot.gameObject.AddComponent<DaySlotView>();
                Set(view, "button", button);
                Set(view, "titleText", title);
                Set(view, "detailText", detail);
                Set(view, "lockIcon", lockIcon);
                slots[i] = view;
            }

            Set(controller, "pilihHariScreen", screen.gameObject);
            SetArray(controller, "daySlots", slots);
            Set(controller, "pilihHariBackButton", back);
            screen.gameObject.SetActive(false);
        }

        // ======================= Taklimat Hari =======================

        private static void BuildTaklimat(Transform canvas, JetiController controller)
        {
            var (screen, stage) = MakeScreen(canvas, "TaklimatHari", Palette.Dim, false);

            var sheet = Card(stage, "Sheet", Palette.Paper, 8, 25, 110, 340, 520, 4, 6, 0.25f);
            Box(sheet, "Clip", Palette.WoodDark, 5, 130, -10, 80, 22);

            var location = T(sheet, "Location", "Kuala Sepetang", BodyFont, 15, Palette.Ink.WithAlpha(0.55f), TextAlignmentOptions.TopLeft, 24, 36, 292, 22);
            var title = T(sheet, "Title", "Taklimat Hari 1", TitleFont, 44, Palette.Ink, TextAlignmentOptions.TopLeft, 24, 58, 292, 54);
            title.textWrappingMode = TextWrappingModes.NoWrap;

            var tip = Box(sheet, "TipBox", Palette.Tan, 8, 24, 124, 292, 112).rectTransform;
            T(tip, "Heading", "Pak Mat kata:", TitleFont, 22, Palette.Coral, TextAlignmentOptions.TopLeft, 14, 10, 264, 28);
            T(tip, "Text", "\"Baca setiap mesej dengan teliti sebelum air surut. Salah jawab, hilang satu umpan.\"",
                BodyFont, 16, Palette.Ink, TextAlignmentOptions.TopLeft, 14, 40, 264, 64);

            T(sheet, "TodayHeading", "Hari ini", TitleFont, 26, Palette.Ink, TextAlignmentOptions.TopLeft, 24, 250, 292, 32);
            float tileW = (292 - 20) / 3f;
            var catches = StatTile(sheet, "Catches", 24, 290, tileW, "10\ntangkapan");
            var bait = StatTile(sheet, "Bait", 24 + tileW + 10, 290, tileW, "3\numpan");
            var lens = StatTile(sheet, "Lens", 24 + 2 * (tileW + 10), 290, tileW, "2\nkanta");

            var start = SignButton(sheet, "StartButton", "MULA", Tone.Coral, 24, 400, 292);
            var back = TextButton(sheet, "BackButton", "Kembali ke Pilih Hari", 16, Palette.Ink.WithAlpha(0.55f),
                TextAlignmentOptions.Center, 24, 474, 292, 30);

            Set(controller, "taklimatScreen", screen.gameObject);
            Set(controller, "briefingTitle", title);
            Set(controller, "briefingLocation", location);
            Set(controller, "briefingCatches", catches);
            Set(controller, "briefingBait", bait);
            Set(controller, "briefingLens", lens);
            Set(controller, "startDayButton", start);
            Set(controller, "taklimatBackButton", back);
            screen.gameObject.SetActive(false);
        }

        /// <summary>A tan tile with a number over its label ("10" / "tangkapan").</summary>
        private static TextMeshProUGUI StatTile(RectTransform parent, string name, float x, float y, float w, string text)
        {
            var tile = Box(parent, name, Palette.Tan, 8, x, y, w, 84).rectTransform;
            var t = Label(tile, "Text", text, TitleFont, 22, Palette.Ink, TextAlignmentOptions.Center);
            Stretch(t.rectTransform, 4 * K, 4 * K, 4 * K, 4 * K);
            t.lineSpacing = -20;
            return t;
        }

        // ======================= Dah terkena scam? =======================

        private static void BuildHelp(Transform canvas, JetiController controller)
        {
            var (screen, stage) = MakeScreen(canvas, "DahTerkenaScam", Palette.Sky, true);
            var back = Header(stage, "Dah terkena scam?", "Ini maklumat sebenar, bukan permainan");

            // NSRC first: the faster the call, the better the chance the money is stopped.
            var nsrc = Card(stage, "NsrcCard", Palette.Coral, 8, 20, 120, 350, 150, 4, 6, 0.25f);
            Pic(nsrc, "Icon", Art("Icons/IconPhone"), 20, 22, 22, 22).color = Palette.Paper;
            T(nsrc, "Heading", "NSRC 997", SignFont, 24, Palette.Paper, TextAlignmentOptions.MidlineLeft, 50, 16, 280, 34);
            T(nsrc, "Text", "Pusat Respons Scam Kebangsaan. Telefon 997 secepat mungkin — lagi cepat, lagi besar peluang duit dapat disekat.",
                BodyFont, 16, Palette.Paper, TextAlignmentOptions.TopLeft, 20, 60, 310, 80);

            var steps = Card(stage, "StepsCard", Palette.Paper, 8, 20, 296, 350, 300, 4, 6, 0.22f);
            T(steps, "Heading", "Lepas tu, buat ni:", TitleFont, 26, Palette.Ink, TextAlignmentOptions.TopLeft, 20, 18, 310, 34);
            string[] lines =
            {
                "Hubungi bank anda segera untuk sekat kad atau akaun.",
                "Semak nombor atau akaun penerima di Semak Mule PDRM.",
                "Buat laporan polis di balai berdekatan.",
                "Tukar kata laluan dan hidupkan 2FA."
            };
            for (int i = 0; i < lines.Length; i++)
            {
                float y = 66 + i * 56;
                var circle = NumberCircle(steps, $"Step{i + 1}Number", i + 1, 24, 16, Palette.Ink);
                Fig(circle, 20, y, 24, 24);
                T(steps, $"Step{i + 1}", lines[i], BodyFont, 16, Palette.Ink, TextAlignmentOptions.TopLeft, 56, y + 1, 276, 46);
            }

            T(stage, "Footer", "Jangan malu. Scammer menipu ramai orang — yang penting, bertindak cepat.", BodyFont, 14,
                Palette.Ink.WithAlpha(0.6f), TextAlignmentOptions.Top, 40, 760, 310, 44);

            Set(controller, "helpScreen", screen.gameObject);
            Set(controller, "helpBackButton", back);
            screen.gameObject.SetActive(false);
        }
    }
}

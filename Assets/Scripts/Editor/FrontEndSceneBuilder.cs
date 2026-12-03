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
    /// Generates the front-end scenes:
    /// Splash.unity (splash + 2 onboarding cards) and Jeti.unity (Jeti Utama, Pilih Hari, Taklimat Hari, Dah Terkena Scam?).
    /// Running a build again rebuilds that scene from scratch.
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
            var canvas = CreateCanvas();
            var frame = SafeFrame("SafeArea", canvas.transform);

            var controller = new GameObject("Splash").AddComponent<SplashController>();
            var (splash, tap, hint) = BuildSplashScreen(frame);
            var card1 = BuildOnboardingCard(frame, 1,
                "Tangkapan = Mesej",
                "Setiap kali Pak Mat tarik pancing, dia dapat satu mesej: SMS, WhatsApp atau e-mel.\n\nBaca setiap mesej dengan teliti sebelum air surut.",
                "SETERUSNYA", BuildCatchIllustration);
            var card2 = BuildOnboardingCard(frame, 2,
                "Leret untuk memilih",
                "Leret ke KIRI untuk LEPAS kalau mesej itu scam.\n\nLeret ke KANAN untuk SIMPAN kalau mesej itu betul.",
                "MULA", BuildSwipeIllustration);

            Set(controller, "splashScreen", splash);
            Set(controller, "tapToStartButton", tap);
            Set(controller, "tapHint", hint);
            SetArray(controller, "onboardingCards", new Object[] { card1.root, card2.root });
            SetArray(controller, "onboardingNextButtons", new Object[] { card1.next, card2.next });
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
            var canvas = CreateCanvas();
            var frame = SafeFrame("SafeArea", canvas.transform);
            JettyStrip(frame);

            var controller = new GameObject("Jeti").AddComponent<JetiController>();
            Set(controller, "catalog", catalog);
            BuildHome(frame, controller);
            BuildPilihHari(frame, controller, catalog.days.Count);
            BuildTaklimat(frame, controller);
            BuildHelp(frame, controller);
            SaveScene(scene, SceneNames.Jeti);
        }

        // ======================= Splash =======================

        private static (GameObject, UnityEngine.UI.Button, TextMeshProUGUI) BuildSplashScreen(RectTransform frame)
        {
            var root = Node("SplashScreen", frame);
            Stretch(root);

            // Tap anywhere: an invisible full-screen button under the decoration.
            var tapRt = Node("TapToStart", root);
            Stretch(tapRt, 0, -400, 0, -400);
            var tapImg = Img(tapRt, new Color(0, 0, 0, 0), null);
            tapImg.raycastTarget = true;
            var tap = tapRt.gameObject.AddComponent<UnityEngine.UI.Button>();
            tap.transition = UnityEngine.UI.Selectable.Transition.None;

            JettyStrip(root);

            // A fishing line with a message note on the hook.
            var line = Node("FishingLine", root);
            Place(line, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(160, 400), new Vector2(6, 1020));
            Img(line, Palette.Paper.WithAlpha(0.7f), null);
            var note = Node("Note", root);
            PlaceTop(note, 600, 260, 180);
            note.anchoredPosition = new Vector2(160, -600);
            note.localRotation = Quaternion.Euler(0, 0, -6f);
            Panel(note, Palette.Paper);
            for (int i = 0; i < 3; i++)
            {
                var bar = Node($"Line{i + 1}", note);
                Place(bar, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -40 - i * 40), new Vector2(i == 2 ? 120 : 200, 16));
                Rounded(Img(bar, Palette.Sand, RoundedSprite), 0.5f);
            }

            var title = Text(root, "Title", "Pukat Scam", 150, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Center);
            PlaceTop(title.rectTransform, 1000, 1000, 180);
            var tagline = Text(root, "Tagline", "Pancing mesej. Lepaskan scam.", 50, Palette.Sand, FontStyles.Normal, TextAlignmentOptions.Center);
            PlaceTop(tagline.rectTransform, 1190, 1000, 70);

            var hint = Text(root, "TapHint", "Tekan untuk mula", 46, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Center);
            Place(hint.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 170), new Vector2(0, 70));

            return (root.gameObject, tap, hint);
        }

        private delegate void Illustration(RectTransform area);

        private static (GameObject root, UnityEngine.UI.Button next) BuildOnboardingCard(
            RectTransform frame, int step, string title, string body, string nextLabel, Illustration drawIllustration)
        {
            var root = Node($"Onboarding{step}", frame);
            Stretch(root);

            var stepText = Text(root, "Step", $"{step} / 2", 40, Palette.Sand, FontStyles.Bold, TextAlignmentOptions.Center);
            PlaceTop(stepText.rectTransform, 90, 600, 60);

            var card = Node("Card", root);
            PlaceTop(card, 190, 940, 1300);
            Panel(card, Palette.Paper);

            var titleText = Text(card, "Title", title, 72, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Center);
            PlaceTop(titleText.rectTransform, 70, 860, 100);

            var art = Node("Illustration", card);
            PlaceTop(art, 220, 860, 560);
            drawIllustration(art);

            var bodyText = Text(card, "Body", body, 48, Palette.Ink, FontStyles.Normal, TextAlignmentOptions.Top);
            PlaceTop(bodyText.rectTransform, 840, 820, 620);
            bodyText.lineSpacing = 10;

            var next = MakeButton(root, "NextButton", nextLabel, Palette.Sand, Palette.Ink, 52);
            Place(next.transform as RectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(640, 160));

            root.gameObject.SetActive(false);
            return (root.gameObject, next);
        }

        /// <summary>Card 1: a fishing line bringing up a message card.</summary>
        private static void BuildCatchIllustration(RectTransform area)
        {
            var water = Node("Water", area);
            Stretch(water);
            Panel(water, Palette.Sea);

            var line = Node("Line", area);
            Place(line, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(6, 150));
            Img(line, Palette.Paper, null);

            var msg = Node("Message", area);
            PlaceTop(msg, 150, 560, 300);
            msg.localRotation = Quaternion.Euler(0, 0, -3f);
            Panel(msg, Palette.Paper);
            var icon = Node("Icon", msg);
            Place(icon, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, -36), new Vector2(90, 90));
            Img(icon, Palette.Brown, CircleSprite);
            var iconText = Text(icon, "Label", "SMS", 26, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(iconText.rectTransform);
            for (int i = 0; i < 3; i++)
            {
                var bar = Node($"Line{i + 1}", msg);
                Place(bar, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(150 - (i > 0 ? 114 : 0), -50 - i * 70 - (i > 0 ? 40 : 0)), new Vector2(i == 0 ? 300 : (i == 1 ? 480 : 360), 22));
                Rounded(Img(bar, Palette.Sand, RoundedSprite), 0.5f);
            }
        }

        /// <summary>Card 2: LEPAS on the left, SIMPAN on the right, a card in the middle.</summary>
        private static void BuildSwipeIllustration(RectTransform area)
        {
            var msg = Node("Message", area);
            Place(msg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(300, 400));
            Panel(msg, Palette.Sand);
            for (int i = 0; i < 4; i++)
            {
                var bar = Node($"Line{i + 1}", msg);
                Place(bar, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -60 - i * 70), new Vector2(i == 3 ? 140 : 220, 22));
                Rounded(Img(bar, Palette.Paper, RoundedSprite), 0.5f);
            }

            Chip(area, "LepasChip", "« LEPAS", Palette.Red, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, -230));
            Chip(area, "SimpanChip", "SIMPAN »", Palette.Brown, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -230));
        }

        private static void Chip(RectTransform parent, string name, string label, Color color, Vector2 anchor, Vector2 pivot, Vector2 pos)
        {
            var chip = Node(name, parent);
            Place(chip, anchor, anchor, pivot, pos, new Vector2(270, 100));
            Rounded(Img(chip, color, RoundedSprite), 0.2f);
            var t = Text(chip, "Label", label, 44, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(t.rectTransform);
        }

        // ======================= Jeti =======================

        private static void JettyStrip(RectTransform parent)
        {
            var strip = Node("Jetty", parent);
            Place(strip, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, -400), new Vector2(0, 700));
            Img(strip, Palette.Sand, null);
            for (int i = 1; i < 6; i++)
            {
                var plank = Node($"Plank{i}", strip);
                Place(plank, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0.5f, 0.5f), new Vector2(i * 180, 0), new Vector2(6, 0));
                Img(plank, Palette.Brown.WithAlpha(0.25f), null);
            }
        }

        private static RectTransform MakeScreen(RectTransform frame, string name, string title, string subtitle)
        {
            var root = Node(name, frame);
            Stretch(root);
            var t = Text(root, "Title", title, 84, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Center);
            PlaceTop(t.rectTransform, 110, 1000, 110);
            if (subtitle != null)
            {
                var s = Text(root, "Subtitle", subtitle, 42, Palette.Sand, FontStyles.Normal, TextAlignmentOptions.Center);
                PlaceTop(s.rectTransform, 230, 1000, 60);
            }
            return root;
        }

        private static UnityEngine.UI.Button BackButton(RectTransform screen, string name = "BackButton")
        {
            var back = MakeButton(screen, name, "KEMBALI", Palette.Paper, Palette.Ink, 46);
            Place(back.transform as RectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 110), new Vector2(560, 140));
            return back;
        }

        private static void BuildHome(RectTransform frame, JetiController controller)
        {
            var home = MakeScreen(frame, "JetiUtama", "Pukat Scam", "Jeti Utama");

            var main = MakeButton(home, "MainButton", "MAIN", Palette.Sand, Palette.Brown, 76);
            PlaceTop(main.transform as RectTransform, 480, 780, 200);

            string[] soon = { "Ensiklopedia", "Profil", "Tetapan" };
            for (int i = 0; i < soon.Length; i++)
            {
                var b = MakeButton(home, $"{soon[i]}Button", soon[i], Palette.Paper, Palette.Ink, 48);
                var rt = (RectTransform)b.transform;
                PlaceTop(rt, 740 + i * 190, 780, 160);
                var label = rt.Find("Label") as RectTransform;
                Stretch(label, 0, 50, 0, 0);
                var caption = Text(rt, "Caption", "Akan datang", 30, Palette.InkSoft, FontStyles.Italic, TextAlignmentOptions.Center);
                Place(caption.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 22), new Vector2(0, 44));
                b.interactable = false; // placeholder until built
                rt.gameObject.AddComponent<CanvasGroup>().alpha = 0.7f;
            }

            var help = MakeButton(home, "HelpButton", "Dah Terkena Scam?", Palette.Red, Palette.Paper, 50);
            PlaceTop(help.transform as RectTransform, 1380, 780, 150);

            Set(controller, "homeScreen", home.gameObject);
            Set(controller, "mainButton", main);
            Set(controller, "helpButton", help);
        }

        private static void BuildPilihHari(RectTransform frame, JetiController controller, int dayCount)
        {
            var screen = MakeScreen(frame, "PilihHari", "Pilih Hari", null);

            var slots = new Object[dayCount];
            for (int i = 0; i < dayCount; i++)
            {
                var slot = Node($"Day{i + 1}", screen);
                PlaceTop(slot, 340 + i * 200, 900, 170);
                var bg = Panel(slot, Palette.Paper);
                bg.raycastTarget = true;
                var button = slot.gameObject.AddComponent<UnityEngine.UI.Button>();
                button.targetGraphic = bg;
                button.colors = Tints();
                slot.gameObject.AddComponent<CanvasGroup>();

                var title = Text(slot, "Title", $"Hari {i + 1}", 54, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Left);
                Place(title.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), new Vector2(50, -24), new Vector2(-180, 66));
                var detail = Text(slot, "Detail", "Kuala Sepetang", 36, Palette.InkSoft, FontStyles.Normal, TextAlignmentOptions.Left);
                Place(detail.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 0), new Vector2(50, 22), new Vector2(-180, 52));

                var lockIcon = Padlock(slot);

                var view = slot.gameObject.AddComponent<DaySlotView>();
                Set(view, "button", button);
                Set(view, "titleText", title);
                Set(view, "detailText", detail);
                Set(view, "lockIcon", lockIcon);
                slots[i] = view;
            }

            var back = BackButton(screen);
            Set(controller, "pilihHariScreen", screen.gameObject);
            SetArray(controller, "daySlots", slots);
            Set(controller, "pilihHariBackButton", back);
            screen.gameObject.SetActive(false);
        }

        /// <summary>A simple padlock: a ring above a rounded body.</summary>
        private static GameObject Padlock(RectTransform parent)
        {
            var root = Node("Lock", parent);
            Place(root, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-60, 0), new Vector2(70, 90));
            var ring = Node("Shackle", root);
            Place(ring, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(50, 50));
            Img(ring, Palette.Brown, CircleSprite);
            var hole = Node("Hole", ring);
            Place(hole, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30, 30));
            Img(hole, Palette.Paper, CircleSprite);
            var body = Node("Body", root);
            Place(body, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(70, 58));
            Rounded(Img(body, Palette.Brown, RoundedSprite), 0.3f);
            return root.gameObject;
        }

        private static void BuildTaklimat(RectTransform frame, JetiController controller)
        {
            var screen = Node("TaklimatHari", frame);
            Stretch(screen);
            var title = Text(screen, "Title", "Taklimat Hari 1", 80, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Center);
            PlaceTop(title.rectTransform, 110, 1000, 110);

            var card = Node("Card", screen);
            PlaceTop(card, 280, 940, 820);
            Panel(card, Palette.Paper);

            var locCaption = Text(card, "LocationCaption", "Lokasi", 34, Palette.InkSoft, FontStyles.Normal, TextAlignmentOptions.Center);
            PlaceTop(locCaption.rectTransform, 60, 860, 50);
            var location = Text(card, "Location", "Kuala Sepetang", 64, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Center);
            PlaceTop(location.rectTransform, 115, 860, 90);

            var catches = StatTile(card, "Catches", 0, "10 tangkapan");
            var bait = StatTile(card, "Bait", 1, "3 umpan");
            var lens = StatTile(card, "Lens", 2, "2 kanta");

            var tip = Text(card, "Tip", "Baca setiap mesej dengan teliti sebelum air surut. Salah jawab, hilang satu umpan.",
                40, Palette.Ink, FontStyles.Normal, TextAlignmentOptions.Top);
            PlaceTop(tip.rectTransform, 600, 820, 160);

            var start = MakeButton(screen, "StartButton", "MULA", Palette.Sand, Palette.Brown, 64);
            PlaceTop(start.transform as RectTransform, 1180, 640, 170); // under the card, above the jetty
            var back = BackButton(screen);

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

        /// <summary>One of three sand tiles in a row on the briefing card; the text is "N label".</summary>
        private static TextMeshProUGUI StatTile(RectTransform card, string name, int column, string text)
        {
            var tile = Node(name, card);
            Place(tile, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2((column - 1) * 280, -260), new Vector2(250, 260));
            Panel(tile, Palette.Sand);
            var t = Text(tile, "Text", text, 44, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(t.rectTransform, 14, 14, 14, 14);
            t.enableAutoSizing = true;
            t.fontSizeMin = 30;
            t.fontSizeMax = 44;
            return t;
        }

        private static void BuildHelp(RectTransform frame, JetiController controller)
        {
            var screen = MakeScreen(frame, "DahTerkenaScam", "Dah Terkena Scam?", "Jangan panik. Buat langkah ini segera:");

            var card = Node("Card", screen);
            PlaceTop(card, 340, 940, 680);
            Panel(card, Palette.Paper);
            NumberedRow(card, "Step1", 1, "Hubungi bank anda segera untuk sekat akaun", 60, 160, 44);
            NumberedRow(card, "Step2", 2, "Hubungi NSRC di talian 997", 260, 160, 44);
            NumberedRow(card, "Step3", 3, "Buat laporan polis", 460, 160, 44);

            var back = BackButton(screen);
            Set(controller, "helpScreen", screen.gameObject);
            Set(controller, "helpBackButton", back);
            screen.gameObject.SetActive(false);
        }
    }
}

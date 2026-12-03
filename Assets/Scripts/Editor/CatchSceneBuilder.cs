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
    /// Generates Assets/Scenes/Catch.unity: the portrait core-gameplay scene with placeholder art.
    /// Running it again rebuilds the scene from scratch, so hand edits to Catch.unity are lost.
    /// </summary>
    public static class CatchSceneBuilder
    {
        [MenuItem("Pukat Scam/Build Catch Scene")]
        public static void Build()
        {
            if (!System.IO.File.Exists(SampleDayCreator.CatalogPath))
            {
                Debug.LogError($"Pukat Scam: {SampleDayCreator.CatalogPath} not found. Run Pukat Scam > Create Sample Day 1 first.");
                return;
            }
            if (!BeginScene(SceneNames.Catch, out var scene)) return;
            var catalog = AssetDatabase.LoadAssetAtPath<DayCatalog>(SampleDayCreator.CatalogPath);

            CreateCamera();
            CreateEventSystem();
            var canvas = CreateCanvas();

            var safe = SafeFrame("SafeArea", canvas.transform);

            var hud = safe.gameObject.AddComponent<CatchHud>();
            var pauseButton = BuildTopBar(safe, hud);
            BuildTideBar(safe, hud);
            var (card, cardView, feedback) = BuildCardArea(safe);
            var (lepas, periksa, simpan) = BuildButtonRow(safe);
            var lensPanel = BuildLensPanel(canvas.transform);
            var (pausePanel, resume) = BuildPausePanel(canvas.transform);
            var dayEnd = BuildDayEndPanel(canvas.transform);

            var controller = new GameObject("CatchGame").AddComponent<CatchGameController>();
            Set(controller, "catalog", catalog);
            Set(controller, "card", card);
            Set(controller, "cardView", cardView);
            Set(controller, "hud", hud);
            Set(controller, "feedback", feedback);
            Set(controller, "cardArea", card.transform.parent.GetComponent<CanvasGroup>());
            Set(controller, "lensPanel", lensPanel);
            Set(controller, "dayEndPanel", dayEnd);
            Set(controller, "lepasButton", lepas);
            Set(controller, "simpanButton", simpan);
            Set(controller, "periksaButton", periksa);
            Set(controller, "pauseButton", pauseButton);
            Set(controller, "pausePanel", pausePanel);
            Set(controller, "resumeButton", resume);

            SaveScene(scene, SceneNames.Catch);
        }

        // ---------- Top bar ----------

        private static UnityEngine.UI.Button BuildTopBar(RectTransform parent, CatchHud hud)
        {
            var bar = Node("TopBar", parent);
            Place(bar, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 190));

            // Background reaches above the safe area so the notch area is sand too.
            var bg = Node("TopBarBg", bar);
            Stretch(bg, 0, 0, 0, -400);
            Img(bg, Palette.Sand, null);

            var pause = MakeButton(bar, "PauseButton", "II", Palette.Brown, Palette.Paper, 56);
            Place(pause.transform as RectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(120, 120));

            var day = Text(bar, "DayText", "Hari 1", 56, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Left);
            Place(day.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(190, 30), new Vector2(420, 70));

            var location = Text(bar, "LocationText", "Kuala Sepetang", 34, Palette.InkSoft, FontStyles.Normal, TextAlignmentOptions.Left);
            Place(location.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(190, -34), new Vector2(480, 50));

            var counter = Text(bar, "CounterText", "J 1/10", 52, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Right);
            Place(counter.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-40, 30), new Vector2(300, 70));

            var baitLabel = Text(bar, "BaitLabel", "Umpan", 30, Palette.InkSoft, FontStyles.Normal, TextAlignmentOptions.Right);
            Place(baitLabel.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-200, -34), new Vector2(160, 44));

            var dots = new UnityEngine.UI.Image[DayState.StartingBait];
            for (int i = 0; i < dots.Length; i++)
            {
                var dot = Node($"BaitDot{i + 1}", bar);
                float x = -40 - (dots.Length - 1 - i) * 52;
                Place(dot, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(x, -34), new Vector2(38, 38));
                dots[i] = Img(dot, Palette.Brown, CircleSprite);
            }

            Set(hud, "dayText", day);
            Set(hud, "locationText", location);
            Set(hud, "counterText", counter);
            SetArray(hud, "baitDots", dots);
            return pause;
        }

        // ---------- Tide bar ----------

        private static void BuildTideBar(RectTransform parent, CatchHud hud)
        {
            var tide = Node("TideBar", parent);
            Place(tide, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -215), new Vector2(-80, 100));

            var label = Text(tide, "TideText", "Air surut dalam 0:48", 38, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Left);
            Place(label.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 52));

            var track = Node("TideTrack", tide);
            Place(track, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, 30));
            Rounded(Img(track, Palette.SeaDark, RoundedSprite), 0.3f);

            var fill = Node("TideFill", track);
            Stretch(fill);
            var fillImg = Img(fill, Palette.Sand, RoundedSprite);
            Rounded(fillImg, 0.3f);

            Set(hud, "tideText", label);
            Set(hud, "tideFill", fill);
            Set(hud, "tideFillImage", fillImg);
        }

        // ---------- Card ----------

        private static (SwipeCard, MessageCardView, FeedbackBanner) BuildCardArea(RectTransform parent)
        {
            var area = Node("CardArea", parent);
            Stretch(area, 0, 330, 0, 345);
            area.gameObject.AddComponent<CanvasGroup>();

            var cardRt = Node("Card", area);
            Place(cardRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(900, 1020));
            cardRt.gameObject.AddComponent<CanvasGroup>();

            var note = Node("Note", cardRt);
            Stretch(note);
            note.localRotation = Quaternion.Euler(0, 0, -1.5f);

            var shadow = Node("Shadow", note);
            Stretch(shadow, 14, -18, -14, 18);
            Rounded(Img(shadow, Palette.Shadow, RoundedSprite), 0.12f);

            var paper = Node("Paper", note);
            Stretch(paper);
            var paperImg = Img(paper, Palette.Paper, RoundedSprite);
            Rounded(paperImg, 0.12f);
            paperImg.raycastTarget = true; // the drag surface

            var tape = Node("Tape", note);
            Place(tape, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(240, 64));
            tape.localRotation = Quaternion.Euler(0, 0, 4f);
            Img(tape, Palette.Sand.WithAlpha(0.9f), null);

            var content = Node("Content", note);
            Stretch(content, 60, 60, 60, 70);

            // A brown ring behind every channel icon keeps light icons visible on the paper.
            var iconRing = Node("ChannelIconRing", content);
            Place(iconRing, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, new Vector2(112, 112));
            Img(iconRing, Palette.Brown, CircleSprite);
            var icon = Node("ChannelIcon", iconRing);
            Place(icon, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, 100));
            var iconImg = Img(icon, Palette.Brown, CircleSprite);
            var iconLabel = Text(icon, "Label", "SMS", 32, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(iconLabel.rectTransform);

            var sender = Text(content, "SenderText", "Pengirim", 42, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Left);
            Place(sender.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), new Vector2(140, -4), new Vector2(-140, 60));
            sender.textWrappingMode = TextWrappingModes.NoWrap;
            sender.enableAutoSizing = true;
            sender.fontSizeMin = 26;
            sender.fontSizeMax = 42;
            sender.overflowMode = TextOverflowModes.Truncate; // LiberationSans SDF has no ellipsis glyph

            var meta = Text(content, "MetaText", "SMS  ·  9:12 pg", 32, Palette.InkSoft, FontStyles.Normal, TextAlignmentOptions.Left);
            Place(meta.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), new Vector2(140, -66), new Vector2(-140, 44));

            var divider = Node("Divider", content);
            Place(divider, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(0, 4));
            Img(divider, Palette.Sand, null);

            var message = Node("Message", content);
            Stretch(message, 0, 90, 0, 190);

            // Body fills the message area above a reserved strip for the link, and auto-sizes 40-56
            // to use the space. MessageCardView places the link just under the rendered body text.
            const float linkReserve = 100f;
            var body = Text(message, "BodyText", "Isi mesej", 56, Palette.Ink, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            Stretch(body.rectTransform, 0, linkReserve, 0, 0);
            body.lineSpacing = 8;
            body.enableAutoSizing = true;
            body.fontSizeMin = 40;
            body.fontSizeMax = 56;

            var link = Text(message, "LinkText", "http://contoh.example", 42, Palette.Sea, FontStyles.Underline, TextAlignmentOptions.TopLeft);
            Place(link.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 60));
            link.textWrappingMode = TextWrappingModes.NoWrap;
            link.enableAutoSizing = true;
            link.fontSizeMin = 30;
            link.fontSizeMax = 42;

            var hint = Text(content, "SwipeHint", "« Lepas          Simpan »", 32, Palette.InkSoft, FontStyles.Normal, TextAlignmentOptions.Center);
            Place(hint.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, 50));

            var scamStamp = Stamp(note, "ScamStamp", "LEPAS", Palette.Red, new Vector2(1, 1), new Vector2(-40, -40), 10f);
            var genuineStamp = Stamp(note, "GenuineStamp", "SIMPAN", Palette.Brown, new Vector2(0, 1), new Vector2(40, -40), -10f);

            var view = cardRt.gameObject.AddComponent<MessageCardView>();
            Set(view, "channelIcon", iconImg);
            Set(view, "channelIconLabel", iconLabel);
            Set(view, "senderText", sender);
            Set(view, "metaText", meta);
            Set(view, "bodyText", body);
            Set(view, "linkText", link);

            var swipe = cardRt.gameObject.AddComponent<SwipeCard>();
            Set(swipe, "scamStamp", scamStamp);
            Set(swipe, "genuineStamp", genuineStamp);

            // Feedback sits over the card, centred.
            var fb = Node("Feedback", area);
            Place(fb, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(780, 320));
            var fbGroup = fb.gameObject.AddComponent<CanvasGroup>();
            fbGroup.alpha = 0f; // hidden until an answer is given
            fbGroup.blocksRaycasts = false;
            fbGroup.interactable = false;
            var fbBg = Img(fb, Palette.Sea, RoundedSprite);
            Rounded(fbBg, 0.12f);
            var fbTitle = Text(fb, "Title", "Tepat!", 100, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Center);
            Place(fbTitle.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(-40, 120));
            var fbDetail = Text(fb, "Detail", "+10 mata", 40, Palette.Paper, FontStyles.Normal, TextAlignmentOptions.Top);
            Place(fbDetail.rectTransform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            fbDetail.rectTransform.offsetMin = new Vector2(30, 20);
            fbDetail.rectTransform.offsetMax = new Vector2(-30, -160);
            var feedback = fb.gameObject.AddComponent<FeedbackBanner>();
            Set(feedback, "background", fbBg);
            Set(feedback, "titleText", fbTitle);
            Set(feedback, "detailText", fbDetail);

            return (swipe, view, feedback);
        }

        private static CanvasGroup Stamp(RectTransform parent, string name, string label, Color color, Vector2 corner, Vector2 pos, float tilt)
        {
            var rt = Node(name, parent);
            Place(rt, corner, corner, corner, pos, new Vector2(300, 110));
            rt.localRotation = Quaternion.Euler(0, 0, tilt);
            Rounded(Img(rt, color, RoundedSprite), 0.2f);
            var t = Text(rt, "Label", label, 60, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(t.rectTransform);
            var group = rt.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            return group;
        }

        // ---------- Buttons ----------

        private static (UnityEngine.UI.Button, UnityEngine.UI.Button, UnityEngine.UI.Button) BuildButtonRow(RectTransform parent)
        {
            var row = Node("ButtonRow", parent);
            Place(row, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(0, 230));

            // Jetty strip behind the buttons, reaching below the safe area.
            var bg = Node("JettyBg", row);
            Stretch(bg, 0, -450, 0, -40);
            Img(bg, Palette.Sand, null);

            var lepas = MakeButton(row, "LepasButton", "LEPAS", Palette.Red, Palette.Paper, 58);
            Place(lepas.transform as RectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(350, 170));

            var simpan = MakeButton(row, "SimpanButton", "SIMPAN", Palette.Brown, Palette.Paper, 58);
            Place(simpan.transform as RectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-40, 0), new Vector2(350, 170));

            var periksa = BuildPeriksaButton(row);
            return (lepas, periksa, simpan);
        }

        private static UnityEngine.UI.Button BuildPeriksaButton(RectTransform row)
        {
            var root = Node("PeriksaButton", row);
            Place(root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200, 220));

            var ring = Node("Ring", root);
            Place(ring, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(156, 156));
            var ringImg = Img(ring, Palette.Brown, CircleSprite);
            ringImg.raycastTarget = true;

            var face = Node("Face", ring);
            Place(face, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(132, 132));
            Img(face, Palette.Paper, CircleSprite);

            // Magnifier: a lens ring and a handle.
            var lens = Node("Lens", face);
            Place(lens, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-10, 10), new Vector2(62, 62));
            Img(lens, Palette.Brown, CircleSprite);
            var glass = Node("Glass", lens);
            Place(glass, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(42, 42));
            Img(glass, Palette.Paper, CircleSprite);
            var handle = Node("Handle", face);
            Place(handle, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(24, -24), new Vector2(14, 44));
            handle.localRotation = Quaternion.Euler(0, 0, 45f);
            Img(handle, Palette.Brown, null);

            var label = Text(root, "Label", "periksa", 32, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Center);
            Place(label.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, 50));

            root.gameObject.AddComponent<CanvasGroup>(); // dims the whole button while disabled
            var button = root.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = ringImg;
            button.colors = Tints();
            return button;
        }

        // ---------- Overlays ----------

        private static LensPanel BuildLensPanel(Transform canvas)
        {
            var overlay = Node("LensPanel", canvas);
            Stretch(overlay);
            Img(overlay, Palette.SeaDark, null).raycastTarget = true; // opaque: hides and blocks the game behind

            var frame = Node("Frame", overlay);
            Stretch(frame);
            frame.gameObject.AddComponent<UnityEngine.UI.SafeArea>();

            var title = Text(frame, "Title", "Mod Kanta", 76, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Center);
            Place(title.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -60), new Vector2(0, 100));
            var subtitle = Text(frame, "Subtitle", "Kanta tinggal: 1", 40, Palette.Sand, FontStyles.Normal, TextAlignmentOptions.Center);
            Place(subtitle.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -165), new Vector2(-80, 56));

            // Message card with the flags underlined.
            var card = Node("MessageCard", frame);
            Place(card, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(960, 760));
            Rounded(Img(card, Palette.Paper, RoundedSprite), 0.12f);

            var content = Node("Content", card);
            Stretch(content, 50, 50, 50, 50);

            var sender = Text(content, "SenderText", "Pengirim", 40, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Left);
            Place(sender.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), Vector2.zero, new Vector2(-70, 56));
            sender.textWrappingMode = TextWrappingModes.NoWrap;
            sender.enableAutoSizing = true;
            sender.fontSizeMin = 24;
            sender.fontSizeMax = 40;
            sender.overflowMode = TextOverflowModes.Overflow;

            var meta = Text(content, "MetaText", "SMS  ·  9:12 pg", 30, Palette.InkSoft, FontStyles.Normal, TextAlignmentOptions.Left);
            Place(meta.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), new Vector2(0, -62), new Vector2(0, 42));

            var divider = Node("Divider", content);
            Place(divider, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -124), new Vector2(0, 4));
            Img(divider, Palette.Sand, null);

            var message = Node("Message", content);
            Stretch(message, 0, 0, 0, 156);

            // Right inset leaves room for a marker at the end of a line.
            var body = Text(message, "BodyText", "Isi mesej", 48, Palette.Ink, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            Stretch(body.rectTransform, 0, 90, 50, 0);
            body.lineSpacing = 14;
            body.enableAutoSizing = true;
            body.fontSizeMin = 34;
            body.fontSizeMax = 48;

            var link = Text(message, "LinkText", "http://contoh.example", 40, Palette.Sea, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            Place(link.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), Vector2.zero, new Vector2(-50, 56));
            link.textWrappingMode = TextWrappingModes.NoWrap;
            link.enableAutoSizing = true;
            link.fontSizeMin = 26;
            link.fontSizeMax = 40;

            var markers = new RectTransform[ScamMessage.MaxRedFlags];
            for (int i = 0; i < markers.Length; i++)
            {
                markers[i] = NumberCircle(card, $"Marker{i + 1}", i + 1, 48, 30);
                markers[i].gameObject.SetActive(false);
            }

            // "Tanda bahaya" list.
            var flags = Node("FlagsCard", frame);
            Place(flags, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -1040), new Vector2(960, 640));
            Rounded(Img(flags, Palette.Sand, RoundedSprite), 0.12f);

            var flagsTitle = Text(flags, "Title", "Tanda bahaya", 46, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Left);
            Place(flagsTitle.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), new Vector2(50, -36), new Vector2(-100, 64));

            var rows = new GameObject[ScamMessage.MaxRedFlags];
            var rowTexts = new TextMeshProUGUI[ScamMessage.MaxRedFlags];
            for (int i = 0; i < rows.Length; i++)
            {
                var row = Node($"Flag{i + 1}", flags);
                Place(row, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -120 - i * 165), new Vector2(-100, 150));
                var circle = NumberCircle(row, "Number", i + 1, 64, 38);
                Place(circle, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(64, 64));
                var text = Text(row, "Text", "Penjelasan", 38, Palette.Ink, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
                Stretch(text.rectTransform, 92, 0, 0, 0);
                text.enableAutoSizing = true;
                text.fontSizeMin = 28;
                text.fontSizeMax = 38;
                rows[i] = row.gameObject;
                rowTexts[i] = text;
            }

            var none = Text(flags, "NoFlagsText", "Tiada tanda bahaya ditemui.", 42, Palette.Sea, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(none.rectTransform, 50, 50, 50, 110);

            var close = MakeButton(frame, "CloseButton", "FAHAM, TUTUP", Palette.Sand, Palette.Ink, 50);
            Place(close.transform as RectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(640, 150));

            var view = overlay.gameObject.AddComponent<LensPanel>();
            Set(view, "subtitleText", subtitle);
            Set(view, "senderText", sender);
            Set(view, "metaText", meta);
            Set(view, "bodyText", body);
            Set(view, "linkText", link);
            SetArray(view, "markers", markers);
            SetArray(view, "flagRows", rows);
            SetArray(view, "flagRowTexts", rowTexts);
            Set(view, "noFlagsText", none);
            Set(view, "closeButton", close);
            Set(view, "closeButtonLabel", close.GetComponentInChildren<TextMeshProUGUI>());
            overlay.gameObject.SetActive(false);
            return view;
        }

        private static (GameObject, UnityEngine.UI.Button) BuildPausePanel(Transform canvas)
        {
            var overlay = Node("PausePanel", canvas);
            Stretch(overlay);
            Img(overlay, Palette.Dim, null).raycastTarget = true; // blocks swipes while paused

            var panel = Node("Panel", overlay);
            Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760, 560));
            Rounded(Img(panel, Palette.Paper, RoundedSprite), 0.12f);

            var title = Text(panel, "Title", "Jeda", 80, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Center);
            Place(title.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -60), new Vector2(0, 100));
            var sub = Text(panel, "Subtitle", "Air surut berhenti sekejap.", 38, Palette.InkSoft, FontStyles.Normal, TextAlignmentOptions.Center);
            Place(sub.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -170), new Vector2(-60, 60));

            var resume = MakeButton(panel, "ResumeButton", "SAMBUNG", Palette.Sea, Palette.Paper, 50);
            Place(resume.transform as RectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(460, 150));

            overlay.gameObject.SetActive(false);
            return (overlay.gameObject, resume);
        }

        private static DayEndPanel BuildDayEndPanel(Transform canvas)
        {
            var overlay = Node("DayEndPanel", canvas);
            Stretch(overlay);
            Img(overlay, Palette.Dim, null).raycastTarget = true;

            var panel = Node("Panel", overlay);
            Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(880, 1060));
            Panel(panel, Palette.Paper);

            var title = Text(panel, "Title", "Hari Selesai", 84, Palette.Ink, FontStyles.Bold, TextAlignmentOptions.Center);
            PlaceTop(title.rectTransform, 80, 820, 110);
            var subtitle = Text(panel, "Subtitle", "Semua 10 tangkapan selesai.", 40, Palette.InkSoft, FontStyles.Normal, TextAlignmentOptions.Center);
            PlaceTop(subtitle.rectTransform, 200, 820, 60);

            var score = Text(panel, "ScoreText", "Mata: 0", 76, Palette.Brown, FontStyles.Bold, TextAlignmentOptions.Center);
            PlaceTop(score.rectTransform, 330, 820, 100);
            var accuracy = Text(panel, "AccuracyText", "Ketepatan: 0%  (0/0)", 46, Palette.Ink, FontStyles.Normal, TextAlignmentOptions.Center);
            PlaceTop(accuracy.rectTransform, 440, 820, 70);
            var best = Text(panel, "BestText", "Terbaik: 0", 42, Palette.Sea, FontStyles.Bold, TextAlignmentOptions.Center);
            PlaceTop(best.rectTransform, 530, 820, 64);

            var replay = MakeButton(panel, "ReplayButton", "MAIN SEMULA", Palette.Sea, Palette.Paper, 50);
            Place(replay.transform as RectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 250), new Vector2(640, 140));
            var jeti = MakeButton(panel, "JetiButton", "KEMBALI KE JETI", Palette.Sand, Palette.Ink, 46);
            Place(jeti.transform as RectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(640, 140));

            var view = overlay.gameObject.AddComponent<DayEndPanel>();
            Set(view, "subtitleText", subtitle);
            Set(view, "scoreText", score);
            Set(view, "accuracyText", accuracy);
            Set(view, "bestText", best);
            Set(view, "replayButton", replay);
            Set(view, "jetiButton", jeti);
            overlay.gameObject.SetActive(false);
            return view;
        }
    }
}

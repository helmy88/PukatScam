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
    /// Generates Assets/Scenes/Catch.unity from the Figma frames "11 · Tangkapan — SMS", "15 · Mod Kanta",
    /// "18 · Jeda" and "19 · Hari Selesai". Running it again rebuilds the scene from scratch, so hand edits are lost.
    /// Numbers are Figma points (390 × 844 frame); see <see cref="UiBuild"/>.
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
            CreateSoundFx();
            var canvas = CreateCanvas(Palette.Sea);
            // Sky above the stage on tall screens; the sea fills below.
            var sky = Node("SkyTop", canvas.transform);
            Place(sky, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, Vector2.zero);
            Img(sky, Palette.Sky, null);

            var stage = Stage(canvas.transform);
            SceneryBuild.Build(stage, SceneryBuild.Catch);

            var playUi = Node("PlayUi", stage);
            Stretch(playUi);
            var playGroup = playUi.gameObject.AddComponent<CanvasGroup>();
            var hud = playUi.gameObject.AddComponent<CatchHud>();
            var pauseButton = BuildTopBar(playUi, hud);
            BuildTideBar(playUi, hud);
            var (lepas, periksa, simpan) = BuildButtonRow(playUi);

            var (cardArea, card, cardView, feedback) = BuildCardArea(stage);
            var lensPanel = BuildLensPanel(canvas.transform);
            var (pausePanel, resume) = BuildPausePanel(canvas.transform);
            var dayEnd = BuildDayEndPanel(canvas.transform);

            var controller = new GameObject("CatchGame").AddComponent<CatchGameController>();
            Set(controller, "catalog", catalog);
            Set(controller, "card", card);
            Set(controller, "cardView", cardView);
            Set(controller, "hud", hud);
            Set(controller, "feedback", feedback);
            Set(controller, "cardArea", cardArea);
            Set(controller, "playUi", playGroup);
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
            var pause = IconButton(parent, "PauseButton", Art("Icons/IconPause"), 18, 52, 44, 24);

            var location = T(parent, "LocationText", "Kuala Sepetang", BodyFont, 14, Palette.Ink.WithAlpha(0.65f), TextAlignmentOptions.TopLeft, 74, 48, 200, 20);
            var day = T(parent, "DayText", "Hari 1", TitleFont, 28, Palette.Ink, TextAlignmentOptions.TopLeft, 74, 64, 200, 36);

            // Score card: hook + "4/10", Umpan dots underneath. Slightly tilted, like a note pinned up.
            var score = Node("ScoreCard", parent);
            FigC(score, 288, 45, 88, 62, -2f);
            AddCardFace(score, Palette.Paper, 6, 2, 3, 0.2f);
            var hook = Pic(score, "HookIcon", Art("Icons/IconHook"), 12, 12, 18, 18);
            hook.preserveAspect = true;
            var counter = T(score, "CounterText", "1/10", TitleFont, 24, Palette.Ink, TextAlignmentOptions.MidlineLeft, 34, 6, 50, 30);
            counter.textWrappingMode = TextWrappingModes.NoWrap;

            var dots = new UnityEngine.UI.Image[DayState.StartingBait];
            for (int i = 0; i < dots.Length; i++)
                dots[i] = Box(score, $"BaitDot{i + 1}", Palette.Coral, 5.5f, 34 + i * 15, 40, 11, 11);

            Set(hud, "dayText", day);
            Set(hud, "locationText", location);
            Set(hud, "counterText", counter);
            SetArray(hud, "baitDots", dots);
            return pause;
        }

        // ---------- Air surut ----------

        private static void BuildTideBar(RectTransform parent, CatchHud hud)
        {
            var label = T(parent, "TideText", "Air surut dalam 0:48", TitleFont, 22, Palette.Paper, TextAlignmentOptions.BottomLeft, 70, 496, 250, 30);

            // A rope in a wooden track: dark border, tan groove, striped rope that shortens as the tide goes out.
            var track = Box(parent, "TideTrack", Palette.WoodDark, 7, 70, 530, 250, 14).rectTransform;
            var groove = Node("Groove", track);
            Stretch(groove, 2 * K, 2 * K, 2 * K, 2 * K);
            Rounded(groove, Palette.Tan, 5);

            var fill = Node("TideFill", groove);
            Stretch(fill);
            var fillImg = Rounded(fill, Palette.Wood, 5);
            var stripes = Node("Stripes", fill);
            Stretch(stripes);
            var stripesImg = Img(stripes, Color.white.WithAlpha(0.55f), Art("UI/RopeStripes"));
            stripesImg.type = UnityEngine.UI.Image.Type.Tiled;
            stripesImg.pixelsPerUnitMultiplier = stripesImg.sprite.rect.height / (10 * K);
            fill.gameObject.AddComponent<UnityEngine.UI.RectMask2D>(); // stripes stop where the rope ends

            Set(hud, "tideText", label);
            Set(hud, "tideFill", fill);
            Set(hud, "tideFillImage", fillImg);
        }

        // ---------- Answer buttons ----------

        private static (UnityEngine.UI.Button, UnityEngine.UI.Button, UnityEngine.UI.Button) BuildButtonRow(RectTransform parent)
        {
            var lepas = SignButton(parent, "LepasButton", "LEPAS", Tone.Coral, 16, 580, 141);
            var simpan = SignButton(parent, "SimpanButton", "SIMPAN", Tone.Wood, 233, 580, 141);

            var periksa = IconButton(parent, "PeriksaButton", Art("Icons/IconMag"), 167, 582, 56, 26, inkBorder: true, shadowDy: 4);
            periksa.gameObject.AddComponent<CanvasGroup>(); // dims the button at 0 charges

            var hintColor = Palette.Paper.WithAlpha(0.85f);
            T(parent, "LepasHint", "← leret kiri", BodyFont, 15, hintColor, TextAlignmentOptions.Center, 16, 642, 141, 22);
            T(parent, "PeriksaHint", "periksa", BodyFont, 15, hintColor, TextAlignmentOptions.Center, 145, 642, 100, 22);
            T(parent, "SimpanHint", "leret kanan →", BodyFont, 15, hintColor, TextAlignmentOptions.Center, 233, 642, 141, 22);
            return (lepas, periksa, simpan);
        }

        // ---------- Message card ----------

        private static (CanvasGroup, SwipeCard, MessageCardView, FeedbackBanner) BuildCardArea(RectTransform stage)
        {
            var area = Node("CardArea", stage);
            Stretch(area);
            var areaGroup = area.gameObject.AddComponent<CanvasGroup>();

            // The swipe moves and tilts this root; the note inside keeps its own 1.5° lean.
            var cardRt = Node("Card", area);
            Fig(cardRt, 30, 168, 330, 320);
            cardRt.gameObject.AddComponent<CanvasGroup>();
            var note = SceneryBuild.BuildNote(cardRt, "Note", 0, 0, 330, 240, 1.5f, maxHeight: 318);
            // Hangs on the line and sways gently while waiting for a verdict.
            note.Root.gameObject.AddComponent<Bob>().Configure(new Vector2(1.5f * K, 2.5f * K), 0.8f, 2.8f, 0.2f);

            var scamStamp = Stamp(note.Root, "ScamStamp", "LEPAS", Palette.Coral, 196, 70, 120, 48, 10f, 26);
            var genuineStamp = Stamp(note.Root, "GenuineStamp", "SIMPAN", Palette.Sea, 14, 70, 130, 48, -10f, 26);

            var view = cardRt.gameObject.AddComponent<MessageCardView>();
            Set(view, "channelIcon", note.ChannelIcon);
            SceneryBuild.WireNoteIcons(view);
            Set(view, "senderText", note.Sender);
            Set(view, "metaText", note.Time);
            Set(view, "bodyText", note.Body);
            Set(view, "linkText", note.Link);
            Set(view, "layout", note.Layout);

            var swipe = cardRt.gameObject.AddComponent<SwipeCard>();
            Set(swipe, "scamStamp", scamStamp);
            Set(swipe, "genuineStamp", genuineStamp);

            // TEPAT! / ALAMAK! stamp over the card.
            var fb = Node("Feedback", area);
            FigC(fb, 45, 230, 300, 150, -4f);
            var fbGroup = fb.gameObject.AddComponent<CanvasGroup>();
            fbGroup.alpha = 0f; // hidden until an answer is given
            fbGroup.blocksRaycasts = false;
            fbGroup.interactable = false;
            var fbShadow = Node("Shadow", fb);
            Stretch(fbShadow, 4 * K, -6 * K, -4 * K, 6 * K);
            Rounded(fbShadow, Palette.Shadow.WithAlpha(0.2f), 10);
            var border = Node("Border", fb);
            Stretch(border);
            var borderImg = Rounded(border, Palette.Sea, 10);
            var face = Node("Face", fb);
            Stretch(face, 4 * K, 4 * K, 4 * K, 4 * K);
            Rounded(face, Palette.Paper, 7);
            var fbTitle = T(fb, "Title", "TEPAT!", SignFont, 50, Palette.Sea, TextAlignmentOptions.Center, 10, 14, 280, 64);
            var fbDetail = T(fb, "Detail", "+10 mata", BodyFont, 18, Palette.Ink, TextAlignmentOptions.Top, 16, 84, 268, 56);
            AutoSize(fbDetail, 13, 18);
            var feedback = fb.gameObject.AddComponent<FeedbackBanner>();
            Set(feedback, "background", borderImg);
            Set(feedback, "titleText", fbTitle);
            Set(feedback, "detailText", fbDetail);

            return (areaGroup, swipe, view, feedback);
        }

        /// <summary>A rubber-stamp label (outlined box, Permanent Marker) that fades in while dragging.</summary>
        private static CanvasGroup Stamp(RectTransform parent, string name, string label, Color color,
            float x, float y, float w, float h, float rotationCw, float fontPt)
        {
            var rt = Node(name, parent);
            FigC(rt, x, y, w, h, rotationCw);
            var border = Node("Border", rt);
            Stretch(border);
            Rounded(border, color, 6);
            var face = Node("Face", rt);
            Stretch(face, 3 * K, 3 * K, 3 * K, 3 * K);
            Rounded(face, Palette.Paper.WithAlpha(0.92f), 4);
            var t = Label(rt, "Label", label, SignFont, fontPt, color, TextAlignmentOptions.Center);
            Stretch(t.rectTransform, 4 * K, 2 * K, 4 * K, 0);
            var group = rt.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            return group;
        }

        // ---------- Mod Kanta ----------

        private static LensPanel BuildLensPanel(Transform canvas)
        {
            var overlay = Node("LensPanel", canvas);
            Stretch(overlay);
            Img(overlay, Palette.SeaDeep, null).raycastTarget = true; // opaque: hides and blocks the game behind
            var stage = Stage(overlay);
            Pic(stage, "Texture", Art("Scene/PaperTextureDark"), 0, 0, FrameW, FrameH);

            Pic(stage, "MagIcon", Art("Icons/IconMagLight"), 24, 52, 30, 30);
            T(stage, "Title", "Mod Kanta", TitleFont, 38, Palette.Paper, TextAlignmentOptions.MidlineLeft, 62, 44, 180, 46);
            var subtitle = T(stage, "Subtitle", "Kanta tinggal: 1", BodyFont, 16, Palette.Paper.WithAlpha(0.75f), TextAlignmentOptions.MidlineRight, 216, 56, 150, 24);

            var note = SceneryBuild.BuildNote(stage, "Note", 24, 118, 330, 240, 0f, maxHeight: 360);
            var markers = new RectTransform[ScamMessage.MaxRedFlags];
            for (int i = 0; i < markers.Length; i++)
            {
                markers[i] = NumberCircle(note.Root, $"Marker{i + 1}", i + 1, 30, 20, Palette.Coral, shadowDy: 2);
                var size = markers[i].sizeDelta;
                Place(markers[i], new Vector2(1, 1), new Vector2(1, 1), new Vector2(0.5f, 0.5f), Vector2.zero, size);
                markers[i].gameObject.SetActive(false);
            }

            // "Tanda bahaya": sized to its rows, placed under the note by LensPanel.
            var flags = Card(stage, "FlagsCard", Palette.Paper, 6, 24, 376, 342, 200);
            IgnoreLayout(flags);
            var layout = flags.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            layout.padding = Pad(18, 18, 16, 18);
            layout.spacing = 12 * K;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            var fitter = flags.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>();
            fitter.verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;

            Label(flags, "Title", "Tanda bahaya", TitleFont, 28, Palette.Ink, TextAlignmentOptions.TopLeft);
            var rows = new GameObject[ScamMessage.MaxRedFlags];
            var rowTexts = new TextMeshProUGUI[ScamMessage.MaxRedFlags];
            for (int i = 0; i < rows.Length; i++)
            {
                var row = Node($"Flag{i + 1}", flags);
                var h = row.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
                h.spacing = 10 * K;
                h.childAlignment = TextAnchor.UpperLeft;
                h.childControlWidth = h.childControlHeight = true;
                h.childForceExpandWidth = h.childForceExpandHeight = false;

                var circle = NumberCircle(row, "Number", i + 1, 26, 18, Palette.Coral);
                var le = circle.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                le.minWidth = le.preferredWidth = le.minHeight = le.preferredHeight = 26 * K;

                var text = Label(row, "Text", "Penjelasan", BodyFont, 17, Palette.Ink, TextAlignmentOptions.TopLeft);
                text.gameObject.AddComponent<UnityEngine.UI.LayoutElement>().flexibleWidth = 1;
                rows[i] = row.gameObject;
                rowTexts[i] = text;
            }
            var none = Label(flags, "NoFlagsText", "Tiada tanda bahaya. Mesej ini betul.", BodyFont, 17, Palette.Sea, TextAlignmentOptions.TopLeft);

            var close = SignButton(stage, "CloseButton", "FAHAM, TUTUP", Tone.Paper, 24, 760, 342);

            var view = overlay.gameObject.AddComponent<LensPanel>();
            Set(view, "subtitleText", subtitle);
            Set(view, "note", note.Root);
            Set(view, "noteLayout", note.Layout);
            Set(view, "channelIcon", note.ChannelIcon);
            SceneryBuild.WireNoteIcons(view);
            Set(view, "senderText", note.Sender);
            Set(view, "metaText", note.Time);
            Set(view, "bodyText", note.Body);
            Set(view, "linkText", note.Link);
            SetArray(view, "markers", markers);
            SetFloat(view, "markerOffsetX", 13 * K);
            Set(view, "flagsCard", flags);
            SetFloat(view, "flagsCardGap", 18 * K);
            SetArray(view, "flagRows", rows);
            SetArray(view, "flagRowTexts", rowTexts);
            Set(view, "noFlagsText", none);
            Set(view, "closeButton", close);
            Set(view, "closeButtonLabel", close.transform.Find("Label").GetComponent<TextMeshProUGUI>());
            overlay.gameObject.SetActive(false);
            return view;
        }

        // ---------- Jeda ----------

        private static (GameObject, UnityEngine.UI.Button) BuildPausePanel(Transform canvas)
        {
            var overlay = Node("PausePanel", canvas);
            Stretch(overlay);
            Img(overlay, Palette.Dim, null).raycastTarget = true; // blocks swipes while paused
            var stage = Stage(overlay);

            var card = Card(stage, "Card", Palette.Paper, 6, 45, 270, 300, 240, 4, 6, 0.25f);
            Pic(card, "Tape", Art("UI/Tape"), 111, -12, 78, 24, 2f);
            T(card, "Title", "Jeda", TitleFont, 56, Palette.Ink, TextAlignmentOptions.Center, 0, 28, 300, 70);
            T(card, "Subtitle", "Air surut berhenti sekejap.", BodyFont, 17, Palette.Ink.WithAlpha(0.65f), TextAlignmentOptions.Center, 0, 100, 300, 26);
            var resume = SignButton(card, "ResumeButton", "SAMBUNG", Tone.Coral, 24, 150, 252);

            overlay.gameObject.SetActive(false);
            return (overlay.gameObject, resume);
        }

        // ---------- Hari selesai ----------

        private static DayEndPanel BuildDayEndPanel(Transform canvas)
        {
            var overlay = Node("DayEndPanel", canvas);
            Stretch(overlay);
            Img(overlay, Palette.Sea, null).raycastTarget = true;
            // As in the design: open sea behind the sheet, no jetty.
            var stage = Stage(overlay);
            SceneryBuild.Build(stage, SceneryBuild.Catch, withJetty: false);

            var sheet = Card(stage, "Sheet", Palette.Paper, 10, 22, 110, 346, 560);
            IgnoreLayout(sheet);
            var layout = sheet.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            layout.padding = Pad(22, 22, 24, 22);
            layout.spacing = 12 * K;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            sheet.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>().verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;

            var title = Label(sheet, "Title", "Hari 1 selesai!", TitleFont, 46, Palette.Ink, TextAlignmentOptions.Center);
            var subtitle = Label(sheet, "Subtitle", "Semua 10 tangkapan selesai.", BodyFont, 16, Palette.Ink.WithAlpha(0.65f), TextAlignmentOptions.Center);

            // Scam and genuine accuracy separately ("5/6 · 83%"), then mistakes, overall and decision time.
            var scams = StatRow(sheet, "ScamsRow", "Scam dilepaskan");
            var genuine = StatRow(sheet, "GenuineRow", "Mesej betul disimpan");
            genuine.color = Palette.Sea;
            var mistakes = StatRow(sheet, "MistakesRow", "Tersilap");
            mistakes.color = Palette.Coral;
            var accuracy = StatRow(sheet, "AccuracyRow", "Ketepatan keseluruhan");
            var averageTime = StatRow(sheet, "AverageTimeRow", "Purata masa membuat keputusan");

            var divider = Node("Divider", sheet);
            Img(divider, Color.white, Art("UI/DashedDivider"));
            Fixed(divider, 2);

            var score = Label(sheet, "ScoreText", "+0 mata", TitleFont, 30, Palette.Ink, TextAlignmentOptions.Center);

            // Tan note with tape: new record or the best so far.
            var box = Node("BestBox", sheet);
            Fixed(box, 66);
            Rounded(box, Palette.Tan, 8);
            var bestTitle = Label(box, "BestTitle", "Rekod baru!", TitleFont, 22, Palette.Coral, TextAlignmentOptions.TopLeft);
            Place(bestTitle.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), new Vector2(14 * K, -8 * K), new Vector2(-28 * K, 28 * K));
            var best = Label(box, "BestText", "Terbaik untuk Hari 1: 0 mata", BodyFont, 15, Palette.Ink, TextAlignmentOptions.TopLeft);
            Place(best.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), new Vector2(14 * K, -36 * K), new Vector2(-28 * K, 22 * K));
            var tape = Pic(box, "Tape", Art("UI/Tape"), 0, 0, 60, 20, 12f).rectTransform;
            tape.anchorMin = tape.anchorMax = new Vector2(1, 1);
            tape.anchoredPosition = new Vector2(-22 * K, -2 * K);

            var replay = SignButton(sheet, "ReplayButton", "MAIN SEMULA", Tone.Coral, 0, 0, 302);
            Fixed((RectTransform)replay.transform, 60);
            var jeti = SignButton(sheet, "JetiButton", "KEMBALI KE JETI", Tone.Paper, 0, 0, 302);
            Fixed((RectTransform)jeti.transform, 60);

            var view = overlay.gameObject.AddComponent<DayEndPanel>();
            Set(view, "titleText", title);
            Set(view, "subtitleText", subtitle);
            Set(view, "scamAccuracyText", scams);
            Set(view, "genuineAccuracyText", genuine);
            Set(view, "averageTimeText", averageTime);
            Set(view, "mistakesText", mistakes);
            Set(view, "accuracyText", accuracy);
            Set(view, "scoreText", score);
            Set(view, "bestTitleText", bestTitle);
            Set(view, "bestText", best);
            Set(view, "replayButton", replay);
            Set(view, "jetiButton", jeti);
            overlay.gameObject.SetActive(false);
            return view;
        }

        /// <summary>Label on the left, number in Caveat on the right. Returns the number text.</summary>
        private static TextMeshProUGUI StatRow(RectTransform parent, string name, string label)
        {
            var row = Node(name, parent);
            Fixed(row, 30);
            var l = Label(row, "Label", label, BodyFont, 18, Palette.Ink, TextAlignmentOptions.MidlineLeft);
            Stretch(l.rectTransform);
            var v = Label(row, "Value", "0", TitleFont, 26, Palette.Ink, TextAlignmentOptions.MidlineRight);
            Stretch(v.rectTransform);
            return v;
        }

        // ---------- Layout helpers ----------

        private static void Fixed(RectTransform rt, float heightPt)
        {
            var le = rt.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.minHeight = le.preferredHeight = heightPt * K;
        }

        /// <summary>The card's shadow and face fill the card; they are not part of its layout.</summary>
        private static void IgnoreLayout(RectTransform card)
        {
            foreach (var part in new[] { "Shadow", "Face" })
            {
                var child = card.Find(part);
                if (child != null) child.gameObject.AddComponent<UnityEngine.UI.LayoutElement>().ignoreLayout = true;
            }
        }

        private static RectOffset Pad(float left, float right, float top, float bottom) =>
            new RectOffset(Mathf.RoundToInt(left * K), Mathf.RoundToInt(right * K), Mathf.RoundToInt(top * K), Mathf.RoundToInt(bottom * K));
    }
}

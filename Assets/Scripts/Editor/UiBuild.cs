using System.Collections.Generic;
using System.IO;
using System.Linq;
using PukatScam.Gameplay;
using PukatScam.Views;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace PukatScam.EditorTools
{
    /// <summary>
    /// Shared helpers for the scene builders. Layout follows the Figma frames ("Pukat Scam — Mobile", 390 × 844 pt):
    /// positions and sizes are given in Figma points from the top-left and scaled by <see cref="K"/> to the
    /// 1080 × 2340 canvas. Use with <c>using static PukatScam.EditorTools.UiBuild;</c>.
    /// </summary>
    public static class UiBuild
    {
        public const string ScenesFolder = "Assets/Scenes";
        public const string ArtFolder = "Assets/Art/Sprites";
        public static readonly Vector2 Reference = new Vector2(1080f, 2340f);

        /// <summary>Canvas pixels per Figma point (1080 / 390).</summary>
        public const float K = 1080f / 390f;
        public const float FrameW = 390f;
        public const float FrameH = 844f;

        public static TMP_FontAsset TitleFont { get; private set; }   // Caveat Bold
        public static TMP_FontAsset BodyFont { get; private set; }    // Patrick Hand
        public static TMP_FontAsset SignFont { get; private set; }    // Permanent Marker
        public static TMP_FontAsset MonoFont { get; private set; }    // Courier Prime
        public static TMP_FontAsset MonoBoldFont { get; private set; } // Courier Prime Bold
        public static Sprite RoundRect { get; private set; }

        public enum Tone { Coral, Wood, Paper }

        // ---------- Scenes ----------

        /// <summary>
        /// Starts a fresh empty scene and loads fonts and shared sprites. Returns false (and logs why) when the build
        /// must not run. Load assets only after this call: opening a new scene unloads assets loaded before it.
        /// </summary>
        public static bool BeginScene(string sceneName, out Scene scene)
        {
            scene = default;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning($"Pukat Scam: exit Play mode before building the {sceneName} scene.");
                return false;
            }
            if (!FontAssetBuilder.AllExist()) FontAssetBuilder.BuildMissing();
            if (!SoundAssetBuilder.AllExist()) SoundAssetBuilder.Create();
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;

            scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            TitleFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetBuilder.Caveat);
            BodyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetBuilder.PatrickHand);
            SignFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetBuilder.PermanentMarker);
            MonoFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetBuilder.CourierPrime);
            MonoBoldFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetBuilder.CourierPrimeBold);
            RoundRect = AssetDatabase.LoadAssetAtPath<Sprite>(ArtImport.RoundRectPath);
            if (TitleFont == null || BodyFont == null || SignFont == null || MonoFont == null || MonoBoldFont == null || RoundRect == null)
            {
                Debug.LogError("Pukat Scam: fonts or Assets/Art sprites are missing. Run Pukat Scam > Build Font Assets and check Assets/Art.");
                return false;
            }
            return true;
        }

        public static void SaveScene(Scene scene, string sceneName)
        {
            string path = $"{ScenesFolder}/{sceneName}.unity";
            EditorSceneManager.SaveScene(scene, path);
            ApplyBuildOrder();
            Debug.Log($"Pukat Scam: built {path}.");
        }

        /// <summary>Build settings: Splash, Jeti, Catch first (those that exist), then any other scenes.</summary>
        public static void ApplyBuildOrder()
        {
            var ours = new[] { SceneNames.Splash, SceneNames.Jeti, SceneNames.Catch }
                .Select(n => $"{ScenesFolder}/{n}.unity")
                .Where(File.Exists)
                .ToList();
            var scenes = new List<EditorBuildSettingsScene>(ours.Select(p => new EditorBuildSettingsScene(p, true)));
            scenes.AddRange(EditorBuildSettings.scenes.Where(s => !ours.Contains(s.path)));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        public static void CreateCamera()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>(); // needed to hear SoundFx
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Sky;
            go.transform.position = new Vector3(0f, 0f, -10f);
        }

        /// <summary>The sound effects player (one per scene; the first survives scene loads).</summary>
        public static void CreateSoundFx()
        {
            var go = new GameObject("SoundFx");
            go.AddComponent<AudioSource>().playOnAwake = false;
            var fx = go.AddComponent<SoundFx>();
            Set(fx, "catchClip", AssetDatabase.LoadAssetAtPath<AudioClip>(SoundAssetBuilder.Catch));
            Set(fx, "tepatClip", AssetDatabase.LoadAssetAtPath<AudioClip>(SoundAssetBuilder.Tepat));
            Set(fx, "alamakClip", AssetDatabase.LoadAssetAtPath<AudioClip>(SoundAssetBuilder.Alamak));
            Set(fx, "tapClip", AssetDatabase.LoadAssetAtPath<AudioClip>(SoundAssetBuilder.Tap));
        }

        /// <summary>Gives a button the tap sound.</summary>
        public static UnityEngine.UI.Button WithTap(UnityEngine.UI.Button button)
        {
            if (button.GetComponent<TapSound>() == null) button.gameObject.AddComponent<TapSound>();
            return button;
        }

        public static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            var module = go.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        /// <summary>Screen Space Overlay canvas, Scale With Screen Size 1080x2340, with a full-screen background colour.</summary>
        public static Canvas CreateCanvas(Color background)
        {
            var go = new GameObject("Canvas", typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = Reference;
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            var bg = Node("Background", go.transform);
            Stretch(bg);
            Img(bg, background, null);
            return canvas;
        }

        /// <summary>
        /// The Figma frame: a fixed 1080 × 2340 area centred on the canvas. On screens with another aspect ratio the
        /// background (and any element stretched past the stage) fills the rest.
        /// </summary>
        public static RectTransform Stage(Transform parent, string name = "Stage")
        {
            var rt = Node(name, parent);
            Place(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Reference);
            return rt;
        }

        // ---------- Layout ----------

        public static RectTransform Node(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static void Place(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        /// <summary>Figma placement: top-left at (x, y) pt inside the parent, size (w, h) pt.</summary>
        public static RectTransform Fig(RectTransform rt, float x, float y, float w, float h)
        {
            Place(rt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(x * K, -y * K), new Vector2(w * K, h * K));
            return rt;
        }

        /// <summary>Figma placement with the pivot in the centre (for rotated elements). Rotation in Figma degrees (clockwise).</summary>
        public static RectTransform FigC(RectTransform rt, float x, float y, float w, float h, float rotationCw = 0f)
        {
            Place(rt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0.5f, 0.5f),
                new Vector2((x + w * 0.5f) * K, -(y + h * 0.5f) * K), new Vector2(w * K, h * K));
            rt.localRotation = Quaternion.Euler(0, 0, -rotationCw);
            return rt;
        }

        /// <summary>Fill the parent, inset by the given margins in canvas pixels (negative = extend outside).</summary>
        public static void Stretch(RectTransform rt, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        // ---------- Images ----------

        public static Sprite Art(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtFolder}/{path}.png");
            if (sprite == null) Debug.LogError($"Pukat Scam: sprite {ArtFolder}/{path}.png not found.");
            return sprite;
        }

        public static UnityEngine.UI.Image Img(RectTransform rt, Color color, Sprite sprite)
        {
            var img = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>A sprite at a Figma position and size.</summary>
        public static UnityEngine.UI.Image Pic(RectTransform parent, string name, Sprite sprite, float x, float y, float w, float h, float rotationCw = 0f)
        {
            var rt = Node(name, parent);
            if (rotationCw != 0f) FigC(rt, x, y, w, h, rotationCw);
            else Fig(rt, x, y, w, h);
            return Img(rt, Color.white, sprite);
        }

        /// <summary>Rounded rectangle (radius in pt; half the height gives a pill or circle).</summary>
        public static UnityEngine.UI.Image Rounded(RectTransform rt, Color color, float radiusPt)
        {
            var img = Img(rt, color, radiusPt > 0f ? RoundRect : null);
            if (radiusPt > 0f)
            {
                img.type = UnityEngine.UI.Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = ArtImport.RoundRectBorder / (radiusPt * K);
            }
            return img;
        }

        public static UnityEngine.UI.Image Box(RectTransform parent, string name, Color color, float radiusPt, float x, float y, float w, float h)
        {
            var rt = Node(name, parent);
            Fig(rt, x, y, w, h);
            return Rounded(rt, color, radiusPt);
        }

        /// <summary>
        /// A card with the design's hard offset shadow (no blur): an empty root at the Figma position holding
        /// "Shadow" and "Face". Put the card's content under the returned root, after the face.
        /// </summary>
        public static RectTransform Card(RectTransform parent, string name, Color color, float radiusPt,
            float x, float y, float w, float h, float shadowDx = 4f, float shadowDy = 6f, float shadowAlpha = 0.2f)
        {
            var root = Node(name, parent);
            Fig(root, x, y, w, h);
            AddCardFace(root, color, radiusPt, shadowDx, shadowDy, shadowAlpha);
            return root;
        }

        public static UnityEngine.UI.Image AddCardFace(RectTransform root, Color color, float radiusPt,
            float shadowDx, float shadowDy, float shadowAlpha)
        {
            if (shadowAlpha > 0f)
            {
                var shadow = Node("Shadow", root);
                Stretch(shadow, shadowDx * K, -shadowDy * K, -shadowDx * K, shadowDy * K);
                Rounded(shadow, Palette.Shadow.WithAlpha(shadowAlpha), radiusPt);
            }
            var face = Node("Face", root);
            Stretch(face);
            return Rounded(face, color, radiusPt);
        }

        // ---------- Text ----------

        /// <summary>Text at a Figma position; size in pt.</summary>
        public static TextMeshProUGUI T(RectTransform parent, string name, string text, TMP_FontAsset font, float sizePt, Color color,
            TextAlignmentOptions align, float x, float y, float w, float h)
        {
            var t = Label(parent, name, text, font, sizePt, color, align);
            Fig(t.rectTransform, x, y, w, h);
            return t;
        }

        /// <summary>Text with no placement (stretch or place it yourself).</summary>
        public static TextMeshProUGUI Label(Transform parent, string name, string text, TMP_FontAsset font, float sizePt, Color color,
            TextAlignmentOptions align)
        {
            var rt = Node(name, parent);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = font;
            t.text = text;
            t.fontSize = sizePt * K;
            t.color = color;
            t.fontStyle = FontStyles.Normal;
            t.alignment = align;
            t.raycastTarget = false;
            return t;
        }

        public static void AutoSize(TextMeshProUGUI t, float minPt, float maxPt)
        {
            t.enableAutoSizing = true;
            t.fontSizeMin = minPt * K;
            t.fontSizeMax = maxPt * K;
        }

        // ---------- Buttons ----------

        /// <summary>
        /// The design's "Sign Button": a nailed wooden board (coral, wood or paper) with a 2 pt border,
        /// a hard shadow 5 pt down and a Permanent Marker label.
        /// </summary>
        public static UnityEngine.UI.Button SignButton(RectTransform parent, string name, string label, Tone tone,
            float x, float y, float w, float h = 60f, float labelPt = 22f)
        {
            var root = Node(name, parent);
            Fig(root, x, y, w, h);
            Color fill = tone switch { Tone.Coral => Palette.Coral, Tone.Wood => Palette.Wood, _ => Palette.Paper };
            Color ink = tone == Tone.Paper ? Palette.Ink : Palette.Paper;

            var shadow = Node("Shadow", root);
            Stretch(shadow, 0, -5 * K, 0, 5 * K);
            Rounded(shadow, Palette.Shadow.WithAlpha(0.3f), 8);
            var border = Node("Border", root);
            Stretch(border);
            var borderImg = Rounded(border, Color.Lerp(fill, Palette.WoodDark, 0.45f), 8);
            var face = Node("Face", root);
            Stretch(face, 2 * K, 2 * K, 2 * K, 2 * K);
            Rounded(face, fill, 6);

            var nail = Art("UI/Nail");
            Pic(root, "NailL", nail, 6, 5, 6, 6);
            var nailR = Pic(root, "NailR", nail, 0, 5, 6, 6).rectTransform;
            Place(nailR, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-6 * K, -5 * K), new Vector2(6 * K, 6 * K));

            var t = Label(root, "Label", label, SignFont, labelPt, ink, TextAlignmentOptions.Center);
            Stretch(t.rectTransform, 14 * K, 2 * K, 14 * K, 0);
            AutoSize(t, 14, labelPt);
            t.textWrappingMode = TextWrappingModes.NoWrap;

            borderImg.raycastTarget = true;
            var button = root.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = borderImg;
            button.colors = Tints();
            return WithTap(button);
        }

        /// <summary>A round paper button with an icon (pause, back, periksa).</summary>
        public static UnityEngine.UI.Button IconButton(RectTransform parent, string name, Sprite icon, float x, float y, float size,
            float iconPt, bool inkBorder = false, float shadowDy = 3f)
        {
            var root = Node(name, parent);
            Fig(root, x, y, size, size);
            var shadow = Node("Shadow", root);
            Stretch(shadow, inkBorder ? 0 : 2 * K, -shadowDy * K, inkBorder ? 0 : -2 * K, shadowDy * K);
            Rounded(shadow, Palette.Shadow.WithAlpha(0.22f), size / 2);
            UnityEngine.UI.Image target;
            if (inkBorder)
            {
                var border = Node("Border", root);
                Stretch(border);
                target = Rounded(border, Palette.Ink, size / 2);
                var face = Node("Face", root);
                Stretch(face, 2 * K, 2 * K, 2 * K, 2 * K);
                Rounded(face, Palette.Paper, size / 2 - 2);
            }
            else
            {
                var face = Node("Face", root);
                Stretch(face);
                target = Rounded(face, Palette.Paper, size / 2);
            }
            var iconRt = Node("Icon", root);
            Place(iconRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(iconPt * K, iconPt * K));
            Img(iconRt, Color.white, icon);

            target.raycastTarget = true;
            var button = root.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = target;
            button.colors = Tints();
            return WithTap(button);
        }

        /// <summary>A text-only button (e.g. "Langkau", "Kembali").</summary>
        public static UnityEngine.UI.Button TextButton(RectTransform parent, string name, string label, float sizePt, Color color,
            TextAlignmentOptions align, float x, float y, float w, float h)
        {
            var t = T(parent, name, label, BodyFont, sizePt, color, align, x, y, w, h);
            t.raycastTarget = true;
            var button = t.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = t;
            button.colors = Tints();
            return WithTap(button);
        }

        /// <summary>A filled circle with a number in Caveat (red-flag markers and numbered steps).</summary>
        public static RectTransform NumberCircle(Transform parent, string name, int number, float sizePt, float fontPt, Color fill, float shadowDy = 0f)
        {
            var rt = Node(name, parent);
            Place(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(sizePt * K, sizePt * K));
            if (shadowDy > 0f)
            {
                var shadow = Node("Shadow", rt);
                Stretch(shadow, 0, -shadowDy * K, 0, shadowDy * K);
                Rounded(shadow, Palette.Shadow.WithAlpha(0.3f), sizePt / 2);
            }
            var face = Node("Face", rt);
            Stretch(face);
            Rounded(face, fill, sizePt / 2);
            var label = Label(rt, "Number", number.ToString(), TitleFont, fontPt, Palette.Paper, TextAlignmentOptions.Center);
            Stretch(label.rectTransform, 0, 0, 0, 1 * K);
            return rt;
        }

        public static UnityEngine.UI.ColorBlock Tints()
        {
            var c = UnityEngine.UI.ColorBlock.defaultColorBlock;
            c.normalColor = Color.white;
            c.highlightedColor = Color.white;
            c.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            c.selectedColor = Color.white;
            c.disabledColor = new Color(1f, 1f, 1f, 0.5f);
            c.fadeDuration = 0.1f;
            return c;
        }

        // ---------- Wiring ----------

        public static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError($"UiBuild: {target.GetType().Name} has no serialized field '{field}'.");
                return;
            }
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetFloat(Object target, string field, float value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError($"UiBuild: {target.GetType().Name} has no serialized field '{field}'.");
                return;
            }
            prop.floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            if (prop == null)
            {
                Debug.LogError($"UiBuild: {target.GetType().Name} has no serialized field '{field}'.");
                return;
            }
            prop.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

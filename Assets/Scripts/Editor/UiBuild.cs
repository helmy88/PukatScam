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
    /// Shared helpers for the scene builders: scene setup, the portrait canvas, placeholder UI pieces,
    /// serialized-field wiring and build settings. Use with <c>using static PukatScam.EditorTools.UiBuild;</c>.
    /// </summary>
    public static class UiBuild
    {
        public const string ScenesFolder = "Assets/Scenes";
        public static readonly Vector2 Reference = new Vector2(1080f, 2340f);

        /// <summary>Built-in rounded rectangle (sliced). Valid after <see cref="BeginScene"/>.</summary>
        public static Sprite RoundedSprite { get; private set; }
        /// <summary>Built-in circle. Valid after <see cref="BeginScene"/>.</summary>
        public static Sprite CircleSprite { get; private set; }

        // ---------- Scenes ----------

        /// <summary>
        /// Starts a fresh empty scene. Returns false (and logs why) when the build must not run.
        /// Load assets only after this call: opening a new scene unloads assets loaded before it.
        /// </summary>
        public static bool BeginScene(string sceneName, out Scene scene)
        {
            scene = default;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning($"Pukat Scam: exit Play mode before building the {sceneName} scene.");
                return false;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;

            scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RoundedSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            CircleSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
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
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Sea;
            go.transform.position = new Vector3(0f, 0f, -10f);
        }

        public static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            var module = go.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        /// <summary>Screen Space Overlay canvas, Scale With Screen Size 1080x2340, with a sea background.</summary>
        public static Canvas CreateCanvas()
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
            Img(bg, Palette.Sea, null);
            return canvas;
        }

        /// <summary>Full-screen container that keeps its children inside the device safe area.</summary>
        public static RectTransform SafeFrame(string name, Transform parent)
        {
            var frame = Node(name, parent);
            Stretch(frame);
            frame.gameObject.AddComponent<UnityEngine.UI.SafeArea>();
            return frame;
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

        /// <summary>Top-centre anchored element: y is measured down from the parent's top edge.</summary>
        public static void PlaceTop(RectTransform rt, float y, float width, float height) =>
            Place(rt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -y), new Vector2(width, height));

        /// <summary>Fill the parent, inset by the given margins (negative = extend outside).</summary>
        public static void Stretch(RectTransform rt, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        // ---------- Pieces ----------

        public static UnityEngine.UI.Image Img(RectTransform rt, Color color, Sprite sprite)
        {
            var img = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            if (sprite != null && sprite == RoundedSprite) img.type = UnityEngine.UI.Image.Type.Sliced;
            return img;
        }

        /// <summary>Lower multiplier = larger corner radius on the sliced built-in sprite.</summary>
        public static void Rounded(UnityEngine.UI.Image img, float pixelsPerUnitMultiplier)
        {
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
        }

        /// <summary>A rounded paper/sand panel.</summary>
        public static UnityEngine.UI.Image Panel(RectTransform rt, Color color)
        {
            var img = Img(rt, color, RoundedSprite);
            Rounded(img, 0.12f);
            return img;
        }

        public static TextMeshProUGUI Text(Transform parent, string name, string text, float size, Color color,
                                           FontStyles style, TextAlignmentOptions align)
        {
            var rt = Node(name, parent);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.fontStyle = style;
            t.alignment = align;
            t.raycastTarget = false;
            return t;
        }

        public static UnityEngine.UI.Button MakeButton(Transform parent, string name, string label, Color bg, Color fg, float fontSize)
        {
            var rt = Node(name, parent);
            var img = Img(rt, bg, RoundedSprite);
            Rounded(img, 0.18f);
            img.raycastTarget = true;
            var button = rt.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = img;
            button.colors = Tints();
            var t = Text(rt, "Label", label, fontSize, fg, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(t.rectTransform);
            return button;
        }

        /// <summary>A red circle with a white number: markers and numbered list bullets.</summary>
        public static RectTransform NumberCircle(Transform parent, string name, int number, float size, float fontSize)
        {
            var rt = Node(name, parent);
            Place(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
            Img(rt, Palette.Red, CircleSprite);
            var label = Text(rt, "Number", number.ToString(), fontSize, Palette.Paper, FontStyles.Bold, TextAlignmentOptions.Center);
            Stretch(label.rectTransform, size * 0.15f, size * 0.15f, size * 0.15f, size * 0.15f);
            label.enableAutoSizing = true; // markers are resized to the text they sit in
            label.fontSizeMin = 12;
            label.fontSizeMax = fontSize;
            return rt;
        }

        /// <summary>A numbered row: red number circle on the left, wrapping text on the right.</summary>
        public static TextMeshProUGUI NumberedRow(Transform parent, string name, int number, string text, float y, float height, float fontSize)
        {
            var row = Node(name, parent);
            Place(row, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -y), new Vector2(-100, height));
            var circle = NumberCircle(row, "Number", number, 64, 38);
            Place(circle, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(64, 64));
            var t = Text(row, "Text", text, fontSize, Palette.Ink, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            Stretch(t.rectTransform, 92, 0, 0, 0);
            t.enableAutoSizing = true;
            t.fontSizeMin = 26;
            t.fontSizeMax = fontSize;
            return t;
        }

        public static UnityEngine.UI.ColorBlock Tints()
        {
            var c = UnityEngine.UI.ColorBlock.defaultColorBlock;
            c.normalColor = Color.white;
            c.highlightedColor = Color.white;
            c.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            c.selectedColor = Color.white;
            c.disabledColor = new Color(1f, 1f, 1f, 0.45f);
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

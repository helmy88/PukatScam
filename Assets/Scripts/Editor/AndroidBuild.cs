using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PukatScam.EditorTools
{
    /// <summary>
    /// Android player settings, the app icon and the APK build.
    /// Settings: version 0.1, minimum API 26, IL2CPP, ARM64 only, portrait only, APK (not AAB).
    /// The icon is composed from the Splash scenery sprites (sunset, kampung, sea, Pak Mat with rod and bobber).
    /// </summary>
    public static class AndroidBuild
    {
        public const string Version = "0.1";
        public const int VersionCode = 1;
        public const string ApkPath = "Builds/PukatScam.apk";

        private const string IconFolder = "Assets/Art/Icon";
        private const string IconPath = IconFolder + "/AppIcon.png";
        private const string IconForegroundPath = IconFolder + "/AppIconForeground.png";
        private const int IconSize = 1024;

        /// <summary>The square of the Splash frame (Figma points) that becomes the icon.</summary>
        private static readonly Rect IconWindow = new Rect(120f, 400f, 270f, 270f);

        // Pak Mat's group (jetty, Pak Mat, rod, line, bobber) is scaled down and moved up so he sits inside the middle
        // two-thirds that Android launchers keep when they mask an adaptive icon.
        private static readonly Vector2 GroupAnchor = new Vector2(284f, 700f); // bottom centre of the group in the frame
        private static readonly Vector2 GroupTarget = new Vector2(262f, 630f);
        private const float GroupScale = 0.72f;

        [MenuItem("Pukat Scam/Android/Configure Build Settings")]
        public static void Configure()
        {
            PlayerSettings.bundleVersion = Version;
            PlayerSettings.Android.bundleVersionCode = VersionCode;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            EditorUserBuildSettings.buildAppBundle = false;
            BuildIcons();
            AssetDatabase.SaveAssets();
            Debug.Log($"Pukat Scam: Android settings applied (v{Version}, API 26+, IL2CPP, ARM64, portrait).");
        }

        [MenuItem("Pukat Scam/Android/Build APK")]
        public static void BuildApk()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Pukat Scam: exit Play mode before building.");
                return;
            }
            Configure();
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            if (summary.result == BuildResult.Succeeded)
                Debug.Log($"Pukat Scam: built {ApkPath} ({new FileInfo(ApkPath).Length / (1024f * 1024f):0.0} MB) in {summary.totalTime:mm\\:ss}.");
            else
                Debug.LogError($"Pukat Scam: APK build {summary.result} with {summary.totalErrors} error(s). See the console above.");
        }

        // ---------- Icon ----------

        [MenuItem("Pukat Scam/Android/Rebuild App Icon")]
        public static void BuildIcons()
        {
            if (!AssetDatabase.IsValidFolder(IconFolder)) AssetDatabase.CreateFolder("Assets/Art", "Icon");

            var square = ComposeSplashIcon();
            File.WriteAllBytes(IconPath, EncodePng(square));
            File.WriteAllBytes(IconForegroundPath, EncodePng(new Color[IconSize * IconSize])); // empty top layer
            foreach (var p in new[] { IconPath, IconForegroundPath }) ImportIcon(p);

            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            var foreground = AssetDatabase.LoadAssetAtPath<Texture2D>(IconForegroundPath);

            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            // Adaptive icon (Unity 6.6 builds only this kind for Android): the scene is the background layer and the
            // launcher crops it to its own shape. The default icon covers anything else.
            SetAndroidIcons(AndroidPlatformIconKind.Adaptive, icon, foreground);
        }

        private static void SetAndroidIcons(PlatformIconKind kind, params Texture2D[] layers)
        {
            var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            foreach (var icon in icons) icon.SetTextures(layers);
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        }

        /// <summary>Paints the Splash scenery inside <see cref="IconWindow"/>, back to front, as in SceneryBuild.</summary>
        private static Color[] ComposeSplashIcon()
        {
            var l = SceneryBuild.Splash;
            var px = new Color[IconSize * IconSize];
            FillRect(px, new Rect(-1000, -1000, 3000, 3000), Views.Palette.Sky);

            DrawSprite(px, "Scene/Sun", new Rect(l.Sun.x, l.Sun.y, l.Sun.z, l.Sun.z));
            DrawSprite(px, "Scene/Kampung", new Rect(-40, l.KampungY, 430, 83));
            FillRect(px, new Rect(-1000, l.Horizon, 3000, 16), Views.Palette.Horizon);
            FillRect(px, new Rect(-1000, l.Horizon + 16, 3000, 3000), Views.Palette.Sea);
            foreach (var w in SceneryBuild.Waves) DrawSprite(px, "Scene/Wave", new Rect(w.x, w.y, 40, 12));
            DrawSprite(px, "Scene/Jetty", Group(new Rect(-200, l.JettyY, 780, 224)));
            DrawSprite(px, "Scene/PakMat", Group(new Rect(l.PakMat.x, l.PakMat.y, 64, 96)));
            var (rod, line) = SceneryBuild.RodBounds[l.Rod];
            DrawSprite(px, $"Scene/Rod_{l.Rod}", Group(rod));
            DrawSprite(px, $"Scene/Line_{l.Rod}", Group(line));
            if (l.Bobber.HasValue) DrawSprite(px, "Scene/Bobber", Group(new Rect(l.Bobber.Value.x, l.Bobber.Value.y, 40, 32)));
            return px;
        }

        private static Rect Group(Rect r) =>
            new Rect(GroupTarget + (r.position - GroupAnchor) * GroupScale, r.size * GroupScale);

        private static float Scale => IconSize / IconWindow.width;

        /// <summary>Pixel rows run top-down here; flipped when encoding.</summary>
        private static void FillRect(Color[] px, Rect pt, Color c)
        {
            GetPixelBounds(pt, out int x0, out int y0, out int x1, out int y1);
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                    px[y * IconSize + x] = c;
        }

        private static void DrawSprite(Color[] px, string sprite, Rect pt)
        {
            var tex = new Texture2D(2, 2);
            tex.LoadImage(File.ReadAllBytes($"{UiBuild.ArtFolder}/{sprite}.png"));
            GetPixelBounds(pt, out int x0, out int y0, out int x1, out int y1);
            for (int y = y0; y < y1; y++)
            {
                float v = 1f - ((y + 0.5f) / Scale + IconWindow.y - pt.y) / pt.height;
                for (int x = x0; x < x1; x++)
                {
                    float u = ((x + 0.5f) / Scale + IconWindow.x - pt.x) / pt.width;
                    var src = tex.GetPixelBilinear(u, v);
                    int i = y * IconSize + x;
                    px[i] = Color.Lerp(px[i], new Color(src.r, src.g, src.b, 1f), src.a);
                }
            }
            Object.DestroyImmediate(tex);
        }

        private static void GetPixelBounds(Rect pt, out int x0, out int y0, out int x1, out int y1)
        {
            x0 = Mathf.Clamp(Mathf.FloorToInt((pt.xMin - IconWindow.x) * Scale), 0, IconSize);
            x1 = Mathf.Clamp(Mathf.CeilToInt((pt.xMax - IconWindow.x) * Scale), 0, IconSize);
            y0 = Mathf.Clamp(Mathf.FloorToInt((pt.yMin - IconWindow.y) * Scale), 0, IconSize);
            y1 = Mathf.Clamp(Mathf.CeilToInt((pt.yMax - IconWindow.y) * Scale), 0, IconSize);
        }

        private static byte[] EncodePng(Color[] topDown)
        {
            var tex = new Texture2D(IconSize, IconSize, TextureFormat.RGBA32, false);
            var bottomUp = new Color[topDown.Length];
            for (int y = 0; y < IconSize; y++)
                for (int x = 0; x < IconSize; x++)
                {
                    bottomUp[(IconSize - 1 - y) * IconSize + x] = topDown[y * IconSize + x];
                }
            tex.SetPixels(bottomUp);
            tex.Apply();
            var png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);
            return png;
        }

        private static void ImportIcon(string path)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = IconSize;
            importer.SaveAndReimport();
        }
    }
}

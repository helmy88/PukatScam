using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace PukatScam.EditorTools
{
    /// <summary>
    /// Creates the TMP font assets for the Figma fonts (Google Fonts, see the licence files next to them):
    /// Caveat Bold (titles, numbers), Patrick Hand (body), Permanent Marker (sign buttons), Courier Prime (messages).
    /// Atlases are static: ASCII plus the punctuation the game uses. Anything else falls back to LiberationSans SDF.
    /// Existing font assets are kept (so scene references stay valid) unless you rebuild them.
    /// </summary>
    public static class FontAssetBuilder
    {
        public const string Folder = "Assets/Art/Fonts";
        public const string Caveat = Folder + "/Caveat-Bold SDF.asset";
        public const string PatrickHand = Folder + "/PatrickHand-Regular SDF.asset";
        public const string PermanentMarker = Folder + "/PermanentMarker-Regular SDF.asset";
        public const string CourierPrime = Folder + "/CourierPrime-Regular SDF.asset";
        public const string CourierPrimeBold = Folder + "/CourierPrime-Bold SDF.asset";

        private const string FallbackPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        private const string Extra = "«»·–—‘’“”…•→←×é";

        public static readonly string[] All = { Caveat, PatrickHand, PermanentMarker, CourierPrime, CourierPrimeBold };

        [MenuItem("Pukat Scam/Build Font Assets")]
        public static void BuildMissing() => Build(false);

        [MenuItem("Pukat Scam/Rebuild Font Assets (replaces them)")]
        public static void RebuildAll() => Build(true);

        public static bool AllExist()
        {
            foreach (var p in All) if (!File.Exists(p)) return false;
            return true;
        }

        private static void Build(bool replace)
        {
            var chars = new System.Text.StringBuilder();
            for (char c = ' '; c <= '~'; c++) chars.Append(c);
            chars.Append(Extra);
            var fallback = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FallbackPath);

            foreach (var path in All)
            {
                if (File.Exists(path) && !replace) continue;
                if (File.Exists(path)) AssetDatabase.DeleteAsset(path);

                string ttf = path.Replace(" SDF.asset", ".ttf");
                var font = AssetDatabase.LoadAssetAtPath<Font>(ttf);
                if (font == null)
                {
                    Debug.LogError($"Pukat Scam: font file {ttf} not found.");
                    continue;
                }

                string name = Path.GetFileNameWithoutExtension(path);
                var asset = TMP_FontAsset.CreateFontAsset(font, 72, 8, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
                asset.name = name;
                AssetDatabase.CreateAsset(asset, path);
                asset.material.name = name + " Material";
                AssetDatabase.AddObjectToAsset(asset.material, asset);

                asset.TryAddCharacters(chars.ToString(), out string missing);
                for (int i = 0; i < asset.atlasTextures.Length; i++)
                {
                    var tex = asset.atlasTextures[i];
                    if (tex == null || AssetDatabase.Contains(tex)) continue;
                    tex.name = $"{name} Atlas {i}";
                    AssetDatabase.AddObjectToAsset(tex, asset);
                }

                asset.atlasPopulationMode = AtlasPopulationMode.Static;
                if (fallback != null) asset.fallbackFontAssetTable = new List<TMP_FontAsset> { fallback };
                EditorUtility.SetDirty(asset);
                if (!string.IsNullOrEmpty(missing)) Debug.Log($"Pukat Scam: {name} has no glyphs for \"{missing}\" (LiberationSans is used instead).");
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Pukat Scam: font assets ready in " + Folder + ".");
        }
    }
}

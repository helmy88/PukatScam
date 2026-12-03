using UnityEditor;
using UnityEngine;

namespace PukatScam.EditorTools
{
    /// <summary>
    /// Import settings for the artwork in Assets/Art/Sprites (exported from Figma at 2x):
    /// single UI sprites, no mipmaps, clamped. Small art stays uncompressed so thin lines stay sharp.
    /// </summary>
    public class ArtImport : AssetPostprocessor
    {
        public const string SpritesFolder = "Assets/Art/Sprites/";

        /// <summary>White rounded rectangle used for 9-sliced panels, buttons and circles.</summary>
        public const string RoundRectPath = SpritesFolder + "UI/RoundRect.png";
        public const int RoundRectBorder = 48;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(SpritesFolder)) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 2048;

            bool large = assetPath.Contains("PaperTexture");
            importer.textureCompression = large ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
            // The rope stripes are tiled along the tide bar.
            importer.wrapMode = assetPath.EndsWith("RopeStripes.png") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);

            if (assetPath == RoundRectPath)
                importer.spriteBorder = new Vector4(RoundRectBorder, RoundRectBorder, RoundRectBorder, RoundRectBorder);
        }
    }
}

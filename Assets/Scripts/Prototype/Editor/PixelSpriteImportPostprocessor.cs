using UnityEditor;
using UnityEngine;

namespace Roguelite.Prototype.Editor
{
    public sealed class PixelSpriteImportPostprocessor : AssetPostprocessor
    {
        private const string TargetFolder = "Assets/Resources/Sprites/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(TargetFolder))
            {
                return;
            }

            if (assetImporter is not TextureImporter importer)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 40f;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}

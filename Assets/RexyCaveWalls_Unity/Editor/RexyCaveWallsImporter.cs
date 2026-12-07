using UnityEditor;
using UnityEngine;
using System.IO;

public static class RexyCaveWallsImporter
{
    [MenuItem("Rexy/Configure Cave Wall Sprites (PPU 100)")]
    public static void Configure()
    {
        string root = "Assets/RexyCaveWalls_Unity/Sprites";
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { root });
        int count = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = 100;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
            count++;
        }
        Debug.Log($"Rexy Cave Walls: configured {count} sprites.");
    }
}

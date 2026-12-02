using UnityEditor;
using UnityEngine;
using System.IO;

public static class RexyCaveSpriteSetup
{
    [MenuItem("Tools/Rexy the Trex/Configure Cave Sprites")]
    public static void Configure()
    {
        string root = "Assets";
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { root });
        int changed = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.Contains("/Sprites/")) continue;
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = 100;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.spriteMeshType = SpriteMeshType.Tight;
            importer.SaveAndReimport();
            changed++;
        }
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Rexy the Trex",
            "Configuración aplicada a " + changed + " sprites de cueva.", "OK");
    }
}

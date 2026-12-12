using UnityEngine;
using UnityEditor;

public static class RexyJungleBackgroundSetup
{
    private const string TexturePath = "Assets/RexyJungleBackground/Jungle_Background_2D_Original.png";

    [MenuItem("Rexy the Trex/Crear fondo 2D de Jungla (imagen original)")]
    public static void CreateBackground()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            EditorUtility.DisplayDialog("Rexy the Trex", "No encuentro una cámara con el tag MainCamera. Asígnaselo a tu cámara principal.", "OK");
            return;
        }
        if (!cam.orthographic)
        {
            EditorUtility.DisplayDialog("Rexy the Trex", "Este fondo está preparado para una cámara 2D Orthographic.", "OK");
            return;
        }

        TextureImporter ti = AssetImporter.GetAtPath(TexturePath) as TextureImporter;
        if (ti == null)
        {
            AssetDatabase.Refresh();
            ti = AssetImporter.GetAtPath(TexturePath) as TextureImporter;
        }
        if (ti == null)
        {
            EditorUtility.DisplayDialog("Rexy the Trex", "No encuentro la imagen original en: " + TexturePath, "OK");
            return;
        }

        bool changed = false;
        if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; changed = true; }
        if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; changed = true; }
        if (ti.mipmapEnabled) { ti.mipmapEnabled = false; changed = true; }
        if (ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }
        if (ti.filterMode != FilterMode.Bilinear) { ti.filterMode = FilterMode.Bilinear; changed = true; }
        if (ti.maxTextureSize < 2048) { ti.maxTextureSize = 2048; changed = true; }
        if (Mathf.Abs(ti.spritePixelsPerUnit - 100f) > 0.01f) { ti.spritePixelsPerUnit = 100f; changed = true; }
        if (changed) ti.SaveAndReimport();

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(TexturePath);
        if (sprite == null)
        {
            AssetDatabase.ImportAsset(TexturePath, ImportAssetOptions.ForceUpdate);
            sprite = AssetDatabase.LoadAssetAtPath<Sprite>(TexturePath);
        }
        if (sprite == null)
        {
            EditorUtility.DisplayDialog("Rexy the Trex", "Unity no ha podido importar la imagen original como Sprite. Revisa la consola.", "OK");
            return;
        }

        GameObject old = GameObject.Find("Rexy_Jungle_Background_2D");
        if (old != null) Undo.DestroyObjectImmediate(old);

        GameObject go = new GameObject("Rexy_Jungle_Background_2D");
        Undo.RegisterCreatedObjectUndo(go, "Crear fondo original de jungla 2D");
        go.transform.position = cam.transform.position + cam.transform.forward * 50f;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = -32768;
        sr.color = Color.white;
        RexyJungleParallax parallax = go.AddComponent<RexyJungleParallax>();
        parallax.distanceFromCamera = 50f;
        parallax.parallaxX = 0.18f;
        parallax.parallaxY = 0.03f;
        parallax.Initialize(cam);
        Selection.activeGameObject = go;
        EditorUtility.SetDirty(go);
        Debug.Log("Fondo 2D creado usando la imagen ORIGINAL del Skybox de Rexy the Trex.");
        EditorUtility.DisplayDialog("Rexy the Trex", "Fondo original de jungla creado.\n\nSe ha utilizado la franja panorámica de la imagen original (montañas, selva, volcán y cielo). El objeto queda detrás del nivel y sigue a la cámara con parallax suave.", "OK");
    }
}

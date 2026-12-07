using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;

public static class RexyJungleSkyboxBuilder
{
    private const string Root = "Assets/RexyJungleSkybox";
    private const int FaceSize = 512;

    // Unity cannot call GetPixels on imported textures unless Read/Write is enabled.
    // Configure and reimport each source face before loading its pixel data.
    private static Texture2D LoadReadableFace(string faceName)
    {
        string path = Root + "/Faces/" + faceName + ".png";
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
            throw new Exception("No se encuentra el archivo PNG o no tiene TextureImporter: " + path);

        bool changed = false;
        if (!importer.isReadable) { importer.isReadable = true; changed = true; }
        if (importer.textureCompression != TextureImporterCompression.Uncompressed)
        { importer.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }
        if (importer.crunchedCompression) { importer.crunchedCompression = false; changed = true; }
        if (importer.maxTextureSize < FaceSize)
        { importer.maxTextureSize = FaceSize; changed = true; }

        if (changed)
            importer.SaveAndReimport();

        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null)
            throw new Exception("Unity no pudo cargar la textura: " + path);
        if (!texture.isReadable)
            throw new Exception("La textura sigue sin ser legible tras reimportar: " + path + ". Activa Read/Write en sus Import Settings.");
        if (texture.width != FaceSize || texture.height != FaceSize)
            throw new Exception("La cara " + faceName + " debe medir " + FaceSize + "x" + FaceSize + " px, pero mide " + texture.width + "x" + texture.height + ".");

        return texture;
    }

    [MenuItem("Rexy the Trex/Crear Skybox de Jungla")]
    public static void Build()
    {
        try
        {
            // Reimport all six faces as readable, uncompressed textures first.
            Texture2D right = LoadReadableFace("Right");
            Texture2D left  = LoadReadableFace("Left");
            Texture2D up    = LoadReadableFace("Up");
            Texture2D down  = LoadReadableFace("Down");
            Texture2D front = LoadReadableFace("Front");
            Texture2D back  = LoadReadableFace("Back");

            Cubemap cube = new Cubemap(FaceSize, TextureFormat.RGBA32, false);
            cube.SetPixels(right.GetPixels(), CubemapFace.PositiveX);
            cube.SetPixels(left.GetPixels(), CubemapFace.NegativeX);
            cube.SetPixels(up.GetPixels(), CubemapFace.PositiveY);
            cube.SetPixels(down.GetPixels(), CubemapFace.NegativeY);
            cube.SetPixels(front.GetPixels(), CubemapFace.PositiveZ);
            cube.SetPixels(back.GetPixels(), CubemapFace.NegativeZ);
            cube.Apply(false, false);

            string cubePath = Root + "/Rexy_Jungle_Cubemap.cubemap";
            if (AssetDatabase.LoadAssetAtPath<Cubemap>(cubePath) != null)
                AssetDatabase.DeleteAsset(cubePath);
            AssetDatabase.CreateAsset(cube, cubePath);

            Shader shader = Shader.Find("Skybox/Cubemap");
            if (shader == null)
                throw new Exception("No se encuentra el shader Skybox/Cubemap. Comprueba que el pipeline de renderizado lo admite.");

            Material mat = new Material(shader);
            mat.name = "Rexy_Jungle_Skybox";
            mat.SetTexture("_Tex", cube);
            mat.SetFloat("_Exposure", 1.0f);

            string matPath = Root + "/Rexy_Jungle_Skybox.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(matPath) != null)
                AssetDatabase.DeleteAsset(matPath);
            AssetDatabase.CreateAsset(mat, matPath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            RenderSettings.skybox = mat;
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

            Debug.Log("Skybox Rexy Jungle creado y asignado a la escena actual.");
            EditorUtility.DisplayDialog("Rexy the Trex", "Skybox creado correctamente y asignado a la escena actual.\n\nMaterial: Rexy_Jungle_Skybox.mat", "OK");
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            EditorUtility.DisplayDialog("Error al crear el Skybox", ex.Message, "OK");
        }
    }
}

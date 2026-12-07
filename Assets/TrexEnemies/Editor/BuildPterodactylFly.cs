using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using System.IO;
using System.Linq;

public static class BuildPterodactylFly
{
    private const string Root = "Assets/TrexEnemies";
    private const string Frames = Root + "/Frames/Pterodactilo/Fly";
    private const string Animations = Root + "/Animations";
    private const string AnimatorFolder = Root + "/Animator";

    [MenuItem("Rexy the Trex/Build Pterodactyl Fly Animation")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Root))
        {
            Debug.LogError("No encuentro " + Root + ". Copia la carpeta PterodactylSprite_Fly dentro de Assets.");
            return;
        }
        Directory.CreateDirectory(Animations);
        Directory.CreateDirectory(AnimatorFolder);
        AssetDatabase.Refresh();

        var paths = Directory.GetFiles(Frames, "*.png")
            .OrderBy(p => p, System.StringComparer.Ordinal).ToArray();
        foreach (var path in paths)
        {
            var assetPath = path.Replace("\\", "/");
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.spritePixelsPerUnit = 100;
                importer.SaveAndReimport();
            }
        }
        if (paths.Length != 8)
        {
            Debug.LogError("Se esperaban 8 PNG en " + Frames + " y hay " + paths.Length);
            return;
        }
        var sprites = paths.Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p.Replace("\\", "/"))).ToArray();
        if (sprites.Any(s => s == null))
        {
            Debug.LogError("Algún frame no está importado como Sprite. Revisa Texture Type = Sprite (2D and UI).");
            return;
        }

        var clip = new AnimationClip { name = "Ptero_Fly", frameRate = 10f, wrapMode = WrapMode.Loop };
        var keys = new ObjectReferenceKeyframe[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / 10f, value = sprites[i] };
        var binding = new EditorCurveBinding { type = typeof(SpriteRenderer), path = "", propertyName = "m_Sprite" };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        var clipSettings = AnimationUtility.GetAnimationClipSettings(clip);
        clipSettings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, clipSettings);
        AssetDatabase.DeleteAsset(Animations + "/Ptero_Fly.anim");
        AssetDatabase.DeleteAsset(AnimatorFolder + "/Pterodactyl.controller");
        AssetDatabase.CreateAsset(clip, Animations + "/Ptero_Fly.anim");

        var controller = AnimatorController.CreateAnimatorControllerAtPath(AnimatorFolder + "/Pterodactyl.controller");
        var state = controller.layers[0].stateMachine.AddState("Fly");
        state.motion = clip;
        controller.layers[0].stateMachine.defaultState = state;
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = controller;
        Debug.Log("Pterodactyl listo: 8 frames, un clip Fly en bucle y un Animator Controller.");
    }
}

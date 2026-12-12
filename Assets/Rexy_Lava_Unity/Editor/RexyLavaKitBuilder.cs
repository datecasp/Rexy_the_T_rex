#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using System.IO;

public static class RexyLavaKitBuilder
{
    private const string Root = "Assets/Rexy_Lava_Unity";
    private const string Sprites = Root + "/Sprites";
    private const string Frames = Root + "/Animations/LavaBubbles";
    private const string AnimOut = Root + "/Animations/Generated";
    private const string Prefabs = Root + "/Prefabs";
    private const string SourceModules = Root + "/Source/Modulos_Lava_Original.png";
    private const string SourceSpritesheet = Root + "/Animations/LavaBubbles/LavaBubbles_Spritesheet.png";

    [MenuItem("Rexy the Trex/Lava/Build animation and prefabs")]
    public static void Build()
    {
        EnsureFolder(Root);
        EnsureFolder(AnimOut);
        EnsureFolder(Prefabs);

        for (int i = 0; i < 8; i++)
        {
            string framePath = Frames + "/LavaBubble_" + i.ToString("00") + ".png";
            var importer = AssetImporter.GetAtPath(framePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        AssetDatabase.Refresh();

        var clip = new AnimationClip
        {
            name = "Lava_Bubbles_Loop",
            frameRate = 8f,
            wrapMode = WrapMode.Loop
        };

        var keys = new ObjectReferenceKeyframe[8];
        for (int i = 0; i < 8; i++)
        {
            string path = Frames + "/LavaBubble_" + i.ToString("00") + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
                sprite = LoadSpriteSubAsset(SourceSpritesheet, "LavaBubbles_Spritesheet_" + i);

            if (sprite == null)
            {
                Debug.LogError("Missing lava bubble frame " + i + ". Coloca el PNG o recorta la spritesheet de burbujas en ocho sprites.");
                return;
            }

            keys[i] = new ObjectReferenceKeyframe { time = i / 8f, value = sprite };
        }

        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        var clipSettings = AnimationUtility.GetAnimationClipSettings(clip);
        clipSettings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, clipSettings);

        AssetDatabase.DeleteAsset(AnimOut + "/Lava_Bubbles_Loop.anim");
        AssetDatabase.CreateAsset(clip, AnimOut + "/Lava_Bubbles_Loop.anim");

        AssetDatabase.DeleteAsset(AnimOut + "/Lava_Bubbles.controller");
        var controller = AnimatorController.CreateAnimatorControllerAtPath(AnimOut + "/Lava_Bubbles.controller");
        var state = controller.layers[0].stateMachine.AddState("Lava_Bubbles_Loop");
        state.motion = clip;
        controller.layers[0].stateMachine.defaultState = state;

        string[] names = { "Lava_Inicio", "Lava_Intermedio_A", "Lava_Intermedio_B", "Lava_Final" };

        for (int i = 0; i < names.Length; i++)
        {
            string name = names[i];
            var baseSprite = AssetDatabase.LoadAssetAtPath<Sprite>(Sprites + "/" + name + ".png");
            if (baseSprite == null)
                baseSprite = LoadSpriteSubAsset(SourceModules, "Modulos_Lava_Original_" + i);

            if (baseSprite == null)
            {
                Debug.LogError("Missing sprite " + name + ". Recorta Modulos_Lava_Original.jpg como Multiple/2x2.");
                continue;
            }

            var go = new GameObject(name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = baseSprite;
            sr.sortingOrder = 0;

            var bubbles = new GameObject("Burbujas");
            bubbles.transform.SetParent(go.transform, false);

            var bubbleRenderer = bubbles.AddComponent<SpriteRenderer>();
            bubbleRenderer.sortingOrder = 1;
            bubbles.AddComponent<Animator>().runtimeAnimatorController = controller;

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(baseSprite.bounds.size.x * 0.92f, baseSprite.bounds.size.y * 0.28f);
            col.offset = new Vector2(0f, baseSprite.bounds.size.y * 0.27f);

            go.AddComponent<LavaHazard2D>();
            PrefabUtility.SaveAsPrefabAsset(go, Prefabs + "/" + name + ".prefab");
            Object.DestroyImmediate(go);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Rexy Lava Kit", "Animación de burbujas y cuatro prefabs creados.", "OK");
    }

    private static Sprite LoadSpriteSubAsset(string path, string spriteName)
    {
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Sprite sprite && sprite.name == spriteName)
                return sprite;
        }
        return null;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);

        if (!AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);

        AssetDatabase.CreateFolder(parent, name);
    }
}
#endif

using System;
using System.IO;
using System.Linq;
using TMPro;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.NPC;
using UltimaChamada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Editor authoring only: run_script --file AgentScripts/FoundationAssetSetup.cs --entry FoundationAssetSetup.CreateReusableAssets
public static class FoundationAssetSetup
{
    private const string Art = "Assets/Art/Placeholders/";
    private const string DataPath = "Assets/ScriptableObjects/Dialogue/CaioFoundation.asset";

    public static string CreateReusableAssets()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode before authoring assets.");
        foreach (var path in new[] { Art.TrimEnd('/'), "Assets/ScriptableObjects/Dialogue", "Assets/Prefabs/Player", "Assets/Prefabs/NPC", "Assets/Prefabs/Interactables" })
            EnsureFolder(path);
        var sprite = CreateSprite();
        var material = Existing<Material>(Art + "FoundationSprite.mat");
        if (material == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) throw new InvalidOperationException("URP 2D unlit shader is missing.");
            material = new Material(shader) { name = "FoundationSprite" };
            AssetDatabase.CreateAsset(material, Art + "FoundationSprite.mat");
        }
        var data = Existing<DialogueData>(DataPath);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<DialogueData>();
            data.Initialize("Caio", new[] {
                "Tenho a sensação de que deveria estar esperando alguém.",
                "Esta praça parece guardar uma lembrança.",
                "Talvez eu consiga entender isso depois."
            });
            AssetDatabase.CreateAsset(data, DataPath);
        }
        if (TMP_Settings.defaultFontAsset == null) throw new InvalidOperationException("TMP Essentials are required.");

        var previous = SceneManager.GetActiveScene();
        var scratch = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        SceneManager.SetActiveScene(scratch);
        try
        {
            SaveIfMissing("Assets/Prefabs/Player/Player.prefab", () => CreatePlayer(sprite, material));
            SaveIfMissing("Assets/Prefabs/NPC/Caio.prefab", () => {
                var root = Actor("Caio", "Caio", new Color(0.65f, 0.35f, 0.9f), sprite, material);
                Set(root.AddComponent<NpcInteractable>(), "dialogueData", data);
                return root;
            });
            SaveIfMissing("Assets/Prefabs/Interactables/InspectableObject.prefab", () => {
                var root = Actor("InspectableObject", "Objeto", new Color(0.95f, 0.45f, 0.15f), sprite, material);
                Set(root.AddComponent<InspectableObject>(), "spriteRenderer", root.transform.Find("Visual").GetComponent<SpriteRenderer>());
                return root;
            });
            AssetDatabase.SaveAssets();
        }
        finally
        {
            if (previous.IsValid()) SceneManager.SetActiveScene(previous);
            EditorSceneManager.CloseScene(scratch, true);
        }
        return "Created/preserved Square, FoundationSprite, CaioFoundation and Player/Caio/InspectableObject prefabs.";
    }

    private static void EnsureFolder(string path)
    {
        var parts = path.Split('/');
        var parent = parts[0];
        for (var i = 1; i < parts.Length; i++)
        {
            var next = parent + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(parent, parts[i]);
            parent = next;
        }
    }

    private static T Existing<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (File.Exists(path) && asset == null) throw new InvalidOperationException("Existing asset has unexpected type: " + path);
        return asset;
    }

    private static Sprite CreateSprite()
    {
        var path = Art + "Square.png";
        var existing = Existing<Sprite>(path);
        if (existing != null) return existing;
        var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        try
        {
            texture.SetPixels(Enumerable.Repeat(Color.white, 32 * 32).ToArray());
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
        }
        finally { Object.DestroyImmediate(texture); }
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static GameObject Actor(string name, string label, Color color, Sprite sprite, Material material)
    {
        var root = new GameObject(name);
        root.SetActive(false);
        root.AddComponent<BoxCollider2D>().size = Vector2.one * 0.8f;
        var visual = new GameObject("Visual");
        visual.transform.SetParent(root.transform, false);
        visual.transform.localScale = Vector3.one * 0.8f;
        var renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sharedMaterial = material;
        renderer.color = color;
        renderer.sortingOrder = 10;
        var labelObject = new GameObject("Label", typeof(RectTransform));
        labelObject.transform.SetParent(root.transform, false);
        labelObject.transform.localPosition = new Vector3(0, 0.9f);
        ((RectTransform)labelObject.transform).sizeDelta = new Vector2(4f, 0.7f);
        var text = labelObject.AddComponent<TextMeshPro>();
        text.font = TMP_Settings.defaultFontAsset;
        text.text = label;
        text.fontSize = 3.5f;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        text.GetComponent<MeshRenderer>().sortingOrder = 20;
        return root;
    }

    private static GameObject CreatePlayer(Sprite sprite, Material material)
    {
        var root = Actor("Player", "Você", new Color(0.15f, 0.8f, 0.95f), sprite, material);
        var movement = root.AddComponent<PlayerMovement>();
        var body = root.GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 0;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var reader = root.AddComponent<PlayerInputReader>();
        var router = root.AddComponent<FoundationInputRouter>();
        var interaction = root.AddComponent<PlayerInteraction>();
        var point = new GameObject("InteractionPoint");
        point.transform.SetParent(root.transform, false);
        Set(interaction, "interactionPoint", point.transform);
        var serialized = new SerializedObject(interaction);
        serialized.FindProperty("interactionLayers").intValue = 1;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        Set(router, "inputReader", reader);
        Set(router, "movement", movement);
        Set(router, "interaction", interaction);
        var references = AssetDatabase.LoadAllAssetsAtPath("Assets/Settings/FoundationControls.inputactions")
            .OfType<InputActionReference>().Where(r => !r.hideFlags.HasFlag(HideFlags.HideInHierarchy)).ToArray();
        foreach (var pair in new[] { ("moveAction", "Move"), ("interactAction", "Interact"), ("cancelAction", "Cancel") })
            Set(reader, pair.Item1, references.Single(r => r.action.actionMap.name == "Foundation" && r.action.name == pair.Item2));
        return root;
    }

    private static void Set(Object component, string field, Object value)
    {
        var serialized = new SerializedObject(component);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SaveIfMissing(string path, Func<GameObject> create)
    {
        if (Existing<GameObject>(path) != null) return;
        var root = create();
        try
        {
            root.SetActive(true);
            if (PrefabUtility.SaveAsPrefabAsset(root, path) == null) throw new InvalidOperationException("Prefab save failed: " + path);
        }
        finally { Object.DestroyImmediate(root); }
    }
}

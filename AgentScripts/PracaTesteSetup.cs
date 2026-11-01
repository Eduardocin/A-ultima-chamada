using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Editor authoring only: experimental visual test, outside sprite scope (art replacement is planned for sprint 7).
// run_script --file AgentScripts/PracaTesteSetup.cs --entry PracaTesteSetup.ImportSprites
// run_script --file AgentScripts/PracaTesteSetup.cs --entry PracaTesteSetup.CreateScene
public static class PracaTesteSetup
{
    private const string Characters = "Assets/Art/Characters/";
    private const string MapPath = "Assets/Art/Environment/PracaDaFonte.png";
    private const string FoundationPath = "Assets/Scenes/Foundation.unity";
    private const string ScenePath = "Assets/Scenes/PracaTeste.unity";
    private const float MapPpu = 64f;
    private const float CharacterPpu = 256f;
    private static readonly string[] Rows = { "Down", "Left", "Right", "Up" };

    // Initialize missing frames on a grid; retain existing IDs, tight crops and custom pivots on reimport.
    // For new sheets, run compute_sprite_rects.py + ApplySpriteRects.Apply afterwards.
    public static string ImportSprites()
    {
        foreach (var name in new[] { "Caio", "DonaMarta", "Elias", "Helena" })
        {
            var path = Characters + name + ".png";
            var importer = Configure(path, CharacterPpu, SpriteImportMode.Multiple);
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            const int cell = 313;
            var existing = new System.Collections.Generic.List<SpriteRect>(provider.GetSpriteRects());
            var rects = new System.Collections.Generic.List<SpriteRect>();
            for (var row = 0; row < 4; row++)
                for (var col = 0; col < 4; col++)
                {
                    var frameName = $"{name}_{Rows[row]}_{col}";
                    var previous = existing.Find(rect => rect.name == frameName);
                    rects.Add(previous ?? new SpriteRect
                    {
                        name = frameName,
                        spriteID = GUID.Generate(),
                        rect = new Rect(col * cell, texture.height - (row + 1) * cell, cell, cell),
                        alignment = SpriteAlignment.Custom,
                        pivot = new Vector2(0.5f, 0.12f)
                    });
                }
            provider.SetSpriteRects(rects.ToArray());
            provider.Apply();
            importer.SaveAndReimport();
        }
        Configure(MapPath, MapPpu, SpriteImportMode.Single);
        return "Imported 4 character sheets (4x4) and the map.";
    }

    public static string CreateScene()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        if (File.Exists(ScenePath)) return "PracaTeste already exists; delete it to regenerate.";
        for (var i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save the open scene first.");
        if (!AssetDatabase.CopyAsset(FoundationPath, ScenePath)) throw new InvalidOperationException("Copy of Foundation failed.");
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/FoundationSprite.mat");

        var environment = GameObject.Find("Environment").transform;
        for (var i = environment.childCount - 1; i >= 0; i--) Object.DestroyImmediate(environment.GetChild(i).gameObject);

        var map = AssetDatabase.LoadAssetAtPath<Sprite>(MapPath);
        var size = map.bounds.size;
        var background = new GameObject("PracaDaFonte");
        background.transform.SetParent(environment, false);
        var renderer = background.AddComponent<SpriteRenderer>();
        renderer.sprite = map;
        renderer.sharedMaterial = material;
        renderer.sortingOrder = -20;

        var halfW = size.x / 2f;
        var halfH = size.y / 2f;
        Wall(environment, "WestWall", new Vector2(-halfW - 0.25f, 0), new Vector2(0.5f, size.y + 1f));
        Wall(environment, "EastWall", new Vector2(halfW + 0.25f, 0), new Vector2(0.5f, size.y + 1f));
        Wall(environment, "NorthWall", new Vector2(0, halfH + 0.25f), new Vector2(size.x + 1f, 0.5f));
        Wall(environment, "SouthWall", new Vector2(0, -halfH - 0.25f), new Vector2(size.x + 1f, 0.5f));
        var fountain = new GameObject("FountainCollider");
        fountain.transform.SetParent(environment, false);
        fountain.transform.localPosition = new Vector2(0, 0.05f);
        fountain.AddComponent<CircleCollider2D>().radius = 1.7f;

        var player = GameObject.Find("Player");
        player.transform.position = new Vector2(0, -4f);
        SetVisual(player, "Elias", true);
        var caio = GameObject.Find("Caio");
        caio.transform.position = new Vector2(-5f, -0.5f);
        SetVisual(caio, "Caio", true);
        var inspectable = GameObject.Find("InspectableObject");
        inspectable.transform.position = new Vector2(5f, -0.5f);

        AddDecor(environment, "Helena", new Vector2(5f, 3.2f), material);
        AddDecor(environment, "DonaMarta", new Vector2(-6.5f, 3.6f), material);

        var camera = UnityEngine.Camera.main;
        camera.transform.position = new Vector3(0, -4f, -10f);
        camera.orthographicSize = 4.5f;

        if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new InvalidOperationException("Save failed.");
        return ScenePath;
    }

    private static TextureImporter Configure(string path, float ppu, SpriteImportMode mode)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = mode;
        importer.spritePixelsPerUnit = ppu;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.maxTextureSize = 2048;
        importer.SaveAndReimport();
        return importer;
    }

    private static Sprite Frame(string character, string frame)
    {
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(Characters + character + ".png"))
            if (asset is Sprite sprite && sprite.name == $"{character}_{frame}") return sprite;
        throw new InvalidOperationException("Missing sprite " + character + "_" + frame);
    }

    // Scene-level override only: the shared prefabs keep their placeholders.
    private static void SetVisual(GameObject actor, string character, bool hideLabel)
    {
        var visual = actor.transform.Find("Visual");
        visual.GetComponent<SpriteRenderer>().sprite = Frame(character, "Down_0");
        visual.GetComponent<SpriteRenderer>().color = Color.white;
        visual.localScale = Vector3.one;
        visual.localPosition = new Vector3(0, -0.4f, 0);
        PrefabUtility.RecordPrefabInstancePropertyModifications(visual);
        PrefabUtility.RecordPrefabInstancePropertyModifications(visual.GetComponent<SpriteRenderer>());
    }

    private static void AddDecor(Transform parent, string character, Vector2 position, Material material)
    {
        var root = new GameObject(character);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = position;
        var renderer = root.AddComponent<SpriteRenderer>();
        renderer.sprite = Frame(character, "Down_0");
        renderer.sharedMaterial = material;
        renderer.sortingOrder = 10;
        var body = root.AddComponent<BoxCollider2D>();
        body.size = new Vector2(0.6f, 0.4f);
        body.offset = new Vector2(0, 0.05f);
    }

    private static void Wall(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = position;
        root.AddComponent<BoxCollider2D>().size = size;
    }
}

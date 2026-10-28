using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UltimaChamada.Player;

public static class EliasWalkIntegration
{
    const string ScenePath = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
    const string Evidence = "docs/evidence/elias-walk-integration";
    static Scene Current()
    {
        if (EditorApplication.isPlaying) throw new Exception("Integration requires Edit Mode");
        var scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.IsValid() || !scene.isLoaded) throw new Exception("Open the V2 scene first");
        return scene;
    }
    static string Id(UnityEngine.Object value) => value ? GlobalObjectId.GetGlobalObjectIdSlow(value).ToString() : "null";
    public static string Import()
    {
        Current();
        var manifest = JArray.Parse(File.ReadAllText(Evidence + "/import-manifest.json"));
        var factory = new SpriteDataProviderFactories(); factory.Init();
        var report = new JArray();
        foreach (JObject entry in manifest)
        {
            string path = (string)entry["asset"];
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 256;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            if (provider == null) throw new Exception("No sprite provider: " + path);
            provider.InitSpriteEditorDataProvider();
            var capability = provider.GetDataProvider<ISpriteFrameEditCapability>();
            if (capability == null || !capability.GetEditCapability().HasCapability(EEditCapability.EditPivot))
                throw new Exception("EditPivot capability absent; aborted: " + path);
            var rects = provider.GetSpriteRects();
            if (rects.Length != 1) throw new Exception("Expected a single sprite: " + path);
            rects[0].alignment = SpriteAlignment.Custom;
            rects[0].pivot = new Vector2((float)entry["pivot"][0], (float)entry["pivot"][1]);
            provider.SetSpriteRects(rects); provider.Apply(); importer.SaveAndReimport();
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (!sprite || sprite.pixelsPerUnit != 256) throw new Exception("Import failed: " + path);
            report.Add(new JObject { ["asset"] = path, ["guid"] = AssetDatabase.AssetPathToGUID(path),
                ["pivotX"] = sprite.pivot.x, ["pivotY"] = sprite.pivot.y, ["ppu"] = sprite.pixelsPerUnit,
                ["editPivotCapability"] = true });
        }
        File.WriteAllText(Evidence + "/import-result.json", report.ToString());
        return "Imported " + report.Count + " sprites via Editor with verified EditPivot capability";
    }

    public static string Integrate()
    {
        var scene = Current();
        var player = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<PlayerMovement>(true)).Single();
        var renderer = player.GetComponent<SpriteRenderer>();
        var animator = player.GetComponent<SpriteWalkAnimator>();
        if (!animator) animator = Undo.AddComponent<SpriteWalkAnimator>(player.gameObject);
        Undo.RecordObject(animator, "Configure Elias walk");
        var serialized = new SerializedObject(animator);
        serialized.FindProperty("body").objectReferenceValue = player.GetComponent<Rigidbody2D>();
        serialized.FindProperty("targetRenderer").objectReferenceValue = renderer;
        foreach (var direction in new[] { "Down", "Left", "Right", "Up" })
        {
            string prefix = "Assets/Art/Characters/Elias/GeneratedWalk/" + direction + "-";
            var group = serialized.FindProperty(direction.ToLowerInvariant());
            group.FindPropertyRelative("idle").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(prefix + "Idle.png");
            var frames = group.FindPropertyRelative("walk"); frames.arraySize = 4;
            for (int i = 0; i < 4; i++)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(prefix + (i + 1).ToString("00") + ".png");
                if (!sprite) throw new Exception("Missing imported sprite: " + direction);
                frames.GetArrayElementAtIndex(i).objectReferenceValue = sprite;
            }
        }
        serialized.ApplyModifiedProperties();
        Undo.RecordObject(renderer, "Show Elias in V2");
        renderer.drawMode = SpriteDrawMode.Simple;
        renderer.flipX = false; renderer.flipY = false;
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Elias/GeneratedWalk/Down-Idle.png");
        PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
        PrefabUtility.RecordPrefabInstancePropertyModifications(animator);
        EditorUtility.SetDirty(animator);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new Exception("Scene save failed");
        Selection.activeGameObject = player.gameObject;
        return "Elias integrated on existing V2 player; scene saved; shared prefab untouched";
    }
    public static string Snapshot(string name)
    {
        var scene = Current();
        var components = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Component>(true)).Where(c=>c).ToArray();
        var player = components.OfType<PlayerMovement>().Single();
        var all = new JObject();
        foreach (var c in components)
        {
            if (c == player.GetComponent<SpriteRenderer>() || c.GetType().Name == "SpriteWalkAnimator") continue;
            var json = EditorJsonUtility.ToJson(c);
            // Canonicalize live instance references to stable scene/asset identifiers across reloads.
            json = System.Text.RegularExpressions.Regex.Replace(json, "\\{\\\"instanceID\\\":(-?[0-9]+)\\}", match =>
                new JObject { ["globalId"] = Id(EditorUtility.EntityIdToObject((EntityId)int.Parse(match.Groups[1].Value))) }.ToString(Newtonsoft.Json.Formatting.None));
            all[Id(c)] = JObject.Parse(json);
        }
        var result = new JObject { ["scene"] = scene.path, ["dirty"] = scene.isDirty,
            ["player"] = Id(player.gameObject), ["components"] = all, ["transforms"] = components.OfType<Transform>().Count(),
            ["rendererMaterial"] = Id(player.GetComponent<SpriteRenderer>().sharedMaterial) };
        Directory.CreateDirectory(Evidence);
        File.WriteAllText(Evidence + "/" + name + ".json", result.ToString());
        return $"Snapshot {name}: {all.Count} protected components, {result["transforms"]} transforms";
    }

    public static string ValidateFinal()
    {
        var scene = Current();
        if (scene.isDirty && !EditorSceneManager.SaveScene(scene)) throw new Exception("Save failed");
        Snapshot("final");
        var baseline = JObject.Parse(File.ReadAllText(Evidence + "/baseline.json"));
        var final = JObject.Parse(File.ReadAllText(Evidence + "/final.json"));
        if (!JToken.DeepEquals(baseline["components"], final["components"])) throw new Exception("Protected component changed");
        if ((string)baseline["player"] != (string)final["player"]) throw new Exception("Player identity changed");
        if ((string)baseline["rendererMaterial"] != (string)final["rendererMaterial"]) throw new Exception("Material changed");
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
        int missing = all.Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
        if (missing != 0) throw new Exception("Missing scripts: " + missing);
        var player = all.Select(t => t.GetComponent<PlayerMovement>()).Single(c => c);
        var animator = player.GetComponent<SpriteWalkAnimator>();
        if (!animator) throw new Exception("Animator absent");
        var settings = new SerializedObject(animator);
        if (settings.FindProperty("body").objectReferenceValue != player.GetComponent<Rigidbody2D>()
            || settings.FindProperty("targetRenderer").objectReferenceValue != player.GetComponent<SpriteRenderer>())
            throw new Exception("Animator references incorrect");
        int sprites = 0;
        foreach (string direction in new[] { "down", "left", "right", "up" })
        {
            var group = settings.FindProperty(direction);
            if (!group.FindPropertyRelative("idle").objectReferenceValue) throw new Exception("Idle absent");
            sprites++;
            var walk = group.FindPropertyRelative("walk");
            if (walk.arraySize != 4) throw new Exception("Wrong phase count");
            for (int i = 0; i < 4; i++)
            {
                if (!walk.GetArrayElementAtIndex(i).objectReferenceValue) throw new Exception("Frame absent");
                sprites++;
            }
        }
        var fountain = all.Single(t => t.name == "CentralFountain").GetComponent<SpriteRenderer>();
        string fountainPath = AssetDatabase.GetAssetPath(fountain.sprite);
        if (!fountainPath.EndsWith("Before.png")) throw new Exception("Scene must finish Before: " + fountainPath);
        var result = new JObject { ["scene"] = scene.path, ["playing"] = EditorApplication.isPlaying,
            ["dirty"] = scene.isDirty, ["protectedComponentsUnchanged"] = ((JObject)baseline["components"]).Count,
            ["transforms"] = all.Length, ["samePlayer"] = true, ["sameMaterial"] = true,
            ["missingScripts"] = missing, ["spriteReferences"] = sprites, ["fountain"] = fountainPath,
            ["runInBackgroundRestored"] = !Application.runInBackground };
        File.WriteAllText(Evidence + "/final-validation.json", result.ToString());
        Selection.activeGameObject = player.gameObject;
        if (SceneView.lastActiveSceneView)
            SceneView.lastActiveSceneView.Frame(new Bounds(player.transform.position + Vector3.up * .5f, Vector3.one * 4), false);
        return result.ToString();
    }
}

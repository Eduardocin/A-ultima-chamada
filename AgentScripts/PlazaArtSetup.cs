using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

// Authoring only; run through the installed Pipeline's run_script command.
public static class PlazaArtSetup
{
    const string Catalog = "docs/plaza-art-slices.json";
    const string ScenePath = "Assets/Scenes/PlazaArtPrototype.unity";
    const string Evidence = "docs/evidence/plaza-art";
    static JArray Slices() => (JArray)JObject.Parse(File.ReadAllText(Catalog))["slices"];
    static string Hash(byte[] bytes)
    {
        using (var sha = SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
    }

    public static string ExtractCandidates()
    {
        Directory.CreateDirectory(Evidence);
        foreach (JObject s in Slices())
        {
            if ((string)s["decision"] == "rejected") continue;
            var sourceBytes = File.ReadAllBytes((string)s["source"]);
            if (Hash(sourceBytes) != (string)s["sourceSha256"]) throw new InvalidOperationException("Source hash changed");
            if ((string)s["treatmentMode"] == "ai_edit")
            {
                var editedBytes = File.ReadAllBytes((string)s["destination"]);
                if (Hash(editedBytes) != (string)s["derivedSha256"])
                    throw new InvalidOperationException("Edited derivative hash changed: " + s["id"]);
                var edited = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                try
                {
                    if (!ImageConversion.LoadImage(edited, editedBytes)) throw new InvalidOperationException("Invalid edited PNG");
                    WriteReview(edited, (string)s["id"] + "-treated");
                }
                finally { Object.DestroyImmediate(edited); }
                continue; // Edited derivatives are never replaced with the rejected rectangular crop.
            }
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            Texture2D crop = null;
            try
            {
                if (!ImageConversion.LoadImage(source, sourceBytes)) throw new InvalidOperationException("Cannot decode source");
                int x = (int)s["x"], top = (int)s["top"], w = (int)s["width"], h = (int)s["height"];
                if (x < 0 || top < 0 || x + w > source.width || top + h > source.height)
                    throw new InvalidOperationException("Crop outside source: " + s["id"]);
                crop = new Texture2D(w, h, TextureFormat.RGBA32, false);
                crop.SetPixels(source.GetPixels(x, source.height - top - h, w, h));
                crop.Apply();
                var path = (string)s["destination"];
                var bytes = crop.EncodeToPNG();
                if (File.Exists(path) && Hash(File.ReadAllBytes(path)) != Hash(bytes) &&
                    Hash(File.ReadAllBytes(path)) != (string)s["previousDerivedSha256"])
                    throw new InvalidOperationException("Refusing divergent destination: " + path);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                if (!File.Exists(path) || Hash(File.ReadAllBytes(path)) != Hash(bytes)) File.WriteAllBytes(path, bytes);
                WriteReview(crop, (string)s["id"]);
            }
            finally { Object.DestroyImmediate(source); if (crop != null) Object.DestroyImmediate(crop); }
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        return "Extracted candidates without changing source pixels; review panels written to " + Evidence;
    }

    static void WriteReview(Texture2D crop, string name)
    {
        int margin = 12, cell = crop.width + margin * 2;
        var panel = new Texture2D(cell * 3, crop.height + margin * 2, TextureFormat.RGBA32, false);
        var background = new[] { Color.white, Color.black, new Color(0.4f, 0.38f, 0.42f) };
        Texture2D floor = null;
        const string floorPath = "Assets/Art/Environment/Plaza/Terrain/PlazaStoneFloor.png";
        if (File.Exists(floorPath))
        {
            floor = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            ImageConversion.LoadImage(floor, File.ReadAllBytes(floorPath));
        }
        for (int y = 0; y < panel.height; y++) for (int x = 0; x < panel.width; x++)
        {
            int col = x / cell, px = x % cell - margin, py = y - margin;
            Color color = background[col];
            if (col == 2 && floor != null)
            {
                color = floor.GetPixel(x % floor.width, y % floor.height);
                color.a = 1;
            }
            if (px >= 0 && py >= 0 && px < crop.width && py < crop.height)
            {
                var fg = crop.GetPixel(px, py);
                color = fg * fg.a + color * (1 - fg.a);
                color.a = 1;
            }
            panel.SetPixel(x, y, color);
        }
        panel.Apply();
        File.WriteAllBytes(Evidence + "/" + name + "-review.png", panel.EncodeToPNG());
        Object.DestroyImmediate(panel);
        if (floor != null) Object.DestroyImmediate(floor);
        if (name != "PlazaStoneFloor") return;
        var mosaic = new Texture2D(crop.width * 3, crop.height * 3, TextureFormat.RGBA32, false);
        for (int y = 0; y < 3; y++) for (int x = 0; x < 3; x++)
            mosaic.SetPixels(x * crop.width, y * crop.height, crop.width, crop.height, crop.GetPixels());
        mosaic.Apply();
        File.WriteAllBytes(Evidence + "/floor-mosaic.png", mosaic.EncodeToPNG());
        Object.DestroyImmediate(mosaic);
    }

    public static string ConfigureImports()
    {
        foreach (JObject s in Slices().Where(s => (string)s["decision"] == "accepted"))
        {
            string path = (string)s["destination"];
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 2048;
            importer.spritePixelsPerUnit = (float)s["ppu"];
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = new Vector2((float)s["pivotX"], (float)s["pivotY"]);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
        AssetDatabase.SaveAssets();
        return "Configured accepted sprites; GUIDs retained";
    }

    static GameObject Child(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go;
    }

    public static string CreatePrototype()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first");
        for (int i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Open scene has unsaved changes; preserved");
        if (File.Exists(ScenePath)) return "Existing scene preserved. " + ValidatePrototype();
        var accepted = Slices().OfType<JObject>().Where(s => (string)s["decision"] == "accepted").ToArray();
        var floor = accepted.SingleOrDefault(s => (string)s["id"] == "PlazaStoneFloor");
        if (floor == null || accepted.Length < 5) throw new InvalidOperationException("Requires floor and at least two accepted pairs");
        foreach (var s in accepted) if (!AssetDatabase.LoadAssetAtPath<Sprite>((string)s["destination"]))
            throw new InvalidOperationException("Missing sprite: " + s["id"]);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Plaza");
        var grid = Child("Grid", root.transform); grid.AddComponent<Grid>();
        var ground = Child("Ground", grid.transform);
        var map = ground.AddComponent<Tilemap>();
        ground.AddComponent<TilemapRenderer>().sortingOrder = -100;
        string tilePath = "Assets/Art/Environment/Plaza/Terrain/PlazaStoneFloor.asset";
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
        if (!tile)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = AssetDatabase.LoadAssetAtPath<Sprite>((string)floor["destination"]);
            tile.colliderType = Tile.ColliderType.None;
            AssetDatabase.CreateAsset(tile, tilePath);
        }
        var environment = Child("Environment", root.transform);
        for (int side = 0; side < 2; side++)
        {
            float center = side == 0 ? -6f : 6f;
            var group = Child(side == 0 ? "BeforeObjects" : "AfterObjects", environment.transform);
            group.transform.position = new Vector3(center, 0, 0);
            for (int x = -5; x < 5; x++) for (int y = -4; y < 4; y++)
                map.SetTile(new Vector3Int((int)center + x, y, 0), tile);
            foreach (var s in accepted.Where(s => (string)s["id"] != "PlazaStoneFloor"))
            {
                string id = (string)s["id"];
                if (!id.EndsWith(side == 0 ? "Before" : "After")) continue;
                var go = Child(id, group.transform);
                Vector2 pos = id.StartsWith("Cherry") ? new Vector2(-2.4f, 0.1f) :
                    id.StartsWith("PlazaFountain") ? new Vector2(1.2f, -0.1f) :
                    id.StartsWith("PlazaBench") ? new Vector2(-2.2f, -2.6f) : new Vector2(3.3f, -2.4f);
                go.transform.localPosition = pos;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>((string)s["destination"]);
                sr.sortingOrder = 10 - Mathf.RoundToInt(pos.y * 10);
            }
            Label(side == 0 ? "ANTES" : "DEPOIS", new Vector3(center, 4.65f, 0), root.transform, 0.13f);
            Label("REFERÊNCIA DE ESCALA: 1 m", new Vector3(center, -4.7f, 0), root.transform, 0.055f);
            ScaleReference(group.transform);
        }
        var camera = new GameObject("PlazaArtCamera").AddComponent<Camera>();
        camera.tag = "MainCamera"; camera.orthographic = true; camera.orthographicSize = 8.5f;
        camera.transform.position = new Vector3(0, 0, -10);
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.055f, 0.06f, 0.085f);
        camera.gameObject.AddComponent<AudioListener>();
        if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("Scene save failed");
        AssetDatabase.SaveAssets();
        return ValidatePrototype();
    }

    static void ScaleReference(Transform parent)
    {
        const string materialPath = "Assets/Art/Environment/Plaza/PlazaScaleReference.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (!material)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (!shader) throw new InvalidOperationException("URP unlit shader not found");
            material = new Material(shader);
            material.SetColor("_BaseColor", Color.white);
            AssetDatabase.CreateAsset(material, materialPath);
        }
        var marker = Child("ScaleReference_1m", parent);
        marker.transform.localPosition = new Vector3(0, -2.8f, -0.1f);
        string[] names = { "Head", "Torso", "LeftLeg", "RightLeg" };
        Vector2[] sizes = { new Vector2(.22f,.22f), new Vector2(.32f,.45f), new Vector2(.12f,.35f), new Vector2(.12f,.35f) };
        Vector2[] positions = { new Vector2(0,.39f), new Vector2(0,.055f), new Vector2(-.09f,-.325f), new Vector2(.09f,-.325f) };
        for (int i = 0; i < names.Length; i++)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Quad);
            part.name = names[i]; part.transform.SetParent(marker.transform, false);
            part.transform.localPosition = positions[i];
            part.transform.localScale = new Vector3(sizes[i].x, sizes[i].y, 1);
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
        }
    }

    // Explicit migration for the prototype created in this run. Never runs automatically.
    public static string RefinePresentation()
    {
        if (SceneManager.GetActiveScene().path != ScenePath || SceneManager.GetActiveScene().isDirty || EditorApplication.isPlaying)
            throw new InvalidOperationException("Expected saved prototype in Edit Mode");
        foreach (string groupName in new[] { "BeforeObjects", "AfterObjects" })
        {
            var group = GameObject.Find("Plaza/Environment/" + groupName).transform;
            var existing = group.Find("ScaleReference_1m");
            if (existing) Object.DestroyImmediate(existing.gameObject);
            ScaleReference(group);
        }
        Camera.main.orthographicSize = 8.5f;
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        return ValidatePrototype();
    }

    static void Label(string text, Vector3 position, Transform parent, float size)
    {
        var go = Child(text, parent); go.transform.position = position;
        var tm = go.AddComponent<TextMesh>(); tm.text = text; tm.fontSize = 64; tm.characterSize = size;
        tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center;
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.font = font; go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
    }

    public static string IntegrateTreatedTrees()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || scene.isDirty || EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Expected saved prototype in Edit Mode; no changes applied");
        var trees = Slices().OfType<JObject>().Where(s => ((string)s["id"]).StartsWith("CherryTree") &&
            (string)s["decision"] == "accepted" && (string)s["treatmentMode"] == "ai_edit").ToArray();
        if (trees.Length != 2) throw new InvalidOperationException("Requires two reviewed treated trees");
        // Validate every dependency before touching the scene.
        foreach (var tree in trees)
        {
            string parentPath = "Plaza/Environment/" + (((string)tree["id"]).EndsWith("Before") ? "BeforeObjects" : "AfterObjects");
            var parent = GameObject.Find(parentPath);
            if (!parent || !AssetDatabase.LoadAssetAtPath<Sprite>((string)tree["destination"]))
                throw new InvalidOperationException("Missing tree parent or imported sprite");
            if (parent.GetComponentsInChildren<Transform>(true).Count(t => t.name == (string)tree["id"]) > 1)
                throw new InvalidOperationException("Duplicate tree objects; preserved for review");
        }
        foreach (var tree in trees)
        {
            string id = (string)tree["id"];
            var parent = GameObject.Find("Plaza/Environment/" + (id.EndsWith("Before") ? "BeforeObjects" : "AfterObjects")).transform;
            var existing = parent.Find(id);
            var go = existing ? existing.gameObject : Child(id, parent);
            go.transform.localPosition = new Vector3(-2.4f, 0.1f, 0);
            go.transform.localScale = Vector3.one;
            var renderer = go.GetComponent<SpriteRenderer>();
            if (!renderer) renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>((string)tree["destination"]);
            renderer.sortingOrder = 9;
        }
        if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Tree scene save failed");
        return ValidatePrototype();
    }

    public static string ValidatePrototype()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath) throw new InvalidOperationException("Prototype is not active");
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
        foreach (var t in all)
            if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) != 0)
                throw new InvalidOperationException("Missing script on " + t.name);
        var sprites = all.Select(t => t.GetComponent<SpriteRenderer>()).Where(s => s != null).ToArray();
        int expected = Slices().Count(s => (string)s["decision"] == "accepted") - 1;
        if (sprites.Length != expected || sprites.Any(s => s.sprite == null)) throw new InvalidOperationException("Missing or unexpected sprites");
        var map = all.Select(t => t.GetComponent<Tilemap>()).FirstOrDefault(t => t != null);
        if (!map || map.GetUsedTilesCount() != 1 || map.GetComponent<TilemapRenderer>() == null)
            throw new InvalidOperationException("Invalid floor");
        if (all.Count(t => t.GetComponent<Camera>() != null) != 1) throw new InvalidOperationException("Expected one camera");
        foreach (JObject s in Slices().Where(s => (string)s["decision"] == "accepted"))
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath((string)s["destination"]);
            if (!importer || importer.filterMode != FilterMode.Point || importer.mipmapEnabled ||
                importer.textureCompression != TextureImporterCompression.Uncompressed ||
                !Mathf.Approximately(importer.spritePixelsPerUnit, (float)s["ppu"]))
                throw new InvalidOperationException("Invalid importer: " + s["id"]);
        }
        return $"PASS: {sprites.Length} object sprites, floor Tilemap, camera, importers, no missing scripts. Visual review still required.";
    }
}

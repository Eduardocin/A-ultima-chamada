using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using UltimaChamada.World;
using Object = UnityEngine.Object;

public static class VillageDressing
{
    const string ScenePath = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
    const string Evidence = "docs/evidence/village-dressing";
    const string Work = "Logs/VillageDressing";
    const string RootPath = "Plaza/Environment/VillageDressing";
    const string Art = "Assets/Art/Environment/Plaza/VillageDressing";
    const string Sheet = "Assets/Art/Environment/Plaza/Source/ChatGPT Image Oct 22, 2026, 06_00_36 PM-2.png";
    static void Require(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
    static Scene Scene() => SceneManager.GetSceneByPath(ScenePath);
    static GameObject Plaza() => Scene().GetRootGameObjects().Single(g => g.name == "Plaza");
    static SpriteRenderer Fountain() => Plaza().transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>();
    static string Hash(string path) { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", ""); }
    static JObject Snapshot()
    {
        var result = new JObject();
        foreach (var root in Scene().GetRootGameObjects()) foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            string path = AnimationUtility.CalculateTransformPath(t, null);
            if (path == RootPath || path.StartsWith(RootPath + "/")) continue;
            var components = new JArray();
            foreach (var component in t.GetComponents<Component>())
            {
                Require(component, "Missing script before dressing: " + path);
                components.Add(new JObject { ["type"] = component.GetType().FullName, ["json"] = EditorJsonUtility.ToJson(component) });
            }
            result[path] = new JObject { ["active"] = t.gameObject.activeSelf, ["layer"] = t.gameObject.layer, ["components"] = components };
        }
        return result;
    }
    public static string Inspect()
    {
        Require(Scene().isLoaded, "Current V2 must be loaded");
        var source = Fountain(); var poles = Plaza().GetComponentsInChildren<SpriteRenderer>(true).Where(r => AssetDatabase.GetAssetPath(r.sprite).Contains("StreetLamp")).ToArray();
        return new JObject { ["scene"] = ScenePath, ["playing"] = EditorApplication.isPlaying, ["dirty"] = Scene().isDirty,
            ["fountainPosition"] = source.transform.position.ToString("R"), ["fountainSprite"] = AssetDatabase.GetAssetPath(source.sprite), ["fountainBounds"] = source.bounds.ToString(),
            ["sourceMaterial"] = AssetDatabase.GetAssetPath(source.sharedMaterial), ["poleCount"] = poles.Length,
            ["poles"] = new JArray(poles.Select(r => new JObject { ["path"] = AnimationUtility.CalculateTransformPath(r.transform, null), ["position"] = r.transform.position.ToString("R"), ["material"] = AssetDatabase.GetAssetPath(r.sharedMaterial) })) }.ToString();
    }
    public static string Backup()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode && Scene().isLoaded, "Loaded current V2 in EditMode required");
        Directory.CreateDirectory(Evidence); Directory.CreateDirectory(Work); Require(!File.Exists(Work + "/baseline.json"), "Existing village baseline preserved");
        string backup = File.ReadAllLines(Work + "/session-backup.txt")[0]; Require(File.Exists(backup), "Initial dirty scene backup absent");
        var snapshot = Snapshot(); File.WriteAllText(Work + "/baseline.json", snapshot.ToString());
        var protectedFiles = new JArray();
        var paths = Directory.GetFiles("Assets/Art", "*", SearchOption.AllDirectories).Concat(new[] { "ProjectSettings/ProjectSettings.asset", "ProjectSettings/EditorBuildSettings.asset", "Packages/manifest.json", "Packages/packages-lock.json", "Assets/Settings/Renderer2D.asset" });
        foreach (string path in paths) protectedFiles.Add(new JObject { ["path"] = path.Replace('\\', '/'), ["sha256"] = Hash(path) });
        var record = new JObject { ["backup"] = backup, ["originalDirty"] = Scene().isDirty, ["objects"] = snapshot.Count, ["baselineSnapshot"] = Work + "/baseline.json", ["snapshotSha256"] = Hash(Work + "/baseline.json"), ["protectedFiles"] = protectedFiles, ["inspection"] = JObject.Parse(Inspect()) };
        Require(EditorSceneManager.SaveScene(Scene(), ScenePath), "Cannot preserve current edited scene to its source path");
        record["sourceSceneSha256"] = Hash(ScenePath); File.WriteAllText(Evidence + "/baseline.json", record.ToString());
        return "Current edited V2 preserved and saved: " + snapshot.Count + " original objects; " + protectedFiles.Count + " file hashes; " + backup;
    }
    static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int split = path.LastIndexOf('/'); Folder(path.Substring(0, split)); AssetDatabase.CreateFolder(path.Substring(0, split), path.Substring(split + 1));
    }
    static void ImportSprite(string path, float ppu, Vector2 pivot)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path); importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single; importer.spritePixelsPerUnit = ppu; importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed; importer.alphaIsTransparency = true;
        var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings); settings.spriteAlignment = (int)SpriteAlignment.Custom; settings.spritePivot = pivot; settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings); importer.SaveAndReimport();
    }
    static JObject CopySprite(string name, string state, string source)
    {
        string destination = Art + "/" + state + "/" + name + ".png"; Require(!File.Exists(destination), "Existing derivative preserved: " + destination);
        Require(AssetDatabase.CopyAsset(source, destination), "Cannot copy accepted art");
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(source);
        ImportSprite(destination, sprite.pixelsPerUnit, sprite.pivot / sprite.rect.size);
        return new JObject { ["id"] = name, ["state"] = state, ["source"] = source, ["destination"] = destination, ["treatment"] = "Copy of accepted derivative; original unchanged", ["sha256"] = Hash(destination) };
    }
    static JObject CropSprite(string name, int x, int top, int width, int height, float worldWidth)
    {
        string destination = Art + "/After/" + name + ".png"; Require(!File.Exists(destination), "Existing derivative preserved");
        var sheet = new Texture2D(2, 2, TextureFormat.RGBA32, false); var crop = new Texture2D(width, height, TextureFormat.RGBA32, false);
        try
        {
            Require(sheet.LoadImage(File.ReadAllBytes(Sheet)), "Cannot decode source sheet");
            var pixels = sheet.GetPixels(x, sheet.height - top - height, width, height); int cleared = 0;
            for (int i = 0; i < pixels.Length; i++) if (pixels[i].a > 0 && pixels[i].a <= 64f / 255f) { pixels[i].a = 0; cleared++; }
            crop.SetPixels(pixels); crop.Apply(); File.WriteAllBytes(destination, crop.EncodeToPNG());
            ImportSprite(destination, width / worldWidth, new Vector2(.5f, .08f));
            return new JObject { ["id"] = name, ["state"] = "After", ["source"] = Sheet, ["sourceSha256"] = Hash(Sheet), ["x"] = x, ["top"] = top, ["width"] = width, ["height"] = height,
                ["destination"] = destination, ["treatment"] = "Literal crop, RGB unchanged; alpha<=64 cleared only in derivative", ["clearedPixels"] = cleared, ["sha256"] = Hash(destination) };
        }
        finally { Object.DestroyImmediate(sheet); Object.DestroyImmediate(crop); }
    }
    public static string BuildAssets()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required"); Folder(Art + "/Before"); Folder(Art + "/After");
        var rows = new JArray();
        foreach (string state in new[] { "Before", "After" }) rows.Add(CopySprite("FloweringShrub", state, "Assets/Art/Environment/AuroraTerrainV2/" + state + "/Shrubs/Shrub_00.png"));
        rows.Add(CopySprite("FlowerPlanter", "Before", "Assets/Art/Environment/Plaza/Vegetation/PlazaDryPlanterBefore.png"));
        rows.Add(CopySprite("FlowerUrn", "Before", "Assets/Art/Environment/Plaza/Vegetation/PlazaDryUrnBefore.png"));
        float planterWidth = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/Before/FlowerPlanter.png").bounds.size.x;
        float urnWidth = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/Before/FlowerUrn.png").bounds.size.x;
        rows.Add(CropSprite("FlowerPlanter", 494, 585, 126, 101, planterWidth)); rows.Add(CropSprite("FlowerUrn", 830, 582, 98, 114, urnWidth));
        File.WriteAllText("docs/village-dressing-assets.json", new JObject { ["status"] = "candidates-for-in-context-review", ["families"] = 3, ["pixellabGenerations"] = 0, ["assets"] = rows }.ToString());
        return "Three Before/After candidate families created; zero PixelLab generations; review derivatives before integration";
    }
    public static string PromoteAssets()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required");
        Directory.CreateDirectory(Evidence + "/asset-review");
        foreach (string name in new[] { "FlowerPlanter", "FlowerUrn" }) File.Copy(Art + "/After/" + name + ".png", Evidence + "/asset-review/rejected-atlas-" + name + ".png", true);
        string destination = Art + "/After/FlowerPlanter.png"; File.Copy(Work + "/FlowerPlanterAfter.png", destination, true);
        var before = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/Before/FlowerPlanter.png");
        ImportSprite(destination, before.pixelsPerUnit, before.pivot / before.rect.size);
        foreach (string state in new[] { "Before", "After" }) Require(AssetDatabase.DeleteAsset(Art + "/" + state + "/FlowerUrn.png"), "Own rejected candidate cleanup failed");
        var manifest = JObject.Parse(File.ReadAllText("docs/village-dressing-assets.json"));
        var rows = (JArray)manifest["assets"];
        foreach (var row in rows.ToArray())
        {
            if ((string)row["id"] == "FlowerUrn") { rows.Remove(row); continue; }
            row["decision"] = "accepted-for-context-review";
            if ((string)row["id"] == "FlowerPlanter" && (string)row["state"] == "After")
            {
                row["source"] = Art + "/Before/FlowerPlanter.png"; row["sourceSha256"] = Hash((string)row["source"]);
                row["treatment"] = "PixelLab edit_image_pixen; restored foliage and flowers, masonry/support retained; no postprocessing";
                row["jobId"] = "cba51820-7a0a-42e5-b2f6-da7bcba21aee"; row["generations"] = 1;
                row["sha256"] = Hash(destination); row["width"] = 128; row["height"] = 96;
            }
        }
        manifest["families"] = 2; manifest["pixellabGenerations"] = 1; manifest["status"] = "two-clean-paired-families-ready-for-context";
        File.WriteAllText("docs/village-dressing-assets.json", manifest.ToString());
        return "Accepted existing flowering shrub + clean PixelLab planter pair; 1/20 object generations; character reserve untouched";
    }
    static Vector2 Point(JToken p) => new Vector2((float)p["x"], (float)p["y"]);
    static IEnumerable<Vector2> RoutePoints()
    {
        foreach (var route in JObject.Parse(File.ReadAllText("docs/plaza-level-design-layout.json"))["routes"])
        {
            var points = route["points"].Select(Point).ToArray();
            for (int i = 1; i < points.Length; i++)
            {
                int count = Mathf.CeilToInt(Vector2.Distance(points[i - 1], points[i]) / .5f);
                for (int j = 0; j <= count; j++) yield return Vector2.Lerp(points[i - 1], points[i], count == 0 ? 0 : (float)j / count);
            }
        }
    }
    static bool Clear(Vector2 point, Vector2 size)
    {
        var hits = new Collider2D[64]; int count = Scene().GetPhysicsScene2D().OverlapBox(point, size, 0, ContactFilter2D.noFilter, hits);
        return !hits.Take(count).Any(c => c && !c.isTrigger && !c.GetComponentInParent<UltimaChamada.Player.PlayerMovement>());
    }
    static float[] Values(Vector3 v) => new[] { v.x, v.y, v.z };
    static JObject OriginalLayout()
    {
        var originals = new JArray();
        foreach (var root in Scene().GetRootGameObjects()) foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            var q = t.localRotation;
            originals.Add(new JObject { ["path"] = AnimationUtility.CalculateTransformPath(t, null), ["position"] = new JArray(Values(t.localPosition)), ["rotation"] = new JArray(q.x, q.y, q.z, q.w), ["scale"] = new JArray(Values(t.localScale)),
                ["materials"] = new JArray(t.GetComponents<Renderer>().SelectMany(r => r.sharedMaterials).Select(AssetDatabase.GetAssetPath)), ["colliders"] = new JArray(t.GetComponents<Collider2D>().Select(c => EditorJsonUtility.ToJson(c))) });
        }
        Physics2D.SyncTransforms(); var samples = RoutePoints().Distinct().ToArray();
        var clear = samples.Where(p => Clear(p, Vector2.one * 1.999f)).ToArray(); var blocked = samples.Except(clear).ToArray();
        return new JObject { ["originals"] = originals, ["originalPoleCount"] = (int)JObject.Parse(File.ReadAllText(Evidence + "/baseline.json"))["inspection"]["poleCount"], ["originalColliderCount"] = Plaza().GetComponentsInChildren<Collider2D>(true).Length,
            ["clearRouteSamples"] = new JArray(clear.Select(p => new JObject { ["x"] = p.x, ["y"] = p.y })), ["preexistingBlockedRouteSamples"] = new JArray(blocked.Select(p => new JObject { ["x"] = p.x, ["y"] = p.y })),
            ["baselineRouteNote"] = "Current user layout: blocked legacy samples reported, never reset; regression checks formerly clear2x2 samples", ["newPoles"] = 0 };
    }
    static void CapturePresentationBaseline()
    {
        var sprites = new JArray(Plaza().GetComponentsInChildren<SpriteRenderer>(true).Select(r => new JObject { ["path"] = AnimationUtility.CalculateTransformPath(r.transform, null), ["sprite"] = AssetDatabase.GetAssetPath(r.sprite), ["order"] = r.sortingOrder }));
        var tiles = new JArray();
        foreach (var map in Plaza().GetComponentsInChildren<Tilemap>(true)) foreach (var p in map.cellBounds.allPositionsWithin)
        {
            var tile = map.GetTile(p); if (!tile) continue; var c = map.GetColor(p);
            tiles.Add(new JObject { ["map"] = AnimationUtility.CalculateTransformPath(map.transform, null), ["x"] = p.x, ["y"] = p.y, ["z"] = p.z, ["tile"] = AssetDatabase.GetAssetPath(tile), ["color"] = new JArray(c.r, c.g, c.b, c.a) });
        }
        File.WriteAllText(Work + "/presentation-baseline.json", new JObject { ["sprites"] = sprites, ["tiles"] = tiles }.ToString());
    }
    static Sprite Sprite(string family, string state) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/" + state + "/" + family + ".png");
    static GameObject Child(Transform parent, string name, Vector3 position)
    { var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.position = position; return go; }
    static void Depth(SpriteRenderer renderer, Transform support, int priority)
    {
        var depth = renderer.gameObject.AddComponent<WorldDepthOrder>(); var so = new SerializedObject(depth);
        so.FindProperty("feetAnchor").objectReferenceValue = support; so.FindProperty("targetRenderer").objectReferenceValue = renderer; so.FindProperty("tiePriority").intValue = priority; so.ApplyModifiedPropertiesWithoutUndo();
        renderer.sortingOrder = WorldDepthOrder.CalculateOrder(support.position.y, priority);
    }
    static string Prefab(string family, bool solid)
    {
        string path = "Assets/Prefabs/Environment/VillageDressing/" + family + ".prefab";
        Require(!File.Exists(path), "Existing village prefab preserved: " + path); var preview = EditorSceneManager.NewPreviewScene(); var go = new GameObject(family); SceneManager.MoveGameObjectToScene(go, preview);
        try
        {
            var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = Sprite(family, "Before"); Require(sr.sprite, "Accepted sprite absent"); sr.sharedMaterial = Fountain().sharedMaterial; Depth(sr, go.transform, 1);
            if (solid) { var box = go.AddComponent<BoxCollider2D>(); box.size = new Vector2(1.1f, .24f); box.offset = new Vector2(0, .08f); }
            Require(PrefabUtility.SaveAsPrefabAsset(go, path), "Prefab save failed");
        }
        finally { EditorSceneManager.ClosePreviewScene(preview); }
        return path;
    }
    static VillageDecorPresentation.Binding Decor(Transform root, string family, string prefab, string name, Vector2 position, float scale)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefab), root); go.name = name; go.transform.position = position; go.transform.localScale = Vector3.one * scale;
        var sr = go.GetComponent<SpriteRenderer>(); sr.sortingOrder = WorldDepthOrder.CalculateOrder(position.y, 1);
        return new VillageDecorPresentation.Binding { renderer = sr, before = Sprite(family, "Before"), after = Sprite(family, "After") };
    }
    static Light2D LampLight(Transform support)
    {
        var go = Child(support, "VillageLight", support.position + new Vector3(0, .25f, 0)); go.SetActive(false);
        var light = go.AddComponent<Light2D>(); light.lightType = Light2D.LightType.Point; light.blendStyleIndex = 1;
        light.color = new Color(1f, .66f, .3f); light.intensity = .28f; light.pointLightInnerRadius = .3f; light.pointLightOuterRadius = 3.2f; light.falloffIntensity = .7f; light.shadowsEnabled = false;
        light.targetSortingLayers = SortingLayer.layers.Select(l => l.id).ToArray(); light.enabled = false; go.SetActive(true); return light;
    }
    static void BindPresenter(VillageDecorPresentation presenter, List<VillageDecorPresentation.Binding> bindings)
    {
        var so = new SerializedObject(presenter); so.FindProperty("sourceRenderer").objectReferenceValue = Fountain();
        so.FindProperty("afterSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png");
        var field = so.FindProperty("bindings"); field.arraySize = bindings.Count;
        for (int i = 0; i < bindings.Count; i++)
        { var p = field.GetArrayElementAtIndex(i); p.FindPropertyRelative("renderer").objectReferenceValue = bindings[i].renderer; p.FindPropertyRelative("before").objectReferenceValue = bindings[i].before; p.FindPropertyRelative("after").objectReferenceValue = bindings[i].after; p.FindPropertyRelative("light").objectReferenceValue = bindings[i].light; }
        so.ApplyModifiedPropertiesWithoutUndo(); presenter.RefreshPresentation();
    }
    public static string CheckPreserved()
    {
        var baseline = JObject.Parse(File.ReadAllText(Work + "/baseline.json")); var current = Snapshot();
        // Unity reuses/reindexes internal caches after SetTile, including unused colors/assets.
        // Compare every USED tile/sprite/matrix/color and flag, rather than those cache slots.
        foreach (var set in new[] { baseline, current }) foreach (var row in set.Properties()) foreach (var component in row.Value["components"])
        {
            if ((string)component["type"] != "UnityEngine.Tilemaps.Tilemap") continue;
            var json = JObject.Parse((string)component["json"]); var map = (JObject)json["Tilemap"];
            var arrays = new[] { "m_TileAssetArray", "m_TileSpriteArray", "m_TileMatrixArray", "m_TileColorArray" };
            var indices = new[] { "m_TileIndex", "m_TileSpriteIndex", "m_TileMatrixIndex", "m_TileColorIndex" };
            foreach (var tile in map["m_Tiles"])
                for (int i = 0; i < arrays.Length; i++)
                { int index = (int)tile["second"][indices[i]]; tile["second"][indices[i]] = index == 65535 ? JValue.CreateNull() : map[arrays[i]][index]["m_Data"].DeepClone(); }
            foreach (string array in arrays) map.Remove(array);
            component["json"] = json.ToString(Newtonsoft.Json.Formatting.None);
        }
        var changed = baseline.Properties().Where(p => !JToken.DeepEquals(p.Value, current[p.Name])).Select(p => p.Name).ToArray();
        if (changed.Length > 0) File.WriteAllText(Work + "/preservation-differences.json", new JObject(changed.Select(p => new JProperty(p, new JObject { ["before"] = baseline[p], ["current"] = current[p] }))).ToString());
        Require(changed.Length == 0, "Original content changed: " + string.Join(", ", changed.Take(5)));
        var record = JObject.Parse(File.ReadAllText(Evidence + "/baseline.json"));
        foreach (var file in record["protectedFiles"]) Require(Hash((string)file["path"]) == (string)file["sha256"], "Protected file changed: " + file["path"]);
        return "PASS: " + baseline.Count + " original objects and " + record["protectedFiles"].Count() + " file hashes preserved";
    }
    public static string RefineFountainBorders()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required"); CheckPreserved();
        foreach (string state in new[] { "Before", "After" })
        {
            string path = Art + "/" + state + "/FlowerBedBase.png"; Require(!File.Exists(path), "Existing border derivative preserved");
            var input = new Texture2D(2, 2); var crop = new Texture2D(128, 48, TextureFormat.RGBA32, false);
            try { input.LoadImage(File.ReadAllBytes(Art + "/" + state + "/FlowerPlanter.png")); crop.SetPixels(input.GetPixels(0, 0, 128, 48)); crop.Apply(); File.WriteAllBytes(path, crop.EncodeToPNG()); ImportSprite(path, 100, new Vector2(.5f, .1f)); }
            finally { Object.DestroyImmediate(input); Object.DestroyImmediate(crop); }
        }
        var root = Plaza().transform.Find("Environment/VillageDressing"); var presenter = root.GetComponent<VillageDecorPresentation>(); var so = new SerializedObject(presenter); var entries = so.FindProperty("bindings");
        var bindings = new List<VillageDecorPresentation.Binding>();
        for (int i = 0; i < entries.arraySize; i++)
        { var p = entries.GetArrayElementAtIndex(i); bindings.Add(new VillageDecorPresentation.Binding { renderer = (SpriteRenderer)p.FindPropertyRelative("renderer").objectReferenceValue, before = (Sprite)p.FindPropertyRelative("before").objectReferenceValue, after = (Sprite)p.FindPropertyRelative("after").objectReferenceValue, light = (Light2D)p.FindPropertyRelative("light").objectReferenceValue }); }
        var center = Fountain().bounds.center; int index = 0; var layout = JObject.Parse(File.ReadAllText("docs/village-dressing-layout.json")); var placements = layout["placements"].Where(p => (string)p["kind"] == "fountain-flower").ToArray();
        foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>().Where(r => r.name.StartsWith("FountainFlowers")).OrderBy(r => int.Parse(r.name.Substring("FountainFlowers".Length))))
        {
            int quadrant = index / 5, angle = new[] { 32, 39, 46, 53, 60 }[index % 5]; float radians = (quadrant * 90 + angle) * Mathf.Deg2Rad;
            var p = new Vector2(center.x + 3.8f * Mathf.Cos(radians), center.y + 3.1f * Mathf.Sin(radians) - (quadrant >= 2 ? .35f : 0)); sr.transform.position = p;
            sr.sortingOrder = WorldDepthOrder.CalculateOrder(p.y, 1); placements[index]["x"] = p.x; placements[index]["y"] = p.y;
            var go = Child(sr.transform, "LowStoneBed", sr.transform.position); var bed = go.AddComponent<SpriteRenderer>(); bed.sprite = Sprite("FlowerBedBase", "Before"); bed.sharedMaterial = Fountain().sharedMaterial;
            Depth(bed, sr.transform, 0); bindings.Add(new VillageDecorPresentation.Binding { renderer = bed, before = Sprite("FlowerBedBase", "Before"), after = Sprite("FlowerBedBase", "After") }); index++;
        }
        BindPresenter(presenter, bindings); layout["lowStoneBeds"] = index; File.WriteAllText("docs/village-dressing-layout.json", layout.ToString());
        var assets = JObject.Parse(File.ReadAllText("docs/village-dressing-assets.json"));
        foreach (string state in new[] { "Before", "After" }) ((JArray)assets["assets"]).Add(new JObject { ["id"] = "FlowerBedBase", ["state"] = state, ["source"] = Art + "/" + state + "/FlowerPlanter.png", ["destination"] = Art + "/" + state + "/FlowerBedBase.png", ["treatment"] = "Lower128x48 crop of own accepted planter masonry; coherent low support under floral arcs", ["decision"] = "accepted-for-context-review" });
        File.WriteAllText("docs/village-dressing-assets.json", assets.ToString());
        string preserved = CheckPreserved(); Require(EditorSceneManager.SaveScene(Scene(), ScenePath), "Save Before failed"); var report = JObject.Parse(File.ReadAllText(Evidence + "/integration.json")); report["lowStoneBeds"] = index; report["sceneSha256"] = Hash(ScenePath); File.WriteAllText(Evidence + "/integration.json", report.ToString());
        return "Refined20 floral supports closer to source, no added collision; " + preserved;
    }
    public static string Integrate()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required"); Require(!Plaza().transform.Find("Environment/VillageDressing"), "Existing village dressing preserved"); CheckPreserved();
        var layout = OriginalLayout(); CapturePresentationBaseline(); Folder("Assets/Prefabs/Environment/VillageDressing");
        string shrubPrefab = Prefab("FloweringShrub", false), planterPrefab = Prefab("FlowerPlanter", true);
        var root = Child(Plaza().transform.Find("Environment"), "VillageDressing", Vector3.zero); var foliage = Child(root.transform, "FloralBorders", Vector3.zero).transform;
        var pots = Child(root.transform, "Planters", Vector3.zero).transform; var polesRoot = Child(root.transform, "FountainLamps", Vector3.zero).transform;
        var bindings = new List<VillageDecorPresentation.Binding>(); var placement = new JArray();
        int shrubs = 0, planters = 0, newPoles = 0; var fountainCenter = Fountain().bounds.center;
        // Keep the existing cardinal paths open, with floral arcs between them.
        foreach (int quadrant in new[] { 0, 1, 2, 3 }) foreach (int angle in new[] { 32, 39, 46, 53, 60 })
        {
            float radians = (quadrant * 90 + angle) * Mathf.Deg2Rad;
            var p = new Vector2(fountainCenter.x + 4.65f * Mathf.Cos(radians), fountainCenter.y + 3.7f * Mathf.Sin(radians));
            bindings.Add(Decor(foliage, "FloweringShrub", shrubPrefab, "FountainFlowers" + shrubs++, p, .7f));
            placement.Add(new JObject { ["kind"] = "fountain-flower", ["x"] = p.x, ["y"] = p.y });
        }
        var ground = Plaza().transform.Find("Grid/TerrainV2Ground").GetComponent<Tilemap>(); var green = new HashSet<Vector3Int>();
        foreach (var cell in ground.cellBounds.allPositionsWithin) if (ground.GetTile(cell) && AssetDatabase.GetAssetPath(ground.GetTile(cell)).Contains("Grass")) green.Add(cell);
        int garden = 0;
        foreach (var cell in green.OrderBy(c => c.x).ThenBy(c => c.y))
        {
            bool edge = new[] { Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right }.Any(d => !green.Contains(cell + d));
            if (!edge || (Math.Abs(cell.x * 7 + cell.y * 11) % 3 == 0)) continue;
            var p = (Vector2)ground.GetCellCenterWorld(cell); if (!Clear(p + Vector2.up * .18f, new Vector2(.75f, .35f))) continue;
            bindings.Add(Decor(foliage, "FloweringShrub", shrubPrefab, "GardenFlowers" + garden++, p, .62f + (Math.Abs(cell.x + cell.y) % 3) * .08f)); shrubs++;
            placement.Add(new JObject { ["kind"] = "garden-flower", ["x"] = p.x, ["y"] = p.y });
        }
        var samples = ((JArray)layout["clearRouteSamples"]).Select(Point).ToArray();
        foreach (var p in new[] { new Vector2(-5.9f, 2.5f), new Vector2(5.9f, 2.5f), new Vector2(-5.9f, -3.6f), new Vector2(5.9f, -3.6f), new Vector2(-16, 11), new Vector2(15, 8.6f), new Vector2(23, 8.6f), new Vector2(17, -10.4f) })
        {
            if (!Clear(p, new Vector2(1.3f, .4f)) || samples.Any(s => Mathf.Abs(s.x - p.x) < 1.58f && Mathf.Abs(s.y - p.y) < 1.16f)) continue;
            bindings.Add(Decor(pots, "FlowerPlanter", planterPrefab, "VillagePlanter" + planters++, p, 1)); placement.Add(new JObject { ["kind"] = "planter", ["x"] = p.x, ["y"] = p.y });
        }
        var beforePole = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/Props/StreetLampBefore.png"); var afterPole = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/Props/StreetLampAfter.png");
        var originals = Plaza().GetComponentsInChildren<SpriteRenderer>(true).Where(r => r.sprite == beforePole || r.sprite == afterPole).ToArray();
        foreach (var sr in originals) bindings.Add(new VillageDecorPresentation.Binding { renderer = sr, before = beforePole, after = afterPole, light = LampLight(sr.transform) });
        foreach (var p in new[] { new Vector2(-6.2f, -4.9f), new Vector2(6.2f, -4.9f), new Vector2(-6.2f, 3.7f), new Vector2(6.2f, 3.7f) })
        {
            if (!Clear(p, new Vector2(.4f, .4f)) || samples.Any(s => Mathf.Abs(s.x - p.x) < 1.2f && Mathf.Abs(s.y - p.y) < 1.2f)) continue;
            var go = Child(polesRoot, "FountainLamp" + newPoles++, p); var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = beforePole; sr.sharedMaterial = Fountain().sharedMaterial; Depth(sr, go.transform, 2);
            var box = go.AddComponent<BoxCollider2D>(); box.size = Vector2.one * .28f; box.offset = new Vector2(0, .1f);
            bindings.Add(new VillageDecorPresentation.Binding { renderer = sr, before = beforePole, after = afterPole, light = LampLight(go.transform) }); placement.Add(new JObject { ["kind"] = "new-pole", ["x"] = p.x, ["y"] = p.y });
        }
        if (!Plaza().GetComponentsInChildren<Light2D>(true).Any(l => l.lightType == Light2D.LightType.Global && l.blendStyleIndex == 0))
        {
            var ambientGo = Child(root.transform, "PreservedDaylight", Vector3.zero); ambientGo.SetActive(false);
            var ambient = ambientGo.AddComponent<Light2D>(); ambient.lightType = Light2D.LightType.Global; ambient.blendStyleIndex = 0; ambient.color = Color.white; ambient.intensity = 1;
            ambient.targetSortingLayers = SortingLayer.layers.Select(l => l.id).ToArray(); ambient.shadowsEnabled = false; ambientGo.SetActive(true);
        }
        var presenter = root.AddComponent<VillageDecorPresentation>(); BindPresenter(presenter, bindings);
        layout["newPoles"] = newPoles; layout["newPlanters"] = planters; layout["newShrubs"] = shrubs; layout["placements"] = placement;
        File.WriteAllText("docs/village-dressing-layout.json", layout.ToString());
        Physics2D.SyncTransforms(); foreach (var p in samples) Require(Clear(p, Vector2.one * 1.999f), "New obstruction: " + p);
        string preservation = CheckPreserved(); Require(EditorSceneManager.SaveScene(Scene(), ScenePath), "V2 save failed");
        File.WriteAllText(Evidence + "/integration.json", new JObject { ["scene"] = ScenePath, ["state"] = "Before", ["shrubs"] = shrubs, ["planters"] = planters, ["newPoles"] = newPoles, ["localLights"] = originals.Length + newPoles, ["preservation"] = preservation, ["sceneSha256"] = Hash(ScenePath) }.ToString());
        return "Integrated Before: " + shrubs + " flowering shrubs, " + planters + " planters, " + newPoles + " new poles; " + preservation;
    }
    static Dictionary<string, string> SpritePairs(string state)
    {
        var result = new Dictionary<string, string>();
        foreach (var p in JObject.Parse(File.ReadAllText("docs/aurora-terrain-v2-object-states.json"))["pairs"])
        { result[(string)p["Before"]] = (string)p[state]; result[(string)p["After"]] = (string)p[state]; }
        var slices = (JArray)JObject.Parse(File.ReadAllText("docs/plaza-buildings-slices.json"))["slices"];
        foreach (var p in slices.Where(p => (string)p["decision"] == "accepted"))
        {
            var target = (string)p["state"] == state ? p : slices.Single(q => (string)q["id"] == (string)p["pair"]);
            result[(string)p["destination"]] = (string)target["destination"];
        }
        return result;
    }
    public static string SaveVerifiedBefore()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required");
        Present("Before"); Validate("Before"); string preserved = CheckPreserved();
        Require(EditorSceneManager.SaveScene(Scene(), ScenePath), "Save Before failed");
        File.WriteAllText(Evidence + "/final-preservation.json", new JObject { ["result"] = preserved, ["scene"] = ScenePath, ["sceneSha256"] = Hash(ScenePath), ["presentation"] = "Before", ["playing"] = false }.ToString());
        return preserved + "; saved current V2 Before";
    }
    public static string Present(string state)
    {
        Require(state == "Before" || state == "After", "State required"); var baseline = JObject.Parse(File.ReadAllText(Work + "/presentation-baseline.json")); var pairs = SpritePairs(state);
        foreach (var p in baseline["sprites"])
        {
            var t = Plaza().transform.Find(((string)p["path"]).Substring("Plaza/".Length)); if (!t) continue; var sr = t.GetComponent<SpriteRenderer>();
            string path = (string)p["sprite"]; string target = state == "After" && pairs.ContainsKey(path) ? pairs[path] : path;
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(target); if (!EditorApplication.isPlaying) sr.sortingOrder = (int)p["order"];
        }
        var palette = JObject.Parse(File.ReadAllText("docs/aurora-ground-hierarchy-layout.json"))["tints"];
        foreach (var p in baseline["tiles"])
        {
            var map = Plaza().transform.Find(((string)p["map"]).Substring("Plaza/".Length)).GetComponent<Tilemap>(); var pos = new Vector3Int((int)p["x"], (int)p["y"], (int)p["z"]);
            string path = (string)p["tile"]; string target = state == "After" ? path.Replace("/Before/", "/After/") : path;
            var tile = AssetDatabase.LoadAssetAtPath<TileBase>(target); if (!tile) tile = AssetDatabase.LoadAssetAtPath<TileBase>(path);
            var c = ((JArray)p["color"]).Select(v => (float)v).ToArray();
            if (state == "After") foreach (var kind in ((JObject)palette["Before"]).Properties())
            { var expected = ((JArray)kind.Value).Select(v => (float)v).ToArray(); if (c.Zip(expected, (a, b) => Mathf.Abs(a - b)).All(d => d < .0001f)) { c = ((JArray)palette["After"][kind.Name]).Select(v => (float)v).ToArray(); break; } }
            map.SetTile(pos, tile); map.SetColor(pos, new Color(c[0], c[1], c[2], c.Length > 3 ? c[3] : 1));
        }
        Fountain().GetComponent<FountainWaterEffect>().RefreshPresentation(); Plaza().GetComponentInChildren<VillageDecorPresentation>().RefreshPresentation();
        return "V2 " + state + " preview applied; no object repositioned, not saved";
    }
    public static string Validate(string state)
    {
        var root = Plaza().transform.Find("Environment/VillageDressing"); Require(root, "Dressing absent"); var presenter = root.GetComponent<VillageDecorPresentation>(); presenter.RefreshPresentation();
        var locals = Plaza().GetComponentsInChildren<Light2D>(true).Where(l => l.lightType != Light2D.LightType.Global).ToArray();
        Require(locals.All(l => l.enabled == (state == "After")), "Wrong local light state");
        foreach (var t in root.GetComponentsInChildren<Transform>(true)) Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) == 0, "Missing script");
        Require(AssetDatabase.GetDependencies(ScenePath, true).All(p => !p.StartsWith("Assets/Experiments/")), "Experimental dependency");
        return "PASS: V2 " + state + ", " + locals.Length + " local lights, valid references";
    }
}

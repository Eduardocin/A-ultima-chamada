using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UltimaChamada.World;
using Object = UnityEngine.Object;

public static class VillageFurnitureIntegration
{
    const string ScenePath = "Assets/Scenes/PlazaTerrainV2Prototype.unity", Evidence = "docs/evidence/village-furniture";
    static Scene Scene() => SceneManager.GetSceneByPath(ScenePath);
    static GameObject Plaza() => Scene().GetRootGameObjects().Single(g => g.name == "Plaza");
    static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    static string Asset(SpriteRenderer sr) => AssetDatabase.GetAssetPath(sr.sprite);
    static bool Furniture(SpriteRenderer sr) => Asset(sr) == "Assets/Art/Environment/Plaza/Props/PlazaBenchBefore.png" || Asset(sr) == "Assets/Art/Environment/Plaza/Structures/PlazaStoneWallBefore.png";
    static JObject Pose(SpriteRenderer sr) => new JObject { ["path"] = AnimationUtility.CalculateTransformPath(sr.transform, null), ["transform"] = EditorJsonUtility.ToJson(sr.transform),
        ["materials"] = new JArray(sr.sharedMaterials.Select(m => AssetDatabase.GetAssetPath(m))), ["colliders"] = new JArray(sr.GetComponents<Collider2D>().Select(c => EditorJsonUtility.ToJson(c))),
        ["depth"] = new JArray(sr.GetComponents<WorldDepthOrder>().Select(c => EditorJsonUtility.ToJson(c))), ["sortingLayer"] = sr.sortingLayerID, ["order"] = sr.sortingOrder, ["sprite"] = Asset(sr) };
    public static string Backup()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode && Scene().isLoaded, "Current V2 Edit Mode required");
        Require(!File.Exists(Evidence + "/baseline.json"), "Existing furniture baseline preserved");
        var objects = Plaza().GetComponentsInChildren<SpriteRenderer>(true).Where(Furniture).ToArray(); Require(objects.Length == 45, "Expected current 11 benches +34 walls");
        Require(Asset(Plaza().transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>()).EndsWith("LDFountainBefore.png"), "Preserve current state; Before required");
        string backup = AssetDatabase.GenerateUniqueAssetPath("Assets/_Recovery/BeforeVillageFurniture-20261027.unity");
        bool dirty = Scene().isDirty; Require(EditorSceneManager.SaveScene(Scene(), backup, true), "Backup failed");
        File.WriteAllText(Evidence + "/baseline.json", new JObject { ["scene"] = ScenePath, ["backup"] = backup, ["originalDirty"] = dirty, ["items"] = new JArray(objects.Select(Pose)) }.ToString());
        Require(EditorSceneManager.SaveScene(Scene(), ScenePath), "Save current user scene failed");
        return "Current V2 protected:45 furniture objects; " + backup;
    }
    static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int i = path.LastIndexOf('/'); Folder(path.Substring(0, i)); AssetDatabase.CreateFolder(path.Substring(0, i), path.Substring(i + 1));
    }
    static int SolidBottom(string path)
    {
        var image = new Texture2D(2, 2);
        try {
            image.LoadImage(File.ReadAllBytes(path)); var pixels = image.GetPixels32();
            for (int y = 0; y < image.height; y++) for (int x = 0; x < image.width; x++) if (pixels[y * image.width + x].a >= 128) return y;
            throw new InvalidOperationException("Empty art: " + path);
        } finally { Object.DestroyImmediate(image); }
    }
    static Sprite Import(string family, Sprite before)
    {
        const string art = "Assets/Art/Environment/Plaza/VillageFurniture/After"; Folder(art);
        string destination = art + "/" + family + "After.png"; Require(!File.Exists(destination), "Existing approved art preserved");
        File.Copy(Evidence + "/" + family + "After-trial.png", destination);
        AssetDatabase.ImportAsset(destination, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(destination); importer.GetSourceTextureWidthAndHeight(out int width, out int height);
        float ppu = width / before.bounds.size.x;
        float support = (SolidBottom(AssetDatabase.GetAssetPath(before)) - before.pivot.y) / before.pixelsPerUnit;
        var pivot = new Vector2(before.pivot.x / before.rect.width, (SolidBottom(destination) - support * ppu) / height);
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single; importer.spritePixelsPerUnit = ppu;
        importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed; importer.alphaIsTransparency = true;
        var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings); settings.spriteAlignment = (int)SpriteAlignment.Custom; settings.spritePivot = pivot; settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings); importer.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Sprite>(destination);
    }
    public static string Integrate()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required"); ValidateOriginals();
        var items = Plaza().GetComponentsInChildren<SpriteRenderer>(true).Where(Furniture).ToArray(); Require(items.Length == 45, "Current45 required");
        var presenter = Plaza().GetComponentInChildren<VillageDecorPresentation>(); var so = new SerializedObject(presenter); var bindings = so.FindProperty("bindings"); int prior = bindings.arraySize;
        for (int i = 0; i < prior; i++) Require(!items.Contains(bindings.GetArrayElementAtIndex(i).FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer), "Furniture already integrated");
        var bench = Import("Bench", items.First(sr => sr.sprite.name.Contains("Bench")).sprite);
        var wall = Import("Wall", items.First(sr => sr.sprite.name.Contains("Wall")).sprite);
        bindings.arraySize = prior + items.Length;
        for (int i = 0; i < items.Length; i++)
        {
            var entry = bindings.GetArrayElementAtIndex(prior + i); entry.FindPropertyRelative("renderer").objectReferenceValue = items[i];
            entry.FindPropertyRelative("before").objectReferenceValue = items[i].sprite; entry.FindPropertyRelative("after").objectReferenceValue = items[i].sprite.name.Contains("Bench") ? bench : wall;
            entry.FindPropertyRelative("light").objectReferenceValue = null;
        }
        so.ApplyModifiedPropertiesWithoutUndo(); presenter.RefreshPresentation(); ValidateOriginals();
        Require(EditorSceneManager.SaveScene(Scene(), ScenePath), "Save V2 failed");
        File.WriteAllText(Evidence + "/integration.json", new JObject { ["scene"] = ScenePath, ["beforeBindings"] = prior, ["afterBindings"] = bindings.arraySize, ["benches"] = 11, ["walls"] = 34,
            ["benchPpu"] = bench.pixelsPerUnit, ["benchPivot"] = bench.pivot.ToString("R"), ["wallPpu"] = wall.pixelsPerUnit, ["wallPivot"] = wall.pivot.ToString("R"), ["state"] = "Before" }.ToString());
        return "45 explicit pairs saved Before; prior " + prior + " bindings preserved";
    }
    static void ValidateOriginals()
    {
        var baseline = JObject.Parse(File.ReadAllText(Evidence + "/baseline.json"));
        foreach (var entry in baseline["items"])
        {
            string path = (string)entry["path"]; var sr = Plaza().transform.Find(path.Substring("Plaza/".Length)).GetComponent<SpriteRenderer>();
            Require(JToken.DeepEquals(entry, Pose(sr)), "Current furniture changed: " + path);
        }
    }
    public static string Validate()
    {
        ValidateOriginals(); var presenter = Plaza().GetComponentInChildren<VillageDecorPresentation>(); var bindings = new SerializedObject(presenter).FindProperty("bindings"); int furniture = 0;
        for (int i = 0; i < bindings.arraySize; i++)
        {
            var b = bindings.GetArrayElementAtIndex(i); Require(b.FindPropertyRelative("renderer").objectReferenceValue && b.FindPropertyRelative("before").objectReferenceValue && b.FindPropertyRelative("after").objectReferenceValue, "Incomplete binding " + i);
            if (AssetDatabase.GetAssetPath(b.FindPropertyRelative("after").objectReferenceValue).Contains("/VillageFurniture/")) furniture++;
        }
        Require(furniture == 45, "45 furniture pairs required");
        foreach (var t in Plaza().GetComponentsInChildren<Transform>(true)) Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) == 0, "Missing script: " + t.name);
        return "PASS:45 saved furniture pairs, original transforms/materials/colliders/order and references preserved";
    }
    public static string Capture(string label, float x, float y, float size)
    {
        Require(label.All(c => char.IsLetterOrDigit(c) || c == '-'), "Invalid label");
        var source = Plaza().GetComponentInChildren<UnityEngine.Camera>(); var go = new GameObject("FurnitureEvidenceCamera"); SceneManager.MoveGameObjectToScene(go, Scene());
        var camera = go.AddComponent<UnityEngine.Camera>(); camera.CopyFrom(source); camera.enabled = false;
        if (source.TryGetComponent<UniversalAdditionalCameraData>(out var data)) EditorUtility.CopySerialized(data, go.AddComponent<UniversalAdditionalCameraData>());
        camera.transform.position = new Vector3(x,y,-10); camera.transform.rotation = Quaternion.identity; camera.orthographicSize = size; camera.aspect = 16f/9;
        var previous = RenderTexture.active; var target = RenderTexture.GetTemporary(1280,720,24); var image = new Texture2D(1280,720,TextureFormat.RGB24,false);
        try { camera.targetTexture = target; camera.Render(); RenderTexture.active = target; image.ReadPixels(new Rect(0,0,1280,720),0,0); image.Apply(); File.WriteAllBytes(Evidence + "/" + label + ".png",image.EncodeToPNG());
            File.WriteAllText(Evidence + "/" + label + ".json",new JObject { ["scene"] = ScenePath, ["playing"] = Application.isPlaying, ["frame"] = Time.frameCount, ["time"] = Time.unscaledTime, ["size"] = size }.ToString()); }
        finally { camera.targetTexture = null; RenderTexture.active = previous; RenderTexture.ReleaseTemporary(target); Object.DestroyImmediate(image); Object.DestroyImmediate(go); }
        return "Captured current V2 " + label;
    }
    public static string Finish()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required"); string result = Validate();
        Require(EditorSceneManager.SaveScene(Scene(), ScenePath), "Save Before failed");
        File.WriteAllText(Evidence + "/final.json", new JObject { ["scene"] = ScenePath, ["state"] = "Before", ["playing"] = false, ["dirty"] = Scene().isDirty, ["validation"] = result }.ToString()); return result;
    }
}

using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UltimaChamada.World;
using UltimaChamada.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Temporary cameras only: no source camera, canvas, settings or saved scene modifications.
public static class VillageCapture
{
    const string ScenePath = "Assets/Scenes/PlazaTerrainV2Prototype.unity", Evidence = "docs/evidence/village-dressing";
    static Scene Scene() => SceneManager.GetSceneByPath(ScenePath);
    static GameObject Plaza() => Scene().GetRootGameObjects().Single(g => g.name == "Plaza");
    static UnityEngine.Camera Camera(float size)
    {
        var original = Plaza().GetComponentInChildren<UnityEngine.Camera>();
        var go = new GameObject("VillageEvidenceCamera"); SceneManager.MoveGameObjectToScene(go, Scene());
        var camera = go.AddComponent<UnityEngine.Camera>(); camera.CopyFrom(original); camera.enabled = false;
        if (original.TryGetComponent<UniversalAdditionalCameraData>(out var data)) EditorUtility.CopySerialized(data, go.AddComponent<UniversalAdditionalCameraData>());
        camera.orthographicSize = size; camera.aspect = size >= 20 ? 4f / 3 : 16f / 9;
        var center = Plaza().transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>().bounds.center;
        camera.transform.position = new Vector3(size >= 20 ? 0 : center.x, size >= 20 ? 0 : center.y, -10); camera.transform.rotation = Quaternion.identity;
        return camera;
    }
    static void Render(UnityEngine.Camera camera, string path)
    {
        int width = 1280, height = camera.orthographicSize >= 20 ? 960 : 720;
        var prior = RenderTexture.active; var oldTarget = camera.targetTexture; var target = RenderTexture.GetTemporary(width, height, 24); var image = new Texture2D(width, height, TextureFormat.RGB24, false);
        try { camera.targetTexture = target; camera.Render(); RenderTexture.active = target; image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply(); File.WriteAllBytes(path, image.EncodeToPNG()); }
        finally { camera.targetTexture = oldTarget; RenderTexture.active = prior; RenderTexture.ReleaseTemporary(target); Object.DestroyImmediate(image); }
    }
    public static string Capture(string label, float size)
    {
        if (!label.All(c => char.IsLetterOrDigit(c) || c == '-')) throw new ArgumentException("Label");
        var camera = Camera(size);
        try
        {
            Render(camera, Evidence + "/" + label + ".png");
            File.WriteAllText(Evidence + "/" + label + ".json", new JObject { ["scene"] = ScenePath, ["playing"] = EditorApplication.isPlaying, ["frame"] = Time.frameCount, ["time"] = Time.unscaledTime, ["cameraSize"] = size,
                ["enabledLocalLights"] = Plaza().GetComponentsInChildren<Light2D>(true).Count(l => l.enabled && l.lightType != Light2D.LightType.Global) }.ToString());
        }
        finally { Object.DestroyImmediate(camera.gameObject); }
        return "Captured current V2: " + label;
    }
    public static string LightingSample()
    {
        var camera = Camera(7.5f); var all = Plaza().GetComponentsInChildren<Light2D>(true); var prior = all.Select(l => l.enabled).ToArray();
        var locals = all.Where(l => l.lightType != Light2D.LightType.Global).ToArray();
        var sample = locals.Where(l => l.transform.parent.parent && l.transform.parent.parent.name == "FountainLamps").Take(2).ToArray();
        if (sample.Length != 2) throw new InvalidOperationException("Two current fountain lamps required");
        try
        {
            foreach (var l in all) l.enabled = false; Render(camera, Evidence + "/lighting-no-lights.png");
            foreach (var l in all.Where(l => l.lightType == Light2D.LightType.Global)) l.enabled = true; Render(camera, Evidence + "/lighting-ambient-only.png");
            foreach (var l in sample) l.enabled = true; Render(camera, Evidence + "/lighting-two-poles.png");
            var centers = new JArray(sample.Select(l => { var p = camera.WorldToViewportPoint(l.transform.position); return new JObject { ["x"] = p.x * 1280, ["y"] = (1 - p.y) * 720, ["radiusPixels"] = l.pointLightOuterRadius * 720 / 15f }; }));
            File.WriteAllText(Evidence + "/lighting-sample.json", new JObject { ["width"] = 1280, ["height"] = 720, ["centers"] = centers, ["ambientIntensity"] = all.Where(l => l.lightType == Light2D.LightType.Global).First().intensity, ["localLightCount"] = locals.Length }.ToString());
        }
        finally { for (int i = 0; i < all.Length; i++) all[i].enabled = prior[i]; Object.DestroyImmediate(camera.gameObject); }
        return "Two-pole real Light2D comparison captured; original state restored";
    }
    public static string EnterPlay()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Already playing");
        SessionState.SetBool("Village.Background", Application.runInBackground); EditorApplication.isPlaying = true; return "Current V2 Play requested";
    }
    public static string RuntimeSetup()
    {
        if (!EditorApplication.isPlaying) throw new InvalidOperationException("Play required");
        Application.runInBackground = true;
        Plaza().GetComponentInChildren<FoundationInputRouter>().enabled = false; Plaza().GetComponentInChildren<PlayerInputReader>().enabled = false;
        var movement = Plaza().GetComponentInChildren<PlayerMovement>(); movement.SetMoveInput(Vector2.zero); movement.GetComponent<Rigidbody2D>().position = new Vector2(0, -6.5f);
        return "Current V2 runtime evidence ready; frames=" + Time.frameCount;
    }
    public static string LightingPose(string mode)
    {
        if (!EditorApplication.isPlaying) throw new InvalidOperationException("Actual Play required");
        var presenter = Plaza().GetComponentInChildren<VillageDecorPresentation>(); var water = Plaza().transform.Find("Environment/CentralFountain").GetComponent<FountainWaterEffect>();
        if (mode == "restore")
        {
            presenter.enabled = true; water.enabled = true; presenter.RefreshPresentation(); water.RefreshPresentation();
            return "Actual After presentation and animated water restored";
        }
        presenter.enabled = false; water.enabled = false;
        var entries = new SerializedObject(presenter).FindProperty("bindings");
        for (int i = 0; i < entries.arraySize; i++)
        { var p = entries.GetArrayElementAtIndex(i); var sr = (SpriteRenderer)p.FindPropertyRelative("renderer").objectReferenceValue; if (sr) sr.sprite = (Sprite)p.FindPropertyRelative("after").objectReferenceValue; }
        var all = Plaza().GetComponentsInChildren<Light2D>(true); foreach (var light in all) light.enabled = light.lightType == Light2D.LightType.Global && mode != "none";
        var locals = all.Where(l => l.lightType != Light2D.LightType.Global).ToArray();
        var sample = locals.Where(l => l.transform.parent.parent && l.transform.parent.parent.name == "FountainLamps").Take(2).ToArray();
        if (mode == "two") foreach (var light in sample) light.enabled = true;
        if (mode == "all") foreach (var light in locals) light.enabled = true;
        var camera = Camera(7.5f);
        try
        {
            File.WriteAllText(Evidence + "/lighting-sample.json", new JObject { ["width"] = 1280, ["height"] = 720, ["frame"] = Time.frameCount, ["mode"] = mode,
                ["centers"] = new JArray(sample.Select(l => { var p = camera.WorldToViewportPoint(l.transform.position); return new JObject { ["x"] = p.x * 1280, ["y"] = (1 - p.y) * 720, ["radiusPixels"] = l.pointLightOuterRadius * 720 / 15f }; })), ["localLightCount"] = locals.Length, ["ambientIntensity"] = 1 }.ToString());
        }
        finally { Object.DestroyImmediate(camera.gameObject); }
        return "Lighting mode " + mode + " set at frame " + Time.frameCount + "; capture after advancing frames; water disabled only for comparison";
    }
    public static string StopPlay()
    { EditorApplication.isPlaying = false; return "Current V2 exit Play requested"; }
    public static string MeasureFrames()
    {
        if (!EditorApplication.isPlaying) throw new InvalidOperationException("Play required");
        var camera = Camera(7.5f); camera.enabled = true;
        var original = Plaza().GetComponentInChildren<UnityEngine.Camera>(); bool wasEnabled = original.enabled; original.enabled = false;
        var presenter = Plaza().GetComponentInChildren<VillageDecorPresentation>(); var water = Plaza().GetComponentInChildren<FountainWaterEffect>();
        presenter.enabled = false; water.enabled = false;
        var locals = Plaza().GetComponentsInChildren<Light2D>(true).Where(l => l.lightType != Light2D.LightType.Global).ToArray();
        var result = new JObject { ["scene"] = ScenePath, ["kind"] = "Editor Time.unscaledDeltaTime; CPU/GPU not isolated; not a build FPS claim", ["width"] = Screen.width, ["height"] = Screen.height, ["cameraSize"] = 7.5, ["localLightCount"] = locals.Length };
        var samples = new System.Collections.Generic.List<float>(); int phase = 0, count = 0, last = Time.frameCount, first = last;
        foreach (var light in locals) light.enabled = false;
        EditorApplication.CallbackFunction tick = null;
        tick = () => {
            if (!EditorApplication.isPlaying) { EditorApplication.update -= tick; return; }
            if (Time.frameCount == last) return; last = Time.frameCount; count++;
            if (count > 90) samples.Add(Time.unscaledDeltaTime * 1000);
            if (samples.Count < 240) return;
            samples.Sort(); result[phase == 0 ? "off" : "on"] = new JObject { ["frames"] = samples.Count, ["warmupFrames"] = 90, ["meanMs"] = samples.Average(), ["medianMs"] = samples[120], ["p95Ms"] = samples[228] };
            if (phase++ == 0) { samples.Clear(); count = 0; foreach (var light in locals) light.enabled = true; return; }
            EditorApplication.update -= tick; result["firstFrame"] = first; result["lastFrame"] = last;
            original.enabled = wasEnabled; Object.DestroyImmediate(camera.gameObject); presenter.enabled = true; water.enabled = true; presenter.RefreshPresentation(); water.RefreshPresentation();
            File.WriteAllText(Evidence + "/frame-times.json", result.ToString());
        };
        EditorApplication.update += tick; return "Warming 90 frames and sampling 240 frames per lighting state; current V2 only";
    }
    public static string RestoreBackground()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("EditMode required");
        Application.runInBackground = SessionState.GetBool("Village.Background", false); return "Original background preference restored";
    }
    public static string CleanupRecoveryAndImportTests()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("EditMode required");
        if (AssetDatabase.LoadAssetAtPath<MonoScript>("Assets/Editor/VillageSessionRecovery.cs")) AssetDatabase.DeleteAsset("Assets/Editor/VillageSessionRecovery.cs");
        AssetDatabase.ImportAsset("Assets/Tests/PlayMode/VillageDressingTests.cs", ImportAssetOptions.ForceUpdate);
        AssetDatabase.Refresh(); return "Temporary recovery helper removed; V2 test imported";
    }
}

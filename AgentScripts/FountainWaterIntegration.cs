using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UltimaChamada.World;
using Object = UnityEngine.Object;

public static class FountainWaterIntegration
{
    const string ScenePath = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
    const string Evidence = "docs/evidence/fountain-water";
    const string Source = "Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png";
    const string Spike = "Assets/Experiments/FountainWaterSpike/";
    const string PrefabPath = "Assets/Prefabs/Environment/FountainWaterEffects.prefab";
    static void Require(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
    static string Hash(string path) { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", ""); }
    static Scene Scene() => SceneManager.GetSceneByPath(ScenePath);
    static SpriteRenderer Fountain() => Scene().GetRootGameObjects().Single(g => g.name == "Plaza").transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>();
    static JObject Snapshot()
    {
        var result = new JObject();
        foreach (var root in Scene().GetRootGameObjects()) foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            string path = AnimationUtility.CalculateTransformPath(t, null);
            if (path.Contains("/WaterEffects")) continue;
            var components = new JArray();
            foreach (var component in t.GetComponents<Component>())
            {
                Require(component, "Missing script: " + path);
                if (component.GetType().FullName == "UltimaChamada.World.FountainWaterEffect" || component is SortingGroup) continue;
                components.Add(new JObject { ["type"] = component.GetType().FullName, ["json"] = EditorJsonUtility.ToJson(component) });
            }
            result[path] = components;
        }
        return result;
    }
    public static string Backup()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required");
        Require(Scene().isLoaded, "Source scene must be loaded"); Directory.CreateDirectory(Evidence);
        Require(!File.Exists(Evidence + "/baseline.json"), "Existing baseline preserved");
        Directory.CreateDirectory("Assets/_Recovery");
        string backup = AssetDatabase.GenerateUniqueAssetPath("Assets/_Recovery/BeforeFountainWaterIntegration-20261026.unity");
        Require(EditorSceneManager.SaveScene(Scene(), backup, true), "Backup failed");
        var source = Fountain();
        var files = new JArray();
        foreach (string path in new[] { Source, Source + ".meta", Source.Replace("After", "Before"), Source.Replace("After", "Before") + ".meta", "ProjectSettings/ProjectSettings.asset", "ProjectSettings/EditorBuildSettings.asset", "Packages/manifest.json", "Packages/packages-lock.json" }) files.Add(new JObject { ["path"] = path, ["sha256"] = Hash(path) });
        var record = new JObject { ["backup"] = backup, ["originalDirty"] = Scene().isDirty, ["files"] = files, ["sceneSnapshot"] = Snapshot(), ["sourceMaterial"] = AssetDatabase.GetAssetPath(source.sharedMaterial), ["sourceSprite"] = AssetDatabase.GetAssetPath(source.sprite), ["sortingGroupOriginallyPresent"] = source.GetComponent<SortingGroup>() != null };
        File.WriteAllText(Evidence + "/baseline.json", record.ToString());
        return "Backed up source scene: " + backup + "; base=" + record["sourceMaterial"] + "; sprite=" + record["sourceSprite"] + "; group=" + record["sortingGroupOriginallyPresent"];
    }
    static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = path.Substring(0, path.LastIndexOf('/')); Folder(parent);
        AssetDatabase.CreateFolder(parent, path.Substring(path.LastIndexOf('/') + 1));
    }
    public static string CheckPreserved()
    {
        var baseline = JObject.Parse(File.ReadAllText(Evidence + "/baseline.json"));
        foreach (var file in baseline["files"]) Require(Hash((string)file["path"]) == (string)file["sha256"], "Protected file changed: " + file["path"]);
        var current = Snapshot(); var original = (JObject)baseline["sceneSnapshot"];
        var differences = original.Properties().Where(p => !JToken.DeepEquals(p.Value, current[p.Name])).Select(p => p.Name).ToArray();
        Require(differences.Length == 0 && current.Count == original.Count, "Existing scene content changed: " + string.Join(", ", differences.Take(10)) + "; counts " + original.Count + "/" + current.Count);
        return "PASS: " + original.Count + " original objects/components preserved; eight protected file hashes match";
    }
    public static string CreateAssets()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required");
        Folder("Assets/Materials/FountainWater"); Folder("Assets/Prefabs/Environment");
        foreach (string name in new[] { "WaterShimmer", "WaterDrop", "FallingWater" })
        {
            string path = "Assets/Materials/FountainWater/" + name + ".mat";
            Require(!File.Exists(path), "Existing material preserved: " + path);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/FountainWater/" + name + ".shader");
            Require(shader && !ShaderUtil.ShaderHasError(shader), "Production shader missing/error: " + name);
            var material = new Material(AssetDatabase.LoadAssetAtPath<Material>(Spike + name + ".mat")) { shader = shader };
            AssetDatabase.CreateAsset(material, path);
        }
        Require(!File.Exists(PrefabPath), "Existing prefab preserved");
        var experiment = SceneManager.GetSceneByPath(Spike + "FountainWaterSpike.unity");
        Require(experiment.isLoaded && !experiment.isDirty, "Saved experiment must be loaded");
        var animated = experiment.GetRootGameObjects().Single(g => g.name == "FountainWaterSpike_DISCARDABLE").transform.Find("AnimatedAfter");
        var preview = EditorSceneManager.NewPreviewScene(); var root = new GameObject("WaterEffects");
        SceneManager.MoveGameObjectToScene(root, preview); root.SetActive(false);
        try
        {
            foreach (string name in new[] { "MaskedWaterGlints", "FallingWater", "UpperBowlDrops", "LeftBowlDrops", "RightBowlDrops" })
            {
                var clone = Object.Instantiate(animated.Find(name).gameObject, root.transform, false); clone.name = name;
                foreach (var t in clone.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Fountain().gameObject.layer;
                var renderer = clone.GetComponent<Renderer>();
                string materialName = name == "MaskedWaterGlints" ? "WaterShimmer" : name == "FallingWater" ? "FallingWater" : "WaterDrop";
                renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/FountainWater/" + materialName + ".mat");
                if (clone.TryGetComponent<ParticleSystem>(out var ps)) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
            Require(PrefabUtility.SaveAsPrefabAsset(root, PrefabPath), "Prefab save failed");
        }
        finally { EditorSceneManager.ClosePreviewScene(preview); }
        return "Three production materials and water-only prefab created without experimental references";
    }
    static void Bind(SerializedObject so, string name, Object value) => so.FindProperty(name).objectReferenceValue = value;
    static void BindArray(SerializedObject so, string name, Object[] values)
    { var field = so.FindProperty(name); field.arraySize = values.Length; for (int i = 0; i < values.Length; i++) field.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; }
    public static string Integrate()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required"); CheckPreserved();
        var source = Fountain(); Require(!source.GetComponent<FountainWaterEffect>() && !source.GetComponent<SortingGroup>() && !source.transform.Find("WaterEffects"), "Existing fountain additions preserved");
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath); Require(prefab, "Create assets first");
        var visual = (GameObject)PrefabUtility.InstantiatePrefab(prefab, source.transform); visual.name = "WaterEffects"; visual.transform.localPosition = Vector3.zero;
        var group = source.gameObject.AddComponent<SortingGroup>();
        var effect = source.gameObject.AddComponent<FountainWaterEffect>(); var so = new SerializedObject(effect);
        Bind(so, "sourceRenderer", source); Bind(so, "afterSprite", AssetDatabase.LoadAssetAtPath<Sprite>(Source)); Bind(so, "sortingGroup", group); Bind(so, "visualsRoot", visual);
        BindArray(so, "overlayRenderers", new Object[] { visual.transform.Find("MaskedWaterGlints").GetComponent<SpriteRenderer>(), visual.transform.Find("FallingWater").GetComponent<SpriteRenderer>() });
        BindArray(so, "particles", visual.GetComponentsInChildren<ParticleSystem>(true)); so.ApplyModifiedPropertiesWithoutUndo(); effect.RefreshPresentation();
        return CompleteIntegration();
    }
    public static string CompleteIntegration()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required");
        var effect = Fountain().GetComponent<FountainWaterEffect>(); Require(effect, "Integration bindings absent");
        var visual = (GameObject)new SerializedObject(effect).FindProperty("visualsRoot").objectReferenceValue;
        Require(visual && PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(visual) == PrefabPath, "Unexpected visual instance");
        visual.name = "WaterEffects"; effect.RefreshPresentation();
        string preservation = CheckPreserved();
        Require(EditorSceneManager.SaveScene(Scene(), ScenePath), "Source scene save failed");
        var experiment = SceneManager.GetSceneByPath(Spike + "FountainWaterSpike.unity");
        if (experiment.isLoaded && !experiment.isDirty) EditorSceneManager.CloseScene(experiment, true);
        SceneManager.SetActiveScene(Scene());
        File.WriteAllText(Evidence + "/integration.json", new JObject { ["status"] = "integrated-before", ["preservation"] = preservation, ["scene"] = ScenePath, ["prefab"] = PrefabPath, ["sceneSha256"] = Hash(ScenePath) }.ToString());
        return Validate("Before") + "; " + preservation;
    }
    public static string Validate(string state)
    {
        var source = Fountain(); var effect = source.GetComponent<FountainWaterEffect>(); Require(effect, "Fountain driver absent"); effect.RefreshPresentation();
        Require(AssetDatabase.GetAssetPath(source.sprite) == Source.Replace("After", state), "Wrong saved/source presentation");
        var visual = source.transform.Find("WaterEffects"); Require(visual && visual.gameObject.activeSelf == (state == "After"), "Wrong water visibility");
        Require(AssetDatabase.GetDependencies(ScenePath, true).All(p => !p.StartsWith("Assets/Experiments/")), "Experimental scene dependency");
        Require(AssetDatabase.GetDependencies(PrefabPath, true).All(p => !p.StartsWith("Assets/Experiments/")), "Experimental prefab dependency");
        Require(visual.GetComponentsInChildren<Collider2D>(true).Length == 0 && visual.GetComponentsInChildren<Rigidbody2D>(true).Length == 0, "Water added physics");
        foreach (var t in source.GetComponentsInChildren<Transform>(true)) Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) == 0, "Missing script");
        foreach (var renderer in visual.GetComponentsInChildren<Renderer>(true)) Require(renderer.sharedMaterial && !ShaderUtil.ShaderHasError(renderer.sharedMaterial.shader), "Missing material or shader error");
        foreach (var emitter in visual.GetComponentsInChildren<ParticleSystem>(true))
        { Require(Mathf.Abs(emitter.main.startSize.constantMin - .07f) < .0001f && Mathf.Abs(emitter.main.startSize.constantMax - .13f) < .0001f, "Wrong splash size"); if (state == "Before") Require(!emitter.isPlaying && emitter.particleCount == 0, "Before has live particles"); }
        Require(Mathf.Abs(visual.Find("FallingWater").GetComponent<SpriteRenderer>().sharedMaterial.GetFloat("_SplashScale") - 1.6f) < .0001f, "Wrong impact size");
        return "PASS: " + state + "; complete production references, no experimental dependencies or new physics, large splashes, shaders compile";
    }
    public static string EnterPlay()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Edit Mode required"); Validate("After");
        SessionState.SetBool("FountainWater.Background", Application.runInBackground); EditorApplication.isPlaying = true; return "Play requested";
    }
    public static string EnableRuntimeBackground()
    {
        Require(EditorApplication.isPlaying, "Play Mode required"); Application.runInBackground = true;
        var body = Scene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<UltimaChamada.Player.PlayerMovement>()).Single().GetComponent<Rigidbody2D>();
        body.position = new Vector2(0, -3); body.linearVelocity = Vector2.zero;
        return "Temporary runtime background enabled; player beside current fountain for evidence";
    }
    public static string StopPlay()
    { EditorApplication.isPlaying = false; return "Exit Play requested"; }
    public static string RestoreSavedBefore()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Wait for Edit Mode");
        string expected = (string)JObject.Parse(File.ReadAllText(Evidence + "/integration.json"))["sceneSha256"];
        Require(Hash(ScenePath) == expected, "Saved integration changed; preserve current scene");
        // This discards only this helper's unsaved After preview; the dirty source was backed up and saved at integration.
        EditorSceneManager.CloseScene(Scene(), true); EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive); SceneManager.SetActiveScene(Scene());
        Application.runInBackground = SessionState.GetBool("FountainWater.Background", false);
        return Validate("Before") + "; " + CheckPreserved();
    }
    static UnityEngine.Camera captureCamera;
    static UnityEngine.Camera CaptureCamera(float size)
    {
        if (!captureCamera)
        {
            captureCamera = Scene().GetRootGameObjects().Where(g => g.name == "FountainWaterEvidenceCamera").Select(g => g.GetComponent<UnityEngine.Camera>()).SingleOrDefault();
            if (!captureCamera)
            {
                var source = Scene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<UnityEngine.Camera>(true)).Single();
                var go = new GameObject("FountainWaterEvidenceCamera"); SceneManager.MoveGameObjectToScene(go, Scene());
                captureCamera = go.AddComponent<UnityEngine.Camera>(); captureCamera.CopyFrom(source); captureCamera.enabled = false;
                if (source.TryGetComponent<UniversalAdditionalCameraData>(out var data)) EditorUtility.CopySerialized(data, go.AddComponent<UniversalAdditionalCameraData>());
            }
        }
        captureCamera.orthographicSize = size; captureCamera.aspect = 16f / 9f;
        var center = Fountain().bounds.center; captureCamera.transform.position = new Vector3(center.x, center.y, -10); captureCamera.transform.rotation = Quaternion.identity;
        return captureCamera;
    }
    public static string PoseForDepth(bool behind)
    {
        Require(EditorApplication.isPlaying, "Play required");
        var body = Scene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<UltimaChamada.Player.PlayerMovement>()).Single().GetComponent<Rigidbody2D>();
        body.position = new Vector2(0, behind ? 1.9f : -.7f); body.linearVelocity = Vector2.zero;
        return "Temporary depth pose; wait for next game frame";
    }
    public static string CaptureDepth(string label)
    {
        Require(EditorApplication.isPlaying && (label == "front" || label == "behind"), "Depth pose and Play required");
        var player = Scene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<UltimaChamada.Player.PlayerMovement>()).Single().GetComponentInChildren<SpriteRenderer>();
        var group = Fountain().GetComponent<SortingGroup>();
        Require(label == "front" ? player.sortingOrder > group.sortingOrder : player.sortingOrder < group.sortingOrder, "Wrong external depth order");
        Render(CaptureCamera(3.2f), Evidence + "/depth-" + label + ".png");
        File.WriteAllText(Evidence + "/depth-" + label + ".json", new JObject { ["playerOrder"] = player.sortingOrder, ["fountainOrder"] = Fountain().sortingOrder, ["groupOrder"] = group.sortingOrder, ["frame"] = Time.frameCount, ["playerPosition"] = player.transform.position.ToString("R") }.ToString());
        return "Depth rendered: " + label;
    }
    static void Render(UnityEngine.Camera camera, string path)
    {
        var previous = RenderTexture.active; var oldTarget = camera.targetTexture;
        var target = RenderTexture.GetTemporary(960, 540, 24); var texture = new Texture2D(960, 540, TextureFormat.RGB24, false);
        try { camera.targetTexture = target; camera.Render(); RenderTexture.active = target; texture.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); texture.Apply(); File.WriteAllBytes(path, texture.EncodeToPNG()); }
        finally { camera.targetTexture = oldTarget; RenderTexture.active = previous; RenderTexture.ReleaseTemporary(target); Object.DestroyImmediate(texture); }
    }
    static EditorApplication.CallbackFunction recordUpdate;
    static float startTime, recordSize; static int captured, firstFrame, lastFrame; static string recordLabel, frames;
    static JArray errors;
    static void OnLog(string message, string stack, LogType type)
    { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(message); }
    public static string Capture(string label, float size)
    {
        Require(EditorApplication.isPlaying, "Actual Play Mode required"); Require(recordUpdate == null, "Recording already active"); Require(label.All(c => char.IsLetterOrDigit(c) || c == '-'), "Bad label");
        Validate("After"); var camera = CaptureCamera(size); recordSize = size; recordLabel = label;
        frames = "Logs/FountainWater/frames-" + label; Directory.CreateDirectory(frames);
        var renderers = Fountain().transform.Find("WaterEffects").GetComponentsInChildren<Renderer>(true); var enabled = renderers.Select(r => r.enabled).ToArray();
        try { foreach (var r in renderers) r.enabled = false; Render(camera, Evidence + "/static-" + label + ".png"); }
        finally { for (int i = 0; i < renderers.Length; i++) renderers[i].enabled = enabled[i]; }
        captured = 0; firstFrame = lastFrame = Time.frameCount; startTime = Time.unscaledTime; errors = new JArray(); Application.logMessageReceived += OnLog;
        recordUpdate = RecordFrame; EditorApplication.update += recordUpdate; WriteRecording("running"); return "Recording actual plaza, 72 frames/6 seconds at 12 fps";
    }
    static void RecordFrame()
    {
        try
        {
            if (!EditorApplication.isPlaying) { Finish("interrupted"); return; }
            if (Time.frameCount == lastFrame || Time.unscaledTime - startTime < captured / 12f) return;
            lastFrame = Time.frameCount; Render(captureCamera, frames + "/frame-" + captured.ToString("000") + ".png"); captured++;
            if (captured >= 72) Finish("completed");
        }
        catch (Exception exception) { Debug.LogException(exception); Finish("failed"); }
    }
    static void WriteRecording(string status)
    {
        var source = Fountain(); var emitters = source.GetComponentsInChildren<ParticleSystem>(true);
        File.WriteAllText(Evidence + "/recording-" + recordLabel + ".json", new JObject { ["status"] = status, ["frames"] = captured, ["fps"] = 12, ["firstFrame"] = firstFrame, ["lastFrame"] = lastFrame, ["elapsed"] = Time.unscaledTime - startTime, ["orthographicSize"] = recordSize, ["frameDirectory"] = frames, ["particleCounts"] = new JArray(emitters.Select(p => p.particleCount)), ["sourceOrder"] = source.sortingOrder, ["groupOrder"] = source.GetComponent<SortingGroup>().sortingOrder, ["errors"] = errors }.ToString());
    }
    static void Finish(string status)
    { EditorApplication.update -= recordUpdate; recordUpdate = null; Application.logMessageReceived -= OnLog; WriteRecording(status); }
}

using System;
using UltimaChamada.Audio;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Editor authoring only (UI02): scene wiring and build for the S1/S2 leftovers.
// Batch: copy to Assets/Editor/_AgentTemp/, run
//   Unity -batchmode -projectPath . -executeMethod Ui02Setup.ConfigureScenes -quit
//   Unity -batchmode -projectPath . -executeMethod Ui02Setup.ConfigureBuild -quit
//   Unity -batchmode -projectPath . -executeMethod Ui02Setup.BuildMac -quit
//   Unity -batchmode -projectPath . -executeMethod Ui02Setup.BuildWindows -quit
// then delete Assets/Editor/_AgentTemp.
public static class Ui02Setup
{
    private const string Plaza = "Assets/Scenes/PracaTeste.unity";
    private const string Sfx = "Assets/Audio/SFX/";
    // UI04-BUILD: the main flow (title, V2 plaza, Cafeteria, Tower, UI07 Ending); PracaTeste stays out of the build. S4-MA-05: with
    // the Cafeteria in the build the plaza gate leads there; the stand-in stays as SceneExit's fallback.
    private static readonly string[] BuildScenes =
    {
        "Assets/Scenes/Title.unity",
        "Assets/Scenes/PlazaTerrainV2Prototype.unity",
        "Assets/Scenes/Cafeteria.unity",
        "Assets/Scenes/Tower.unity",
        "Assets/Scenes/Ending.unity",
        "Assets/Scenes/CafeteriaEmBreve.unity"
    };

    public static void ConfigureScenes()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");

        // UI02-TYPE: the retained PracaTeste reveals at the configured default speed.
        SetRevealSpeed(Plaza, 40f);

        // UI02-SFX: provisional investigation sounds in PracaTeste.
        var scene = EditorSceneManager.OpenScene(Plaza, OpenSceneMode.Single);
        // Without a listener nothing is audible; the scene camera hears the plaza (2D, non-spatial sounds).
        var camera = Camera.main != null ? Camera.main : Object.FindAnyObjectByType<Camera>();
        if (Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include).Length == 0)
            camera.gameObject.AddComponent<AudioListener>();
        var old = GameObject.Find("InvestigationAudio");
        if (old != null) Object.DestroyImmediate(old);
        var host = new GameObject("InvestigationAudio");
        host.SetActive(false);
        var source = host.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        var sfx = host.AddComponent<InvestigationSfx>();
        sfx.Configure(Object.FindAnyObjectByType<InvestigationState>(), source,
            Clip("SFX_clue"), Clip("SFX_memory_found"), Clip("SFX_memory_recovered"));
        EditorUtility.SetDirty(sfx);
        host.SetActive(true);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("UI02 scenes configured.");
    }

    public static void ConfigureBuild()
    {
        EditorBuildSettings.scenes = Array.ConvertAll(BuildScenes, path => new EditorBuildSettingsScene(path, true));
        PlayerSettings.productName = "Última Chamada";
        AssetDatabase.SaveAssets();
        Debug.Log("UI02 build settings configured.");
    }

    public static void BuildMac()
    {
        UnityEditor.OSXStandalone.UserBuildSettings.architecture = UnityEditor.Build.OSArchitecture.x64ARM64;
        Build(BuildTarget.StandaloneOSX, "Builds/macOS/UltimaChamada.app");
    }

    public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, "Builds/Windows/UltimaChamada.exe");

    private static void Build(BuildTarget target, string path)
    {
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = BuildScenes,
            locationPathName = path,
            target = target,
            options = BuildOptions.None
        });
        Debug.Log($"UI02 build {target}: {report.summary.result}, {report.summary.totalErrors} errors, {report.summary.totalSize} bytes -> {path}");
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new InvalidOperationException("Build failed: " + target);
    }

    private static void SetRevealSpeed(string scenePath, float speed)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        foreach (var view in Object.FindObjectsByType<DialogueView>(FindObjectsInactive.Include))
        {
            var so = new SerializedObject(view);
            so.FindProperty("charactersPerSecond").floatValue = speed;
            so.ApplyModifiedPropertiesWithoutUndo();
            if (PrefabUtility.IsPartOfPrefabInstance(view)) PrefabUtility.RecordPrefabInstancePropertyModifications(view);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static AudioClip Clip(string name)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Sfx + name + ".wav");
        if (clip == null) throw new InvalidOperationException("Missing clip " + name);
        return clip;
    }
}

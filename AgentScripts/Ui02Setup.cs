using System;
using System.Diagnostics;
using System.IO;
using UltimaChamada.Audio;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;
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
        const string app = "Builds/macOS/UltimaChamada.app";
        Build(BuildTarget.StandaloneOSX, app);
        SignMacApp(app);
    }

    // BUG-025: Unity names the executable after productName, and codesign does not recognize the accented name as the main
    // executable, so the seal never matches. An ASCII name fixes it; the displayed name (CFBundleName) keeps the accent.
    private static void SignMacApp(string app)
    {
        const string executable = "UltimaChamada";
        var folder = Path.Combine(app, "Contents/MacOS");
        var files = Directory.GetFiles(folder);
        if (files.Length != 1) throw new InvalidOperationException($"Expected one executable in {folder}, found {files.Length}.");
        if (Path.GetFileName(files[0]) != executable) File.Move(files[0], Path.Combine(folder, executable));
        Run("/usr/bin/plutil", $"-replace CFBundleExecutable -string {executable} \"{app}/Contents/Info.plist\"");
        Run("/usr/bin/codesign", $"--force --deep --sign - \"{app}\"");
        Run("/usr/bin/codesign", $"--verify --deep --strict \"{app}\"");
        Debug.Log("UI02 macOS signature verified: " + app);
    }

    private static void Run(string tool, string arguments)
    {
        using var process = Process.Start(new ProcessStartInfo(tool, arguments)
            { UseShellExecute = false, RedirectStandardError = true });
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0) throw new InvalidOperationException($"{tool} {arguments} failed ({process.ExitCode}): {error}");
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

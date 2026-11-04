using System;
using System.Linq;
using UltimaChamada.Audio;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Editor authoring only: retain UI02 audio/reveal without replacing the PR 8 HUD.
// Does not enter Play Mode, execute tests, or save other loaded scenes.
public static class Pr8ConflictResolution
{
    public static string Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Stop Play Mode before scene authoring.");
        const string path = "Assets/Scenes/PracaTeste.unity";
        var scene = SceneManager.GetSceneByPath(path);
        bool opened = !scene.IsValid() || !scene.isLoaded;
        if (!opened && scene.isDirty)
            throw new InvalidOperationException("PracaTeste has unsaved edits; save it before authoring.");
        var previous = SceneManager.GetActiveScene();
        if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
        try
        {
            var roots = scene.GetRootGameObjects();
            var state = roots.SelectMany(r => r.GetComponentsInChildren<InvestigationState>(true)).Single();
            var camera = roots.SelectMany(r => r.GetComponentsInChildren<Camera>(true)).Single();
            var clips = new[] { "SFX_clue", "SFX_memory_found", "SFX_memory_recovered" }
                .Select(n => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/" + n + ".wav")).ToArray();
            if (clips.Any(c => !c)) throw new InvalidOperationException("UI02 audio clips are missing.");
            if (!camera.GetComponent<AudioListener>()) camera.gameObject.AddComponent<AudioListener>();
            var host = roots.SingleOrDefault(r => r.name == "InvestigationAudio");
            if (!host)
            {
                host = new GameObject("InvestigationAudio");
                SceneManager.MoveGameObjectToScene(host, scene);
            }
            var source = host.GetComponent<AudioSource>();
            if (!source) source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            var sfx = host.GetComponent<InvestigationSfx>();
            if (!sfx) sfx = host.AddComponent<InvestigationSfx>();
            sfx.Configure(state, source, clips[0], clips[1], clips[2]);
            EditorUtility.SetDirty(sfx);
            foreach (var view in roots.SelectMany(r => r.GetComponentsInChildren<DialogueView>(true)))
            {
                var data = new SerializedObject(view);
                data.FindProperty("charactersPerSecond").floatValue = 40f;
                data.ApplyModifiedPropertiesWithoutUndo();
                if (PrefabUtility.IsPartOfPrefabInstance(view))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(view);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save PracaTeste.");
            return "PracaTeste: PR 8 HUD and three clues retained; UI02 audio/listener and reveal authored. No tests or Play Mode executed.";
        }
        finally
        {
            if (opened) EditorSceneManager.CloseScene(scene, true);
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
        }
    }
}

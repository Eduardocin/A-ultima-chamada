using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UltimaChamada.NPC;

public static class CaioAnimationIntegration
{
    private const string Evidence = "docs/evidence/plaza-narrative-assets/caio-runtime";

    public static string ApplyToPrefab()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/PlazaTerrainV2Prototype.unity") throw new InvalidOperationException("Open the V2 scene first.");
        var actor = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<CaioIdleAnimator>(true)).Single();
        var path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(actor.gameObject);
        if (path != "Assets/Prefabs/Narrative/CaioNarrative.prefab") throw new InvalidOperationException("Unexpected Caio prefab: " + path);
        if (PrefabUtility.IsAddedComponentOverride(actor))
            PrefabUtility.ApplyAddedComponent(actor, path, InteractionMode.AutomatedAction);
        var sprite = new SerializedObject(actor.GetComponent<SpriteRenderer>()).FindProperty("m_Sprite");
        if (sprite.prefabOverride) PrefabUtility.ApplyPropertyOverride(sprite, path, InteractionMode.AutomatedAction);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        return "Idle applied to CaioNarrative prefab; V2 inherits the animator and sprite.\n" + Inspect();
    }

    public static string CaptureRuntime()
    {
        if (!EditorApplication.isPlaying) throw new InvalidOperationException("Capture in Play Mode only.");
        var actor = UnityEngine.Object.FindAnyObjectByType<CaioIdleAnimator>();
        var renderer = actor.GetComponent<SpriteRenderer>();
        var seen = new HashSet<int>();
        var report = new List<string>();
        Directory.CreateDirectory(Evidence);
        EditorApplication.CallbackFunction observe = null;
        observe = () => {
            if (!EditorApplication.isPlaying || !actor) { EditorApplication.update -= observe; return; }
            if (!seen.Add(actor.FrameIndex)) return;
            report.Add("frame=" + Time.frameCount + " time=" + Time.time + " index=" + actor.FrameIndex + " sprite=" + renderer.sprite.name);
            var source = GameObject.Find("Plaza/PlazaCamera").GetComponent<Camera>();
            var temporary = new GameObject("Caio runtime observation") { hideFlags = HideFlags.HideAndDontSave };
            var camera = temporary.AddComponent<Camera>();
            camera.CopyFrom(source);
            camera.enabled = false;
            camera.transform.position = new Vector3(actor.transform.position.x, actor.transform.position.y + .8f, source.transform.position.z);
            camera.orthographicSize = 2f;
            camera.aspect = 1f;
            var target = RenderTexture.GetTemporary(640, 640, 24);
            var previous = RenderTexture.active;
            var pixels = new Texture2D(640, 640, TextureFormat.RGB24, false);
            try {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                pixels.ReadPixels(new Rect(0, 0, 640, 640), 0, 0);
                pixels.Apply();
                File.WriteAllBytes(Evidence + "/frame-" + actor.FrameIndex + ".png", pixels.EncodeToPNG());
                File.WriteAllLines(Evidence + "/observation.txt", report);
            } finally {
                camera.targetTexture = null;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.DestroyImmediate(pixels);
                UnityEngine.Object.DestroyImmediate(temporary);
            }
            if (seen.Count == 4) EditorApplication.update -= observe;
        };
        EditorApplication.update += observe;
        return "Capturing the four displayed sprites from the live V2 scene, without moving the player.";
    }

    public static string Inspect()
    {
        var scene = SceneManager.GetActiveScene();
        var actors = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<CaioIdleAnimator>(true));
        return "scene=" + scene.path + " dirty=" + scene.isDirty + " play=" + EditorApplication.isPlaying
            + " paused=" + EditorApplication.isPaused + " frame=" + Time.frameCount + " time=" + Time.time + " scale=" + Time.timeScale + "\n"
            + string.Join("\n", actors.Select(actor => {
                var data = new SerializedObject(actor);
                var frames = data.FindProperty("idleFrames");
                return actor.name + " active=" + actor.gameObject.activeInHierarchy + " enabled=" + actor.enabled
                    + " index=" + actor.FrameIndex + " renderer=" + data.FindProperty("targetRenderer").objectReferenceValue
                    + " frames=" + string.Join(",", Enumerable.Range(0, frames.arraySize).Select(i => frames.GetArrayElementAtIndex(i).objectReferenceValue?.name ?? "MISSING"))
                    + " sprite=" + actor.GetComponent<SpriteRenderer>()?.sprite?.name;
            }));
    }
}

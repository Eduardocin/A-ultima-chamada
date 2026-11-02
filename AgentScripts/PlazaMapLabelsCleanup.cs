using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PlazaMapLabelsCleanup
{
    private static string PathOf(Transform value) => value.parent ? PathOf(value.parent) + "/" + value.name : value.name;

    public static string Inspect()
    {
        var scene = SceneManager.GetActiveScene();
        return "scene=" + scene.path + " dirty=" + scene.isDirty + " play=" + EditorApplication.isPlaying + "\n"
            + string.Join("\n", scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<TextMesh>(true))
                .Select(label => PathOf(label.transform) + " active=" + label.gameObject.activeSelf + " text=" + label.text));
    }

    public static string Apply()
    {
        var scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlaying || scene.path != "Assets/Scenes/PlazaTerrainV2Prototype.unity")
            throw new InvalidOperationException("Open the V2 scene in Edit Mode.");
        var labels = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<TextMesh>(true))
            .Where(label => label.name.StartsWith("Region_", StringComparison.Ordinal) && label.transform.parent?.name == "Plaza").ToArray();
        if (labels.Length != 5 || labels.Any(label => label.transform.childCount != 0
            || label.GetComponents<Component>().Any(component => !(component is Transform) && !(component is TextMesh) && !(component is MeshRenderer))))
            throw new InvalidOperationException("Expected five standalone region labels only.");
        var before = Inspect();
        Capture("before");
        foreach (var label in labels)
        {
            Undo.RecordObject(label.gameObject, "Hide Plaza region label");
            label.gameObject.SetActive(false);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save V2.");
        Capture("after");
        var report = "MAP-LABEL-01/02 — Editor inspection; no gameplay route or automated tests.\nBefore:\n" + before + "\nAfter:\n" + Inspect();
        File.WriteAllText("docs/evidence/plaza-label-cleanup/inspection.txt", report);
        return report;
    }

    private static void Capture(string name)
    {
        var source = GameObject.Find("Plaza/PlazaCamera").GetComponent<Camera>();
        var temporary = new GameObject("Map label review") { hideFlags = HideFlags.HideAndDontSave };
        var camera = temporary.AddComponent<Camera>();
        camera.CopyFrom(source);
        camera.enabled = false;
        camera.transform.position = new Vector3(0f, 0f, source.transform.position.z);
        camera.transform.rotation = source.transform.rotation;
        camera.orthographicSize = 26f;
        camera.aspect = 4f / 3f;
        var target = RenderTexture.GetTemporary(1280, 960, 24);
        var previous = RenderTexture.active;
        var pixels = new Texture2D(1280, 960, TextureFormat.RGB24, false);
        try
        {
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            pixels.ReadPixels(new Rect(0, 0, 1280, 960), 0, 0);
            pixels.Apply();
            Directory.CreateDirectory("docs/evidence/plaza-label-cleanup");
            File.WriteAllBytes("docs/evidence/plaza-label-cleanup/" + name + ".png", pixels.EncodeToPNG());
        }
        finally
        {
            camera.targetTexture = null;
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.DestroyImmediate(pixels);
            UnityEngine.Object.DestroyImmediate(temporary);
        }
    }
}

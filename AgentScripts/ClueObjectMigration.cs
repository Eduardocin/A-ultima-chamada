using System;
using System.Linq;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Targeted, idempotent Editor migration for S2-FE-02. Does not rebuild the plaza.
public static class ClueObjectMigration
{
    private const string ScenePath = "Assets/Scenes/PracaTeste.unity";
    private const string PrefabFolder = "Assets/Prefabs/Interactables/";
    private const string DataFolder = "Assets/ScriptableObjects/Investigation/";

    public static string Migrate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode first.");
        var scene = SceneManager.GetSceneByPath(ScenePath);
        var opened = !scene.IsValid() || !scene.isLoaded;
        var previous = SceneManager.GetActiveScene();
        if (!opened && scene.isDirty) throw new InvalidOperationException("Save PracaTeste before migrating.");
        if (opened) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        try
        {
            var bench = All<Transform>(scene).Single(t => t.name == "ClueBench").gameObject;
            var photo = All<Transform>(scene).Single(t => t.name == "CluePhoto").gameObject;
            var state = All<InvestigationState>(scene).Single();
            var controller = All<DialogueController>(scene).Single();
            var noteData = Load<ClueData>("Clue_note");
            var photoData = Load<ClueData>("Clue_photo");
            var benchText = Load<DialogueData>("BenchExamine");
            var photoText = Load<DialogueData>("PhotoExamine");
            if (!noteData.IsValid || !photoData.IsValid || !benchText.IsValid || !photoText.IsValid)
                throw new InvalidOperationException("Invalid clue or dialogue content.");

            // Old scene overrides point to the component being replaced in the prefab.
            var benchOverrides = RetainedOverrides(bench);
            var photoOverrides = RetainedOverrides(photo);
            MigratePrefab("ClueBench");
            MigratePrefab("CluePhoto");

            var manager = state.GetComponent<ClueManager>() ?? state.gameObject.AddComponent<ClueManager>();
            SetReference(manager, "state", state);
            Wire(bench, benchOverrides, noteData, benchText, manager, controller);
            Wire(photo, photoOverrides, photoData, photoText, manager, controller);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            return "S2-FE-02: ClueBench and CluePhoto use ClueObject and the scene ClueManager; GUIDs preserved.";
        }
        finally
        {
            if (opened) EditorSceneManager.CloseScene(scene, true);
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
        }
    }

    private static void MigratePrefab(string name)
    {
        var path = PrefabFolder + name + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) throw new InvalidOperationException("Missing prefab: " + path);
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            var old = root.GetComponent<ClueInteractable>();
            var clue = root.GetComponent<ClueObject>();
            if (clue == null)
            {
                if (old == null) throw new InvalidOperationException("Missing clue component: " + path);
                var source = new SerializedObject(old);
                var renderer = source.FindProperty("spriteRenderer").objectReferenceValue as SpriteRenderer;
                var examined = source.FindProperty("examinedSprite").objectReferenceValue as Sprite;
                var collect = source.FindProperty("collectOnExamine").boolValue;
                clue = root.AddComponent<ClueObject>();
                SetReference(clue, "spriteRenderer", renderer);
                SetReference(clue, "examinedSprite", examined);
                var serialized = new SerializedObject(clue);
                serialized.FindProperty("collectOnExamine").boolValue = collect;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                Object.DestroyImmediate(old);
            }
            else if (old != null) Object.DestroyImmediate(old);
            if (root.GetComponent<SpriteRenderer>() == null) throw new InvalidOperationException("Missing renderer: " + path);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    private static PropertyModification[] RetainedOverrides(GameObject instance)
        => (PrefabUtility.GetPropertyModifications(instance) ?? Array.Empty<PropertyModification>())
            .Where(m => m.target != null && !(m.target is ClueInteractable)).ToArray();

    private static void Wire(GameObject instance, PropertyModification[] overrides, ClueData data,
        DialogueData text, ClueManager manager, DialogueController controller)
    {
        PrefabUtility.SetPropertyModifications(instance, overrides);
        var clue = instance.GetComponent<ClueObject>();
        if (clue == null || clue.GetType() != typeof(ClueObject))
            throw new InvalidOperationException("Prefab instance did not acquire ClueObject: " + instance.name);
        SetReference(clue, "clue", data);
        SetReference(clue, "examineDialogue", text);
        SetReference(clue, "clueManager", manager);
        SetReference(clue, "dialogueController", controller);
        PrefabUtility.RecordPrefabInstancePropertyModifications(clue);
    }

    private static T Load<T>(string name) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(DataFolder + name + ".asset");
        if (asset == null) throw new InvalidOperationException("Missing content: " + name);
        return asset;
    }

    private static T[] All<T>(Scene scene) where T : Component
        => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).ToArray();

    private static void SetReference(Object target, string field, Object value)
    {
        var serialized = new SerializedObject(target);
        var property = serialized.FindProperty(field);
        if (property == null) throw new InvalidOperationException("Missing field " + field + " on " + target);
        property.objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}

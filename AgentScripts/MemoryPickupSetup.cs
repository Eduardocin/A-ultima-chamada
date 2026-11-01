using System;
using System.Linq;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// S2-FE-01 targeted, idempotent Editor migration; does not rebuild the plaza.
public static class MemoryPickupSetup
{
    private const string ScenePath = "Assets/Scenes/PracaTeste.unity";
    private const string PrefabPath = "Assets/Prefabs/Interactables/ClueLetter.prefab";
    private const string Data = "Assets/ScriptableObjects/Investigation/";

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
            var letter = All<Transform>(scene).Single(t => t.name == "ClueLetter").gameObject;
            // Capture unrelated overrides before removing the old prefab component.
            var retained = (PrefabUtility.GetPropertyModifications(letter) ?? Array.Empty<PropertyModification>())
                .Where(m => m.target != null && !(m.target is ClueInteractable) && !(m.target is ClueObject)).ToArray();
            var memory = Load<MemoryData>("Memory_friendship");
            var text = Load<DialogueData>("LetterExamine");
            var note = Load<ClueData>("Clue_note");
            var photo = Load<ClueData>("Clue_photo");
            memory.Initialize(memory.Id, memory.Title, memory.AssociatedNpcId, new[] { note, photo });
            EditorUtility.SetDirty(memory);

            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                var old = root.GetComponent<ClueInteractable>();
                if (old != null) Object.DestroyImmediate(old);
                var clueObject = root.GetComponent<ClueObject>();
                if (clueObject != null) Object.DestroyImmediate(clueObject);
                var pickup = root.GetComponent<MemoryPickup>() ?? root.AddComponent<MemoryPickup>();
                Set(pickup, "spriteRenderer", root.GetComponent<SpriteRenderer>());
                Set(pickup, "memory", memory);
                Set(pickup, "pickupDialogue", text);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }

            PrefabUtility.SetPropertyModifications(letter, retained);
            var instance = letter.GetComponent<MemoryPickup>();
            if (instance == null) throw new InvalidOperationException("Prefab migration did not update the letter instance.");
            Set(instance, "state", All<InvestigationState>(scene).Single());
            Set(instance, "dialogueController", All<DialogueController>(scene).Single());
            var hud = All<InvestigationHudView>(scene).Single();
            var so = new SerializedObject(hud);
            var clues = so.FindProperty("clues");
            clues.arraySize = 2;
            clues.GetArrayElementAtIndex(0).objectReferenceValue = note;
            clues.GetArrayElementAtIndex(1).objectReferenceValue = photo;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            return "S2-FE-01: ClueLetter uses MemoryPickup; Amizade requires fragment discovery and two clues. GUIDs preserved.";
        }
        finally
        {
            if (opened) EditorSceneManager.CloseScene(scene, true);
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
        }
    }

    private static T Load<T>(string name) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(Data + name + ".asset");
        if (asset == null) throw new InvalidOperationException("Missing content: " + name);
        return asset;
    }

    private static T[] All<T>(Scene scene) where T : Component
        => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).ToArray();

    private static void Set(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}

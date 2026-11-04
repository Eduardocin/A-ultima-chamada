using System;
using System.Linq;
using System.Threading.Tasks;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Runtime-only FE-02 inspection. Never saves scene or assets.
public static class ClueObjectInspection
{
    public static async Task<string> CaptureBefore()
    {
        if (!Application.isPlaying) throw new InvalidOperationException("Enter Play Mode first.");
        var load = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
            "Assets/Scenes/PracaTeste.unity", new LoadSceneParameters(LoadSceneMode.Single));
        while (!load.isDone) await Task.Yield();
        var interaction = UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>();
        interaction.GetComponent<FoundationInputRouter>().enabled = false;
        var bench = Find("ClueBench");
        var body = interaction.GetComponent<Rigidbody2D>();
        body.position = (Vector2)bench.transform.position + Vector2.down * 0.7f;
        body.transform.position = body.position;
        Physics2D.SyncTransforms();
        interaction.SetFacingInput(Vector2.up);
        interaction.RefreshTarget();
        if (!ReferenceEquals(interaction.CurrentTarget, bench))
            throw new InvalidOperationException("Bench is not selected.");
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        for (var i = 0; i < 8; i++) await Task.Yield();
        ScreenCapture.CaptureScreenshot("/tmp/s2-fe-02-before.png");
        return Check();
    }

    public static async Task<string> CaptureAfter()
    {
        var interaction = UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>();
        if (!interaction.TryInteract()) throw new InvalidOperationException("Bench interaction failed.");
        if (!UnityEngine.Object.FindAnyObjectByType<DialogueController>().IsOpen)
            throw new InvalidOperationException("Bench dialogue did not open.");
        for (var i = 0; i < 8; i++) await Task.Yield();
        ScreenCapture.CaptureScreenshot("/tmp/s2-fe-02-after.png");
        return Check();
    }

    public static async Task<string> CapturePhotoBefore()
    {
        if (!Application.isPlaying) throw new InvalidOperationException("Enter Play Mode first.");
        var load = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
            "Assets/Scenes/PracaTeste.unity", new LoadSceneParameters(LoadSceneMode.Single));
        while (!load.isDone) await Task.Yield();
        var interaction = UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>();
        interaction.GetComponent<FoundationInputRouter>().enabled = false;
        var photo = Find("CluePhoto");
        var body = interaction.GetComponent<Rigidbody2D>();
        body.position = (Vector2)photo.transform.position + Vector2.down * 0.7f;
        body.transform.position = body.position;
        Physics2D.SyncTransforms();
        interaction.SetFacingInput(Vector2.up);
        interaction.RefreshTarget();
        if (!ReferenceEquals(interaction.CurrentTarget, photo))
            throw new InvalidOperationException("Photo is not selected.");
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        for (var i = 0; i < 8; i++) await Task.Yield();
        ScreenCapture.CaptureScreenshot("/tmp/s2-fe-02-photo-before.png");
        return Check();
    }

    public static async Task<string> CapturePhotoAfter()
    {
        var interaction = UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>();
        if (!interaction.TryInteract()) throw new InvalidOperationException("Photo interaction failed.");
        if (Find("CluePhoto").GetComponent<SpriteRenderer>().enabled)
            throw new InvalidOperationException("Collected photo is still visible.");
        for (var i = 0; i < 8; i++) await Task.Yield();
        ScreenCapture.CaptureScreenshot("/tmp/s2-fe-02-photo-after.png");
        return Check();
    }

    public static string Check()
    {
        var roots = SceneManager.GetActiveScene().GetRootGameObjects();
        var missing = roots.Sum(r => r.GetComponentsInChildren<Transform>(true)
            .Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)));
        var state = UnityEngine.Object.FindAnyObjectByType<InvestigationState>();
        var manager = UnityEngine.Object.FindAnyObjectByType<ClueManager>();
        var clues = new[] { Find("ClueBench"), Find("CluePhoto") };
        foreach (var clue in clues)
        {
            var serialized = new SerializedObject(clue);
            foreach (var field in new[] { "clue", "examineDialogue", "clueManager", "dialogueController", "spriteRenderer" })
                if (serialized.FindProperty(field).objectReferenceValue == null)
                    throw new InvalidOperationException("Missing " + field + " on " + clue.name);
        }
        return $"Missing scripts: {missing}; manager ready: {manager.CanRegister}; clues: {state.ClueCount}; " +
            $"bench sprite: {Find("ClueBench").GetComponent<SpriteRenderer>().sprite?.name}; " +
            $"photo visible: {Find("CluePhoto").GetComponent<SpriteRenderer>().enabled}";
    }

    private static ClueObject Find(string name)
        => UnityEngine.Object.FindObjectsByType<ClueObject>(FindObjectsInactive.Include)
            .Single(c => c.name == name && c.GetType() == typeof(ClueObject));
}

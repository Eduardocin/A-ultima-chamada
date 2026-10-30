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

// Runtime inspection only; never saves scene or content assets.
public static class MemoryPickupInspection
{
    public static async Task<string> Prepare()
    {
        if (!Application.isPlaying) throw new InvalidOperationException("Enter Play Mode first.");
        var load = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/PracaTeste.unity", new LoadSceneParameters(LoadSceneMode.Single));
        while (!load.isDone) await Task.Yield();
        var interaction = UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>();
        interaction.GetComponent<FoundationInputRouter>().enabled = false;
        var pickup = UnityEngine.Object.FindAnyObjectByType<MemoryPickup>();
        var body = interaction.GetComponent<Rigidbody2D>();
        body.position = (Vector2)pickup.transform.position + Vector2.down * 0.7f;
        body.transform.position = body.position;
        Physics2D.SyncTransforms();
        interaction.SetFacingInput(Vector2.up);
        interaction.RefreshTarget();
        if (!ReferenceEquals(interaction.CurrentTarget, pickup)) throw new InvalidOperationException("Fragment is not selected.");
        return Check();
    }

    public static async Task<string> CaptureBefore()
    {
        var result = await Prepare();
        var gameView = EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor"));
        gameView.Focus();
        for (var i = 0; i < 8; i++) await Task.Yield();
        ScreenCapture.CaptureScreenshot("/tmp/s2-fe-01-ui-before.png");
        return result;
    }

    public static async Task<string> CaptureAfter()
    {
        var result = Collect();
        for (var i = 0; i < 4; i++) await Task.Yield();
        ScreenCapture.CaptureScreenshot("/tmp/s2-fe-01-ui-after.png");
        return result;
    }

    public static string Collect()
    {
        var interaction = UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>();
        if (!interaction.TryInteract()) throw new InvalidOperationException("Collection failed.");
        return Check();
    }

    public static string Check()
    {
        var roots = SceneManager.GetActiveScene().GetRootGameObjects();
        var missing = roots.Sum(r => r.GetComponentsInChildren<Transform>(true)
            .Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)));
        var pickup = UnityEngine.Object.FindAnyObjectByType<MemoryPickup>();
        var serialized = new SerializedObject(pickup);
        foreach (var field in new[] { "memory", "state", "pickupDialogue", "dialogueController", "spriteRenderer" })
            if (serialized.FindProperty(field).objectReferenceValue == null) throw new InvalidOperationException("Missing reference: " + field);
        var state = UnityEngine.Object.FindAnyObjectByType<InvestigationState>();
        var memory = (MemoryData)serialized.FindProperty("memory").objectReferenceValue;
        return $"Missing scripts: {missing}; sprite loaded: {pickup.GetComponent<SpriteRenderer>().sprite != null}; discovered: {state.IsDiscovered(memory)}; recovered: {state.IsRecovered(memory)}; clues: {state.ClueCount}; can interact: {pickup.CanInteract}";
    }
}

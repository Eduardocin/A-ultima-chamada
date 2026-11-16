using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UltimaChamada.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Final smoke observation only. Never a production dependency or a full manual route.
public static class PlazaNarrativeObserve
{
    const string Evidence = "docs/evidence/aurora-narrative-integration/";

    static GameObject Plaza()
    {
        if (!Application.isPlaying) throw new InvalidOperationException("Play Mode required");
        return SceneManager.GetSceneByPath("Assets/Scenes/PlazaTerrainV2Prototype.unity").GetRootGameObjects().Single(g => g.name == "Plaza");
    }

    public static string Snapshot(string name)
    {
        var plaza = Plaza();
        // Runtime-only; leaving Play restores the project's original setting.
        Application.runInBackground = true;
        var state = plaza.GetComponentInChildren<InvestigationState>();
        var memory = AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Memory_friendship.asset");
        var gate = plaza.GetComponentInChildren<MemoryGate>();
        var effect = plaza.GetComponentInChildren<FountainWaterEffect>();
        var water = new SerializedObject(effect).FindProperty("visualsRoot").objectReferenceValue as GameObject;
        var fountain = plaza.transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>();
        var report = new { playing = Application.isPlaying, frame = Time.frameCount, clues = state.ClueCount,
            recovered = state.IsRecovered(memory), fountain = AssetDatabase.GetAssetPath(fountain.sprite), water = water.activeSelf,
            activeLocalLights = plaza.GetComponentsInChildren<Light2D>(true).Count(l => l.enabled && l.lightType != Light2D.LightType.Global),
            gateOpen = gate.IsOpen, gateBlocker = gate.GetComponent<BoxCollider2D>().enabled,
            openPosts = gate.transform.Find("OpenPosts").gameObject.activeSelf,
            dialogueOpen = plaza.GetComponentInChildren<DialogueController>().IsOpen,
            movementEnabled = plaza.GetComponentInChildren<PlayerMovement>().ControlEnabled,
            missingScripts = plaza.GetComponentsInChildren<Transform>(true).Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)) };
        string json = JsonConvert.SerializeObject(report, Formatting.Indented);
        File.WriteAllText(Evidence + name + ".json", json);
        return json;
    }

    public static string RecoverForPresentationCheck()
    {
        var plaza = Plaza();
        var state = plaza.GetComponentInChildren<InvestigationState>();
        var memory = AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Memory_friendship.asset");
        state.DiscoverMemory(memory);
        foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
        if (!state.TryReconstruct(memory, "caio")) throw new InvalidOperationException("Recovery failed");
        return Snapshot("smoke-after");
    }
}

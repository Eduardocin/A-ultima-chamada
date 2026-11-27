#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // S5-MA-02 and S5-MA-03 on the real Tower (PR #22, wired by Ui04Setup.ConfigureTower): it starts with the wind,
    // the final memory brings the theme, and leaving through the opened entrance reaches the Ending.
    public class TowerEndingTests
    {
        [UnityTearDown]
        public IEnumerator Unload()
        {
            SceneTravelSession.Reset();
            Time.timeScale = 1f;
            AudioListener.pause = false;
            var loaded = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt).ToList();
            foreach (var each in loaded)
                if (each.isLoaded) foreach (var root in each.GetRootGameObjects()) root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("Tower test cleanup " + Time.frameCount));
            foreach (var each in loaded)
                if (each.isLoaded) yield return SceneManager.UnloadSceneAsync(each);
        }

        private static IEnumerator LoadTower()
        {
            SceneTravelSession.Reset();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Tower.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
        }

        private static T One<T>() where T : Object
        {
            var found = Object.FindObjectsByType<T>(FindObjectsInactive.Include)
                .Where(o => o is Component c && c.gameObject.scene == SceneManager.GetActiveScene()).ToArray();
            Assert.That(found.Length, Is.EqualTo(1), typeof(T).Name);
            return found[0];
        }

        // As after the real journey: Amizade and Música already recovered (SceneTravelSession carries them in play).
        private static void RecoverEarlierMemories()
        {
            var state = One<InvestigationState>();
            foreach (var path in new[] { "Assets/ScriptableObjects/Investigation/Memory_friendship.asset",
                         "Assets/ScriptableObjects/Investigation/Cafeteria/Memory_music.asset" })
            {
                var memory = AssetDatabase.LoadAssetAtPath<MemoryData>(path);
                state.DiscoverMemory(memory);
                foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
                Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True, path);
            }
        }

        private static IEnumerator RecoverTheFinalMemory()
        {
            var state = One<InvestigationState>();
            var memory = (MemoryData)new SerializedObject(One<PlazaMusic>()).FindProperty("memory").objectReferenceValue;
            Assert.That(memory.Id, Is.EqualTo("memory_tower"));
            state.DiscoverMemory(memory);
            foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True);
            var interlude = One<VideoInterlude>();
            if (interlude.IsPlaying) interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheTowerStartsWithTheWindAndTheFinalMemoryBringsTheTheme()
        {
            yield return LoadTower();
            var audio = One<AudioManager>();
            Assert.That(audio.CurrentMusic, Is.Null, "UI06 decision 2: the Tower starts without music.");
            Assert.That(audio.AmbienceSource.clip.name, Is.EqualTo("AMB_tower"));
            Assert.That(One<PauseMenu>(), Is.Not.Null);
            RecoverEarlierMemories();
            var label = (TMPro.TMP_Text)new SerializedObject(One<InvestigationHudView>()).FindProperty("label").objectReferenceValue;
            // The memory chain: the earlier two collapse to one line each, the final one is active (PR #22's theme shows
            // the objective outside the HUD, so the label carries no objective line).
            Assert.That(label.text, Does.StartWith("Memória: Amizade — recuperada"), label.text);
            Assert.That(label.text, Does.Contain("Memória: Música — recuperada"));
            Assert.That(label.text, Does.Contain("— não descoberta"), "The final memory is the active one.");
            yield return RecoverTheFinalMemory();
            Assert.That(audio.CurrentMusic.name, Is.EqualTo("MUS_final"));
            Assert.That(audio.AmbienceSource.clip.name, Is.EqualTo("AMB_tower_recovered"));
            Assert.That(label.text, Does.Contain("— recuperada\n").Or.EndsWith("— recuperada"), label.text);
        }

        [UnityTest]
        public IEnumerator LeavingTheTowerAfterTheMemoryReachesTheEnding()
        {
            yield return LoadTower();
            var exit = One<SceneExit>();
            Assert.That(exit.Destination, Is.EqualTo("Ending"));
            var body = One<PlayerMovement>().GetComponent<Rigidbody2D>();

            body.position = exit.transform.position; // before the memory the entrance stays shut
            for (var i = 0; i < 10; i++) yield return new WaitForFixedUpdate();
            Assert.That(One<SceneFader>().IsLeaving, Is.False, "No ending before the final memory.");

            body.position = new Vector2(0f, -6.15f);
            for (var i = 0; i < 10; i++) yield return new WaitForFixedUpdate(); // let physics register leaving the trigger
            yield return RecoverTheFinalMemory();
            Assert.That(One<MemoryGate>().IsOpen, Is.True);
            var audio = One<AudioManager>();
            var before = audio.SfxPlayCount;
            body.position = exit.transform.position;
            for (var t = 0f; t < 3f && !One<SceneFader>().IsLeaving; t += Time.unscaledDeltaTime) yield return null;
            Assert.That(audio.LastSfx.name, Is.EqualTo("SFX_door"));
            Assert.That(audio.SfxPlayCount, Is.GreaterThan(before));
            for (var t = 0f; t < 10f && SceneManager.GetActiveScene().name != "Ending"; t += Time.unscaledDeltaTime) yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Ending"));
            yield return null;
            Assert.That(One<AudioManager>().CurrentMusic.name, Is.EqualTo("MUS_final"), "The theme carries on into the Ending.");
        }
    }
}
#endif

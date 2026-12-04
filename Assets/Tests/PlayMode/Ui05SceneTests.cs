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
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // S4-MA-02/04/05 on the real Cafeteria (Eduardo's scene, wired by Ui04Setup.ConfigureCafeteria) and on the
    // way there from the V2 plaza. Loading by name needs the Cafeteria in the build settings (Ui02Setup).
    public class Ui05SceneTests
    {
        private const string V2 = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
        private const string Cafeteria = "Assets/Scenes/Cafeteria.unity";

        [UnityTearDown]
        public IEnumerator Unload()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            var loaded = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt).ToList();
            foreach (var each in loaded)
                if (each.isLoaded) foreach (var root in each.GetRootGameObjects()) root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("UI05 test cleanup " + Time.frameCount));
            foreach (var each in loaded)
                if (each.isLoaded) yield return SceneManager.UnloadSceneAsync(each);
        }

        private static IEnumerator Load(string path)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null; // Start
        }

        private static T One<T>() where T : Object
        {
            var found = Object.FindObjectsByType<T>(FindObjectsInactive.Include);
            Assert.That(found.Length, Is.EqualTo(1), typeof(T).Name);
            return found[0];
        }

        private static Object Reference(Object target, string name)
            => new SerializedObject(target).FindProperty(name).objectReferenceValue;

        private static MemoryGate NorthGate() => GameObject.Find("ClosedGate").GetComponent<MemoryGate>();
        private static SceneExit NorthExit() => GameObject.Find("GateExit").GetComponent<SceneExit>();

        [UnityTest]
        public IEnumerator TheCafeteriaStartsQuietWithItsHudAndFlow()
        {
            yield return Load(Cafeteria);
            var audio = One<AudioManager>();
            Assert.That(audio.CurrentMusic, Is.Null, "UI05 decision 6: no music before the memory.");
            Assert.That(audio.AmbienceSource.clip.name, Is.EqualTo("AMB_cafe"));
            Assert.That(audio.AmbienceSource.isPlaying, Is.True);
            var music = One<PlazaMusic>();
            Assert.That(((MemoryData)Reference(music, "memory")).Id, Is.EqualTo("music"));
            Assert.That(Reference(music, "presentation"), Is.SameAs(One<MemoryPresentation>()));
            Assert.That(Reference(One<PauseMenu>(), "fader"), Is.SameAs(One<SceneFader>()));
            Assert.That(One<EventSystem>(), Is.Not.Null);
            var hud = new SerializedObject(One<InvestigationHudView>()).FindProperty("memories");
            Assert.That(hud.arraySize, Is.EqualTo(2), "S4-MA-04: Amizade, then Música.");
            Assert.That(((MemoryData)hud.GetArrayElementAtIndex(0).FindPropertyRelative("memory").objectReferenceValue).Id,
                Is.EqualTo("friendship"));
        }

        // S4-MA-02: recovering Música (no video yet) brings the gramophone in once the dialogue closes.
        [UnityTest]
        public IEnumerator RecoveringTheMusicPlaysTheGramophoneAfterTheDialogue()
        {
            yield return Load(Cafeteria);
            var audio = One<AudioManager>();
            var state = One<InvestigationState>();
            var dialogue = One<DialogueController>();
            var memory = (MemoryData)Reference(One<PlazaMusic>(), "memory");
            var lines = ScriptableObject.CreateInstance<DialogueData>();
            lines.Initialize("Dona Marta", new[] { "Era a música da Helena." });
            state.DiscoverMemory(memory);
            foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
            Assert.That(dialogue.TryOpen(lines), Is.True);
            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True);
            Assert.That(audio.CurrentMusic, Is.Null, "No gramophone under the recovery dialogue.");
            dialogue.Close();
            var interlude = One<VideoInterlude>(); // UI14: the gramophone comes after the Música video
            if (interlude.IsPlaying) interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            yield return null;
            Assert.That(audio.CurrentMusic.name, Is.EqualTo("MUS_cafe_gramophone"));
            Assert.That(audio.AmbienceSource.clip.name, Is.EqualTo("AMB_cafe_recovered"));
            Object.Destroy(lines);
        }

        // S4-MA-05: with the gate open, walking into the plaza exit fades into the Cafeteria.
        [UnityTest]
        public IEnumerator ThePlazaGateLeadsIntoTheCafeteria()
        {
            yield return Load(V2);
            var state = One<InvestigationState>();
            var memory = (MemoryData)Reference(NorthGate(), "memory");
            state.DiscoverMemory(memory);
            foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True);
            var interlude = One<VideoInterlude>();
            if (interlude.IsPlaying) interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            Assert.That(NorthGate().IsOpen, Is.True);

            var body = One<PlayerMovement>().GetComponent<Rigidbody2D>();
            body.position = NorthExit().transform.position;
            for (var t = 0f; t < 10f && SceneManager.GetActiveScene().name != "Cafeteria"; t += Time.unscaledDeltaTime)
                yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Cafeteria"));
        }
    }
}
#endif

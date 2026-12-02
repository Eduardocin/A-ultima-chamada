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
    // S4-MA-04/05 end to end, with the travel state of PR #16: Amizade recovered in the plaza crosses the gate,
    // and in the Cafeteria the HUD collapses it to one line while the room waits, silent, for Música.
    public class CafeteriaJourneyTests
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("Journey test cleanup " + Time.frameCount));
            foreach (var each in loaded)
                if (each.isLoaded) yield return SceneManager.UnloadSceneAsync(each);
        }

        private static T One<T>() where T : Object
        {
            var found = Object.FindObjectsByType<T>(FindObjectsInactive.Include)
                .Where(o => o is Component c && c.gameObject.scene == SceneManager.GetActiveScene()).ToArray();
            Assert.That(found.Length, Is.EqualTo(1), typeof(T).Name);
            return found[0];
        }

        private static Object Reference(Object target, string name)
            => new SerializedObject(target).FindProperty(name).objectReferenceValue;

        private static MemoryGate NorthGate() => GameObject.Find("ClosedGate").GetComponent<MemoryGate>();
        private static SceneExit NorthExit() => GameObject.Find("GateExit").GetComponent<SceneExit>();

        private static IEnumerator RecoverFriendshipAndCross()
        {
            SceneTravelSession.Reset();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/PlazaTerrainV2Prototype.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var state = One<InvestigationState>();
            var memory = (MemoryData)Reference(NorthGate(), "memory");
            state.DiscoverMemory(memory);
            foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True);
            var interlude = One<VideoInterlude>();
            if (interlude.IsPlaying) interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            One<PlayerMovement>().GetComponent<Rigidbody2D>().position = NorthExit().transform.position;
            for (var t = 0f; t < 10f && SceneManager.GetActiveScene().name != "Cafeteria"; t += Time.unscaledDeltaTime)
                yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Cafeteria"));
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheCafeteriaRemembersAmizadeAndShowsMusicaAsActive()
        {
            yield return RecoverFriendshipAndCross();
            var state = One<InvestigationState>();
            var hud = One<InvestigationHudView>();
            var label = (TMPro.TMP_Text)Reference(hud, "label");
            Assert.That(label.text, Does.StartWith("Memória: Amizade — recuperada"), label.text);
            Assert.That(label.text, Does.Contain("Memória: Música"), "Música is the active memory now.");
            Assert.That(label.text, Does.EndWith("Objetivo: investigue a cafeteria."));
            var audio = One<AudioManager>();
            Assert.That(audio.CurrentMusic, Is.Null, "The Cafeteria waits, silent, for its own memory.");
            Assert.That(audio.AmbienceSource.clip.name, Is.EqualTo("AMB_cafe"));
            Assert.That(state.ClueCount, Is.GreaterThan(0), "The plaza clues came along.");
        }

        // S6-MA-03 (door): crossing a passage plays the door sound as the fade out begins, both ways.
        [UnityTest]
        public IEnumerator CrossingADoorPlaysTheDoorSoundBothWays()
        {
            SceneTravelSession.Reset();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/PlazaTerrainV2Prototype.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var state = One<InvestigationState>();
            var memory = (MemoryData)Reference(NorthGate(), "memory");
            state.DiscoverMemory(memory);
            foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True);
            var interlude = One<VideoInterlude>();
            if (interlude.IsPlaying) interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            yield return Cross(NorthExit(), "Cafeteria");
            yield return null;
            yield return null;
            var back = Object.FindObjectsByType<SceneExit>(FindObjectsInactive.Include)
                .Single(e => e.gameObject.scene == SceneManager.GetActiveScene());
            yield return new WaitForSeconds(1f); // let the fade in end before leaving again
            yield return Cross(back, "PlazaTerrainV2Prototype");
        }

        private static IEnumerator Cross(SceneExit exit, string destination)
        {
            var audio = One<AudioManager>();
            var fader = One<SceneFader>();
            var before = audio.SfxPlayCount;
            One<PlayerMovement>().GetComponent<Rigidbody2D>().position = exit.transform.position;
            for (var t = 0f; t < 3f && !fader.IsLeaving; t += Time.unscaledDeltaTime) yield return null;
            Assert.That(fader.IsLeaving, Is.True, "The player crossed " + exit.name);
            Assert.That(audio.SfxPlayCount, Is.EqualTo(before + 1));
            Assert.That(audio.LastSfx.name, Is.EqualTo("SFX_door"));
            for (var t = 0f; t < 10f && SceneManager.GetActiveScene().name != destination; t += Time.unscaledDeltaTime)
                yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(destination));
        }

        [UnityTest]
        public IEnumerator RecoveringMusicaAfterTheJourneyBringsTheGramophone()
        {
            yield return RecoverFriendshipAndCross();
            var state = One<InvestigationState>();
            var music = (MemoryData)Reference(One<PlazaMusic>(), "memory");
            state.DiscoverMemory(music);
            foreach (var clue in music.RequiredClues) state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(music, music.AssociatedNpcId), Is.True);
            var interlude = One<VideoInterlude>(); // UI14: the gramophone comes after the Música video
            if (interlude.IsPlaying) interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            yield return null;
            Assert.That(One<AudioManager>().CurrentMusic.name, Is.EqualTo("MUS_cafe_gramophone"));
            var label = (TMPro.TMP_Text)Reference(One<InvestigationHudView>(), "label");
            Assert.That(label.text, Does.EndWith("Objetivo: siga o caminho até a Torre."));
        }
    }
}
#endif

#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // UI03 wiring on the real PracaTeste, as authored by AgentScripts/Ui03Setup.cs.
    public class PlazaAudioSceneTests
    {
        private const string Path = "Assets/Scenes/PracaTeste.unity";
        private Scene scene;
        private AudioManager audio;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Path, new LoadSceneParameters(LoadSceneMode.Single));
            scene = SceneManager.GetSceneByPath(Path);
            audio = One<AudioManager>();
            yield return null; // PlazaMusic.Start
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            if (scene.IsValid() && scene.isLoaded)
            {
                foreach (var root in scene.GetRootGameObjects()) root.SetActive(false);
                SceneManager.SetActiveScene(SceneManager.CreateScene("Plaza audio test cleanup"));
                yield return SceneManager.UnloadSceneAsync(scene);
            }
        }

        private T One<T>() where T : Component
        {
            var matches = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).ToArray();
            Assert.That(matches.Length, Is.EqualTo(1), typeof(T).Name);
            return matches[0];
        }

        private static Object Field(Object component, string name)
            => new SerializedObject(component).FindProperty(name).objectReferenceValue;

        private static InputAction Action(Object component, string name)
            => ((InputActionReference)Field(component, name)).action;

        [Test]
        public void OnlyTheWindPlaysFromTheStart()
        {
            // UI03-SILENCE: no music until the memory comes back.
            Assert.That(audio.CurrentMusic, Is.Null);
            Assert.That(audio.CurrentMusicSource.isPlaying, Is.False);
            Assert.That(audio.AmbienceVolume, Is.EqualTo(0.35f).Within(1e-4f));
            Assert.That(audio.AmbienceSource.clip.name, Is.EqualTo("AMB_plaza"));
            Assert.That(((AudioClip)Field(One<InvestigationSfx>(), "memoryRecoveredClip")).name, Is.EqualTo("SFX_bell_toll"));
            Assert.That(audio.AmbienceSource.isPlaying, Is.True);
        }

        [Test]
        public void EffectsShareTheManagerChannelAndThePlayer()
        {
            Assert.That(Field(One<InvestigationSfx>(), "source"), Is.SameAs(audio.SfxSource));
            var interaction = One<PlayerInteraction>();
            Assert.That(Field(One<FootstepSfx>(), "body"), Is.SameAs(interaction.GetComponent<Rigidbody2D>()));
            Assert.That(Field(One<GateSfx>(), "gate"), Is.SameAs(One<MemoryGate>()));
            var reader = One<PlayerInputReader>();
            Assert.That(Action(One<InteractionSfx>(), "interactAction"), Is.SameAs(Action(reader, "interactAction")));
            Assert.That(Action(One<PauseMenu>(), "cancelAction"), Is.SameAs(Action(reader, "cancelAction")));
        }

        [Test]
        public void PauseMenuIsHiddenAndHasAnEventSystem()
        {
            var menu = One<PauseMenu>();
            Assert.That(menu.IsPaused, Is.False);
            Assert.That(((GameObject)Field(menu, "panel")).activeInHierarchy, Is.False);
            Assert.That(One<EventSystem>().isActiveAndEnabled, Is.True);
            Assert.That(((InputSystemUIInputModule)One<BaseInputModule>()).actionsAsset, Is.Not.Null);
            menu.Pause();
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(One<FoundationInputRouter>().enabled, Is.False);
            var resume = (Button)Field(menu, "continueButton");
            Assert.That(EventSystem.current.currentSelectedGameObject, Is.SameAs(resume.gameObject), "Enter works without a mouse.");
            resume.onClick.Invoke();
            Assert.That(menu.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(One<FoundationInputRouter>().enabled, Is.True);
        }

        [UnityTest]
        public IEnumerator RecoveringTheMemoryAddsLayerFountainBellAndThenTheCreak()
        {
            var state = One<InvestigationState>();
            var memory = (MemoryData)Field(One<MemoryGate>(), "memory");
            state.DiscoverMemory(memory);
            foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
            var before = audio.SfxPlayCount;
            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True);
            Assert.That(audio.CurrentMusic.name, Is.EqualTo("MUS_plaza_recovered"));
            Assert.That(audio.AmbienceSource.clip.name, Is.EqualTo("AMB_plaza_recovered"));
            yield return null;
            Assert.That(audio.SfxPlayCount, Is.EqualTo(before), "The creak waits for the bell.");
            yield return new WaitForSeconds(1.7f);
            Assert.That(audio.LastSfx.name, Is.EqualTo("SFX_gate_open"));
            Assert.That(audio.SfxPlayCount, Is.EqualTo(before + 1));
        }
    }
}
#endif

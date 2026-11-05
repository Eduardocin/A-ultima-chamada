#if UNITY_EDITOR
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UltimaChamada.Tests
{
    // Keyboard rig shared by UI03 input tests: the real reader and router over DialogueTestScene,
    // with the Foundation actions instantiated once so every listener shares the same InputAction.
    public abstract class Ui03KeyboardFixture : InputTestFixture
    {
        private protected DialogueTestScene scene;
        protected FoundationInputRouter router;
        protected PlayerInputReader reader;
        protected Keyboard keyboard;
        protected InputActionAsset actions;
        protected AudioManager audio;
        protected readonly List<Object> owned = new List<Object>();

        [SetUp]
        public override void Setup()
        {
            base.Setup();
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
            scene = new DialogueTestScene();
            scene.Player.SetActive(false);
            reader = scene.Player.AddComponent<PlayerInputReader>();
            router = scene.Player.AddComponent<FoundationInputRouter>();
            actions = scene.Own(Object.Instantiate(AssetDatabase.LoadAssetAtPath<InputActionAsset>(
                "Assets/Settings/FoundationControls.inputactions")));
            DialogueTestScene.Assign(reader, "moveAction", Action("Move"));
            DialogueTestScene.Assign(reader, "interactAction", Action("Interact"));
            DialogueTestScene.Assign(reader, "cancelAction", Action("Cancel"));
            DialogueTestScene.Assign(router, "inputReader", reader);
            DialogueTestScene.Assign(router, "movement", scene.Movement);
            DialogueTestScene.Assign(router, "interaction", scene.Interaction);
            DialogueTestScene.Assign(router, "dialogueController", scene.Controller);
            scene.Player.SetActive(true);
            reader.SendMessage("OnApplicationFocus", true);
            scene.Refresh();
            audio = AudioManagerTests.Create(owned);
        }

        [TearDown]
        public override void TearDown()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
            if (scene != null && scene.Player != null) scene.Player.SetActive(false);
            scene?.Dispose();
            base.TearDown();
        }

        protected InputActionReference Action(string name)
            => scene.Own(InputActionReference.Create(actions.FindAction("Foundation/" + name, true)));

        protected void E() { Release(keyboard.eKey); Press(keyboard.eKey); }
        protected void Esc() { Release(keyboard.escapeKey); Press(keyboard.escapeKey); }
    }

    // UI03-SFX: the interaction click plays only when E actually interacts.
    public class InteractionSfxTests : Ui03KeyboardFixture
    {
        private InteractionSfx sfx;
        private AudioClip click;

        [SetUp]
        public void CreateSfx()
        {
            click = AudioManagerTests.Clip(owned, "click", 1);
            var host = new GameObject("InteractionSfx");
            owned.Add(host);
            host.SetActive(false);
            sfx = host.AddComponent<InteractionSfx>();
            sfx.Configure(Action("Interact"), scene.Interaction, audio, click);
            host.SetActive(true);
        }

        [Test]
        public void ClickOnInteractButNotOnDialogueAdvance()
        {
            E();
            Assert.That(scene.Controller.IsOpen, Is.True);
            Assert.That(audio.SfxPlayCount, Is.EqualTo(1));
            Assert.That(audio.LastSfx, Is.SameAs(click));
            E();
            E();
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(audio.SfxPlayCount, Is.EqualTo(1), "Advancing and closing the dialogue must not click.");
        }

        [Test]
        public void NoTargetNoClick()
        {
            scene.NpcObject.transform.position = new Vector3(1100f, 1000f);
            scene.Refresh();
            E();
            Assert.That(audio.SfxPlayCount, Is.Zero);
        }

        [Test]
        public void DisablingTheSfxKeepsTheSharedActionAlive()
        {
            sfx.enabled = false;
            E();
            Assert.That(scene.Controller.IsOpen, Is.True, "The reader still receives E.");
            Assert.That(audio.SfxPlayCount, Is.Zero);
        }
    }

    // UI03-PAUSE: Esc pauses without stealing the dialogue's Esc.
    public class PauseMenuTests : Ui03KeyboardFixture
    {
        private PauseMenu menu;
        private GameObject panel;

        [SetUp]
        public void CreateMenu()
        {
            panel = new GameObject("Pause panel");
            owned.Add(panel);
            panel.SetActive(false);
            var host = new GameObject("PauseMenu");
            owned.Add(host);
            host.SetActive(false);
            menu = host.AddComponent<PauseMenu>();
            menu.Configure(Action("Cancel"), scene.Controller, new Behaviour[] { router, scene.Interaction },
                audio, panel, null, null);
            host.SetActive(true);
        }

        [Test]
        public void EscPausesAndEscResumes()
        {
            Esc();
            Assert.That(menu.IsPaused, Is.True);
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(panel.activeSelf, Is.True);
            Assert.That(router.enabled, Is.False);
            Assert.That(scene.Interaction.enabled, Is.False);
            Assert.That(AudioListener.pause, Is.True);
            Assert.That(audio.MusicDuck, Is.EqualTo(0.5f));
            Esc();
            Assert.That(menu.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(panel.activeSelf, Is.False);
            Assert.That(router.enabled, Is.True);
            Assert.That(scene.Interaction.enabled, Is.True);
            Assert.That(AudioListener.pause, Is.False);
            Assert.That(audio.MusicDuck, Is.EqualTo(1f));
        }

        [Test]
        public void EWhilePausedDoesNotInteract()
        {
            Esc();
            E();
            Assert.That(scene.Controller.IsOpen, Is.False);
            Esc();
            scene.Refresh();
            E();
            Assert.That(scene.Controller.IsOpen, Is.True, "Interaction works again after resuming.");
        }

        [Test]
        public void PlayerDoesNotMoveWhilePaused()
        {
            Esc();
            Press(keyboard.dKey);
            scene.Movement.SendMessage("FixedUpdate");
            Assert.That(scene.Player.GetComponent<Rigidbody2D>().linearVelocity, Is.EqualTo(Vector2.zero));
            Release(keyboard.dKey);
        }

        [Test]
        public void EAndEscInTheSameUpdateResumeWithoutInteracting()
        {
            Esc();
            Release(keyboard.eKey);
            Release(keyboard.escapeKey);
            Press(keyboard.eKey, queueEventOnly: true);
            Press(keyboard.escapeKey, queueEventOnly: true);
            InputSystem.Update();
            Assert.That(menu.IsPaused, Is.False);
            Assert.That(scene.Controller.IsOpen, Is.False, "The E queued while paused must not interact.");
        }

        [Test]
        public void EscWithDialogueOpenOnlyClosesTheDialogue()
        {
            E();
            Assert.That(scene.Controller.IsOpen, Is.True);
            Esc();
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(menu.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Esc();
            Assert.That(menu.IsPaused, Is.True, "Without dialogue, the next Esc pauses.");
        }

        [Test]
        public void ResumeRestoresPreviousStateAndTimeScale()
        {
            scene.Interaction.enabled = false;
            Time.timeScale = 0.5f;
            menu.Pause();
            menu.Resume();
            Assert.That(scene.Interaction.enabled, Is.False);
            Assert.That(router.enabled, Is.True);
            Assert.That(Time.timeScale, Is.EqualTo(0.5f));
        }

        [Test]
        public void DisablingThePausedMenuResumes()
        {
            menu.Pause();
            menu.enabled = false;
            Assert.That(menu.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(router.enabled, Is.True);
        }

        [Test]
        public void DisablingTheMenuKeepsTheSharedCancelAlive()
        {
            menu.enabled = false;
            E();
            Esc();
            Assert.That(scene.Controller.IsOpen, Is.False, "The reader still receives Esc.");
        }
    }
}
#endif

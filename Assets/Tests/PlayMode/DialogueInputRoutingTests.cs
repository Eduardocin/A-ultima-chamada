#if UNITY_EDITOR
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UltimaChamada.Tests
{
    public class DialogueInputRoutingTests : InputTestFixture
    {
        private DialogueTestScene scene;
        private FoundationInputRouter router;
        private PlayerInputReader reader;
        private Keyboard keyboard;
        private InteractionTestTarget world;
        private readonly List<bool> states = new List<bool>();
        private readonly List<string> lines = new List<string>();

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
            var asset = scene.Own(Object.Instantiate(AssetDatabase.LoadAssetAtPath<InputActionAsset>(
                "Assets/Settings/FoundationControls.inputactions")));
            foreach (var pair in new[] { ("moveAction", "Move"), ("interactAction", "Interact"), ("cancelAction", "Cancel") })
                DialogueTestScene.Assign(reader, pair.Item1, scene.Own(InputActionReference.Create(
                    asset.FindAction("Foundation/" + pair.Item2, true))));
            DialogueTestScene.Assign(router, "inputReader", reader);
            DialogueTestScene.Assign(router, "movement", scene.Movement);
            DialogueTestScene.Assign(router, "interaction", scene.Interaction);
            DialogueTestScene.Assign(router, "dialogueController", scene.Controller);
            states.Clear(); lines.Clear();
            scene.Controller.OpenChanged += states.Add;
            scene.Controller.LineChanged += (_, text) => lines.Add(text);
            var other = scene.Own(new GameObject("Counting world target"));
            other.layer = 30;
            other.transform.position = new Vector3(1010f, 1000f);
            other.AddComponent<BoxCollider2D>();
            world = other.AddComponent<InteractionTestTarget>();
            scene.Player.SetActive(true);
            reader.SendMessage("OnApplicationFocus", true);
            scene.Refresh();
        }

        [TearDown]
        public override void TearDown()
        {
            if (scene != null && scene.Player != null) scene.Player.SetActive(false);
            scene?.Dispose();
            base.TearDown();
        }

        private void E() { Release(keyboard.eKey); Press(keyboard.eKey); }
        private void MoveTick()
        {
            router.SendMessage("Update");
            scene.Movement.SendMessage("FixedUpdate");
        }
        private Vector2 Velocity => scene.Player.GetComponent<Rigidbody2D>().linearVelocity;
        private void BringWorldCloser()
        {
            world.transform.position = new Vector3(1000.6f, 1000f);
            scene.Refresh();
        }

        [Test]
        public void OpeningPressDoesNotAdvanceFirstLine()
        {
            E();
            for (var i = 0; i < 4; i++) InputSystem.Update();
            Assert.That(scene.Controller.CurrentLine, Is.EqualTo("Primeira"));
            E();
            Assert.That(scene.Controller.CurrentLine, Is.EqualTo("Segunda"));
            E();
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(lines, Is.EqualTo(new[] { "Primeira", "Segunda" }));
            Assert.That(states, Is.EqualTo(new[] { true, false }));
        }

        [Test]
        public void ClosingPressDoesNotReopenOrInteractWithWorld()
        {
            scene.Data.Initialize("Caio", new[] { "Primeira" });
            E();
            E();
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(states, Is.EqualTo(new[] { true, false }));
            E();
            Assert.That(states, Is.EqualTo(new[] { true, false, true }));
            BringWorldCloser();
            E();
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(world.Calls, Is.Zero, "Closing E must return before any world dispatch.");
            E();
            Assert.That(world.Calls, Is.EqualTo(1));
        }

        [Test]
        public void DialogueBlocksMovementWorldAndPrompt()
        {
            Press(keyboard.wKey); MoveTick();
            Assert.That(Velocity, Is.EqualTo(Vector2.up * 3f));
            Assert.That(scene.PromptPanel.activeSelf, Is.True);
            E();
            Assert.That(Velocity, Is.EqualTo(Vector2.zero), "Opening must stop velocity before the next physics tick.");
            Assert.That(scene.Movement.ControlEnabled, Is.False);
            Assert.That(scene.PromptPanel.activeSelf, Is.False);
            BringWorldCloser();
            Assert.That(scene.Interaction.TryInteract(), Is.False);
            E(); MoveTick();
            Assert.That(scene.Controller.CurrentLine, Is.EqualTo("Segunda"));
            Assert.That(world.Calls, Is.Zero);
            Assert.That(Velocity, Is.EqualTo(Vector2.zero));
        }

        [TestCase(false)] [TestCase(true)]
        public void CompletionAndEscapeRestoreHeldMovement(bool cancel)
        {
            Press(keyboard.wKey); MoveTick();
            E();
            Assert.That(scene.Movement.ControlEnabled, Is.False);
            if (cancel) Press(keyboard.escapeKey);
            else { E(); E(); }
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(scene.Movement.ControlEnabled, Is.True);
            // No router Update here: closing itself must restore held intent.
            scene.Movement.SendMessage("FixedUpdate");
            Assert.That(Velocity, Is.EqualTo(Vector2.up * 3f));
            scene.Refresh();
            Assert.That(scene.PromptPanel.activeSelf, Is.True);
            Assert.That(scene.Panel.activeSelf, Is.False);
            Assert.That(states, Is.EqualTo(new[] { true, false }));
        }

        [TestCase(false)] [TestCase(true)]
        public void CancelWithoutDialogueDoesNotInteract(bool noController)
        {
            if (noController)
            {
                router.enabled = false;
                DialogueTestScene.Assign(router, "dialogueController", null);
                router.enabled = true;
            }
            BringWorldCloser();
            Press(keyboard.escapeKey);
            scene.Controller.Close();
            router.HandleCancelPressed();
            Assert.That(world.Calls, Is.Zero);
            Assert.That(states, Is.Empty);
            Assert.That(scene.Movement.ControlEnabled, Is.True);
            E();
            Assert.That(world.Calls, Is.EqualTo(1), "A closed sync must not lock the existing world flow.");
        }

        [Test]
        public void EmptyDialogueNeverAcquiresControlLock()
        {
            scene.Data.Initialize("Caio", new[] { "", "  " });
            E();
            Assert.That(scene.Controller.TryOpen(scene.Data), Is.False);
            Assert.That(scene.Panel.activeSelf, Is.False);
            Press(keyboard.wKey); MoveTick();
            Assert.That(Velocity, Is.EqualTo(Vector2.up * 3f));
            BringWorldCloser(); E();
            Assert.That(world.Calls, Is.EqualTo(1));
            Assert.That(states, Is.Empty);
        }

        [TestCase("component")] [TestCase("object")] [TestCase("destroy")]
        public void DisableOrDestroyControllerReleasesControls(string mode)
        {
            E();
            Assert.That(scene.Movement.ControlEnabled, Is.False);
            if (mode == "component") scene.Controller.enabled = false;
            else if (mode == "object") scene.Controller.gameObject.SetActive(false);
            else Object.DestroyImmediate(scene.Controller);
            Assert.That(states, Is.EqualTo(new[] { true, false }));
            Assert.That(scene.Panel.activeSelf, Is.False);
            Assert.That(scene.Movement.ControlEnabled, Is.True);
            BringWorldCloser();
            Assert.That(scene.Interaction.TryInteract(), Is.True);
            Assert.That(world.Calls, Is.EqualTo(1));
            if (mode == "destroy") return;
            scene.Controller.enabled = true;
            scene.Controller.gameObject.SetActive(true);
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(scene.Controller.TryOpen(scene.Data), Is.True);
            Assert.That(scene.LineLabel.text, Is.EqualTo("Primeira"));
        }

        [TestCase(false)] [TestCase(true)]
        public void DisableRouterClosesAndReleasesBeforeUnsubscribing(bool noMovement)
        {
            if (noMovement)
            {
                router.enabled = false;
                DialogueTestScene.Assign(router, "movement", null);
                router.enabled = true;
            }
            Press(keyboard.wKey); MoveTick();
            E();
            router.enabled = false;
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(scene.Panel.activeSelf, Is.False);
            Assert.That(scene.Movement.ControlEnabled, Is.True);
            Assert.That(Velocity, Is.EqualTo(Vector2.zero));
            BringWorldCloser();
            Assert.That(scene.Interaction.TryInteract(), Is.True);
            Assert.That(world.Calls, Is.EqualTo(1));
            E();
            Assert.That(world.Calls, Is.EqualTo(1), "Disabled router must remove E subscription.");
            router.enabled = true;
            E();
            Assert.That(world.Calls, Is.EqualTo(2));
            Assert.That(states, Is.EqualTo(new[] { true, false }));
        }

        [Test]
        public void EnableRouterSynchronizesAlreadyOpenDialogue()
        {
            router.enabled = false;
            scene.Controller.TryOpen(scene.Data);
            Assert.That(scene.Movement.ControlEnabled, Is.True);
            router.enabled = true;
            Assert.That(scene.Movement.ControlEnabled, Is.False);
            Assert.That(scene.PromptPanel.activeSelf, Is.False);
            router.enabled = false;
            Assert.That(scene.Controller.IsOpen, Is.False);
            for (var i = 0; i < 2; i++)
            {
                router.enabled = true;
                reader.enabled = false; reader.enabled = true;
                router.enabled = false;
            }
            router.enabled = true;
            states.Clear(); lines.Clear();
            E(); E(); E();
            Assert.That(states, Is.EqualTo(new[] { true, false }));
            Assert.That(lines, Is.EqualTo(new[] { "Primeira", "Segunda" }));
            E();
            Press(keyboard.escapeKey);
            Assert.That(states, Is.EqualTo(new[] { true, false, true, false }));
        }

        [TestCase("interaction")] [TestCase("movement")] [TestCase("dialogueController")] [TestCase("inputReader")]
        public void MissingReferencesAreSafe(string field)
        {
            router.enabled = false;
            DialogueTestScene.Assign(router, field, null);
            router.enabled = true;
            if (field == "dialogueController") BringWorldCloser();
            Assert.DoesNotThrow(() => router.SendMessage("Update"));
            Assert.DoesNotThrow(router.HandleInteractPressed);
            Assert.DoesNotThrow(router.HandleCancelPressed);
            Assert.DoesNotThrow(() => router.enabled = false);
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(scene.Panel.activeSelf, Is.False);
            Assert.That(scene.Movement.ControlEnabled, Is.True);
        }

        [Test]
        public void FocusLossDuringDialogueIgnoresCommandsUntilRefocused()
        {
            E();
            reader.SendMessage("OnApplicationFocus", false);
            E(); Press(keyboard.escapeKey);
            Assert.That(scene.Controller.CurrentLine, Is.EqualTo("Primeira"));
            Assert.That(scene.Movement.ControlEnabled, Is.False);
            reader.SendMessage("OnApplicationFocus", true);
            Release(keyboard.escapeKey); Press(keyboard.escapeKey);
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(scene.Movement.ControlEnabled, Is.True);
        }

        [Test]
        public void ControlStateTracksDialogueAndExternalLockWithoutDuplicateTransitions()
        {
            var transitions = new List<PlayerControlState>();
            router.ControlStateChanged += transitions.Add;
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.Free));

            router.SetExternalLock(true);
            router.SetExternalLock(true);
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.Locked));
            Assert.That(scene.Controller.TryOpen(scene.Data), Is.True);
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.InDialogue));
            scene.Controller.Close();
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.Locked));
            router.SetExternalLock(false);
            router.SetExternalLock(false);
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.Free));
            Assert.That(transitions, Is.EqualTo(new[]
            {
                PlayerControlState.Locked,
                PlayerControlState.InDialogue,
                PlayerControlState.Locked,
                PlayerControlState.Free
            }));
        }

        [Test]
        public void ExternalLockActivatedDuringDialogueRemainsAfterClose()
        {
            Assert.That(scene.Controller.TryOpen(scene.Data), Is.True);
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.InDialogue));
            router.SetExternalLock(true);
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.InDialogue));
            scene.Controller.Close();
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.Locked));
            router.SetExternalLock(false);
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.Free));
        }

        [Test]
        public void ExternalLockImmediatelyStopsMovementAndWorldInteractionUntilReleased()
        {
            Press(keyboard.wKey); MoveTick();
            Assert.That(Velocity, Is.EqualTo(Vector2.up * 3f));
            Assert.That(scene.PromptPanel.activeSelf, Is.True);
            router.SetExternalLock(true);
            Assert.That(Velocity, Is.EqualTo(Vector2.zero));
            Assert.That(scene.Movement.ControlEnabled, Is.False);
            Assert.That(scene.PromptPanel.activeSelf, Is.False);
            BringWorldCloser();
            Assert.That(scene.Interaction.TryInteract(), Is.False);
            E(); MoveTick();
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(world.Calls, Is.Zero);
            Assert.That(Velocity, Is.EqualTo(Vector2.zero));
            router.SetExternalLock(false);
            Assert.That(scene.Movement.ControlEnabled, Is.True);
            scene.Movement.SendMessage("FixedUpdate");
            Assert.That(Velocity, Is.EqualTo(Vector2.up * 3f));
            E();
            Assert.That(world.Calls, Is.EqualTo(1));
        }

        [Test]
        public void ExternalLockAllowsOpenDialogueToAdvanceAndCancelWithoutUnlockingWorld()
        {
            Press(keyboard.wKey); MoveTick();
            E();
            router.SetExternalLock(true);
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.InDialogue));
            E();
            Assert.That(scene.Controller.CurrentLine, Is.EqualTo("Segunda"));
            Press(keyboard.escapeKey);
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.Locked));
            Assert.That(scene.Movement.ControlEnabled, Is.False);
            Assert.That(Velocity, Is.EqualTo(Vector2.zero));
            BringWorldCloser();
            E();
            Assert.That(world.Calls, Is.Zero);
        }

        [Test]
        public void ExternalLockSurvivesControllerAndRouterDisableCycles()
        {
            router.SetExternalLock(true);
            Assert.That(scene.Controller.TryOpen(scene.Data), Is.True);
            scene.Controller.enabled = false;
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.Locked));
            Assert.That(scene.Movement.ControlEnabled, Is.False);
            router.enabled = false;
            Assert.That(scene.Movement.ControlEnabled, Is.False);
            router.enabled = true;
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.Locked));
            Assert.That(scene.Movement.ControlEnabled, Is.False);
            BringWorldCloser();
            Assert.That(scene.Interaction.TryInteract(), Is.False);
            router.SetExternalLock(false);
            Assert.That(scene.Movement.ControlEnabled, Is.True);
            Assert.That(scene.Interaction.TryInteract(), Is.True);
        }

        [Test]
        public void ReleasingLockWhileRouterDisabledDoesNotLeaveStaleMovement()
        {
            Press(keyboard.wKey); MoveTick();
            router.SetExternalLock(true);
            router.enabled = false;
            router.SetExternalLock(false);
            Release(keyboard.wKey);
            scene.Movement.SendMessage("FixedUpdate");
            Assert.That(Velocity, Is.EqualTo(Vector2.zero));
            router.enabled = true;
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.Free));
            scene.Movement.SendMessage("FixedUpdate");
            Assert.That(Velocity, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void StateChangeNotificationObservesWorldAlreadyBlocked()
        {
            Press(keyboard.wKey); MoveTick();
            bool? movementEnabledAtNotification = null;
            Vector2? velocityAtNotification = null;
            bool? promptVisibleAtNotification = null;
            router.ControlStateChanged += state =>
            {
                if (state != PlayerControlState.Locked) return;
                movementEnabledAtNotification = scene.Movement.ControlEnabled;
                velocityAtNotification = Velocity;
                promptVisibleAtNotification = scene.PromptPanel.activeSelf;
            };
            router.SetExternalLock(true);
            Assert.That(movementEnabledAtNotification, Is.False);
            Assert.That(velocityAtNotification, Is.EqualTo(Vector2.zero));
            Assert.That(promptVisibleAtNotification, Is.False);
        }
    }
}
#endif

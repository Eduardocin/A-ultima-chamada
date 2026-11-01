#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Camera;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.NPC;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    public class FoundationSceneTests
    {
        private const string Path = "Assets/Scenes/Foundation.unity";
        private const string First = "Tenho a sensação de que deveria estar esperando alguém.";
        private Scene scene;
        private Keyboard keyboard;
        private InputActionAsset controls;
        private InputDevice[] originalDevices;
        private InputSettings.UpdateMode originalUpdateMode;
        private readonly HashSet<Key> held = new HashSet<Key>();
        private PlayerInputReader reader;
        private FoundationInputRouter router;
        private PlayerMovement movement;
        private PlayerInteraction interaction;
        private Rigidbody2D body;
        private DialogueController dialogue;
        private NpcInteractable npc;
        private InspectableObject inspected;
        private SpriteRenderer objectRenderer;
        private DialogueView view;
        private GameObject panel, prompt;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            originalUpdateMode = InputSystem.settings.updateMode;
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>("FoundationSceneTestKeyboard");
            held.Clear();
            yield return Load();
        }

        public IEnumerator Load()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(Path), Is.Not.Null, "Missing integrated Foundation scene.");
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Path, new LoadSceneParameters(LoadSceneMode.Single));
            scene = SceneManager.GetSceneByPath(Path);
            reader = One<PlayerInputReader>(); router = One<FoundationInputRouter>();
            movement = One<PlayerMovement>(); interaction = One<PlayerInteraction>();
            body = movement.GetComponent<Rigidbody2D>(); dialogue = One<DialogueController>();
            npc = One<NpcInteractable>(); inspected = One<InspectableObject>();
            objectRenderer = (SpriteRenderer)Reference(inspected, "spriteRenderer");
            view = One<DialogueView>();
            // Keep the real Input System and serialized references; isolate only the device.
            var liveControls = ((InputActionReference)Reference(reader, "interactAction")).action.actionMap.asset;
            if (controls != liveControls)
            {
                controls = liveControls;
                originalDevices = controls.devices.HasValue ? controls.devices.Value.ToArray() : null;
            }
            controls.devices = new InputDevice[] { keyboard };
            panel = (GameObject)Reference(view, "contentRoot");
            prompt = (GameObject)Reference(One<InteractionPromptView>(), "contentRoot");
            reader.SendMessage("OnApplicationFocus", true);
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            try
            {
                if (scene.IsValid() && scene.isLoaded)
                {
                    foreach (var root in scene.GetRootGameObjects()) root.SetActive(false);
                    var holding = SceneManager.CreateScene("Foundation test cleanup");
                    SceneManager.SetActiveScene(holding);
                    yield return SceneManager.UnloadSceneAsync(scene);
                }
            }
            finally
            {
                if (controls != null)
                {
                    // A null array converts to a non-null, empty ReadOnlyArray.
                    // Assign literal null to restore unrestricted device selection.
                    if (originalDevices == null) controls.devices = null;
                    else controls.devices = originalDevices;
                }
                if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.updateMode = originalUpdateMode;
                controls = null;
            }
        }

        private T One<T>() where T : Component
        {
            var matches = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).ToArray();
            Assert.That(matches.Length, Is.EqualTo(1), typeof(T).Name);
            return matches[0];
        }

        private static Object Reference(Object owner, string field)
            => new SerializedObject(owner).FindProperty(field).objectReferenceValue;
        private void Press(KeyControl key)
        {
            held.Add(key.keyCode);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(held.ToArray()));
            InputSystem.Update();
        }
        private void Release(KeyControl key)
        {
            held.Remove(key.keyCode);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(held.ToArray()));
            InputSystem.Update();
        }
        private void E() { Release(keyboard.eKey); Press(keyboard.eKey); }
        private void Place(Vector2 position)
        {
            body.linearVelocity = Vector2.zero;
            body.position = position;
            body.transform.position = position;
            Physics2D.SyncTransforms();
            interaction.RefreshTarget();
        }
        private static IEnumerator PhysicsTicks(int count)
        {
            for (var i = 0; i < count; i++) yield return new WaitForFixedUpdate();
            yield return new WaitForEndOfFrame();
        }

        [UnityTest]
        public IEnumerator CleanupRestoresOriginalDeviceAvailability()
        {
            var liveControls = controls;
            var previousDevices = originalDevices;
            yield return Unload();
            if (previousDevices == null)
                Assert.That(liveControls.devices.HasValue, Is.False,
                    "Cleanup must allow all devices again, rather than restrict input to an empty list.");
            else
            {
                Assert.That(liveControls.devices.HasValue, Is.True);
                Assert.That(liveControls.devices.Value.ToArray(), Is.EqualTo(previousDevices));
            }
        }

        [Test]
        public void SceneHasCompletePersistentWiring()
        {
            var camera = One<UnityEngine.Camera>();
            var follow = One<CameraFollow>();
            Assert.That(camera.orthographic, Is.True);
            Assert.That(Reference(follow, "target"), Is.EqualTo(movement.transform));
            Assert.That(Reference(router, "inputReader"), Is.EqualTo(reader));
            Assert.That(Reference(router, "movement"), Is.EqualTo(movement));
            Assert.That(Reference(router, "interaction"), Is.EqualTo(interaction));
            Assert.That(Reference(router, "dialogueController"), Is.EqualTo(dialogue));
            Assert.That(Reference(npc, "dialogueController"), Is.EqualTo(dialogue));
            Assert.That(Reference(view, "dialogueController"), Is.EqualTo(dialogue));
            Assert.That(Reference(interaction, "promptView"), Is.EqualTo(One<InteractionPromptView>()));
            Assert.That(Reference(view, "speakerLabel"), Is.Not.Null);
            Assert.That(Reference(view, "lineLabel"), Is.Not.Null);
            Assert.That(panel.transform.IsChildOf(view.transform), Is.True);
            Assert.That(panel, Is.Not.EqualTo(view.gameObject));
            Assert.That(panel.activeSelf, Is.False);
            Assert.That(prompt.activeSelf, Is.False);
            Assert.That(One<Canvas>().renderMode, Is.EqualTo(RenderMode.ScreenSpaceOverlay));
            foreach (var root in scene.GetRootGameObjects())
            {
                Assert.That(root.activeSelf, Is.True);
                foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                    Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(transform.gameObject), Is.Zero);
            }
            foreach (var actor in new[] { movement.gameObject, npc.gameObject, inspected.gameObject })
            {
                Assert.That(actor.GetComponent<BoxCollider2D>().isTrigger, Is.False);
                Assert.That(actor.GetComponentInChildren<SpriteRenderer>().sprite, Is.Not.Null);
                Assert.That(actor.GetComponentInChildren<SpriteRenderer>().sharedMaterial, Is.Not.Null);
            }
        }

        [UnityTest]
        public IEnumerator SceneKeyboardOpensAdvancesCancelsAndRestoresMovement()
        {
            Place(new Vector2(-3, 1));
            Press(keyboard.wKey);
            yield return PhysicsTicks(3);
            Assert.That(body.linearVelocity.y, Is.EqualTo(3f).Within(0.001f));
            E();
            Assert.That(dialogue.CurrentLine, Is.EqualTo(First));
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
            Assert.That(panel.activeSelf, Is.True);
            Assert.That(prompt.activeSelf, Is.False);
            for (var i = 0; i < 4; i++) InputSystem.Update();
            Assert.That(dialogue.CurrentLine, Is.EqualTo(First));
            E(); Assert.That(dialogue.CurrentLine, Is.EqualTo("Esta praça parece guardar uma lembrança."));
            E(); Assert.That(dialogue.CurrentLine, Is.EqualTo("Talvez eu consiga entender isso depois."));
            E(); Assert.That(dialogue.IsOpen, Is.False);
            yield return PhysicsTicks(2);
            Assert.That(body.linearVelocity.y, Is.EqualTo(3f).Within(0.001f));
            E(); Assert.That(dialogue.IsOpen, Is.True);
            Press(keyboard.escapeKey);
            Assert.That(dialogue.IsOpen, Is.False);
            yield return PhysicsTicks(2);
            Assert.That(body.linearVelocity.y, Is.EqualTo(3f).Within(0.001f));
            Assert.That(panel.activeSelf, Is.False);
            interaction.RefreshTarget();
            Assert.That(prompt.activeSelf, Is.True);
        }

        [Test]
        public void SceneObjectAndDialogueUseExclusiveInteraction()
        {
            var original = objectRenderer.color;
            E(); Assert.That(dialogue.IsOpen, Is.False);
            Assert.That(objectRenderer.color, Is.EqualTo(original));
            Place(new Vector2(1, 1)); E();
            Assert.That(objectRenderer.color, Is.EqualTo(Color.yellow));
            for (var i = 0; i < 4; i++) InputSystem.Update();
            Assert.That(objectRenderer.color, Is.EqualTo(Color.yellow));
            Place(new Vector2(-3, 1)); E();
            Assert.That(dialogue.IsOpen, Is.True);
            // Keep the object closer than the NPC to the new downward interaction point.
            inspected.transform.position = new Vector3(-3, 0.1f);
            Physics2D.SyncTransforms();
            Assert.That(interaction.TryInteract(), Is.False);
            E(); E(); E();
            Assert.That(dialogue.IsOpen, Is.False);
            Assert.That(objectRenderer.color, Is.EqualTo(Color.yellow));
            E(); Assert.That(objectRenderer.color, Is.EqualTo(original));
        }

        [UnityTest]
        public IEnumerator SceneObstacleStopsAndAllowsRetreat()
        {
            Place(new Vector2(-2.6f, -2)); Press(keyboard.dKey);
            yield return PhysicsTicks(35);
            var obstacle = scene.GetRootGameObjects().Single(r => r.name == "Environment").transform.Find("CentralObstacle").GetComponent<BoxCollider2D>();
            Assert.That(body.GetComponent<BoxCollider2D>().bounds.max.x, Is.LessThanOrEqualTo(obstacle.bounds.min.x + 0.05f));
            var atContact = body.position;
            Release(keyboard.dKey); Press(keyboard.aKey);
            yield return PhysicsTicks(10);
            Assert.That(body.position.x, Is.LessThan(atContact.x - 0.3f));
        }

        [UnityTest]
        public IEnumerator CameraFollowsScenePlayerAndKeepsDepth()
        {
            var camera = One<UnityEngine.Camera>();
            Press(keyboard.dKey);
            yield return PhysicsTicks(30);
            Assert.That(body.position.x, Is.GreaterThan(-4f));
            Assert.That(camera.transform.position.x, Is.EqualTo(movement.transform.position.x).Within(0.05f));
            Assert.That(camera.transform.position.y, Is.EqualTo(movement.transform.position.y).Within(0.05f));
            Assert.That(camera.transform.position.z, Is.EqualTo(-10f));
            var screen = camera.WorldToViewportPoint(movement.transform.position);
            Assert.That(screen.x, Is.InRange(0f, 1f)); Assert.That(screen.y, Is.InRange(0f, 1f));
        }

        [UnityTest]
        public IEnumerator ReloadResetsTransientState()
        {
            var original = objectRenderer.color;
            var data = (DialogueData)Reference(npc, "dialogueData");
            var content = new List<string>(data.Lines);
            Place(new Vector2(1, 1)); E();
            Assert.That(objectRenderer.color, Is.EqualTo(Color.yellow));
            Place(new Vector2(-3, 1)); E(); E();
            Assert.That(dialogue.CurrentLine, Is.EqualTo("Esta praça parece guardar uma lembrança."));
            Release(keyboard.eKey);
            yield return Load();
            Assert.That(dialogue.IsOpen, Is.False);
            Assert.That(panel.activeSelf, Is.False);
            Assert.That(body.position, Is.EqualTo(new Vector2(-5, 0)));
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
            Assert.That(objectRenderer.color, Is.EqualTo(original));
            Assert.That(data.Lines, Is.EqualTo(content));
            Place(new Vector2(-3, 1)); E();
            Assert.That(dialogue.CurrentLine, Is.EqualTo(First));
            E(); E(); E(); Assert.That(dialogue.IsOpen, Is.False);
        }

        [Test]
        public void EnableDisableDoesNotDuplicateInput()
        {
            for (var i = 0; i < 2; i++)
            {
                router.enabled = false; reader.enabled = false;
                reader.enabled = true; router.enabled = true;
            }
            var states = new List<bool>(); var lines = new List<string>();
            dialogue.OpenChanged += states.Add;
            dialogue.LineChanged += (_, line) => lines.Add(line);
            Place(new Vector2(-3, 1)); E();
            Assert.That(dialogue.CurrentLine, Is.EqualTo(First));
            E(); E(); E();
            Assert.That(states, Is.EqualTo(new[] { true, false }));
            Assert.That(lines.Count, Is.EqualTo(3));
            var targetObject = inspected.gameObject;
            Object.DestroyImmediate(inspected);
            var counter = targetObject.AddComponent<InteractionTestTarget>();
            Place(new Vector2(1, 1)); E();
            Assert.That(counter.Calls, Is.EqualTo(1));
            E(); Assert.That(counter.Calls, Is.EqualTo(2));
        }
    }
}
#endif

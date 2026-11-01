#if UNITY_EDITOR
using NUnit.Framework;
using UltimaChamada.Player;
using UltimaChamada.Interaction;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UltimaChamada.Tests
{
    public class FoundationInputTests : InputTestFixture
    {
        private GameObject player;
        private PlayerInputReader reader;
        private PlayerMovement movement;
        private InputActionAsset controls;
        private InputActionReference moveReference;
        private InputActionReference interactReference;
        private InputActionReference cancelReference;
        private Keyboard keyboard;
        private FoundationInputRouter router;
        private PlayerInteraction interaction;
        private GameObject interactionObject;
        private SpriteRenderer interactionRenderer;

        [SetUp]
        public override void Setup()
        {
            base.Setup();
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
            var source = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Settings/FoundationControls.inputactions");
            Assert.That(source, Is.Not.Null, "The foundation input asset must be created with the setup script.");
            controls = Object.Instantiate(source);
            moveReference = InputActionReference.Create(controls.FindAction("Foundation/Move", true));
            interactReference = InputActionReference.Create(controls.FindAction("Foundation/Interact", true));
            cancelReference = InputActionReference.Create(controls.FindAction("Foundation/Cancel", true));
            player = new GameObject("Input test");
            player.SetActive(false);
            reader = player.AddComponent<PlayerInputReader>();
            movement = player.AddComponent<PlayerMovement>();
            player.transform.position = new Vector3(1000f, 1000f);
            router = player.AddComponent<FoundationInputRouter>();
            interaction = player.AddComponent<PlayerInteraction>();
            Assign(interaction, "interactionPoint", player.transform);
            var interactionSettings = new SerializedObject(interaction);
            interactionSettings.FindProperty("interactionLayers").intValue = 1 << 30;
            interactionSettings.ApplyModifiedPropertiesWithoutUndo();
            Assign(router, "interaction", interaction);
            interactionObject = new GameObject("Input interaction target");
            interactionObject.SetActive(false);
            interactionObject.layer = 30;
            interactionObject.transform.position = new Vector3(1001f, 1000f);
            interactionObject.AddComponent<BoxCollider2D>();
            interactionRenderer = interactionObject.AddComponent<SpriteRenderer>();
            interactionRenderer.color = Color.white;
            var inspected = interactionObject.AddComponent<InspectableObject>();
            Assign(inspected, "spriteRenderer", interactionRenderer);
            interactionObject.SetActive(true);
            Physics2D.SyncTransforms();
            Assign(reader, "moveAction", moveReference);
            Assign(reader, "interactAction", interactReference);
            Assign(reader, "cancelAction", cancelReference);
            Assign(router, "inputReader", reader);
            Assign(router, "movement", movement);
            player.SetActive(true);
            reader.SendMessage("OnApplicationFocus", true);
        }

        private static void Assign(Object component, string field, Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public override void TearDown()
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(interactionObject);
            Object.DestroyImmediate(moveReference);
            Object.DestroyImmediate(interactReference);
            Object.DestroyImmediate(cancelReference);
            Object.DestroyImmediate(controls);
            base.TearDown();
        }

        [Test]
        public void HeldInteractChangesObjectOnlyOnce()
        {
            Press(keyboard.eKey);
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.yellow));
            for (var i = 0; i < 4; i++) { InputSystem.Update(); interaction.RefreshTarget(); }
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.yellow));
            Release(keyboard.eKey);
            Press(keyboard.eKey);
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.white));
        }

        [Test]
        public void OutOfRangeInteractDoesNothing()
        {
            interactionObject.transform.position += Vector3.right * 10f;
            Physics2D.SyncTransforms();
            Press(keyboard.eKey);
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.white));
            interactionObject.transform.position = new Vector3(1001f, 1000f);
            Physics2D.SyncTransforms();
            Release(keyboard.eKey);
            Press(keyboard.eKey);
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.yellow));
        }

        [Test]
        public void RouterReenableDoesNotDuplicateInteraction()
        {
            Object.DestroyImmediate(interactionObject.GetComponent<InspectableObject>());
            var target = interactionObject.AddComponent<InteractionTestTarget>();
            router.enabled = false;
            router.enabled = true;
            router.enabled = false;
            router.enabled = true;
            Press(keyboard.eKey);
            Assert.That(target.Calls, Is.EqualTo(1));
            Release(keyboard.eKey);
            Press(keyboard.eKey);
            Assert.That(target.Calls, Is.EqualTo(2));
        }

        [Test]
        public void RouterWithoutMovementStillUnsubscribes()
        {
            Assign(router, "movement", null);
            router.enabled = false;
            Press(keyboard.eKey);
            router.HandleInteractPressed();
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.white));
            Release(keyboard.eKey);
            router.enabled = true;
            Press(keyboard.eKey);
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.yellow));
        }

        [Test]
        public void MissingRouterDestinationsAreSafe()
        {
            player.SetActive(false);
            Assign(router, "interaction", null);
            Assign(router, "inputReader", null);
            player.SetActive(true);
            Assert.DoesNotThrow(router.HandleInteractPressed);
            Assert.DoesNotThrow(() => router.SendMessage("Update"));
            movement.SendMessage("FixedUpdate");
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void BlockedWorldAndCancelDoNotInteract()
        {
            interaction.SetInteractionEnabled(false);
            Press(keyboard.eKey);
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.white));
            Release(keyboard.eKey);
            interaction.SetInteractionEnabled(true);
            Press(keyboard.escapeKey);
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.white));
            Press(keyboard.eKey);
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.yellow));
        }

        [Test]
        public void FocusLossDoesNotInteractWithWorld()
        {
            reader.SendMessage("OnApplicationFocus", false);
            Press(keyboard.eKey);
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.white));
            reader.SendMessage("OnApplicationFocus", true);
            Release(keyboard.eKey);
            Press(keyboard.eKey);
            Assert.That(interactionRenderer.color, Is.EqualTo(Color.yellow));
        }

        [Test]
        public void WasdAndArrowsProduceSameMovement()
        {
            Press(keyboard.wKey);
            Assert.That(reader.Move, Is.EqualTo(Vector2.up));
            Release(keyboard.wKey);
            Press(keyboard.upArrowKey);
            Assert.That(reader.Move, Is.EqualTo(Vector2.up));
            Release(keyboard.upArrowKey);
            Press(keyboard.dKey);
            Assert.That(reader.Move, Is.EqualTo(Vector2.right));
            Release(keyboard.dKey);
            Press(keyboard.rightArrowKey);
            Assert.That(reader.Move, Is.EqualTo(Vector2.right));
        }

        [Test]
        public void ReleaseAndOppositeKeysStopMovement()
        {
            Press(keyboard.aKey);
            Assert.That(reader.Move, Is.EqualTo(Vector2.left));
            Press(keyboard.dKey);
            Assert.That(reader.Move, Is.EqualTo(Vector2.zero));
            Release(keyboard.aKey);
            Release(keyboard.dKey);
            Assert.That(reader.Move, Is.EqualTo(Vector2.zero));
        }

        [TestCase(Key.A, Key.RightArrow)]
        [TestCase(Key.D, Key.LeftArrow)]
        [TestCase(Key.W, Key.DownArrow)]
        [TestCase(Key.S, Key.UpArrow)]
        public void OppositeKeysAcrossWasdAndArrowsCancel(Key first, Key second)
        {
            Press(keyboard[first]);
            Press(keyboard[second]);
            Assert.That(reader.Move, Is.EqualTo(Vector2.zero));
        }

        [TestCase(Key.A, Key.LeftArrow, -1f, 0f)]
        [TestCase(Key.D, Key.RightArrow, 1f, 0f)]
        [TestCase(Key.W, Key.UpArrow, 0f, 1f)]
        [TestCase(Key.S, Key.DownArrow, 0f, -1f)]
        public void EachWasdKeyMatchesItsArrow(Key wasd, Key arrow, float x, float y)
        {
            Press(keyboard[wasd]);
            Assert.That(reader.Move, Is.EqualTo(new Vector2(x, y)));
            Release(keyboard[wasd]);
            Press(keyboard[arrow]);
            Assert.That(reader.Move, Is.EqualTo(new Vector2(x, y)));
        }

        [Test]
        public void HeldInteractEmitsOnlyOncePerPress()
        {
            var count = 0;
            reader.InteractPressed += () => count++;
            Press(keyboard.eKey);
            for (var i = 0; i < 4; i++) InputSystem.Update();
            Assert.That(count, Is.EqualTo(1));
            Release(keyboard.eKey);
            Press(keyboard.eKey);
            Assert.That(count, Is.EqualTo(2));
        }

        [Test]
        public void CancelIsPressOnly()
        {
            var count = 0;
            reader.CancelPressed += () => count++;
            Press(keyboard.escapeKey);
            InputSystem.Update();
            Assert.That(count, Is.EqualTo(1));
            Release(keyboard.escapeKey);
            Assert.That(count, Is.EqualTo(1));
        }

        [Test]
        public void FocusLossClearsMovementAndIgnoresCommands()
        {
            Press(keyboard.wKey);
            reader.SendMessage("OnApplicationFocus", false);
            Assert.That(reader.Move, Is.EqualTo(Vector2.zero));
            var count = 0;
            reader.InteractPressed += () => count++;
            Press(keyboard.eKey);
            Assert.That(count, Is.Zero);
            reader.SendMessage("OnApplicationFocus", true);
            Release(keyboard.eKey);
            Press(keyboard.eKey);
            Assert.That(count, Is.EqualTo(1));
        }

        [Test]
        public void DisableClearsMovementAndDoesNotDuplicateSubscriptions()
        {
            var count = 0;
            reader.InteractPressed += () => count++;
            Press(keyboard.wKey);
            reader.enabled = false;
            Assert.That(reader.Move, Is.EqualTo(Vector2.zero));
            reader.enabled = true;
            reader.enabled = false;
            reader.enabled = true;
            Press(keyboard.eKey);
            Assert.That(count, Is.EqualTo(1));
        }

        [Test]
        public void RouterFeedsMovementAndStopsWhenDisabled()
        {
            Press(keyboard.sKey);
            player.GetComponent<FoundationInputRouter>().SendMessage("Update");
            movement.SendMessage("FixedUpdate");
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity.y, Is.EqualTo(-3f).Within(0.001f));
            player.GetComponent<FoundationInputRouter>().enabled = false;
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity, Is.EqualTo(Vector2.zero));
        }
    }
}
#endif

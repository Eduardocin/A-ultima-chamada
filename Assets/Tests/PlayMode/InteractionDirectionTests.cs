#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Player;
using UltimaChamada.NPC;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    public class InteractionDirectionTests : InputTestFixture
    {
        private GameObject player;
        private Scene physicsScene;
        private Transform point;
        private PlayerInteraction interaction;
        private FoundationInputRouter router;
        private DialogueController dialogue;
        private PlayerInputReader reader;
        private Keyboard keyboard;
        private InputActionAsset controls;
        private readonly List<Object> owned = new List<Object>();

        private void Set(Object owner, string field, Object value)
        {
            var so = new SerializedObject(owner);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private void Build(bool interactFirst = false)
        {
            keyboard = InputSystem.AddDevice<Keyboard>();
            controls = ScriptableObject.CreateInstance<InputActionAsset>(); owned.Add(controls);
            var map = controls.AddActionMap("Direction");
            InputAction move, interact;
            if (interactFirst) { interact = map.AddAction("Interact", InputActionType.Button, "<Keyboard>/e", "Press(behavior=0)"); move = map.AddAction("Move", InputActionType.Value); }
            else { move = map.AddAction("Move", InputActionType.Value); interact = map.AddAction("Interact", InputActionType.Button, "<Keyboard>/e", "Press(behavior=0)"); }
            move.AddCompositeBinding("2DVector(mode=1)").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            var cancel = map.AddAction("Cancel", InputActionType.Button, "<Keyboard>/escape");
            player = new GameObject("Directional player"); owned.Add(player); player.SetActive(false);
            player.transform.position = new Vector3(1000,1000);
            reader = player.AddComponent<PlayerInputReader>();
            var movement = player.AddComponent<PlayerMovement>();
            interaction = player.AddComponent<PlayerInteraction>();
            router = player.AddComponent<FoundationInputRouter>();
            dialogue = player.AddComponent<DialogueController>();
            point = new GameObject("InteractionPoint").transform; point.SetParent(player.transform, false);
            Set(interaction,"interactionPoint",point);
            var so = new SerializedObject(interaction); so.FindProperty("interactionLayers").intValue = 1 << 30; so.ApplyModifiedPropertiesWithoutUndo();
            Set(router,"inputReader",reader); Set(router,"movement",movement); Set(router,"interaction",interaction); Set(router,"dialogueController",dialogue);
            foreach (var pair in new[] { ("moveAction",move), ("interactAction",interact), ("cancelAction",cancel) })
            {
                var reference = InputActionReference.Create(pair.Item2); owned.Add(reference); Set(reader,pair.Item1,reference);
            }
            player.SetActive(true); reader.SendMessage("OnApplicationFocus", true);
        }

        [SetUp] public override void Setup()
        {
            base.Setup(); InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
        }

        [TearDown] public override void TearDown()
        {
            if (player != null) player.SetActive(false);
            for (var i=owned.Count-1;i>=0;i--) if (owned[i]!=null) Object.DestroyImmediate(owned[i]);
            owned.Clear(); base.TearDown();
        }

        private void PositionIs(float x, float y)
        {
            Assert.That(point.localPosition.x, Is.EqualTo(x).Within(0.0001f));
            Assert.That(point.localPosition.y, Is.EqualTo(y).Within(0.0001f));
        }

        [TestCase(1,0,0.5f,0)] [TestCase(-1,0,-0.5f,0)]
        [TestCase(0,1,0,0.5f)] [TestCase(0,-1,0,-0.5f)]
        [TestCase(1,1,0.3535534f,0.3535534f)] [TestCase(-1,-1,-0.3535534f,-0.3535534f)]
        public void DirectionOffsetsAndStoppingKeepsLastDirection(float x,float y,float wantX,float wantY)
        {
            Build(); interaction.SetFacingInput(new Vector2(x,y)); PositionIs(wantX,wantY);
            interaction.SetFacingInput(Vector2.zero); PositionIs(wantX,wantY);
        }

        [Test] public void InitialDirectionIsDownAndDistanceIsConfigurable()
        {
            Build(); PositionIs(0,-0.5f);
            var so = new SerializedObject(interaction); so.FindProperty("facingDistance").floatValue=0.8f; so.ApplyModifiedPropertiesWithoutUndo();
            interaction.SetFacingInput(Vector2.right); PositionIs(0.8f,0);
        }

        [Test] public void DialogueFreezesDirectionAndReleasesItOnClose()
        {
            Build(); Press(keyboard.dKey); router.SendMessage("Update"); PositionIs(0.5f,0);
            var data=ScriptableObject.CreateInstance<DialogueData>(); owned.Add(data); data.Initialize("Caio",new[]{"Fala"});
            Assert.That(dialogue.TryOpen(data),Is.True);
            Release(keyboard.dKey); Press(keyboard.wKey); router.SendMessage("Update");
            interaction.SetFacingInput(Vector2.up); PositionIs(0.5f,0);
            dialogue.Close(); router.SendMessage("Update"); PositionIs(0,0.5f);
        }

        [Test] public void ExternalLockFreezesDirectionUntilReleased()
        {
            Build(); Press(keyboard.dKey); router.SendMessage("Update"); PositionIs(0.5f,0);
            router.SetExternalLock(true);
            Release(keyboard.dKey); Press(keyboard.wKey); router.SendMessage("Update");
            PositionIs(0.5f,0);
            router.SetExternalLock(false); router.SendMessage("Update");
            PositionIs(0,0.5f);
        }

        [TestCase(false)] [TestCase(true)]
        public void SameInputEventFacesBeforeSelectingRegardlessOfActionOrder(bool interactFirst)
        {
            Build(interactFirst);
            var right = Target(new Vector2(1001.6f,1000));
            var down = Target(new Vector2(1000,998.4f));
            Physics2D.SyncTransforms();
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.D,Key.E)); InputSystem.Update();
            PositionIs(0.5f,0);
            Assert.That(right.Calls,Is.EqualTo(1)); Assert.That(down.Calls,Is.Zero);
            InputSystem.Update(); Assert.That(right.Calls,Is.EqualTo(1));
        }

        [TestCase(false)] [TestCase(true)]
        public void SeparateEventsInOneUpdateUseLatestMovementBeforeInteraction(bool interactFirst)
        {
            Build();
            var right = Target(new Vector2(1001.6f,1000));
            var down = Target(new Vector2(1000,998.4f));
            Physics2D.SyncTransforms();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(interactFirst ? Key.E : Key.D));
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E, Key.D));
            InputSystem.Update();
            PositionIs(0.5f,0);
            Assert.That(right.Calls, Is.EqualTo(1));
            Assert.That(down.Calls, Is.Zero);
            InputSystem.Update(); Assert.That(right.Calls, Is.EqualTo(1));
        }

        [Test] public void StationaryBodyStillFacesInputAndSelfPointNeverMovesPlayer()
        {
            Build(); Press(keyboard.aKey); router.SendMessage("Update"); PositionIs(-0.5f,0);
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity,Is.EqualTo(Vector2.zero));
            Set(interaction,"interactionPoint",player.transform);
            interaction.SetFacingInput(Vector2.up); Assert.That(player.transform.position,Is.EqualTo(new Vector3(1000,1000)));
        }

        private void AddNpcBelowPlayer()
        {
            var target = Target(new Vector2(1000,998.4f));
            var go = target.gameObject; Object.DestroyImmediate(target);
            var npc = go.AddComponent<NpcInteractable>();
            var data = ScriptableObject.CreateInstance<DialogueData>(); owned.Add(data);
            data.Initialize("Caio",new[]{"Primeira","Segunda","Terceira"});
            Set(npc,"dialogueData",data); Set(npc,"dialogueController",dialogue);
            Physics2D.SyncTransforms();
        }

        [TestCase(false)] [TestCase(true)]
        public void InteractAndCancelInOneUpdatePreserveEventOrder(bool cancelFirst)
        {
            Build(); AddNpcBelowPlayer();
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(cancelFirst ? Key.Escape : Key.E));
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Escape,Key.E));
            InputSystem.Update();
            Assert.That(dialogue.IsOpen, Is.EqualTo(cancelFirst));
            Assert.That(player.GetComponent<PlayerMovement>().ControlEnabled, Is.EqualTo(!cancelFirst));
        }

        [Test]
        public void TwoDistinctInteractPressesInOneUpdateAreBothDelivered()
        {
            Build(); AddNpcBelowPlayer();
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));
            InputSystem.Update();
            Assert.That(dialogue.CurrentLine, Is.EqualTo("Segunda"));
        }

        [Test]
        public void RealWallContactDoesNotPreventTurningFromInput()
        {
            Build();
            physicsScene = SceneManager.CreateScene("Facing wall test", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
            SceneManager.MoveGameObjectToScene(player, physicsScene);
            var playerCollider = player.AddComponent<BoxCollider2D>(); playerCollider.size = Vector2.one * 0.8f;
            var wall = new GameObject("Facing wall"); owned.Add(wall);
            SceneManager.MoveGameObjectToScene(wall, physicsScene);
            wall.transform.position = new Vector3(1001,1000);
            var wallCollider = wall.AddComponent<BoxCollider2D>(); wallCollider.size = new Vector2(0.5f,3);
            var movement = player.GetComponent<PlayerMovement>();
            Press(keyboard.dKey);
            for (var i=0;i<60;i++)
            {
                router.SendMessage("Update"); movement.SendMessage("FixedUpdate");
                physicsScene.GetPhysicsScene2D().Simulate(0.02f);
            }
            Assert.That(playerCollider.Distance(wallCollider).distance, Is.InRange(-0.05f,0.05f));
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity.x, Is.EqualTo(0).Within(0.01f));
            PositionIs(0.5f,0);
            Release(keyboard.dKey); Press(keyboard.wKey); router.SendMessage("Update"); PositionIs(0,0.5f);
        }

        [UnityTearDown]
        public IEnumerator UnloadPhysicsScene()
        {
            if (physicsScene.IsValid() && physicsScene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(physicsScene);
        }

        private InteractionTestTarget Target(Vector2 position)
        {
            var go = new GameObject("Directional target"); owned.Add(go); go.layer=30; go.transform.position=position;
            go.AddComponent<CircleCollider2D>().radius=0.05f;
            return go.AddComponent<InteractionTestTarget>();
        }
    }
}
#endif

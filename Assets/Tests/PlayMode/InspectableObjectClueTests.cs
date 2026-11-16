#if UNITY_EDITOR
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class InspectableObjectClueTests
    {
        private GameObject host;
        private InvestigationState state;
        private ClueManager manager;
        private DialogueController dialogue;
        private DialogueData text;
        private ClueData clue;
        private PlayerInteraction interaction;
        private InspectableObject target;
        private SpriteRenderer renderer;

        [SetUp]
        public void Setup()
        {
            host = new GameObject("Inspectable clue test");
            state = host.AddComponent<InvestigationState>();
            manager = host.AddComponent<ClueManager>();
            dialogue = host.AddComponent<DialogueController>();
            Assign(manager, "state", state);
            clue = ScriptableObject.CreateInstance<ClueData>();
            clue.Initialize("clue_clock", "Relógio", "Parado ao meio-dia");
            text = ScriptableObject.CreateInstance<DialogueData>();
            text.Initialize("Você", new[] { "O relógio está parado." });
            var player = new GameObject("Player");
            player.transform.SetParent(host.transform);
            player.transform.position = new Vector2(1000, 1000);
            var point = new GameObject("InteractionPoint").transform;
            point.SetParent(player.transform, false);
            interaction = player.AddComponent<PlayerInteraction>();
            Assign(interaction, "interactionPoint", point);
            var item = new GameObject("Clock");
            item.transform.SetParent(host.transform);
            item.transform.position = player.transform.position + Vector3.down;
            item.AddComponent<BoxCollider2D>().size = Vector2.one * 0.5f;
            renderer = item.AddComponent<SpriteRenderer>();
            renderer.color = Color.white;
            target = item.AddComponent<InspectableObject>();
            Assign(target, "spriteRenderer", renderer);
            Assign(target, "clue", clue);
            Assign(target, "clueManager", manager);
            Assign(target, "examineDialogue", text);
            Assign(target, "dialogueController", dialogue);
            Physics2D.SyncTransforms();
        }

        [TearDown]
        public void Cleanup()
        {
            Object.DestroyImmediate(host);
            Object.DestroyImmediate(clue);
            Object.DestroyImmediate(text);
        }

        private static void Assign(Object component, string field, Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [Test]
        public void InspectingClueOpensDialogueAndRegistersOnce()
        {
            var discovered = 0;
            state.ClueDiscovered += _ => discovered++;
            interaction.RefreshTarget();
            Assert.That(interaction.CurrentTarget, Is.SameAs(target));
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(dialogue.IsOpen, Is.True);
            Assert.That(state.ClueCount, Is.EqualTo(1));
            Assert.That(renderer.color, Is.EqualTo(Color.yellow));
            dialogue.Close();
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(dialogue.IsOpen, Is.True);
            Assert.That(renderer.color, Is.EqualTo(Color.yellow));
            Assert.That(state.ClueCount, Is.EqualTo(1));
            Assert.That(discovered, Is.EqualTo(1));
        }

        [Test]
        public void BusyOrInvalidDialogueDoesNotRegisterOrChangeColor()
        {
            Assert.That(dialogue.TryOpen(text), Is.True);
            target.Interact();
            Assert.That(state.ClueCount, Is.Zero);
            Assert.That(renderer.color, Is.EqualTo(Color.white));
            dialogue.Close();
            text.Initialize("", new string[0]);
            target.Interact();
            Assert.That(state.ClueCount, Is.Zero);
            Assert.That(renderer.color, Is.EqualTo(Color.white));
        }

        [TestCase("clueManager")]
        [TestCase("examineDialogue")]
        [TestCase("dialogueController")]
        [TestCase("spriteRenderer")]
        public void IncompleteClueConfigurationCannotInspect(string field)
        {
            Assign(target, field, null);
            Assert.That(target.CanInteract, Is.False);
            Assert.DoesNotThrow(target.Interact);
            Assert.That(state.ClueCount, Is.Zero);
            Assert.That(renderer.color, Is.EqualTo(Color.white));
        }

        [Test]
        public void InvalidClueDoesNotFallBackToPlainInspection()
        {
            clue.Initialize(" ", "", "");
            Assert.That(target.CanInteract, Is.False);
            target.Interact();
            Assert.That(renderer.color, Is.EqualTo(Color.white));
            Assert.That(state.ClueCount, Is.Zero);
        }

        [Test]
        public void WithoutClueRetainsFoundationColorToggle()
        {
            Assign(target, "clue", null);
            Assign(target, "clueManager", null);
            Assign(target, "dialogueController", null);
            Assign(target, "examineDialogue", null);
            Assert.That(target.CanInteract, Is.True);
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(renderer.color, Is.EqualTo(Color.yellow));
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(renderer.color, Is.EqualTo(Color.white));
            Assert.That(state.ClueCount, Is.Zero);
        }
    }
}
#endif

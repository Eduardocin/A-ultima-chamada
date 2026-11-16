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
    public class ClueObjectTests
    {
        private GameObject host, item;
        private InvestigationState state;
        private ClueManager manager;
        private DialogueController dialogue;
        private DialogueData text;
        private ClueData clue;
        private PlayerInteraction interaction;
        private ClueObject target;
        private SpriteRenderer renderer;
        private Texture2D texture;
        private Sprite examined;

        [SetUp]
        public void Setup()
        {
            host = new GameObject("Clue test");
            state = host.AddComponent<InvestigationState>();
            manager = host.AddComponent<ClueManager>();
            dialogue = host.AddComponent<DialogueController>();
            Assign(manager, "state", state);
            clue = ScriptableObject.CreateInstance<ClueData>();
            clue.Initialize("clue_note", "Bilhete", "Um bilhete dobrado");
            text = ScriptableObject.CreateInstance<DialogueData>();
            text.Initialize("Você", new[] { "Há um bilhete." });
            var player = new GameObject("Player");
            player.transform.SetParent(host.transform);
            player.transform.position = new Vector2(1000, 1000);
            var point = new GameObject("InteractionPoint").transform;
            point.SetParent(player.transform, false);
            interaction = player.AddComponent<PlayerInteraction>();
            Assign(interaction, "interactionPoint", point);
            item = new GameObject("Bench");
            item.transform.SetParent(host.transform);
            item.transform.position = player.transform.position + Vector3.down;
            item.AddComponent<BoxCollider2D>().size = Vector2.one * 0.5f;
            renderer = item.AddComponent<SpriteRenderer>();
            target = item.AddComponent<ClueObject>();
            Assign(target, "clue", clue);
            Assign(target, "clueManager", manager);
            Assign(target, "examineDialogue", text);
            Assign(target, "dialogueController", dialogue);
            Assign(target, "spriteRenderer", renderer);
            texture = new Texture2D(1, 1);
            examined = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
            Assign(target, "examinedSprite", examined);
            Physics2D.SyncTransforms();
        }

        [TearDown]
        public void Cleanup()
        {
            Object.DestroyImmediate(host);
            Object.DestroyImmediate(clue);
            Object.DestroyImmediate(text);
            Object.DestroyImmediate(examined);
            Object.DestroyImmediate(texture);
        }

        private static void Assign(Object component, string field, Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [Test]
        public void ExaminingAndReexaminingRegistersOneClue()
        {
            var events = 0;
            state.ClueDiscovered += _ => events++;
            interaction.RefreshTarget();
            Assert.That(interaction.CurrentTarget, Is.SameAs(target));
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(dialogue.IsOpen, Is.True);
            Assert.That(state.ClueCount, Is.EqualTo(1));
            Assert.That(renderer.sprite, Is.SameAs(examined));
            dialogue.Close();
            Assert.That(target.CanInteract, Is.True);
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(dialogue.IsOpen, Is.True);
            Assert.That(state.ClueCount, Is.EqualTo(1));
            Assert.That(events, Is.EqualTo(1));
        }

        [Test]
        public void CollectedClueDisappearsAndCannotBeExaminedAgain()
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty("collectOnExamine").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(renderer.enabled, Is.False);
            Assert.That(target.CanInteract, Is.False);
            dialogue.Close();
            interaction.RefreshTarget();
            Assert.That(interaction.CurrentTarget, Is.Null);
            Assert.That(state.ClueCount, Is.EqualTo(1));
        }

        [Test]
        public void DuplicateObjectCanBeExaminedWithoutDuplicateDiscovery()
        {
            var events = 0;
            state.ClueDiscovered += _ => events++;
            var duplicate = Object.Instantiate(item, host.transform).GetComponent<ClueObject>();
            Assert.That(interaction.TryInteract(), Is.True);
            dialogue.Close();
            duplicate.Interact();
            Assert.That(dialogue.IsOpen, Is.True);
            Assert.That(state.ClueCount, Is.EqualTo(1));
            Assert.That(events, Is.EqualTo(1));
        }

        [Test]
        public void BusyOrInvalidDialogueLeavesClueAndAppearanceUntouched()
        {
            Assert.That(dialogue.TryOpen(text), Is.True);
            target.Interact();
            Assert.That(state.ClueCount, Is.Zero);
            Assert.That(renderer.sprite, Is.Null);
            dialogue.Close();
            text.Initialize("", new string[0]);
            target.Interact();
            Assert.That(state.ClueCount, Is.Zero);
            Assert.That(renderer.sprite, Is.Null);
        }

        [TestCase("clue")]
        [TestCase("clueManager")]
        [TestCase("examineDialogue")]
        [TestCase("dialogueController")]
        [TestCase("spriteRenderer")]
        public void MissingReferenceCannotInspect(string field)
        {
            Assign(target, field, null);
            Assert.That(target.CanInteract, Is.False);
            Assert.DoesNotThrow(target.Interact);
            Assert.That(state.ClueCount, Is.Zero);
            Assert.That(renderer.sprite, Is.Null);
        }
    }
}
#endif

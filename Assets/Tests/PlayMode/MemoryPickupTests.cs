#if UNITY_EDITOR
using System;
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    // S2-FE-01: isolated gameplay contract, independent of plaza art.
    public class MemoryPickupTests
    {
        private GameObject host, item;
        private InvestigationState state;
        private MemoryData memory;
        private DialogueData text;
        private DialogueController dialogue;
        private PlayerInteraction interaction;
        private MemoryPickup pickup;
        private SpriteRenderer sprite;
        private IInteractable Target => (IInteractable)pickup;
        private bool Discovered() => state.IsDiscovered(memory);

        [SetUp]
        public void Setup()
        {
            host = new GameObject("Memory pickup test");
            state = host.AddComponent<InvestigationState>();
            dialogue = host.AddComponent<DialogueController>();
            memory = ScriptableObject.CreateInstance<MemoryData>();
            memory.Initialize("friendship", "Amizade", "caio", Array.Empty<ClueData>());
            text = ScriptableObject.CreateInstance<DialogueData>();
            text.Initialize("Você", new[] { "Uma carta rasgada." });
            var player = new GameObject("Player");
            player.transform.SetParent(host.transform);
            player.transform.position = new Vector2(1000, 1000);
            var point = new GameObject("InteractionPoint").transform;
            point.SetParent(player.transform, false);
            interaction = player.AddComponent<PlayerInteraction>();
            Assign(interaction, "interactionPoint", point);
            item = new GameObject("Fragment");
            item.transform.SetParent(host.transform);
            item.transform.position = player.transform.position + Vector3.down;
            item.AddComponent<BoxCollider2D>().size = Vector2.one * 0.5f;
            sprite = item.AddComponent<SpriteRenderer>();
            pickup = item.AddComponent<MemoryPickup>();
            Assign(pickup, "memory", memory);
            Assign(pickup, "state", state);
            Assign(pickup, "pickupDialogue", text);
            Assign(pickup, "dialogueController", dialogue);
            Assign(pickup, "spriteRenderer", sprite);
            Physics2D.SyncTransforms();
        }

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void Cleanup()
        {
            Object.DestroyImmediate(host);
            Object.DestroyImmediate(memory);
            Object.DestroyImmediate(text);
        }

        [Test]
        public void InteractionDiscoversWithoutRecoveringOrAddingClue()
        {
            var recovered = 0;
            state.MemoryRecovered += _ => recovered++;
            var original = JsonUtility.ToJson(memory);
            interaction.RefreshTarget();
            Assert.That(interaction.CurrentTarget, Is.SameAs(pickup));
            Assert.That(Target.Prompt, Is.EqualTo("Coletar fragmento"));
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(Discovered(), Is.True);
            Assert.That(state.IsRecovered(memory), Is.False);
            Assert.That(state.ClueCount, Is.Zero);
            Assert.That(recovered, Is.Zero);
            Assert.That(dialogue.IsOpen, Is.True);
            Assert.That(sprite.enabled, Is.False);
            Assert.That(Target.CanInteract, Is.False);
            Assert.That(JsonUtility.ToJson(memory), Is.EqualTo(original));
            dialogue.Close();
            interaction.RefreshTarget();
            Assert.That(interaction.CurrentTarget, Is.Null);
        }

        [Test]
        public void PickupPublishesVisibleFragmentFeedback()
        {
            var notification = new GameObject("Notification");
            notification.transform.SetParent(host.transform);
            notification.SetActive(false);
            var content = new GameObject("Content");
            content.transform.SetParent(notification.transform);
            var label = new GameObject("Text", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
            label.transform.SetParent(content.transform);
            var view = notification.AddComponent<NotificationView>();
            Assign(view, "state", state);
            Assign(view, "contentRoot", content);
            Assign(view, "label", label);
            notification.SetActive(true);
            Assert.That(content.activeSelf, Is.False);
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(content.activeSelf, Is.True);
            Assert.That(label.text, Is.EqualTo("Fragmento encontrado: Amizade"));
        }

        [Test]
        public void ReenabledOrDuplicatePickupCannotCollectAgain()
        {
            Assert.That(interaction.TryInteract(), Is.True);
            dialogue.Close();
            pickup.enabled = false;
            pickup.enabled = true;
            Target.Interact();
            Assert.That(Target.CanInteract, Is.False);
            Assert.That(dialogue.IsOpen, Is.False);
            var duplicate = Object.Instantiate(item, host.transform);
            var duplicateTarget = (IInteractable)duplicate.GetComponent<MemoryPickup>();
            Assert.That(duplicateTarget.CanInteract, Is.False);
            duplicateTarget.Interact();
            Assert.That(dialogue.IsOpen, Is.False);
        }

        [Test]
        public void OpenDialogueDoesNotConsumeFragment()
        {
            Assert.That(dialogue.TryOpen(text), Is.True);
            Target.Interact();
            Assert.That(Discovered(), Is.False);
            Assert.That(sprite.enabled, Is.True);
            dialogue.Close();
            Assert.That(interaction.TryInteract(), Is.True);
        }

        [TestCase("memory")]
        [TestCase("state")]
        [TestCase("pickupDialogue")]
        [TestCase("dialogueController")]
        [TestCase("spriteRenderer")]
        public void MissingReferenceDoesNotConsumeFragment(string field)
        {
            Assign(pickup, field, null);
            Assert.That(Target.CanInteract, Is.False);
            Assert.DoesNotThrow(() => Target.Interact());
            Assert.That(Discovered(), Is.False);
            Assert.That(sprite.enabled, Is.True);
        }

        [Test]
        public void InvalidDialogueOrMemoryDoesNotConsumeFragment()
        {
            text.Initialize("", Array.Empty<string>());
            Target.Interact();
            Assert.That(Discovered(), Is.False);
            text.Initialize("Você", new[] { "Carta" });
            memory.Initialize(" ", "", "caio", Array.Empty<ClueData>());
            Target.Interact();
            Assert.That(Discovered(), Is.False);
            Assert.That(sprite.enabled, Is.True);
        }
    }
}
#endif

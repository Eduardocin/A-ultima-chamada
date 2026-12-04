#if UNITY_EDITOR
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class CafeteriaExamineTests
    {
        private GameObject host;
        private DialogueController controller;
        private DialogueData text;
        private InspectableObject examine;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("Old object test");
            controller = host.AddComponent<DialogueController>();
            var renderer = host.AddComponent<SpriteRenderer>();
            examine = host.AddComponent<InspectableObject>();
            text = ScriptableObject.CreateInstance<DialogueData>();
            text.Initialize("Você", new[] { "Um objeto antigo." });
            var data = new SerializedObject(examine);
            data.FindProperty("spriteRenderer").objectReferenceValue = renderer;
            data.FindProperty("examineDialogue").objectReferenceValue = text;
            data.FindProperty("dialogueController").objectReferenceValue = controller;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            Object.DestroyImmediate(text);
        }

        [Test]
        public void ClueFreeObjectOpensSameTextOnEachExamination()
        {
            Assert.That(examine.CanInteract, Is.True);
            examine.Interact();
            Assert.That(controller.CurrentLine, Is.EqualTo("Um objeto antigo."));
            controller.Close();
            examine.Interact();
            Assert.That(controller.CurrentLine, Is.EqualTo("Um objeto antigo."));
        }

        [Test]
        public void InvalidDialogueDoesNotChangePresentation()
        {
            text.Initialize("Você", new string[0]);
            var original = host.GetComponent<SpriteRenderer>().color;
            Assert.That(examine.CanInteract, Is.False);
            examine.Interact();
            Assert.That(controller.IsOpen, Is.False);
            Assert.That(host.GetComponent<SpriteRenderer>().color, Is.EqualTo(original));
        }
    }
}
#endif

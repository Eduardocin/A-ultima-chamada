#if UNITY_EDITOR
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class CafeteriaConditionalExamineTests
    {
        private GameObject host;
        private ClueInteractable gramophone;
        private InvestigationState state;
        private DialogueController dialogue;
        private ClueData gramophoneClue;
        private ClueData photoClue;
        private DialogueData before;
        private DialogueData after;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("Cafe conditional test");
            state = host.AddComponent<InvestigationState>();
            dialogue = host.AddComponent<DialogueController>();
            gramophoneClue = ScriptableObject.CreateInstance<ClueData>();
            gramophoneClue.Initialize("gramophone", "Vitrola", "Vitrola antiga");
            photoClue = ScriptableObject.CreateInstance<ClueData>();
            photoClue.Initialize("cafe_photo", "Fotografia", "Fotografia antiga");
            before = ScriptableObject.CreateInstance<DialogueData>();
            before.Initialize("Você", new[] { "O disco ainda espera." });
            after = ScriptableObject.CreateInstance<DialogueData>();
            after.Initialize("Você", new[] { "É a vitrola da fotografia." });

            var item = new GameObject("Gramophone");
            item.transform.SetParent(host.transform);
            var renderer = item.AddComponent<SpriteRenderer>();
            gramophone = item.AddComponent<ClueInteractable>();
            var serialized = new SerializedObject(gramophone);
            serialized.FindProperty("clue").objectReferenceValue = gramophoneClue;
            serialized.FindProperty("examineDialogue").objectReferenceValue = before;
            serialized.FindProperty("state").objectReferenceValue = state;
            serialized.FindProperty("dialogueController").objectReferenceValue = dialogue;
            serialized.FindProperty("spriteRenderer").objectReferenceValue = renderer;
            var condition = serialized.FindProperty("conditionClue");
            var conditionalDialogue = serialized.FindProperty("dialogueAfterCondition");
            if (condition != null) condition.objectReferenceValue = photoClue;
            if (conditionalDialogue != null) conditionalDialogue.objectReferenceValue = after;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            Object.DestroyImmediate(gramophoneClue);
            Object.DestroyImmediate(photoClue);
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PhotoChangesGramophoneTextWithoutDuplicatingItsClue(bool photoFirst)
        {
            if (photoFirst) state.DiscoverClue(photoClue);
            Assert.That(gramophone.CanInteract, Is.True);
            gramophone.Interact();
            Assert.That(dialogue.CurrentLine, Is.EqualTo(photoFirst ? "É a vitrola da fotografia." : "O disco ainda espera."));
            Assert.That(state.HasClue(gramophoneClue), Is.True);
            dialogue.Close();

            if (!photoFirst) state.DiscoverClue(photoClue);
            var count = state.ClueCount;
            gramophone.Interact();
            Assert.That(dialogue.CurrentLine, Is.EqualTo("É a vitrola da fotografia."));
            Assert.That(state.ClueCount, Is.EqualTo(count));
        }
    }
}
#endif

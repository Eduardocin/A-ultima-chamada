#if UNITY_EDITOR
using NUnit.Framework;
using UltimaChamada.UI;
using UnityEditor;

namespace UltimaChamada.Tests
{
    // UI02-TYPE: the dialogue box reveals text gradually; E completes the line before advancing.
    public class DialogueRevealPresentationTests
    {
        private DialogueTestScene scene;

        [SetUp]
        public void SetUp()
        {
            scene = new DialogueTestScene();
            var serialized = new SerializedObject(scene.View);
            serialized.FindProperty("charactersPerSecond").floatValue = 4f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown] public void TearDown() => scene?.Dispose();

        [Test]
        public void LineRevealsOverTime()
        {
            scene.Controller.TryOpen(scene.Data);
            Assert.That(scene.LineLabel.text, Is.EqualTo("Primeira"));
            Assert.That(scene.View.IsRevealing, Is.True);
            Assert.That(scene.LineLabel.maxVisibleCharacters, Is.EqualTo(0));
            scene.View.Tick(1f);
            Assert.That(scene.LineLabel.maxVisibleCharacters, Is.EqualTo(4));
            scene.View.Tick(10f);
            Assert.That(scene.View.IsRevealing, Is.False);
            Assert.That(scene.LineLabel.maxVisibleCharacters, Is.GreaterThanOrEqualTo("Primeira".Length));
        }

        [Test]
        public void FirstAdvanceCompletesThenSecondAdvances()
        {
            scene.Controller.TryOpen(scene.Data);
            scene.Controller.Advance();
            Assert.That(scene.Controller.CurrentLine, Is.EqualTo("Primeira"), "E during the reveal only completes the line.");
            Assert.That(scene.View.IsRevealing, Is.False);
            scene.Controller.Advance();
            Assert.That(scene.Controller.CurrentLine, Is.EqualTo("Segunda"));
            Assert.That(scene.View.IsRevealing, Is.True, "Each new line starts revealing from the beginning.");
            Assert.That(scene.LineLabel.maxVisibleCharacters, Is.EqualTo(0));
        }

        [Test]
        public void CloseWorksDuringReveal()
        {
            scene.Controller.TryOpen(scene.Data);
            scene.Controller.Close();
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(scene.Panel.activeSelf, Is.False);
        }

        // BUG-019: hiding in the middle of a reveal does not leave the label partially visible.
        [Test]
        public void HidingDuringRevealLeavesNoPartialText()
        {
            scene.Controller.TryOpen(scene.Data);
            scene.View.Tick(1f);
            Assert.That(scene.LineLabel.maxVisibleCharacters, Is.EqualTo(4));
            scene.View.Hide();
            Assert.That(scene.LineLabel.maxVisibleCharacters, Is.GreaterThanOrEqualTo("Primeira".Length));
        }

        [Test]
        public void DisabledViewDoesNotBlockAdvance()
        {
            scene.Controller.TryOpen(scene.Data);
            scene.View.enabled = false;
            scene.Controller.Advance();
            Assert.That(scene.Controller.CurrentLine, Is.EqualTo("Segunda"));
        }
    }
}
#endif

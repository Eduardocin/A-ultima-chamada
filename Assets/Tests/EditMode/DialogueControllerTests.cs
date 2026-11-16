using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class DialogueControllerTests
    {
        private GameObject owner;
        private DialogueController controller;
        private readonly List<DialogueData> data = new List<DialogueData>();
        private readonly List<bool> states = new List<bool>();
        private readonly List<string> lines = new List<string>();

        [SetUp]
        public void SetUp()
        {
            owner = new GameObject("Dialogue session test");
            controller = owner.AddComponent<DialogueController>();
            states.Clear();
            lines.Clear();
            controller.OpenChanged += states.Add;
            controller.LineChanged += (speaker, text) => lines.Add(speaker + ":" + text);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(owner);
            foreach (var item in data) Object.DestroyImmediate(item);
            data.Clear();
        }

        private DialogueData Content(string speaker = "Caio", string[] text = null)
        {
            var item = ScriptableObject.CreateInstance<DialogueData>();
            item.Initialize(speaker, text);
            data.Add(item);
            return item;
        }

        [Test]
        public void OpensAdvancesClosesAndReopens()
        {
            var item = Content(text: new[] { "Primeira", "Segunda" });
            controller.OpenChanged += open =>
            {
                if (!open) return;
                Assert.That(controller.IsOpen, Is.True);
                Assert.That(controller.CurrentSpeaker, Is.EqualTo("Caio"));
                Assert.That(controller.CurrentLine, Is.EqualTo("Primeira"));
            };
            Assert.That(controller.TryOpen(item), Is.True);
            Assert.That(lines, Is.EqualTo(new[] { "Caio:Primeira" }));
            controller.Advance();
            Assert.That(controller.CurrentLine, Is.EqualTo("Segunda"));
            controller.Advance();
            Assert.That(controller.IsOpen, Is.False);
            Assert.That(states, Is.EqualTo(new[] { true, false }));
            Assert.That(lines, Is.EqualTo(new[] { "Caio:Primeira", "Caio:Segunda" }));
            Assert.That(controller.TryOpen(item), Is.True);
            Assert.That(lines, Is.EqualTo(new[] { "Caio:Primeira", "Caio:Segunda", "Caio:Primeira" }));
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)]
        public void EmptyDialogueDoesNotLock(int invalid)
        {
            var item = invalid == 0 ? null : Content(invalid == 4 ? "  " : "Caio",
                invalid == 1 ? null : invalid == 2 ? new string[0] :
                invalid == 3 ? new[] { null, "", "  " } : new[] { "Primeira" });
            Assert.That(controller.TryOpen(item), Is.False);
            Assert.That(controller.IsOpen, Is.False);
            Assert.That(states, Is.Empty);
            Assert.That(lines, Is.Empty);
            Assert.That(controller.TryOpen(Content(text: new[] { "Primeira" })), Is.True);
        }

        [Test]
        public void SkipsBlankLinesWithoutChangingContent()
        {
            var item = Content(text: new[] { "", " Primeira ", null, "  ", "Segunda" });
            Assert.That(controller.TryOpen(item), Is.True);
            controller.Advance();
            controller.Advance();
            Assert.That(lines, Is.EqualTo(new[] { "Caio: Primeira ", "Caio:Segunda" }));
            Assert.That(item.Lines, Is.EqualTo(new[] { "", " Primeira ", null, "  ", "Segunda" }));
            Assert.That(item.Speaker, Is.EqualTo("Caio"));
        }

        [Test]
        public void OpenSessionRejectsReplacement()
        {
            controller.TryOpen(Content(text: new[] { "Primeira", "Segunda" }));
            Assert.That(controller.TryOpen(Content("Outro", new[] { "Substituição" })), Is.False);
            controller.Advance();
            Assert.That(states, Is.EqualTo(new[] { true }));
            Assert.That(lines, Is.EqualTo(new[] { "Caio:Primeira", "Caio:Segunda" }));
        }

        [Test]
        public void SessionUsesContentSnapshot()
        {
            var source = new[] { "Primeira", "Segunda" };
            var item = Content(text: source);
            source[0] = "Alterada";
            Assert.That(controller.TryOpen(item), Is.True);
            item.Initialize("Outro", new[] { "Outra" });
            controller.Advance();
            Assert.That(lines, Is.EqualTo(new[] { "Caio:Primeira", "Caio:Segunda" }));
        }

        [Test]
        public void CloseIsIdempotentAndClosedAdvanceDoesNothing()
        {
            var item = Content(text: new[] { "Primeira" });
            controller.Advance();
            Assert.That(lines, Is.Empty);
            controller.TryOpen(item);
            controller.Close();
            controller.Close();
            controller.Advance();
            Assert.That(states, Is.EqualTo(new[] { true, false }));
            Assert.That(lines, Is.EqualTo(new[] { "Caio:Primeira" }));
            Assert.That(controller.CurrentSpeaker, Is.Empty);
            Assert.That(controller.CurrentLine, Is.Empty);
            Assert.That(controller.TryOpen(item), Is.True);
        }
    }
}

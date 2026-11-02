using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEngine;
using Stage = UltimaChamada.Investigation.InvestigationNpc.Stage;

namespace UltimaChamada.Tests
{
    // UI01-DATA, UI01-TEXT and the stage labels of UI01-RECOVER.
    public class MemoryCardTextTests
    {
        private ClueData a, b, c;
        private MemoryData memory;
        private HashSet<ClueData> found;

        [SetUp]
        public void SetUp()
        {
            a = Clue("a", "Carta", "Uma praça");
            b = Clue("b", "Banco", "duas pessoas");
            c = Clue("c", "Fotografia", "alguém esperando");
            memory = ScriptableObject.CreateInstance<MemoryData>();
            memory.Initialize("friendship", "Amizade", "caio", new[] { a, b, c });
            found = new HashSet<ClueData>();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var asset in new Object[] { a, b, c, memory }) Object.DestroyImmediate(asset);
        }

        private static ClueData Clue(string id, string title, string fragment)
        {
            var clue = ScriptableObject.CreateInstance<ClueData>();
            clue.Initialize(id, title, "", fragment);
            return clue;
        }

        private string Phrase(Stage stage, ClueData highlight = null)
            => MemoryCardText.Phrase(stage, memory, found.Contains, highlight);

        [Test]
        public void PartialJoinsFoundFragmentsInRequiredOrder()
        {
            found.Add(c);
            found.Add(a);
            Assert.That(Phrase(Stage.Partial), Is.EqualTo("Uma praça… alguém esperando…"));
        }

        [Test]
        public void NoCluesIsEmpty()
        {
            Assert.That(Phrase(Stage.NoClues), Is.EqualTo(""));
        }

        [Test]
        public void ReadyAndRecoveredUseReconstructedText()
        {
            memory.Initialize("friendship", "Amizade", "caio", new[] { a, b, c }, "Uma praça. Duas pessoas.");
            Assert.That(Phrase(Stage.Ready), Is.EqualTo("Uma praça. Duas pessoas."));
            Assert.That(Phrase(Stage.Recovered), Is.EqualTo("Uma praça. Duas pessoas."));
        }

        [Test]
        public void EmptyFragmentFallsBackToTitle()
        {
            var blank = Clue("d", "Fotografia", "  ");
            Assert.That(MemoryCardText.Fragment(blank), Is.EqualTo("Fotografia"));
            Object.DestroyImmediate(blank);
        }

        [Test]
        public void FragmentIsTrimmed()
        {
            var padded = Clue("e", "Carta", "  Uma praça  ");
            Assert.That(MemoryCardText.Fragment(padded), Is.EqualTo("Uma praça"));
            Object.DestroyImmediate(padded);
        }

        [Test]
        public void EmptyReconstructedJoinsAllFragments()
        {
            Assert.That(MemoryCardText.Reconstructed(memory), Is.EqualTo("Uma praça, duas pessoas, alguém esperando."));
        }

        [Test]
        public void HighlightWrapsOnlyTheNewFragment()
        {
            found.Add(a);
            found.Add(b);
            Assert.That(Phrase(Stage.Partial, b), Is.EqualTo("Uma praça… <color=#E0B45A>duas pessoas…</color>"));
        }

        [Test]
        public void NeverEmitsDigitsOrQuestionMarks()
        {
            found.Add(a);
            foreach (var stage in new[] { Stage.NoClues, Stage.Partial, Stage.Ready, Stage.Recovered })
            {
                var visible = System.Text.RegularExpressions.Regex.Replace(Phrase(stage, a), "<[^>]+>", "");
                Assert.That(visible, Does.Not.Match(@"\d|\?\?\?"), stage.ToString());
                Assert.That(MemoryCardText.Kicker(stage, memory), Does.Not.Match(@"\d|\?\?\?"), stage.ToString());
            }
        }

        [Test]
        public void KickerRevealsTitleOnlyAfterRecovery()
        {
            Assert.That(MemoryCardText.Kicker(Stage.NoClues, memory), Is.EqualTo(""));
            Assert.That(MemoryCardText.Kicker(Stage.Partial, memory), Is.EqualTo("Memória fragmentada"));
            Assert.That(MemoryCardText.Kicker(Stage.Ready, memory), Is.EqualTo("Memória reconstruída"));
            Assert.That(MemoryCardText.Kicker(Stage.Ready, memory), Does.Not.Contain("Amizade"));
            Assert.That(MemoryCardText.Kicker(Stage.Recovered, memory), Is.EqualTo("Memória recuperada · Amizade"));
        }

        // Adendo UI01 (ADR-006): opening fragment shown once the memory is discovered.
        [Test]
        public void PartialStartsWithOpeningFragment()
        {
            memory.Initialize("friendship", "Amizade", "caio", new[] { a, b, c }, "", " Era fim de tarde ");
            found.Add(b);
            Assert.That(Phrase(Stage.Partial), Is.EqualTo("Era fim de tarde… duas pessoas…"));
        }

        [Test]
        public void DiscoveredWithoutCluesShowsOnlyOpening()
        {
            memory.Initialize("friendship", "Amizade", "caio", new[] { a, b, c }, "", "Era fim de tarde");
            Assert.That(Phrase(Stage.Partial), Is.EqualTo("Era fim de tarde…"));
        }

        [Test]
        public void PartialWithoutOpeningOrCluesIsEllipsis()
        {
            Assert.That(Phrase(Stage.Partial), Is.EqualTo("…"));
        }

        [Test]
        public void HighlightOpeningWrapsOnlyTheOpening()
        {
            memory.Initialize("friendship", "Amizade", "caio", new[] { a, b, c }, "", "Era fim de tarde");
            found.Add(a);
            Assert.That(MemoryCardText.Phrase(Stage.Partial, memory, found.Contains, null, highlightOpening: true),
                Is.EqualTo("<color=#E0B45A>Era fim de tarde…</color> Uma praça…"));
        }

        [Test]
        public void EmptyReconstructedStartsWithOpening()
        {
            memory.Initialize("friendship", "Amizade", "caio", new[] { a, b }, "", "Era fim de tarde");
            Assert.That(MemoryCardText.Reconstructed(memory), Is.EqualTo("Era fim de tarde, Uma praça, duas pessoas."));
        }
    }
}

using System.Reflection;
using NUnit.Framework;
using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class ClueManagerTests
    {
        private GameObject host;
        private InvestigationState state;
        private ClueManager manager;
        private ClueData clue;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("Clue manager test");
            state = host.AddComponent<InvestigationState>();
            manager = host.AddComponent<ClueManager>();
            typeof(ClueManager).GetField("state", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(manager, state);
            clue = ScriptableObject.CreateInstance<ClueData>();
            clue.Initialize("clue_note", "Bilhete", "Um bilhete dobrado");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            Object.DestroyImmediate(clue);
        }

        [Test]
        public void RegistersOnceThroughExistingStateEvents()
        {
            var discovered = 0;
            var changed = 0;
            state.ClueDiscovered += _ => discovered++;
            state.Changed += () => changed++;

            Assert.That(manager.RegisterClue(clue), Is.True);
            Assert.That(manager.RegisterClue(clue), Is.False);
            Assert.That(manager.HasClue(clue), Is.True);
            Assert.That(state.ClueCount, Is.EqualTo(1));
            Assert.That(discovered, Is.EqualTo(1));
            Assert.That(changed, Is.EqualTo(1));
            Assert.That(clue.Title, Is.EqualTo("Bilhete"));
        }

        [Test]
        public void RejectsInvalidCluesAndMissingOrDisabledState()
        {
            var blank = ScriptableObject.CreateInstance<ClueData>();
            blank.Initialize(" ", "Inválida", "");
            try
            {
                Assert.That(manager.RegisterClue(null), Is.False);
                Assert.That(manager.RegisterClue(blank), Is.False);
                Assert.That(manager.HasClue(blank), Is.False);
                Assert.That(state.ClueCount, Is.Zero);
                state.enabled = false;
                Assert.That(manager.CanRegister, Is.False);
                Assert.That(manager.RegisterClue(clue), Is.False);
                state.enabled = true;
                typeof(ClueManager).GetField("state", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(manager, null);
                Assert.That(manager.CanRegister, Is.False);
                Assert.That(manager.RegisterClue(clue), Is.False);
                Assert.That(manager.HasClue(clue), Is.False);
            }
            finally { Object.DestroyImmediate(blank); }
        }
    }
}

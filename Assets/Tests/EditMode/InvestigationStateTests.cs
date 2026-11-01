using NUnit.Framework;
using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class InvestigationStateTests
    {
        private GameObject host;
        private InvestigationState state;
        private ClueData photo, note;
        private MemoryData friendship;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("State");
            state = host.AddComponent<InvestigationState>();
            photo = Clue("photo");
            note = Clue("note");
            friendship = ScriptableObject.CreateInstance<MemoryData>();
            friendship.Initialize("friendship", "Amizade", "caio", new[] { photo, note });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            Object.DestroyImmediate(photo);
            Object.DestroyImmediate(note);
            Object.DestroyImmediate(friendship);
        }

        private static ClueData Clue(string id)
        {
            var clue = ScriptableObject.CreateInstance<ClueData>();
            clue.Initialize(id, id, "");
            return clue;
        }

        [Test]
        public void DiscoveringTwiceCountsOnceAndNotifiesOnce()
        {
            var events = 0;
            state.ClueDiscovered += _ => events++;
            Assert.That(state.DiscoverClue(photo), Is.True);
            Assert.That(state.DiscoverClue(photo), Is.False);
            Assert.That(state.ClueCount, Is.EqualTo(1));
            Assert.That(events, Is.EqualTo(1));
        }

        [Test]
        public void InvalidCluesAreRejected()
        {
            var blank = Clue(" ");
            Assert.That(state.DiscoverClue(null), Is.False);
            Assert.That(state.DiscoverClue(blank), Is.False);
            Assert.That(state.ClueCount, Is.EqualTo(0));
            Object.DestroyImmediate(blank);
        }

        [Test]
        public void MemoryNeedsEveryRequiredClue()
        {
            state.DiscoverClue(photo);
            Assert.That(state.CanReconstruct(friendship), Is.False);
            Assert.That(state.TryReconstruct(friendship, "caio"), Is.False);
            state.DiscoverClue(note);
            Assert.That(state.CanReconstruct(friendship), Is.True);
        }

        [Test]
        public void ReconstructionWorksOnceForTheAssociatedNpcOnly()
        {
            state.DiscoverClue(photo);
            state.DiscoverClue(note);
            var recovered = 0;
            state.MemoryRecovered += _ => recovered++;
            Assert.That(state.TryReconstruct(friendship, "helena"), Is.False);
            Assert.That(state.IsRecovered(friendship), Is.False);
            Assert.That(state.TryReconstruct(friendship, "caio"), Is.True);
            Assert.That(state.TryReconstruct(friendship, "caio"), Is.False);
            Assert.That(state.IsRecovered(friendship), Is.True);
            Assert.That(recovered, Is.EqualTo(1));
        }

        [Test]
        public void MemoryWithoutRequirementsIsReady()
        {
            friendship.Initialize("free", "Livre", "caio", new ClueData[0]);
            Assert.That(state.CanReconstruct(friendship), Is.True);
        }

        [Test]
        public void HudShowsOnlyDiscoveredTitles()
        {
            var clues = new[] { photo, note };
            Assert.That(InvestigationHudView.Format(state, clues, friendship),
                Does.Contain("Pistas 0/2").And.Contain("[ ] ???").And.Contain("bloqueada"));
            state.DiscoverClue(photo);
            Assert.That(InvestigationHudView.Format(state, clues, friendship), Does.Contain("Pistas 1/2").And.Contain("[x] photo"));
            state.DiscoverClue(note);
            Assert.That(InvestigationHudView.Format(state, clues, friendship), Does.Contain("pronta para reconstruir"));
        }
    }
}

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
            state.DiscoverMemory(friendship);
            state.DiscoverClue(photo);
            Assert.That(state.CanReconstruct(friendship), Is.False);
            Assert.That(state.TryReconstruct(friendship, "caio"), Is.False);
            state.DiscoverClue(note);
            Assert.That(state.CanReconstruct(friendship), Is.True);
        }

        [Test]
        public void ReconstructionWorksOnceForTheAssociatedNpcOnly()
        {
            state.DiscoverMemory(friendship);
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
            Assert.That(state.CanReconstruct(friendship), Is.False);
            state.DiscoverMemory(friendship);
            Assert.That(state.CanReconstruct(friendship), Is.True);
        }

        [Test]
        public void FragmentDiscoveryIsDistinctFromCluesAndRecovery()
        {
            var discovered = 0;
            var recovered = 0;
            state.MemoryDiscovered += _ => discovered++;
            state.MemoryRecovered += _ => recovered++;
            var changed = 0;
            state.Changed += () => changed++;
            Assert.That(state.DiscoverMemory(friendship), Is.True);
            Assert.That(state.DiscoverMemory(friendship), Is.False);
            Assert.That(changed, Is.EqualTo(1));
            Assert.That(discovered, Is.EqualTo(1));
            Assert.That(recovered, Is.Zero);
            Assert.That(state.IsDiscovered(friendship), Is.True);
            Assert.That(state.ClueCount, Is.Zero);
            Assert.That(state.IsRecovered(friendship), Is.False);
        }

        [Test]
        public void InvalidMemoriesAreRejectedWithoutEvents()
        {
            var changed = 0;
            state.Changed += () => changed++;
            friendship.Initialize(" ", "", "caio", new ClueData[0]);
            Assert.That(state.DiscoverMemory(null), Is.False);
            Assert.That(state.DiscoverMemory(friendship), Is.False);
            Assert.That(state.IsDiscovered(friendship), Is.False);
            Assert.That(changed, Is.Zero);
        }

        [Test]
        public void AllCluesWithoutFragmentCannotReconstruct()
        {
            state.DiscoverClue(photo);
            state.DiscoverClue(note);
            Assert.That(state.CanReconstruct(friendship), Is.False);
            Assert.That(state.TryReconstruct(friendship, "caio"), Is.False);
        }

        [Test]
        public void HudAndNpcRequireFragmentEvenWhenAllCluesWereFound()
        {
            state.DiscoverClue(photo);
            state.DiscoverClue(note);
            var npc = host.AddComponent<InvestigationNpc>();
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            typeof(InvestigationNpc).GetField("state", flags).SetValue(npc, state);
            typeof(InvestigationNpc).GetField("memory", flags).SetValue(npc, friendship);
            Assert.That(npc.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.NoClues));
            var hud = InvestigationHudView.Format(state, new[] { photo, note }, friendship);
            Assert.That(hud, Does.Contain("não descoberta").And.Contain("procure fragmentos"));
            state.DiscoverMemory(friendship);
            Assert.That(npc.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.Ready));
            Assert.That(InvestigationHudView.Format(state, new[] { photo, note }, friendship),
                Does.Contain("pronta para reconstruir").And.Contain("mostre as pistas ao Caio"));
        }

        [Test]
        public void FragmentFeedbackNamesMemoryAndHudShowsDiscovery()
        {
            Assert.That(NotificationView.FragmentMessage(friendship), Is.EqualTo("Fragmento encontrado: Amizade"));
            state.DiscoverMemory(friendship);
            Assert.That(InvestigationHudView.Format(state, new[] { photo, note }, friendship),
                Does.Contain("— descoberta").And.Contain("continue procurando pistas"));
        }

        [Test]
        public void HudShowsOnlyDiscoveredTitles()
        {
            state.DiscoverMemory(friendship);
            var clues = new[] { photo, note };
            Assert.That(InvestigationHudView.Format(state, clues, friendship),
                Does.Contain("Pistas 0/2").And.Contain("[ ] ???").And.Contain("— descoberta"));
            state.DiscoverClue(photo);
            Assert.That(InvestigationHudView.Format(state, clues, friendship), Does.Contain("Pistas 1/2").And.Contain("[x] photo"));
            state.DiscoverClue(note);
            Assert.That(InvestigationHudView.Format(state, clues, friendship), Does.Contain("pronta para reconstruir"));
        }
    }
}

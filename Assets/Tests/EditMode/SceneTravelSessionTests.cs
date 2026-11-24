#if UNITY_EDITOR
using NUnit.Framework;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class SceneTravelSessionTests
    {
        [TearDown]
        public void TearDown() => SceneTravelSession.Reset();

        [Test]
        public void SnapshotCopiesIdsAndRestoresWithoutChangingAssets()
        {
            var clue = ScriptableObject.CreateInstance<ClueData>();
            clue.Initialize("photo", "Foto", "Foto antiga");
            var host = new GameObject("State");
            try
            {
                var state = host.AddComponent<InvestigationState>();
                state.DiscoverClue(clue);
                var snapshot = state.Capture();
                snapshot.Clues[0] = "altered";
                var second = state.Capture();
                Assert.That(second.Clues, Is.EquivalentTo(new[] { "photo" }));
                var restored = new GameObject("Restored");
                try
                {
                    var next = restored.AddComponent<InvestigationState>();
                    next.Restore(second);
                    Assert.That(next.HasClue(clue), Is.True);
                    Assert.That(next.ClueCount, Is.EqualTo(1));
                }
                finally { Object.DestroyImmediate(restored); }
            }
            finally { Object.DestroyImmediate(host); Object.DestroyImmediate(clue); }
        }

        [Test]
        public void SessionMatchesOnlyDestinationAndResetClearsIt()
        {
            var snapshot = new SceneTravelSession.Snapshot(new[] { "photo" }, null, null);
            SceneTravelSession.Prepare("Cafeteria", "from_plaza", snapshot);
            Assert.That(SceneTravelSession.TryGet("PlazaTerrainV2Prototype", out _, out _), Is.False);
            Assert.That(SceneTravelSession.TryGet("Cafeteria", out var arrival, out var result), Is.True);
            Assert.That(arrival, Is.EqualTo("from_plaza"));
            Assert.That(result.Clues, Is.EquivalentTo(new[] { "photo" }));
            SceneTravelSession.Reset();
            Assert.That(SceneTravelSession.TryGet("Cafeteria", out _, out _), Is.False);
        }

        [Test]
        public void NewGameClearsPendingTravel()
        {
            SceneTravelSession.Prepare("Cafeteria", "from_plaza",
                new SceneTravelSession.Snapshot(new[] { "photo" }, null, null));
            var host = new GameObject("Title");
            try
            {
                host.AddComponent<TitleMenu>().Play();
                Assert.That(SceneTravelSession.TryGet("Cafeteria", out _, out _), Is.False);
            }
            finally { Object.DestroyImmediate(host); }
        }
    }
}
#endif

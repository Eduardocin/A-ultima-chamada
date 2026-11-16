#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    public class S4FeCafeteriaFlowTests
    {
        [UnityTest]
        public IEnumerator PlazaDoorRespondsToRealPhysicsTrigger()
        {
            SceneTravelSession.Reset();
            SceneManager.LoadScene("PlazaTerrainV2Prototype");
            yield return null;
            var state = Object.FindAnyObjectByType<InvestigationState>();
            state.Restore(new SceneTravelSession.Snapshot(null, new[] { "friendship" },
                new[] { "friendship" }));
            GameObject.Find("ClosedGate").GetComponent<MemoryGate>().RefreshPresentation();
            var exit = GameObject.Find("GateExit");
            var fader = new SerializedObject(exit.GetComponent<SceneExit>())
                .FindProperty("fader").objectReferenceValue as SceneFader;
            var body = Object.FindAnyObjectByType<PlayerMovement>().GetComponent<Rigidbody2D>();
            body.position = exit.transform.position;
            body.transform.position = exit.transform.position;
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();
            Assert.That(fader.PendingScene, Is.EqualTo("Cafeteria"));
            yield return WaitForScene("Cafeteria");
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Cafeteria"));
            SceneTravelSession.Reset();
        }

        [UnityTest]
        public IEnumerator CafeDoorRespondsToRealPhysicsTrigger()
        {
            SceneTravelSession.Reset();
            SceneManager.LoadScene("Cafeteria");
            yield return null;
            var exit = GameObject.Find("PlazaReturnDoor");
            var fader = new SerializedObject(exit.GetComponent<SceneExit>())
                .FindProperty("fader").objectReferenceValue as SceneFader;
            var body = Object.FindAnyObjectByType<PlayerMovement>().GetComponent<Rigidbody2D>();
            var oldPosition = new Vector2(-11.4f, 1.55f);
            body.position = oldPosition;
            body.transform.position = oldPosition;
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();
            Assert.That(fader.PendingScene, Is.Empty,
                "A posição próxima à estante não deve iniciar a travessia.");
            body.position = exit.transform.position;
            body.transform.position = exit.transform.position;
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();
            Assert.That(fader.PendingScene, Is.EqualTo("PlazaTerrainV2Prototype"));
            yield return WaitForScene("PlazaTerrainV2Prototype");
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("PlazaTerrainV2Prototype"));
            AssertArrival(0f, 20.5f);
            SceneTravelSession.Reset();
        }

        [UnityTest]
        public IEnumerator PlazaCafePlazaCafeKeepsProgressAndDoesNotBounce()
        {
            SceneTravelSession.Reset();
            SceneManager.LoadScene("PlazaTerrainV2Prototype");
            yield return null;
            var state = Object.FindAnyObjectByType<InvestigationState>();
            state.Restore(new SceneTravelSession.Snapshot(new[] { "cafe_photo", "gramophone" },
                new[] { "friendship", "music" }, new[] { "friendship", "music" }));
            GameObject.Find("ClosedGate").GetComponent<MemoryGate>().RefreshPresentation();

            Trigger("GateExit");
            yield return WaitForScene("Cafeteria");
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Cafeteria"));
            AssertArrival(-11.4f, 3.25f);
            AssertProgress();
            Assert.That(GameObject.Find("ClueCafePhoto").GetComponent<SpriteRenderer>().enabled, Is.False);
            Assert.That(GameObject.Find("ClueSheetMusic").GetComponent<SpriteRenderer>().enabled, Is.False);
            Assert.That(GameObject.Find("EntranceDoor").GetComponent<MemoryGate>(), Is.Null);
            yield return new WaitForFixedUpdate();
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Cafeteria"));

            Trigger("PlazaReturnDoor");
            yield return WaitForScene("PlazaTerrainV2Prototype");
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("PlazaTerrainV2Prototype"));
            AssertArrival(0f, 20.5f);
            AssertProgress();
            yield return new WaitForFixedUpdate();
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("PlazaTerrainV2Prototype"));

            Trigger("GateExit");
            yield return WaitForScene("Cafeteria");
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Cafeteria"));
            AssertProgress();
            SceneTravelSession.Reset();
        }

        private static void Trigger(string name)
        {
            var exit = GameObject.Find(name).GetComponent<SceneExit>();
            var player = Object.FindAnyObjectByType<PlayerMovement>().GetComponent<Collider2D>();
            Assert.That(exit, Is.Not.Null);
            Assert.That(player, Is.Not.Null);
            var serialized = new SerializedObject(exit);
            var fader = serialized.FindProperty("fader").objectReferenceValue as SceneFader;
            Assert.That(serialized.FindProperty("state").objectReferenceValue, Is.Not.Null);
            Assert.That(fader, Is.Not.Null);
            Assert.That(exit.Destination, Is.Not.Empty);
            Assert.That(fader.IsLeaving, Is.False);
            exit.SendMessage("OnTriggerEnter2D", player);
            Assert.That(fader.PendingScene, Is.EqualTo(exit.Destination));
        }

        private static IEnumerator WaitForScene(string name)
        {
            var started = Time.realtimeSinceStartup;
            while (SceneManager.GetActiveScene().name != name && Time.realtimeSinceStartup - started < 5f)
                yield return null;
        }

        private static void AssertArrival(float x, float y)
        {
            var position = Object.FindAnyObjectByType<PlayerMovement>().transform.position;
            Assert.That(position.x, Is.EqualTo(x).Within(0.25f));
            Assert.That(position.y, Is.EqualTo(y).Within(0.25f));
        }

        private static void AssertProgress()
        {
            var state = Object.FindAnyObjectByType<InvestigationState>();
            var snapshot = state.Capture();
            Assert.That(snapshot.Clues, Does.Contain("cafe_photo"));
            Assert.That(snapshot.Clues, Does.Contain("gramophone"));
            Assert.That(snapshot.DiscoveredMemories, Does.Contain("friendship"));
            Assert.That(snapshot.RecoveredMemories, Does.Contain("music"));
        }
    }
}
#endif

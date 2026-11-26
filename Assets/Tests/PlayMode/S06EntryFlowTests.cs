#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Dialogue;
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
    public sealed class S06EntryFlowTests
    {
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            SceneTravelSession.Reset();
            Time.timeScale = 1f;
            AudioListener.pause = false;
            yield return null;
        }

        [UnityTest]
        public IEnumerator SouthGateStaysClosedAfterFriendshipAndNeverLeavesForTower()
        {
            SceneTravelSession.Reset();
            SceneManager.LoadScene("PlazaTerrainV2Prototype");
            yield return null;
            var gate = GameObject.Find("TowerGate").GetComponent<MemoryGate>();
            var state = Object.FindAnyObjectByType<InvestigationState>();
            state.Restore(new SceneTravelSession.Snapshot(null,
                new[] { "friendship" }, new[] { "friendship" }));
            gate.RefreshPresentation();
            Assert.That(gate.IsOpen, Is.False);
            var blocker = new SerializedObject(gate).FindProperty("blocker").objectReferenceValue as Collider2D;
            Assert.That(blocker, Is.Not.Null);
            Assert.That(blocker.enabled, Is.True);
            Physics2D.SyncTransforms();
            Assert.That(HasSolidAcrossSouthAt(0f), Is.True, "The closed gate must seal the south opening.");
            Assert.That(HasSolidAcrossSouthAt(5f), Is.True, "The rest of the south boundary stays solid.");
            var exit = GameObject.Find("TowerExit").GetComponent<SceneExit>();
            var fader = new SerializedObject(exit).FindProperty("fader").objectReferenceValue as SceneFader;
            var movement = Object.FindAnyObjectByType<PlayerMovement>();
            var body = movement.GetComponent<Rigidbody2D>();
            Object.FindAnyObjectByType<FoundationInputRouter>().enabled = false;
            body.position = new Vector2(0f, -21.5f);
            body.transform.position = body.position;
            Physics2D.SyncTransforms();
            movement.SetMoveInput(Vector2.down);
            for (var i = 0; i < 60; i++) yield return new WaitForFixedUpdate();
            movement.SetMoveInput(Vector2.zero);
            Assert.That(body.position.y, Is.GreaterThan(-22.8f), "The player must not walk through the closed gate.");
            Assert.That(fader.PendingScene, Is.Empty);
            body.position = exit.transform.position;
            body.transform.position = exit.transform.position;
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();
            Assert.That(fader.PendingScene, Is.Empty);
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("PlazaTerrainV2Prototype"));
            Assert.That(gate.CanInteract, Is.True);
            gate.Interact();
            Assert.That(Object.FindAnyObjectByType<DialogueController>().IsOpen, Is.True);
        }

        [UnityTest]
        public IEnumerator MusicFromCafeOpensSouthGateAndCarriesProgressIntoTower()
        {
            SceneTravelSession.Reset();
            SceneManager.LoadScene("Cafeteria");
            yield return null;
            var cafeState = Object.FindAnyObjectByType<InvestigationState>();
            cafeState.Restore(new SceneTravelSession.Snapshot(
                new[] { "cafe_photo", "gramophone" },
                new[] { "friendship", "music" },
                new[] { "friendship", "music" }));
            var cafeExit = GameObject.Find("PlazaReturnDoor").GetComponent<SceneExit>();
            Trigger(cafeExit);
            yield return WaitForScene("PlazaTerrainV2Prototype");
            var plazaPlayer = Object.FindAnyObjectByType<PlayerMovement>().transform.position;
            Assert.That(plazaPlayer.y, Is.EqualTo(20.5f).Within(0.25f));
            var gate = GameObject.Find("TowerGate").GetComponent<MemoryGate>();
            Assert.That(gate.IsOpen, Is.True);
            var blocker = new SerializedObject(gate).FindProperty("blocker").objectReferenceValue as Collider2D;
            Assert.That(blocker.enabled, Is.False);
            Physics2D.SyncTransforms();
            Assert.That(HasSolidAcrossSouthAt(0f), Is.False, "Music must clear the south opening.");
            Assert.That(HasSolidAcrossSouthAt(5f), Is.True, "Opening the gate must not remove the boundary.");
            var towerExit = GameObject.Find("TowerExit").GetComponent<SceneExit>();
            Assert.That(towerExit.Destination, Is.EqualTo("Tower"));
            var fader = new SerializedObject(towerExit).FindProperty("fader").objectReferenceValue as SceneFader;
            var movement = Object.FindAnyObjectByType<PlayerMovement>();
            var body = movement.GetComponent<Rigidbody2D>();
            Object.FindAnyObjectByType<FoundationInputRouter>().enabled = false;
            body.position = new Vector2(0f, -21.5f);
            body.transform.position = body.position;
            Physics2D.SyncTransforms();
            movement.SetMoveInput(Vector2.down);
            for (var i = 0; i < 80 && fader.PendingScene != "Tower"; i++)
                yield return new WaitForFixedUpdate();
            Assert.That(fader.PendingScene, Is.EqualTo("Tower"),
                "Walking through the open south gate must activate the exit trigger.");
            yield return WaitForScene("Tower");
            var towerPlayer = Object.FindAnyObjectByType<PlayerMovement>().transform.position;
            Assert.That(towerPlayer.y, Is.GreaterThan(-9f).And.LessThan(-5f));
            var snapshot = Object.FindAnyObjectByType<InvestigationState>().Capture();
            Assert.That(snapshot.Clues, Does.Contain("cafe_photo"));
            Assert.That(snapshot.RecoveredMemories, Does.Contain("music"));
            yield return new WaitForFixedUpdate();
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Tower"));
        }

        [UnityTest]
        public IEnumerator DirectPlazaStartUsesCentralSpawnWithoutTriggeringAnExit()
        {
            SceneTravelSession.Reset();
            SceneManager.LoadScene("PlazaTerrainV2Prototype");
            yield return null;
            var player = Object.FindAnyObjectByType<PlayerMovement>().transform.position;
            Assert.That(player.x, Is.GreaterThan(-19f).And.LessThan(-3f));
            Assert.That(player.y, Is.GreaterThan(-8f).And.LessThan(7f));
            yield return new WaitForFixedUpdate();
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("PlazaTerrainV2Prototype"));
        }

        private static void Trigger(SceneExit exit)
        {
            var player = Object.FindAnyObjectByType<PlayerMovement>().GetComponent<Collider2D>();
            var fader = new SerializedObject(exit).FindProperty("fader").objectReferenceValue as SceneFader;
            Assert.That(fader, Is.Not.Null);
            exit.SendMessage("OnTriggerEnter2D", player);
            Assert.That(fader.PendingScene, Is.EqualTo(exit.Destination));
        }

        private static bool HasSolidAcrossSouthAt(float x)
        {
            return Physics2D.RaycastAll(new Vector2(x, -22.5f), Vector2.down, 2f)
                .Any(hit => hit.collider != null && !hit.collider.isTrigger);
        }

        private static IEnumerator WaitForScene(string name)
        {
            var started = Time.realtimeSinceStartup;
            while (SceneManager.GetActiveScene().name != name && Time.realtimeSinceStartup - started < 8f)
                yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(name));
        }
    }
}
#endif

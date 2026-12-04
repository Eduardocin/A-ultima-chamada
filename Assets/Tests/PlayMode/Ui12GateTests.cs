#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // UI12-GATE on the real V2: the restored (After) open gate draws its own columns, so the old OpenPosts art hides,
    // but the columns keep their colliders (plaza-gate-after.md: no collider changed).
    public class Ui12GateTests
    {
        [UnityTearDown]
        public IEnumerator Unload()
        {
            SceneTravelSession.Reset();
            Time.timeScale = 1f;
            AudioListener.pause = false;
            var loaded = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt).ToList();
            foreach (var each in loaded)
                if (each.isLoaded) foreach (var root in each.GetRootGameObjects()) root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("Gate test cleanup " + Time.frameCount));
            foreach (var each in loaded)
                if (each.isLoaded) yield return SceneManager.UnloadSceneAsync(each);
        }

        private static MemoryGate Gate(string name) => GameObject.Find(name).GetComponent<MemoryGate>();

        private static MemoryData Memory(MemoryGate gate)
            => (MemoryData)new SerializedObject(gate).FindProperty("memory").objectReferenceValue;

        private static IEnumerator Recover(MemoryData memory)
        {
            var state = Object.FindObjectsByType<InvestigationState>(FindObjectsInactive.Include)
                .Single(s => s.gameObject.scene == SceneManager.GetActiveScene());
            state.DiscoverMemory(memory);
            foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True, memory.Id);
            var interlude = Object.FindObjectsByType<VideoInterlude>(FindObjectsInactive.Include)
                .Single(i => i.gameObject.scene == SceneManager.GetActiveScene());
            if (interlude.IsPlaying) interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            yield return null;
        }

        private static void AssertSolidHiddenColumns(MemoryGate gate)
        {
            Assert.That(gate.IsOpen, Is.True, gate.name);
            var posts = gate.transform.Find("OpenPosts");
            var columns = posts.GetComponentsInChildren<BoxCollider2D>(true);
            Assert.That(columns.Length, Is.EqualTo(2), gate.name);
            foreach (var column in columns)
            {
                Assert.That(column.enabled && column.gameObject.activeInHierarchy && !column.isTrigger, Is.True,
                    gate.name + "/" + column.name + " must still block.");
                Assert.That(Physics2D.OverlapPointAll(column.bounds.center).Contains(column), Is.True, column.name);
            }
            Assert.That(posts.GetComponentsInChildren<SpriteRenderer>(true).Any(r => r.enabled), Is.False,
                gate.name + ": the After sprite already draws the columns.");
            Assert.That(gate.GetComponent<SpriteRenderer>().enabled, Is.True, gate.name + " shows the open After sprite.");
        }

        [UnityTest]
        public IEnumerator RestoredOpenGatesKeepSolidColumns()
        {
            SceneTravelSession.Reset();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/PlazaTerrainV2Prototype.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var north = Gate("ClosedGate");
            var south = Gate("TowerGate");
            Assert.That(south.IsOpen, Is.False);
            Assert.That(new SerializedObject(south).FindProperty("blocker").objectReferenceValue as Collider2D,
                Has.Property("enabled").EqualTo(true), "A closed gate still blocks in the middle.");

            yield return Recover(Memory(north));
            Physics2D.SyncTransforms();
            AssertSolidHiddenColumns(north);
            Assert.That(south.IsOpen, Is.False, "The lower gate waits for Música.");

            yield return Recover(Memory(south));
            Physics2D.SyncTransforms();
            AssertSolidHiddenColumns(north);
            AssertSolidHiddenColumns(south);
        }
    }
}
#endif

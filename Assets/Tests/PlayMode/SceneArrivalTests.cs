#if UNITY_EDITOR
using NUnit.Framework;
using UltimaChamada.Interaction;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class SceneArrivalTests
    {
        private GameObject root;
        private GameObject player;

        [SetUp]
        public void SetUp()
        {
            SceneTravelSession.Reset();
            root = new GameObject("Arrival");
            player = new GameObject("Player");
            player.AddComponent<Rigidbody2D>();
        }

        [TearDown]
        public void TearDown()
        {
            SceneTravelSession.Reset();
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(player);
        }

        [Test]
        public void TravelUsesMatchingMarkerAndConsumesPendingArrival()
        {
            var point = new GameObject("Point").transform;
            point.SetParent(root.transform);
            point.position = new Vector3(5f, 7f, 0f);
            var arrival = root.AddComponent<SceneArrival>();
            var data = new SerializedObject(arrival);
            data.FindProperty("player").objectReferenceValue = player.GetComponent<Rigidbody2D>();
            var markers = data.FindProperty("markers");
            markers.arraySize = 1;
            markers.GetArrayElementAtIndex(0).FindPropertyRelative("id").stringValue = "from_plaza";
            markers.GetArrayElementAtIndex(0).FindPropertyRelative("point").objectReferenceValue = point;
            data.ApplyModifiedPropertiesWithoutUndo();
            SceneTravelSession.Prepare(SceneManager.GetActiveScene().name, "from_plaza",
                new SceneTravelSession.Snapshot(null, null, null));
            arrival.SendMessage("Awake");
            Assert.That(player.transform.position.x, Is.EqualTo(5f).Within(0.01f));
            Assert.That(player.transform.position.y, Is.EqualTo(7f).Within(0.01f));
            Assert.That(SceneTravelSession.TryGet(SceneManager.GetActiveScene().name, out _, out _), Is.False);
        }

        [Test]
        public void DirectSceneOpenKeepsDefaultPosition()
        {
            player.transform.position = new Vector3(2f, 3f, 0f);
            root.AddComponent<SceneArrival>();
            Assert.That(player.transform.position.x, Is.EqualTo(2f).Within(0.01f));
            Assert.That(player.transform.position.y, Is.EqualTo(3f).Within(0.01f));
        }
    }
}
#endif

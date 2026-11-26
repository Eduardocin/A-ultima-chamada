#if UNITY_EDITOR
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UltimaChamada.Tests
{
    public sealed class S06EntrySceneAuthoringTests
    {
        private static Scene scene;

        [TearDown]
        public void CloseScene()
        {
            if (scene.IsValid() && scene.isLoaded) EditorSceneManager.ClosePreviewScene(scene);
        }

        [Test]
        public void PlazaHasIndependentMusicGateAndTowerExit()
        {
            Open("Assets/Scenes/PlazaTerrainV2Prototype.unity");
            var gate = Find("TowerGate").GetComponent<MemoryGate>();
            var exitObject = Find("TowerExit");
            var exit = exitObject.GetComponent<SceneExit>();
            Assert.That(gate, Is.Not.Null);
            Assert.That(exit, Is.Not.Null);
            Assert.That(PrefabUtility.GetCorrespondingObjectFromSource(exitObject),
                Is.EqualTo(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Interactables/Door.prefab")));

            var gateData = new SerializedObject(gate);
            var music = AssetDatabase.LoadAssetAtPath<MemoryData>(
                "Assets/ScriptableObjects/Investigation/Cafeteria/Memory_music.asset");
            Assert.That(gateData.FindProperty("memory").objectReferenceValue, Is.SameAs(music));
            Assert.That(gateData.FindProperty("state").objectReferenceValue,
                Is.SameAs(FindComponent<InvestigationState>()));
            Assert.That(gateData.FindProperty("blocker").objectReferenceValue, Is.Not.Null);
            var dialogue = gateData.FindProperty("lockedDialogue").objectReferenceValue as DialogueData;
            Assert.That(dialogue, Is.Not.Null);
            Assert.That(dialogue.IsValid, Is.True);
            Assert.That(gateData.FindProperty("spriteRenderer").objectReferenceValue, Is.Not.Null);
            Assert.That(gateData.FindProperty("closedSprite").objectReferenceValue, Is.Not.Null);
            Assert.That(gateData.FindProperty("openSprite").objectReferenceValue != null
                || gateData.FindProperty("openVisuals").objectReferenceValue != null, Is.True);

            var exitData = new SerializedObject(exit);
            Assert.That(exitData.FindProperty("targetScene").stringValue, Is.EqualTo("Tower"));
            Assert.That(exitData.FindProperty("arrivalId").stringValue, Is.EqualTo("from_plaza"));
            Assert.That(exitData.FindProperty("gate").objectReferenceValue, Is.SameAs(gate));
            Assert.That(exitData.FindProperty("state").objectReferenceValue,
                Is.SameAs(FindComponent<InvestigationState>()));
            Assert.That(exitData.FindProperty("fader").objectReferenceValue, Is.Not.Null);
            Assert.That(exitObject.transform.position.y, Is.LessThan(gate.transform.position.y));

            var cafeExit = Find("GateExit").GetComponent<SceneExit>();
            Assert.That(new SerializedObject(cafeExit).FindProperty("targetScene").stringValue,
                Is.EqualTo("Cafeteria"));
            Assert.That(Find("ClosedGate").GetComponent<MemoryGate>(), Is.Not.SameAs(gate));
            AssertNoMissingScripts();
        }

        [Test]
        public void PlazaDefaultSpawnIsBetweenCaioAndFountainWhileCafeArrivalStaysNorth()
        {
            Open("Assets/Scenes/PlazaTerrainV2Prototype.unity");
            var player = FindComponent<PlayerMovement>().transform.position;
            var caio = Find("Caio").transform.position;
            var fountain = Find("CentralFountain").transform.position;
            Assert.That(player.x, Is.GreaterThan(caio.x + 2f).And.LessThan(fountain.x - 2f));
            Assert.That(player.y, Is.GreaterThan(fountain.y).And.LessThan(caio.y + 2f));
            Assert.That(player.y, Is.GreaterThan(-8f));
            var arrival = FindComponent<SceneArrival>();
            var markers = new SerializedObject(arrival).FindProperty("markers");
            Assert.That(markers.arraySize, Is.GreaterThan(0));
            var cafe = Enumerable.Range(0, markers.arraySize)
                .Select(i => markers.GetArrayElementAtIndex(i))
                .Single(m => m.FindPropertyRelative("id").stringValue == "from_cafe");
            var point = cafe.FindPropertyRelative("point").objectReferenceValue as Transform;
            Assert.That(point, Is.Not.Null);
            Assert.That(point.position.y, Is.EqualTo(20.5f).Within(0.25f));
        }

        [Test]
        public void TowerHasSafeArrivalMarkerFromPlaza()
        {
            Open("Assets/Scenes/Tower.unity");
            var arrival = FindComponent<SceneArrival>();
            Assert.That(arrival, Is.Not.Null);
            var data = new SerializedObject(arrival);
            Assert.That(data.FindProperty("player").objectReferenceValue,
                Is.SameAs(FindComponent<PlayerMovement>().GetComponent<Rigidbody2D>()));
            var markers = data.FindProperty("markers");
            var marker = Enumerable.Range(0, markers.arraySize)
                .Select(i => markers.GetArrayElementAtIndex(i))
                .Single(m => m.FindPropertyRelative("id").stringValue == "from_plaza");
            var point = marker.FindPropertyRelative("point").objectReferenceValue as Transform;
            Assert.That(point, Is.Not.Null);
            Assert.That(point.position.y, Is.GreaterThan(-9f).And.LessThan(-5f));
            AssertNoMissingScripts();
        }

        private static void Open(string path) => scene = EditorSceneManager.OpenPreviewScene(path);

        private static GameObject Find(string name)
        {
            var result = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .FirstOrDefault(item => item.name == name);
            Assert.That(result, Is.Not.Null, name);
            return result.gameObject;
        }

        private static T FindComponent<T>() where T : Component
        {
            var result = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<T>(true)).FirstOrDefault();
            Assert.That(result, Is.Not.Null, typeof(T).Name);
            return result;
        }

        private static void AssertNoMissingScripts()
        {
            foreach (var root in scene.GetRootGameObjects())
                foreach (var item in root.GetComponentsInChildren<Transform>(true))
                    Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject),
                        Is.Zero, item.name);
        }
    }
}
#endif

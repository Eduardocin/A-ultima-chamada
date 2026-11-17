#if UNITY_EDITOR
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class S4FeSceneAuthoringTests
    {
        private const string Assets = "Assets/ScriptableObjects/Investigation/Cafeteria/";

        [Test]
        public void DoorPrefabAndDialoguesExist()
        {
            var door = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Interactables/Door.prefab");
            Assert.That(door, Is.Not.Null);
            Assert.That(door.GetComponent<SceneExit>(), Is.Not.Null);
            Assert.That(door.GetComponent<BoxCollider2D>().isTrigger, Is.True);
            Assert.That(AssetDatabase.LoadAssetAtPath<DialogueData>(Assets + "AntiqueGlobeExamine.asset").IsValid, Is.True);
            Assert.That(AssetDatabase.LoadAssetAtPath<DialogueData>(Assets + "StorageChestExamine.asset").IsValid, Is.True);
            Assert.That(AssetDatabase.LoadAssetAtPath<DialogueData>(Assets + "GramophoneAfterPhoto.asset").IsValid, Is.True);
        }

        [TestCase("Assets/Scenes/Cafeteria.unity", "PlazaReturnDoor", "PlazaTerrainV2Prototype")]
        [TestCase("Assets/Scenes/PlazaTerrainV2Prototype.unity", "GateExit", "Cafeteria")]
        public void BothScenesUseDoorPrefabAndHaveArrival(string scenePath, string exitName, string destination)
        {
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var exit = GameObject.Find(exitName);
            Assert.That(exit, Is.Not.Null);
            Assert.That(PrefabUtility.GetCorrespondingObjectFromSource(exit), Is.Not.Null);
            Assert.That(exit.GetComponent<SceneExit>(), Is.Not.Null);
            Assert.That(new SerializedObject(exit.GetComponent<SceneExit>()).FindProperty("targetScene").stringValue,
                Is.EqualTo(destination));
            Assert.That(new SerializedObject(exit.GetComponent<SceneExit>()).FindProperty("state").objectReferenceValue,
                Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<SceneArrival>(), Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<InvestigationState>(), Is.Not.Null);
            foreach (var gameObject in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include))
                Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(gameObject), Is.Zero,
                    gameObject.name);
        }

        [Test]
        public void CafeObjectsHaveDialogueAndReturnUsesVisibleEntrance()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Cafeteria.unity", OpenSceneMode.Single);
            foreach (var name in new[] { "AntiqueGlobe", "StorageChest" })
            {
                var examine = GameObject.Find(name).GetComponent<InspectableObject>();
                Assert.That(examine, Is.Not.Null, name);
                Assert.That(new SerializedObject(examine).FindProperty("examineDialogue").objectReferenceValue,
                    Is.Not.Null, name);
            }
            var gramophone = GameObject.Find("ClueGramophone").GetComponent<ClueInteractable>();
            Assert.That(new SerializedObject(gramophone).FindProperty("conditionClue").objectReferenceValue, Is.Not.Null);
            Assert.That(new SerializedObject(gramophone).FindProperty("dialogueAfterCondition").objectReferenceValue, Is.Not.Null);
            var entrance = GameObject.Find("EntranceDoor");
            var exit = GameObject.Find("PlazaReturnDoor");
            Assert.That(entrance.GetComponent<SpriteRenderer>(), Is.Not.Null);
            Assert.That(entrance.GetComponent<MemoryGate>(), Is.Null);
            Assert.That(entrance.GetComponent<BoxCollider2D>(), Is.Null,
                "A porta visível não deve bloquear o acesso ao gatilho de retorno.");
            Assert.That(exit.transform.position.x, Is.EqualTo(entrance.transform.position.x).Within(0.1f));
            Assert.That(entrance.transform.position.y - exit.transform.position.y,
                Is.InRange(0.3f, 0.9f), "O gatilho deve ficar na base da porta visível.");
            Assert.That(exit.GetComponent<BoxCollider2D>().size.x, Is.LessThanOrEqualTo(1.6f));
        }
    }
}
#endif

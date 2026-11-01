using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.NPC;
using UltimaChamada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Linq;

namespace UltimaChamada.Tests
{
    public class FoundationPrefabTests
    {
        private static GameObject Prefab(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.That(prefab, Is.Not.Null, "Missing reusable prefab: " + path);
            foreach (var transform in prefab.GetComponentsInChildren<Transform>(true))
                Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(transform.gameObject), Is.Zero);
            return prefab;
        }

        private static Object Reference(Object owner, string field)
            => new SerializedObject(owner).FindProperty(field).objectReferenceValue;

        [Test]
        public void FoundationSceneRetainsPrefabSources()
        {
            const string path = "Assets/Scenes/Foundation.unity";
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(path), Is.Not.Null);
            var scene = SceneManager.GetSceneByPath(path);
            var wasLoaded = scene.IsValid() && scene.isLoaded;
            if (!wasLoaded) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                foreach (var pair in new[] { ("Player", "Player/Player"), ("Caio", "NPC/Caio"), ("InspectableObject", "Interactables/InspectableObject") })
                {
                    var actor = scene.GetRootGameObjects().Single(r => r.name == pair.Item1);
                    Assert.That(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(actor), Is.EqualTo("Assets/Prefabs/" + pair.Item2 + ".prefab"));
                }
            }
            finally { if (!wasLoaded) EditorSceneManager.CloseScene(scene, true); }
        }

        [Test]
        public void PlayerPrefabHasPersistentInputAndInternalReferences()
        {
            var prefab = Prefab("Assets/Prefabs/Player/Player.prefab");
            var reader = prefab.GetComponent<PlayerInputReader>();
            var router = prefab.GetComponent<FoundationInputRouter>();
            var movement = prefab.GetComponent<PlayerMovement>();
            var interaction = prefab.GetComponent<PlayerInteraction>();
            Assert.That(reader, Is.Not.Null);
            Assert.That(router, Is.Not.Null);
            Assert.That(movement, Is.Not.Null);
            Assert.That(interaction, Is.Not.Null);
            Assert.That(Reference(router, "inputReader"), Is.EqualTo(reader));
            Assert.That(Reference(router, "movement"), Is.EqualTo(movement));
            Assert.That(Reference(router, "interaction"), Is.EqualTo(interaction));
            var point = Reference(interaction, "interactionPoint") as Transform;
            Assert.That(point, Is.Not.Null);
            Assert.That(point.IsChildOf(prefab.transform), Is.True);
            Assert.That(Reference(router, "dialogueController"), Is.Null);
            Assert.That(Reference(interaction, "promptView"), Is.Null);
            Assert.That(prefab.GetComponent<BoxCollider2D>().isTrigger, Is.False);
            var controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Settings/FoundationControls.inputactions");
            foreach (var pair in new[] { ("moveAction", "Move"), ("interactAction", "Interact"), ("cancelAction", "Cancel") })
            {
                var action = Reference(reader, pair.Item1) as InputActionReference;
                Assert.That(action, Is.Not.Null);
                Assert.That(EditorUtility.IsPersistent(action), Is.True);
                Assert.That(AssetDatabase.GetAssetPath(action), Is.EqualTo("Assets/Settings/FoundationControls.inputactions"));
                Assert.That(action.action, Is.SameAs(controls.FindAction("Foundation/" + pair.Item2, true)));
            }
        }

        [Test]
        public void NpcAndObjectPrefabsKeepReusableContent()
        {
            var npc = Prefab("Assets/Prefabs/NPC/Caio.prefab");
            var target = Prefab("Assets/Prefabs/Interactables/InspectableObject.prefab");
            var interactable = npc.GetComponent<NpcInteractable>();
            Assert.That(interactable, Is.Not.Null);
            var data = Reference(interactable, "dialogueData") as DialogueData;
            Assert.That(data, Is.Not.Null);
            Assert.That(data.IsValid, Is.True);
            Assert.That(EditorUtility.IsPersistent(data), Is.True);
            Assert.That(Reference(interactable, "dialogueController"), Is.Null);
            Assert.That(npc.GetComponent<BoxCollider2D>().isTrigger, Is.False);
            var inspected = target.GetComponent<InspectableObject>();
            Assert.That(inspected, Is.Not.Null);
            var renderer = Reference(inspected, "spriteRenderer") as SpriteRenderer;
            Assert.That(renderer, Is.Not.Null);
            Assert.That(renderer.transform.IsChildOf(target.transform), Is.True);
            Assert.That(renderer.sprite, Is.Not.Null);
            Assert.That(renderer.sharedMaterial, Is.Not.Null);
            Assert.That(renderer.color, Is.Not.EqualTo(Color.yellow));
            Assert.That(target.GetComponent<BoxCollider2D>().isTrigger, Is.False);
        }

        [Test]
        public void CaioContentPlaysWithoutMutatingAsset()
        {
            var data = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/ScriptableObjects/Dialogue/CaioFoundation.asset");
            Assert.That(data, Is.Not.Null, "Missing persistent Caio content.");
            var original = new List<string>(data.Lines);
            var owner = new GameObject("Persistent dialogue test");
            try
            {
                var controller = owner.AddComponent<DialogueController>();
                var lines = new List<string>();
                controller.LineChanged += (speaker, text) => { Assert.That(speaker, Is.EqualTo("Caio")); lines.Add(text); };
                Assert.That(controller.TryOpen(data), Is.True);
                controller.Advance(); controller.Advance(); controller.Advance();
                Assert.That(controller.IsOpen, Is.False);
                Assert.That(lines, Is.EqualTo(new[] {
                    "Tenho a sensação de que deveria estar esperando alguém.",
                    "Esta praça parece guardar uma lembrança.",
                    "Talvez eu consiga entender isso depois."
                }));
                Assert.That(controller.TryOpen(data), Is.True);
                Assert.That(controller.CurrentLine, Is.EqualTo("Tenho a sensação de que deveria estar esperando alguém."));
                Assert.That(data.Lines, Is.EqualTo(original));
            }
            finally { Object.DestroyImmediate(owner); }
        }
    }
}

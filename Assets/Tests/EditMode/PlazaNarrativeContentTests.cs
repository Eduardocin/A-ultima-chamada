#if UNITY_EDITOR
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class PlazaNarrativeContentTests
    {
        [Test]
        public void SavedV2ContainsMemoryFragmentTwoCluesAndCaioBoundToFriendship()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/PlazaTerrainV2Prototype.unity");
            try
            {
                var components = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MonoBehaviour>(true)).Where(c => c).ToArray();
                var states = components.Where(c => c.GetType().FullName == "UltimaChamada.Investigation.InvestigationState").ToArray();
                Assert.That(states.Length, Is.EqualTo(1), "NAR-04: the V2 needs its own investigation state");
                var clues = components.Where(c => c.GetType().FullName == "UltimaChamada.Investigation.ClueObject").ToArray();
                Assert.That(clues.Length, Is.EqualTo(2));
                var ids = clues.Select(c =>
                {
                    var serialized = new SerializedObject(c);
                    Assert.That(new SerializedObject(serialized.FindProperty("clueManager").objectReferenceValue).FindProperty("state").objectReferenceValue, Is.SameAs(states[0]));
                    var clue = serialized.FindProperty("clue").objectReferenceValue;
                    Assert.That(clue, Is.Not.Null);
                    return new SerializedObject(clue).FindProperty("id").stringValue;
                }).OrderBy(id => id).ToArray();
                Assert.That(ids, Is.EqualTo(new[] { "note", "photo" }));
                var pickup = components.Single(c => c.GetType().FullName == "UltimaChamada.Interaction.MemoryPickup");
                Assert.That(new SerializedObject(pickup).FindProperty("state").objectReferenceValue, Is.SameAs(states[0]));
                var caio = components.Single(c => c.GetType().FullName == "UltimaChamada.Investigation.InvestigationNpc");
                var npc = new SerializedObject(caio);
                Assert.That(npc.FindProperty("npcId").stringValue, Is.EqualTo("caio"));
                var memory = npc.FindProperty("memory").objectReferenceValue;
                Assert.That(memory, Is.Not.Null);
                var content = new SerializedObject(memory);
                Assert.That(content.FindProperty("id").stringValue, Is.EqualTo("friendship"));
                Assert.That(content.FindProperty("requiredClues").arraySize, Is.EqualTo(2));
                Assert.That(caio.GetComponent("SpriteWalkAnimator"), Is.Null, "NAR-02: old NPC walk cycle must not be imported");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
#endif

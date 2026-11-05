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
        public void SavedV2CountsLetterNoteAndPhotoAsThreeFriendshipClues()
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
                var letter = new SerializedObject(pickup);
                Assert.That(letter.FindProperty("state").objectReferenceValue, Is.SameAs(states[0]));
                var letterClue = letter.FindProperty("clue").objectReferenceValue;
                Assert.That(letterClue, Is.Not.Null, "The letter also registers the fragment clue.");
                Assert.That(new SerializedObject(letterClue).FindProperty("id").stringValue, Is.EqualTo("fragment"));
                Assert.That(new SerializedObject(letter.FindProperty("clueManager").objectReferenceValue).FindProperty("state").objectReferenceValue, Is.SameAs(states[0]));
                var caio = components.Single(c => c.GetType().FullName == "UltimaChamada.Investigation.InvestigationNpc");
                var npc = new SerializedObject(caio);
                Assert.That(npc.FindProperty("npcId").stringValue, Is.EqualTo("caio"));
                var memory = npc.FindProperty("memory").objectReferenceValue;
                Assert.That(memory, Is.Not.Null);
                var content = new SerializedObject(memory);
                Assert.That(content.FindProperty("id").stringValue, Is.EqualTo("friendship"));
                var required = content.FindProperty("requiredClues");
                Assert.That(required.arraySize, Is.EqualTo(3));
                var requiredIds = Enumerable.Range(0, required.arraySize).Select(i =>
                    new SerializedObject(required.GetArrayElementAtIndex(i).objectReferenceValue).FindProperty("id").stringValue).OrderBy(id => id).ToArray();
                Assert.That(requiredIds, Is.EqualTo(new[] { "fragment", "note", "photo" }));
                Assert.That(caio.GetComponent("SpriteWalkAnimator"), Is.Null, "NAR-02: old NPC walk cycle must not be imported");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
#endif

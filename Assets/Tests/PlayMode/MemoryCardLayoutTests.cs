#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // UI01-DATA limit vs UI01-EXPAND layout: the longest allowed text (100 chars) fits the expanded card in 3 lines.
    [Explicit("UI01 opt-in visual/layout validation; builds an isolated card fixture because ADR-011 keeps the card out of approved scenes.")]
    public class MemoryCardLayoutTests
    {
        private const string ScenePath = "Assets/Scenes/PracaTeste.unity";
        private const string LongestText = "Uma praça ao entardecer. Duas pessoas dividindo um banco. Alguém que sempre esperava pelo outro ali.";
        private GameObject fixture;
        private MemoryData memory;

        [TearDown]
        public void TearDown()
        {
            if (fixture) Object.DestroyImmediate(fixture);
            if (memory) Object.DestroyImmediate(memory);
        }

        [UnityTest]
        public IEnumerator LongestAllowedReconstructedTextFitsExpandedCard()
        {
            Assert.That(LongestText.Length, Is.EqualTo(100));
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            var scene = SceneManager.GetSceneByPath(ScenePath);
            var state = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<InvestigationState>(true)).Single();
            var real = Resources.FindObjectsOfTypeAll<MemoryData>().Single(m => m.Id == "friendship");
            fixture = new GameObject("MemoryCard Layout Fixture", typeof(RectTransform), typeof(Canvas));
            fixture.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            memory = ScriptableObject.CreateInstance<MemoryData>();
            memory.Initialize("friendship-long", "Amizade", "caio", real.RequiredClues.ToArray(), LongestText);
            var card = MemoryCardTestFixture.Build(fixture.transform, state, memory, null, out var phrase);
            state.DiscoverMemory(memory);
            foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
            Assert.That(card.CurrentMode, Is.EqualTo(MemoryCardView.Mode.Expanded));

            yield return null;
            Canvas.ForceUpdateCanvases();
            phrase.ForceMeshUpdate();
            Assert.That(phrase.text, Is.EqualTo(LongestText));
            Assert.That(phrase.isTextTruncated, Is.False, "The longest allowed text must not be cut.");
            Assert.That(phrase.textInfo.lineCount, Is.LessThanOrEqualTo(3));
            Assert.That(phrase.fontSize * 720f / 1080f, Is.GreaterThanOrEqualTo(16f), "Line height stays legible at 720p.");
        }
    }
}
#endif

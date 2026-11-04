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
using UnityEngine.UI;

namespace UltimaChamada.Tests
{
    // UI01-DATA limit vs UI01-EXPAND layout: the longest allowed text (100 chars) fits the expanded card in 3 lines.
    [Explicit("UI01 opt-in: author the memory-card fixture with MemoryCardSetup.BuildScene first; the approved PR 8 scenes use InvestigationHudView.")]
    public class MemoryCardLayoutTests
    {
        private const string ScenePath = "Assets/Scenes/PracaTeste.unity";
        private const string LongestText = "Uma praça ao entardecer. Duas pessoas dividindo um banco. Alguém que sempre esperava pelo outro ali.";

        [UnityTest]
        public IEnumerator LongestAllowedReconstructedTextFitsExpandedCard()
        {
            Assert.That(LongestText.Length, Is.EqualTo(100));
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            var scene = SceneManager.GetSceneByPath(ScenePath);
            var state = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<InvestigationState>(true)).Single();
            var card = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<MemoryCardView>(true)).Single();
            var content = card.transform.Find("Content");
            var phrase = content.Find("Phrase").GetComponent<TMPro.TMP_Text>();
            var pieces = content.GetComponentsInChildren<Image>(true).Where(i => i.name.StartsWith("Piece")).ToArray();
            var real = Resources.FindObjectsOfTypeAll<MemoryData>().Single(m => m.Id == "friendship");

            var memory = ScriptableObject.CreateInstance<MemoryData>();
            memory.Initialize("friendship-long", "Amizade", "caio", real.RequiredClues.ToArray(), LongestText);
            card.gameObject.SetActive(false);
            card.Configure(state, memory, null, content.gameObject, card.GetComponent<Image>(),
                content.Find("Kicker").GetComponent<TMPro.TMP_Text>(), phrase, pieces);
            card.gameObject.SetActive(true);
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
            Object.Destroy(memory);
        }
    }
}
#endif

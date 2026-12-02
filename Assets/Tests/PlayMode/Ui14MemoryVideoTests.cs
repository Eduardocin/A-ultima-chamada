#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Audio;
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
    // UI14-WIRE: recovering Música in the Cafeteria and the final memory in the Tower plays Theo's video, and the
    // area's music only comes after it (the reward listens to MemoryPresentation.Presented).
    public class Ui14MemoryVideoTests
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("UI14 test cleanup " + Time.frameCount));
            foreach (var each in loaded)
                if (each.isLoaded) yield return SceneManager.UnloadSceneAsync(each);
        }

        private static T One<T>() where T : Object
        {
            var found = Object.FindObjectsByType<T>(FindObjectsInactive.Include)
                .Where(o => o is Component c && c.gameObject.scene == SceneManager.GetActiveScene()).ToArray();
            Assert.That(found.Length, Is.EqualTo(1), typeof(T).Name);
            return found[0];
        }

        private static void Recover(InvestigationState state, MemoryData memory)
        {
            state.DiscoverMemory(memory);
            foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True, memory.Id);
        }

        private static MemoryData Load(string path) => AssetDatabase.LoadAssetAtPath<MemoryData>(path);

        [UnityTest]
        public IEnumerator TheCafeteriaPlaysTheMusicVideoBeforeTheGramophone()
        {
            SceneTravelSession.Reset();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Cafeteria.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            yield return TheVideoComesBeforeTheMusic("Assets/ScriptableObjects/Investigation/Cafeteria/Memory_music.asset",
                "VID_memory_music", "MUS_cafe_gramophone");
        }

        [UnityTest]
        public IEnumerator TheTowerPlaysTheFinalVideoBeforeTheTheme()
        {
            SceneTravelSession.Reset();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Tower.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var state = One<InvestigationState>();
            Recover(state, Load("Assets/ScriptableObjects/Investigation/Memory_friendship.asset"));
            Recover(state, Load("Assets/ScriptableObjects/Investigation/Cafeteria/Memory_music.asset"));
            var final = (MemoryData)new SerializedObject(One<MemoryPresentation>()).FindProperty("memory").objectReferenceValue;
            yield return TheVideoComesBeforeTheMusic(AssetDatabase.GetAssetPath(final), "VID_memory_final", "MUS_final");
            Assert.That(One<AudioManager>().AmbienceSource.clip.name, Is.EqualTo("AMB_tower_recovered"));
        }

        private static IEnumerator TheVideoComesBeforeTheMusic(string memoryPath, string video, string music)
        {
            var audio = One<AudioManager>();
            var interlude = One<VideoInterlude>();
            Recover(One<InvestigationState>(), Load(memoryPath));
            yield return null;
            Assert.That(interlude.IsPlaying, Is.True, "The memory video plays on recovery.");
            Assert.That(interlude.CurrentClip.name, Is.EqualTo(video));
            Assert.That(audio.CurrentMusic == null || audio.CurrentMusic.name != music, Is.True, "The music waits for the video.");
            interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            yield return null;
            Assert.That(audio.CurrentMusic.name, Is.EqualTo(music));
        }
    }
}
#endif

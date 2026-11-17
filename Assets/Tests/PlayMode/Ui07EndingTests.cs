#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // UI07 on the real Ending scene, as authored by Ui04Setup.CreateEnding (in the build via Ui02Setup).
    public class Ui07EndingTests
    {
        private const string Ending = "Assets/Scenes/Ending.unity";
        private Keyboard keyboard;

        [UnityTearDown]
        public IEnumerator Unload()
        {
            if (keyboard != null) InputSystem.RemoveDevice(keyboard);
            keyboard = null;
            Time.timeScale = 1f;
            var loaded = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt).ToList();
            foreach (var each in loaded)
                if (each.isLoaded) foreach (var root in each.GetRootGameObjects()) root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("UI07 test cleanup " + Time.frameCount));
            foreach (var each in loaded)
                if (each.isLoaded) yield return SceneManager.UnloadSceneAsync(each);
        }

        private static IEnumerator Load()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Ending, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null; // Start
        }

        private static T One<T>() where T : Object
        {
            var found = Object.FindObjectsByType<T>(FindObjectsInactive.Include);
            Assert.That(found.Length, Is.EqualTo(1), typeof(T).Name);
            return found[0];
        }

        [UnityTest]
        public IEnumerator TheEndingPlaysTheThemeAndRunsToTheBackButton()
        {
            yield return Load();
            var screen = One<EndingScreen>();
            Assert.That(One<AudioManager>().CurrentMusic.name, Is.EqualTo("MUS_final"));
            Assert.That(One<SceneFader>(), Is.Not.Null);
            Assert.That(One<EventSystem>(), Is.Not.Null);
            Assert.That(screen.Stage, Is.EqualTo(EndingStage.Closing), "No ending video yet, so the text starts at once.");
            Assert.That(screen.BackButton.gameObject.activeInHierarchy, Is.False);
            screen.Tick(100f);
            Assert.That(screen.IsDone, Is.True);
            yield return null;
            yield return null;
            Assert.That(screen.BackButton.gameObject.activeInHierarchy, Is.True);
            Assert.That(EventSystem.current.currentSelectedGameObject, Is.SameAs(screen.BackButton.gameObject));
        }

        [UnityTest]
        public IEnumerator EJumpsToTheEnd()
        {
            yield return Load();
            var screen = One<EndingScreen>();
            Assert.That(screen.IsDone, Is.False);
            // A temporary keyboard on the real input system: the scene's own actions read it, as in play. In the
            // Editor, Play Mode input needs the Game View in focus unless the settings say otherwise.
            var settings = InputSystem.settings;
            var editorBehavior = settings.editorInputBehaviorInPlayMode;
            var background = settings.backgroundBehavior;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
            InputSystem.Update();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            InputSystem.Update();
            settings.editorInputBehaviorInPlayMode = editorBehavior;
            settings.backgroundBehavior = background;
            Assert.That(screen.IsDone, Is.True, "E skips to the credits and the button.");
        }

        [UnityTest]
        public IEnumerator TheBackButtonReturnsToTheTitle()
        {
            yield return Load();
            var screen = One<EndingScreen>();
            screen.Skip();
            yield return null;
            yield return null;
            screen.BackButton.GetComponent<SceneButton>().Go();
            for (var t = 0f; t < 5f && SceneManager.GetActiveScene().name != "Title"; t += Time.unscaledDeltaTime)
                yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Title"));
        }
    }
}
#endif

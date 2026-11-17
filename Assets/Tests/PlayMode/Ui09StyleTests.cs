#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace UltimaChamada.Tests
{
    // UI09-APPLY: in every scene with interface, panels, buttons and sliders use the pixel-art frames.
    public class Ui09StyleTests
    {
        private static readonly string[] Scenes =
        {
            "Assets/Scenes/Title.unity", "Assets/Scenes/PlazaTerrainV2Prototype.unity", "Assets/Scenes/Cafeteria.unity",
            "Assets/Scenes/Ending.unity", "Assets/Scenes/CafeteriaEmBreve.unity", "Assets/Scenes/PracaTeste.unity"
        };

        [UnityTearDown]
        public IEnumerator Unload()
        {
            Time.timeScale = 1f;
            var loaded = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt).ToList();
            foreach (var each in loaded)
                if (each.isLoaded) foreach (var root in each.GetRootGameObjects()) root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("UI09 test cleanup " + Time.frameCount));
            foreach (var each in loaded)
                if (each.isLoaded) yield return SceneManager.UnloadSceneAsync(each);
        }

        // Same rule as Ui09Setup.IsPanel: a dark, opaque, non-stretched Image that is not part of a control.
        private static bool LooksLikeAnUnstyledPanel(Image image)
        {
            if (image.sprite != null || image.GetComponent<Selectable>() != null || image.GetComponentInParent<Slider>(true) != null) return false;
            var rect = (RectTransform)image.transform;
            if (rect.anchorMin == Vector2.zero && rect.anchorMax == Vector2.one) return false;
            var c = image.color;
            return c.a >= 0.75f && Mathf.Max(c.r, Mathf.Max(c.g, c.b)) <= 0.2f;
        }

        [UnityTest]
        public IEnumerator EveryInterfaceUsesThePixelFrames([ValueSource(nameof(Scenes))] string path)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include);
            Assert.That(buttons, Is.Not.Empty);
            foreach (var button in buttons)
                Assert.That(((Image)button.targetGraphic).sprite.name, Is.EqualTo("UI_Button"), button.name);
            foreach (var slider in Object.FindObjectsByType<Slider>(FindObjectsInactive.Include))
            {
                Assert.That(slider.transform.Find("Background").GetComponent<Image>().sprite.name, Is.EqualTo("UI_SliderTrack"));
                Assert.That(slider.handleRect.GetComponent<Image>().sprite.name, Is.EqualTo("UI_SliderHandle"));
            }
            var unstyled = Object.FindObjectsByType<Image>(FindObjectsInactive.Include).Where(LooksLikeAnUnstyledPanel).Select(i => i.name).ToArray();
            Assert.That(unstyled, Is.Empty, "Flat panels left: " + string.Join(", ", unstyled));
            var panels = Object.FindObjectsByType<Image>(FindObjectsInactive.Include).Where(i => i.sprite != null && i.sprite.name == "UI_Panel").ToArray();
            foreach (var panel in panels) Assert.That(panel.type, Is.EqualTo(Image.Type.Sliced), panel.name);
        }
    }
}
#endif

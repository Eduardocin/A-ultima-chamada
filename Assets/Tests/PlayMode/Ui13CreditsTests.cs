#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Interaction;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace UltimaChamada.Tests
{
    // UI13 on the real Ending: style B, the lit city behind credits that list each person under their axis.
    public class Ui13CreditsTests
    {
        private static readonly (string role, string name)[] People =
        {
            ("GAMEPLAY", "Fernanda"), ("NARRATIVA", "Theo"), ("MUNDO", "Eduardo"), ("SISTEMAS", "Iasmin"),
            ("UI, ÁUDIO E INTEGRAÇÃO", "Marcos")
        };

        [UnitySetUp]
        public IEnumerator Load()
        {
            SceneTravelSession.Reset();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Ending.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            var loaded = SceneManager.GetActiveScene();
            foreach (var root in loaded.GetRootGameObjects()) root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("Credits test cleanup " + Time.frameCount));
            yield return SceneManager.UnloadSceneAsync(loaded);
        }

        private static T[] All<T>() where T : Component
            => SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();

        private static Object Field(Object target, string name) => new SerializedObject(target).FindProperty(name).objectReferenceValue;

        [Test]
        public void TheLitCityIsTheBackground()
        {
            Assert.That(All<Transform>().Where(t => t.name.StartsWith("Glow")), Is.Empty, "UI07's provisional bands are gone.");
            var background = All<Image>().Single(i => i.name == "Background");
            Assert.That(background.sprite, Is.Not.Null);
            Assert.That(background.sprite.name, Is.EqualTo("EndingAuroraPanorama"));
            Assert.That(background.color.r, Is.LessThan(0.9f), "Darkened, so the credits read over it.");
            Assert.That(background.GetComponent<AspectRatioFitter>()?.aspectMode, Is.EqualTo(AspectRatioFitter.AspectMode.EnvelopeParent),
                "Covers any screen without stretching the art.");
            var shade = All<Image>().Single(i => i.name == "Shade");
            Assert.That(shade.sprite.name, Is.EqualTo("UI_EndingShade"));
            Assert.That(shade.transform.GetSiblingIndex(), Is.GreaterThan(background.transform.GetSiblingIndex()));
        }

        [Test]
        public void TheCreditsListEachPersonUnderTheirAxis()
        {
            var screen = All<EndingScreen>().Single();
            var text = new SerializedObject(screen).FindProperty("creditsText").stringValue;
            var plain = System.Text.RegularExpressions.Regex.Replace(text, "<[^>]+>", "");
            var at = plain.IndexOf("Última Chamada", System.StringComparison.Ordinal);
            Assert.That(at, Is.GreaterThanOrEqualTo(0));
            foreach (var (role, name) in People)
            {
                var next = plain.IndexOf(role + "\n" + name, at, System.StringComparison.Ordinal);
                Assert.That(next, Is.GreaterThan(at), role + " / " + name);
                at = next;
            }
            Assert.That(plain.IndexOf("Obrigado por jogar", at, System.StringComparison.Ordinal), Is.GreaterThan(at));
            Assert.That(text, Does.Contain("<color=#B9A8DA>"), "Roles in lilac.");
            var credits = (RectTransform)Field(screen, "credits");
            Assert.That(credits.GetComponentsInChildren<Image>(true).Count(i => i.sprite != null && i.sprite.name == "UC_IconDiamond"),
                Is.EqualTo(3), "The diamonds rise with the title.");
        }

        [Test]
        public void TheTextsHaveAShadow()
        {
            var screen = All<EndingScreen>().Single();
            foreach (var name in new[] { "creditsLabel", "closingLabel" })
            {
                var label = (TMPro.TMP_Text)Field(screen, name);
                Assert.That(label.fontSharedMaterial.IsKeywordEnabled("UNDERLAY_ON"), Is.True, name);
            }
        }
    }
}
#endif

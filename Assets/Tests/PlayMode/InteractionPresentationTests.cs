#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UltimaChamada.Interaction;
using UltimaChamada.UI;
using UnityEngine;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    public class InteractionPresentationTests
    {
        private GameObject player;
        private GameObject targetObject;
        private GameObject canvasObject;
        private GameObject content;
        private TMPro.TMP_Text label;
        private PlayerInteraction interaction;
        private InteractionPromptView view;
        private InteractionTestTarget target;

        [SetUp]
        public void SetUp()
        {
            Assert.That(TMPro.TMP_Settings.defaultFontAsset, Is.Not.Null, "Prepare TMP Essentials before UI tests.");
            canvasObject = new GameObject("Prompt tests", typeof(RectTransform), typeof(Canvas));
            canvasObject.SetActive(false);
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            content = new GameObject("Prompt content", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            content.transform.SetParent(canvasObject.transform, false);
            ((RectTransform)content.transform).sizeDelta = new Vector2(400f, 60f);
            content.GetComponent<UnityEngine.UI.Image>().color = Color.black;
            content.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            var textObject = new GameObject("Prompt text", typeof(RectTransform));
            textObject.transform.SetParent(content.transform, false);
            var rect = (RectTransform)textObject.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            label = textObject.AddComponent<TMPro.TextMeshProUGUI>();
            label.font = TMPro.TMP_Settings.defaultFontAsset;
            label.color = Color.white;
            label.fontSize = 28f;
            label.raycastTarget = false;
            view = canvasObject.AddComponent<InteractionPromptView>();
            PlayerInteractionTests.Assign(view, "contentRoot", content);
            PlayerInteractionTests.Assign(view, "label", label);
            canvasObject.SetActive(true);
            Assert.That(content.activeSelf, Is.False, "Awake must hide the prompt before world selection begins.");

            player = new GameObject("Presentation player");
            player.SetActive(false);
            player.transform.position = new Vector3(1000f, 1000f);
            interaction = player.AddComponent<PlayerInteraction>();
            PlayerInteractionTests.Assign(interaction, "interactionPoint", player.transform);
            PlayerInteractionTests.Assign(interaction, "promptView", view);
            player.SetActive(true);
            targetObject = new GameObject("Presentation target");
            targetObject.transform.position = new Vector3(1001f, 1000f);
            targetObject.AddComponent<BoxCollider2D>();
            target = targetObject.AddComponent<InteractionTestTarget>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(targetObject);
            Object.DestroyImmediate(canvasObject);
        }

        private void Refresh()
        {
            Physics2D.SyncTransforms();
            interaction.RefreshTarget();
        }

        [UnityTest]
        public IEnumerator PromptTracksAvailability()
        {
            Physics2D.SyncTransforms();
            yield return new WaitForEndOfFrame();
            Assert.That(content.activeSelf, Is.True);
            Assert.That(label.text, Is.EqualTo("E — Examinar objeto"));
            targetObject.transform.position += Vector3.right * 10f;
            Physics2D.SyncTransforms();
            yield return new WaitForEndOfFrame();
            Assert.That(content.activeSelf, Is.False);
            targetObject.transform.position = new Vector3(1001f, 1000f);
            Physics2D.SyncTransforms();
            yield return new WaitForEndOfFrame();
            Assert.That(content.activeSelf, Is.True);
            target.enabled = false;
            yield return new WaitForEndOfFrame();
            Assert.That(content.activeSelf, Is.False);
            target.enabled = true;
            yield return new WaitForEndOfFrame();
            Assert.That(content.activeSelf, Is.True);
            Object.Destroy(target);
            yield return null;
            yield return new WaitForEndOfFrame();
            Assert.That(content.activeSelf, Is.False);
        }

        [Test]
        public void PromptUpdatesForSameTarget()
        {
            var events = 0;
            interaction.TargetChanged += _ => events++;
            Refresh();
            Assert.That(label.text, Is.EqualTo("E — Examinar objeto"));
            target.PromptText = "Conversar";
            Refresh();
            Assert.That(label.text, Is.EqualTo("E — Conversar"));
            Assert.That(events, Is.EqualTo(1));
        }

        [Test]
        public void BlockedOrDisabledInteractionCannotDispatch()
        {
            Refresh();
            Assert.That(content.activeSelf, Is.True);
            var clears = 0;
            interaction.TargetChanged += value => { if (value == null) clears++; };
            interaction.SetInteractionEnabled(false);
            interaction.SetInteractionEnabled(false);
            Assert.That(content.activeSelf, Is.False);
            Assert.That(interaction.CurrentTarget, Is.Null);
            Assert.That(interaction.TryInteract(), Is.False);
            interaction.enabled = false;
            interaction.enabled = true;
            Assert.That(interaction.TryInteract(), Is.False);
            Assert.That(target.Calls, Is.Zero);
            Assert.That(clears, Is.EqualTo(1));
            interaction.SetInteractionEnabled(true);
            Refresh();
            Assert.That(content.activeSelf, Is.True);
            interaction.enabled = false;
            Assert.That(content.activeSelf, Is.False);
            Assert.That(interaction.TryInteract(), Is.False);
            interaction.enabled = true;
            Refresh();
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(target.Calls, Is.EqualTo(1));
        }

        [Test]
        public void MissingPresentationReferencesAreSafe()
        {
            Object.DestroyImmediate(view);
            var unconfigured = canvasObject.AddComponent<InteractionPromptView>();
            Assert.DoesNotThrow(() => unconfigured.Show("Examinar objeto"));
            Assert.DoesNotThrow(unconfigured.Hide);
            Refresh();
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(target.Calls, Is.EqualTo(1));
        }

        [Test]
        public void InspectableObjectAlternatesColor()
        {
            targetObject.SetActive(false);
            Object.DestroyImmediate(target);
            var renderer = targetObject.AddComponent<SpriteRenderer>();
            renderer.color = Color.white;
            var inspected = targetObject.AddComponent<InspectableObject>();
            PlayerInteractionTests.Assign(inspected, "spriteRenderer", renderer);
            targetObject.SetActive(true);
            var otherRenderer = player.AddComponent<SpriteRenderer>();
            otherRenderer.sharedMaterial = renderer.sharedMaterial;
            Assert.That(inspected.Prompt, Is.EqualTo("Examinar objeto"));
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(renderer.color, Is.EqualTo(Color.yellow));
            Assert.That(otherRenderer.color, Is.EqualTo(Color.white));
            inspected.enabled = false;
            Assert.That(inspected.CanInteract, Is.False);
            inspected.Interact();
            Assert.That(renderer.color, Is.EqualTo(Color.yellow));
            inspected.enabled = true;
            inspected.Interact();
            Assert.That(renderer.color, Is.EqualTo(Color.white));
            PlayerInteractionTests.Assign(inspected, "spriteRenderer", null);
            Assert.That(inspected.CanInteract, Is.False);
            Assert.DoesNotThrow(inspected.Interact);
        }
    }
}
#endif

#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UltimaChamada.Interaction;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    public class TargetHighlightTests
    {
        private GameObject root;
        private Texture2D texture;
        private Sprite firstSprite;
        private Sprite secondSprite;
        private SpriteRenderer source;
        private SpriteRenderer overlay;
        private TargetHighlight highlight;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("Target");
            root.SetActive(false);
            texture = new Texture2D(2, 2);
            firstSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.zero);
            secondSprite = Sprite.Create(texture, new Rect(1, 0, 1, 1), Vector2.zero);
            source = new GameObject("Source").AddComponent<SpriteRenderer>();
            source.transform.SetParent(root.transform, false);
            source.sprite = firstSprite;
            source.color = Color.magenta;
            overlay = new GameObject("Glow").AddComponent<SpriteRenderer>();
            overlay.transform.SetParent(source.transform, false);
            overlay.enabled = false;
            highlight = root.AddComponent<TargetHighlight>();
            Assign("sourceRenderer", source);
            Assign("overlayRenderer", overlay);
            root.SetActive(true);
        }

        private void Assign(string name, Object value)
        {
            var serialized = new SerializedObject(highlight);
            serialized.FindProperty(name).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(firstSprite);
            Object.DestroyImmediate(secondSprite);
            Object.DestroyImmediate(texture);
        }

        [UnityTest]
        public IEnumerator SetHighlighted_ControlsOverlayWithoutChangingSource()
        {
            var originalMaterial = source.sharedMaterial;
            Assert.That(overlay.enabled, Is.False);
            highlight.SetHighlighted(true);
            yield return null;
            Assert.That(overlay.enabled, Is.True);
            Assert.That(overlay.sprite, Is.SameAs(firstSprite));
            Assert.That(source.color, Is.EqualTo(Color.magenta));
            Assert.That(source.sprite, Is.SameAs(firstSprite));
            Assert.That(source.sharedMaterial, Is.SameAs(originalMaterial));
            highlight.SetHighlighted(false);
            Assert.That(overlay.enabled, Is.False);
        }

        [UnityTest]
        public IEnumerator ChangingSourceSpriteWhileHighlighted_MirrorsOverlay()
        {
            highlight.SetHighlighted(true);
            source.sprite = secondSprite;
            source.flipX = true;
            source.sortingOrder = 12;
            yield return null;
            Assert.That(overlay.sprite, Is.SameAs(secondSprite));
            Assert.That(overlay.flipX, Is.True);
            Assert.That(overlay.sortingOrder, Is.EqualTo(13));
        }

        [UnityTest]
        public IEnumerator HiddenSource_HidesOverlay()
        {
            highlight.SetHighlighted(true);
            yield return null;
            Assert.That(overlay.enabled, Is.True);
            source.enabled = false;
            yield return null;
            Assert.That(overlay.enabled, Is.False);
        }

        [Test]
        public void MissingReferences_AreSafe()
        {
            Assign("sourceRenderer", null);
            Assert.DoesNotThrow(() => highlight.SetHighlighted(true));
            Assert.That(overlay.enabled, Is.False);
        }
    }
}
#endif

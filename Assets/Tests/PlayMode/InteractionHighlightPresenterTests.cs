#if UNITY_EDITOR
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Interaction;
using UnityEditor;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class InteractionHighlightPresenterTests
    {
        private readonly List<GameObject> targets = new List<GameObject>();
        private GameObject player;
        private Texture2D texture;
        private Sprite sprite;
        private Transform point;
        private PlayerInteraction interaction;
        private InteractionHighlightPresenter presenter;
        private const int TargetLayer = 30;

        [SetUp]
        public void SetUp()
        {
            texture = new Texture2D(2, 2);
            sprite = Sprite.Create(texture, new Rect(0, 0, 2, 2), Vector2.zero);
            player = new GameObject("Player");
            player.transform.position = new Vector3(1000f, 1000f);
            player.SetActive(false);
            point = new GameObject("InteractionPoint").transform;
            point.SetParent(player.transform, false);
            interaction = player.AddComponent<PlayerInteraction>();
            Assign(interaction, "interactionPoint", point);
            var interactionData = new SerializedObject(interaction);
            interactionData.FindProperty("interactionLayers").intValue = 1 << TargetLayer;
            interactionData.ApplyModifiedPropertiesWithoutUndo();
            presenter = player.AddComponent<InteractionHighlightPresenter>();
            Assign(presenter, "interaction", interaction);
            player.SetActive(true);
        }

        private static void Assign(Object owner, string field, Object value)
        {
            var serialized = new SerializedObject(owner);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private InteractionTestTarget Target(Vector2 offset, bool withHighlight = true)
        {
            var target = new GameObject("Target");
            target.SetActive(false);
            target.layer = TargetLayer;
            target.transform.position = point.position + (Vector3)offset;
            target.AddComponent<BoxCollider2D>().size = Vector2.one * 0.2f;
            var interactable = target.AddComponent<InteractionTestTarget>();
            if (withHighlight)
            {
                var source = new GameObject("Source").AddComponent<SpriteRenderer>();
                source.transform.SetParent(target.transform, false);
                source.sprite = sprite;
                var overlay = new GameObject("Glow").AddComponent<SpriteRenderer>();
                overlay.transform.SetParent(source.transform, false);
                overlay.enabled = false;
                var highlight = target.AddComponent<TargetHighlight>();
                Assign(highlight, "sourceRenderer", source);
                Assign(highlight, "overlayRenderer", overlay);
            }
            targets.Add(target);
            target.SetActive(true);
            return interactable;
        }

        private static bool Glows(InteractionTestTarget target) =>
            target != null && target.GetComponent<TargetHighlight>() != null
            && target.transform.Find("Source/Glow").GetComponent<SpriteRenderer>().enabled;

        private void Refresh()
        {
            Physics2D.SyncTransforms();
            interaction.RefreshTarget();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(player);
            foreach (var target in targets) if (target != null) Object.DestroyImmediate(target);
            targets.Clear();
            Object.DestroyImmediate(sprite);
            Object.DestroyImmediate(texture);
        }

        [Test]
        public void NearestTargetAloneGlowsAndReceivesInteraction()
        {
            var near = Target(new Vector2(0.2f, 0f));
            var far = Target(new Vector2(0.8f, 0f));
            Refresh();
            Assert.That(Glows(near), Is.True);
            Assert.That(Glows(far), Is.False);
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(near.Calls, Is.EqualTo(1));
            Assert.That(far.Calls, Is.Zero);
            near.transform.position += Vector3.right * 4f;
            Refresh();
            Assert.That(Glows(near), Is.False);
            Assert.That(Glows(far), Is.True);
        }

        [Test]
        public void TieKeepsOneHighlightedUntilAvailabilityChanges()
        {
            var a = Target(new Vector2(-0.5f, 0f));
            var b = Target(new Vector2(0.5f, 0f));
            Refresh();
            var selected = (InteractionTestTarget)interaction.CurrentTarget;
            for (var i = 0; i < 5; i++)
            {
                Refresh();
                Assert.That(interaction.CurrentTarget, Is.SameAs(selected));
                Assert.That(Glows(a), Is.Not.EqualTo(Glows(b)));
            }
            selected.Available = false;
            Refresh();
            Assert.That(Glows(selected), Is.False);
            Assert.That(Glows(selected == a ? b : a), Is.True);
        }

        [Test]
        public void LockAndDisableClearGlowThenReenableRestoresIt()
        {
            var target = Target(Vector2.zero);
            Refresh();
            Assert.That(Glows(target), Is.True);
            interaction.SetInteractionEnabled(false);
            Assert.That(Glows(target), Is.False);
            interaction.SetInteractionEnabled(true);
            Refresh();
            Assert.That(Glows(target), Is.True);
            presenter.enabled = false;
            Assert.That(Glows(target), Is.False);
            presenter.enabled = true;
            Assert.That(Glows(target), Is.True);
        }

        [Test]
        public void DestroyedTargetAndMissingHighlightRemainSafe()
        {
            var first = Target(Vector2.zero);
            Refresh();
            Object.DestroyImmediate(first.gameObject);
            var plain = Target(Vector2.zero, false);
            Assert.DoesNotThrow(Refresh);
            Assert.That(interaction.CurrentTarget, Is.SameAs(plain));
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(plain.Calls, Is.EqualTo(1));
        }
    }
}
#endif

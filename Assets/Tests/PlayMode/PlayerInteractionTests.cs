#if UNITY_EDITOR
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Interaction;
using UnityEditor;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class PlayerInteractionTests
    {
        private GameObject root;
        private Transform point;
        private PlayerInteraction interaction;
        private bool previousTriggers;
        private const int TestLayer = 30;

        [SetUp]
        public void SetUp()
        {
            previousTriggers = Physics2D.queriesHitTriggers;
            root = new GameObject("Interaction tests");
            root.transform.position = new Vector3(1000f, 1000f, 0f);
            root.SetActive(false);
            point = Child("Point", Vector2.zero).transform;
            interaction = root.AddComponent<PlayerInteraction>();
            Assign(interaction, "interactionPoint", point);
            var serialized = new SerializedObject(interaction);
            serialized.FindProperty("interactionLayers").intValue = 1 << TestLayer;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            root.SetActive(true);
        }

        private GameObject Child(string name, Vector2 position)
        {
            var child = new GameObject(name);
            child.layer = TestLayer;
            child.transform.SetParent(root.transform, false);
            child.transform.localPosition = position;
            return child;
        }

        private InteractionTestTarget Target(Vector2 position, Vector2? size = null)
        {
            // Sibling of the player: targets must not be in the player's own hierarchy.
            var target = Child("Target", position);
            target.transform.SetParent(null, true);
            targets.Add(target);
            target.AddComponent<BoxCollider2D>().size = size ?? Vector2.one;
            return target.AddComponent<InteractionTestTarget>();
        }

        private readonly List<GameObject> targets = new List<GameObject>();

        internal static void Assign(Object component, string field, Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private void Refresh()
        {
            Physics2D.SyncTransforms();
            interaction.RefreshTarget();
        }

        private bool Interact()
        {
            Physics2D.SyncTransforms();
            return interaction.TryInteract();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            foreach (var target in targets) if (target != null) Object.DestroyImmediate(target);
            targets.Clear();
            Physics2D.queriesHitTriggers = previousTriggers;
        }

        [Test]
        public void SelectsClosestInRange()
        {
            var first = Target(new Vector2(1f, 0f));
            var second = Target(new Vector2(1.5f, 0f));
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(first));
            Assert.That(Interact(), Is.True);
            Assert.That(first.Calls, Is.EqualTo(1));
            Assert.That(second.Calls, Is.Zero);
            point.localPosition = new Vector2(3f, 0f);
            first.transform.position = root.transform.position + new Vector3(10f, 0f);
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(second));
        }

        [Test]
        public void IncludesRangeBoundary()
        {
            var target = Target(new Vector2(1.75f, 0f));
            Assert.That(Interact(), Is.True);
            Assert.That(target.Calls, Is.EqualTo(1));
            target.transform.position = root.transform.position + new Vector3(1.76f, 0f);
            Assert.That(Interact(), Is.False);
            Assert.That(interaction.CurrentTarget, Is.Null);
            Assert.That(target.Calls, Is.EqualTo(1));
        }

        [Test]
        public void UsesColliderDistanceInsteadOfPivot()
        {
            var wide = Target(new Vector2(2f, 0f), new Vector2(3f, 1f));
            Target(new Vector2(1f, 0f), new Vector2(0.2f, 1f));
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(wide));
        }

        [Test]
        public void NoTargetDoesNothing()
        {
            Assert.That(Interact(), Is.False);
            var other = Child("No interaction", Vector2.zero);
            other.AddComponent<BoxCollider2D>();
            other.transform.SetParent(null, true);
            targets.Add(other);
            Assert.That(Interact(), Is.False);
            Assert.That(interaction.CurrentTarget, Is.Null);
        }

        [Test]
        public void EqualDistanceKeepsCurrentTarget()
        {
            var a = Target(new Vector2(-1f, 0f));
            var b = Target(new Vector2(1f, 0f));
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(a.GetEntityId() < b.GetEntityId() ? a : b));
            a.Available = false;
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(b));
            a.Available = true;
            for (var i = 0; i < 10; i++)
            {
                Refresh();
                Assert.That(interaction.CurrentTarget, Is.SameAs(b));
            }
            b.Available = false;
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(a));
        }

        [Test]
        public void CloserTargetOverridesPreviousSelection()
        {
            Target(new Vector2(1f, 0f));
            Refresh();
            var closer = Target(new Vector2(-0.99f, 0f));
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(closer));
        }

        [Test]
        public void MultipleCollidersInteractOnce()
        {
            var target = Target(new Vector2(4f, 0f));
            Object.DestroyImmediate(target.GetComponent<BoxCollider2D>());
            var near = new GameObject("Near collider");
            near.layer = TestLayer;
            near.transform.SetParent(target.transform, false);
            near.transform.localPosition = new Vector3(-3f, 0f);
            var nearCollider = near.AddComponent<BoxCollider2D>();
            var far = new GameObject("Far collider");
            far.layer = TestLayer;
            far.transform.SetParent(target.transform, false);
            far.transform.localPosition = new Vector3(-2.5f, 0f);
            far.AddComponent<BoxCollider2D>();
            var second = Target(new Vector2(-1.25f, 0f));
            Assert.That(Interact(), Is.True);
            Assert.That(interaction.CurrentTarget, Is.SameAs(target));
            Assert.That(target.Calls, Is.EqualTo(1));
            Assert.That(second.Calls, Is.Zero);
            nearCollider.enabled = false;
            far.transform.localPosition = Vector3.zero;
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(second));
        }

        [TestCase("destroy")]
        [TestCase("component")]
        [TestCase("object")]
        [TestCase("collider")]
        [TestCase("availability")]
        public void DestroyedOrDisabledTargetIsIgnored(string change)
        {
            var target = Target(new Vector2(1f, 0f));
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(target));
            switch (change)
            {
                case "destroy": Object.DestroyImmediate(target); break;
                case "component": target.enabled = false; break;
                case "object": target.gameObject.SetActive(false); break;
                case "collider": target.GetComponent<BoxCollider2D>().enabled = false; break;
                case "availability": target.Available = false; break;
            }
            Assert.That(Interact(), Is.False);
            Assert.That(interaction.CurrentTarget, Is.Null);
            Assert.That(target.Calls, Is.Zero);
            if (change == "destroy") return;
            target.enabled = true;
            target.gameObject.SetActive(true);
            target.GetComponent<BoxCollider2D>().enabled = true;
            target.Available = true;
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(target));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void LayerAndTriggerFiltering(bool globalTriggers)
        {
            Physics2D.queriesHitTriggers = globalTriggers;
            var excluded = Target(Vector2.zero);
            excluded.gameObject.layer = 29;
            var included = Target(new Vector2(1f, 0f));
            included.GetComponent<BoxCollider2D>().isTrigger = true;
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(globalTriggers ? included : null));
            included.GetComponent<BoxCollider2D>().isTrigger = false;
            Refresh();
            Assert.That(interaction.CurrentTarget, Is.SameAs(included));
            Assert.That(Physics2D.queriesHitTriggers, Is.EqualTo(globalTriggers));
        }

        [Test]
        public void DenseCandidatesAreNotTruncated()
        {
            var candidates = new List<InteractionTestTarget>();
            for (var i = 0; i < 80; i++)
            {
                var candidate = Target(Vector2.right);
                candidate.Available = false;
                candidates.Add(candidate);
            }
            foreach (var candidate in candidates)
            {
                candidate.Available = true;
                Assert.That(Interact(), Is.True);
                Assert.That(interaction.CurrentTarget, Is.SameAs(candidate));
                candidate.Available = false;
            }
            foreach (var candidate in candidates) Assert.That(candidate.Calls, Is.EqualTo(1));
        }

        [Test]
        public void MissingPointAndOwnCollidersAreIgnored()
        {
            var external = Target(Vector2.right);
            Assign(interaction, "interactionPoint", null);
            Assert.That(Interact(), Is.False);
            Assign(interaction, "interactionPoint", point);
            root.layer = TestLayer;
            root.AddComponent<BoxCollider2D>();
            var own = root.AddComponent<InteractionTestTarget>();
            Assert.That(Interact(), Is.True);
            Assert.That(interaction.CurrentTarget, Is.SameAs(external));
            Assert.That(own.Calls, Is.Zero);
        }

        [Test]
        public void TargetChangedReportsIdentityTransitionsOnce()
        {
            var a = Target(Vector2.right);
            var b = Target(Vector2.left);
            b.Available = false;
            var changes = new List<IInteractable>();
            interaction.TargetChanged += changes.Add;
            Refresh();
            Refresh();
            a.Available = false;
            b.Available = true;
            Refresh();
            Object.DestroyImmediate(b);
            Refresh();
            Refresh();
            Assert.That(changes.Count, Is.EqualTo(3));
            Assert.That(changes[0], Is.SameAs(a));
            Assert.That(changes[1], Is.SameAs(b));
            Assert.That(changes[2], Is.Null);
        }
    }
}
#endif

using System;
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Investigation;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class TowerSpriteSequenceTests
    {
        protected readonly List<Object> owned = new List<Object>();
        protected Sprite[] frames;
        protected GameObject node;
        protected SpriteRenderer renderer;
        protected Component sequence;

        protected T Own<T>(T obj) where T : Object { owned.Add(obj); return obj; }
        protected static object Call(Component component, string method, params object[] args)
            => component.GetType().GetMethod(method).Invoke(component, args);
        protected static int Index(Component component) => (int)component.GetType().GetProperty("FrameIndex").GetValue(component);
        protected Component Add(GameObject target, string name)
        {
            var type = typeof(InvestigationState).Assembly.GetType("UltimaChamada.World." + name);
            Assert.That(type, Is.Not.Null, "Missing runtime component " + name);
            return target.AddComponent(type);
        }

        [SetUp] public void SetUp()
        {
            var texture = Own(new Texture2D(4, 1));
            frames = new Sprite[4];
            for (int i = 0; i < 4; i++) frames[i] = Own(Sprite.Create(texture, new Rect(i, 0, 1, 1), Vector2.one * .5f));
            node = Own(new GameObject("AnimatedBody"));
            renderer = node.AddComponent<SpriteRenderer>();
            sequence = Add(node, "TowerSpriteSequence");
        }
        [TearDown] public void TearDown()
        {
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i]) Object.DestroyImmediate(owned[i]);
            owned.Clear();
        }
        [Test] public void EvaluateAt_SelectsFramesAndWraps()
        {
            Assert.That(Call(sequence, "Configure", renderer, frames, 4f, 0f), Is.EqualTo(true));
            Call(sequence, "SetVisible", true);
            Call(sequence, "EvaluateAt", 0f); Assert.That(renderer.sprite, Is.SameAs(frames[0]));
            Call(sequence, "EvaluateAt", .25f); Assert.That(renderer.sprite, Is.SameAs(frames[1]));
            Call(sequence, "EvaluateAt", 1f); Assert.That(renderer.sprite, Is.SameAs(frames[0]));
            Call(sequence, "Configure", renderer, new[] { frames[0] }, 4f, 0f);
            Call(sequence, "EvaluateAt", 25f); Assert.That(renderer.sprite, Is.SameAs(frames[0]));
        }
        [TestCase(0f)] [TestCase(-1f)] [TestCase(float.NaN)] [TestCase(float.PositiveInfinity)]
        public void Configure_InvalidFps_HidesSequence(float fps)
        {
            Assert.That(Call(sequence, "Configure", renderer, frames, fps, 0f), Is.EqualTo(false));
            Assert.That(renderer.enabled, Is.False);
        }
        [Test] public void Configure_InvalidInput_HidesSequence()
        {
            Call(sequence, "Configure", renderer, frames, 4f, 0f);
            Call(sequence, "SetVisible", true);
            Assert.That(Call(sequence, "Configure", renderer, new Sprite[] { null }, 4f, 0f), Is.EqualTo(false));
            Assert.That(renderer.enabled, Is.False);
            Assert.That(Call(sequence, "Configure", null, frames, 4f, 0f), Is.EqualTo(false));
        }
        [Test] public void SetVisible_DoesNotMoveTarget()
        {
            node.transform.localPosition = new Vector3(2, 3, 1);
            node.transform.localRotation = Quaternion.Euler(0, 0, 12);
            node.transform.localScale = new Vector3(2, 1, 1);
            Call(sequence, "Configure", renderer, frames, 4f, .25f);
            Call(sequence, "SetVisible", true);
            Call(sequence, "EvaluateAt", .25f);
            Assert.That(renderer.sprite, Is.SameAs(frames[2]));
            Call(sequence, "SetVisible", false);
            Assert.That(renderer.enabled, Is.False);
            Assert.That(node.transform.localPosition, Is.EqualTo(new Vector3(2, 3, 1)));
            Assert.That(node.transform.localRotation, Is.EqualTo(Quaternion.Euler(0, 0, 12)));
            Assert.That(node.transform.localScale, Is.EqualTo(new Vector3(2, 1, 1)));
        }
    }
}

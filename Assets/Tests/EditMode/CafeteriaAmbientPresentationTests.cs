using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UltimaChamada.Investigation;
using UltimaChamada.World;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public sealed class CafeteriaAmbientPresentationTests
    {
        private readonly List<Object> owned = new List<Object>();
        private Component presentation;
        private InvestigationState state;
        private MemoryData music;
        private ClueData clue;
        private TowerSpriteSequence sequence;
        private SpriteRenderer animated, source;
        private Sprite[] frames;
        private T Own<T>(T item) where T : Object { owned.Add(item); return item; }
        private object Call(string method, params object[] args)
            => presentation.GetType().GetMethod(method).Invoke(presentation, args);
        private void Configure(TowerSpriteSequence[] layers = null, SpriteRenderer[] sources = null)
            => Call("Configure", state, music, layers ?? new[] { sequence }, sources ?? new[] { source });
        private void Recover(MemoryData memory)
        {
            state.DiscoverMemory(memory);
            foreach (var required in memory.RequiredClues) state.DiscoverClue(required);
            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True);
        }
        [SetUp] public void SetUp()
        {
            var root = Own(new GameObject("Cafeteria presentation"));
            state = root.AddComponent<InvestigationState>();
            clue = Own(ScriptableObject.CreateInstance<ClueData>()); clue.Initialize("sheet", "Partitura", "");
            music = Own(ScriptableObject.CreateInstance<MemoryData>());
            music.Initialize("music", "Música", "marta", new[] { clue });
            var texture = Own(new Texture2D(2, 1));
            frames = new[] { Own(Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.one * .5f)),
                Own(Sprite.Create(texture, new Rect(1, 0, 1, 1), Vector2.one * .5f)) };
            animated = Own(new GameObject("Animated layer")).AddComponent<SpriteRenderer>();
            sequence = animated.gameObject.AddComponent<TowerSpriteSequence>();
            Assert.That(sequence.Configure(animated, frames, 4f), Is.True);
            source = Own(new GameObject("Static support")).AddComponent<SpriteRenderer>(); source.sprite = frames[0];
            var type = typeof(InvestigationState).Assembly.GetType("UltimaChamada.World.CafeteriaAmbientPresentation");
            Assert.That(type, Is.Not.Null, "Missing CafeteriaAmbientPresentation");
            presentation = root.AddComponent(type);
            Configure();
        }
        [TearDown] public void TearDown()
        {
            // Controller releases renderer references before the owned objects disappear.
            if (presentation) Object.DestroyImmediate(presentation);
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i]) Object.DestroyImmediate(owned[i]);
            owned.Clear();
        }
        [Test] public void OnlyMusicRecoveryActivatesSequences()
        {
            Assert.That(animated.enabled, Is.False); Assert.That(source.enabled, Is.True);
            state.DiscoverMemory(music); state.DiscoverClue(clue); Call("EvaluateAt", .25f);
            Assert.That(animated.enabled, Is.False); Assert.That(animated.sprite, Is.SameAs(frames[0]));
            var other = Own(ScriptableObject.CreateInstance<MemoryData>());
            other.Initialize("other", "Other", "other", Array.Empty<ClueData>()); Recover(other);
            Assert.That(animated.enabled, Is.False);
            Assert.That(state.TryReconstruct(music, "marta"), Is.True);
            Assert.That(animated.enabled, Is.True); Assert.That(source.enabled, Is.False);
        }
        [Test] public void DisableRestoresSourcesAndStopsPresentation()
        {
            Recover(music); Call("EvaluateAt", .25f); Assert.That(animated.sprite, Is.SameAs(frames[1]));
            ((Behaviour)presentation).enabled = false;
            Assert.That(animated.enabled, Is.False); Assert.That(source.enabled, Is.True);
            Call("EvaluateAt", 0f);
            Assert.That(animated.enabled, Is.False); Assert.That(source.enabled, Is.True);
            Assert.That(animated.sprite, Is.SameAs(frames[1]));
        }
        [Test] public void ReenableSynchronizesRecoveredState()
        {
            ((Behaviour)presentation).enabled = false; Recover(music);
            Assert.That(animated.enabled, Is.False);
            ((Behaviour)presentation).enabled = true;
            Assert.That(animated.enabled, Is.True); Assert.That(source.enabled, Is.False);
            Assert.That(animated.sprite, Is.SameAs(frames[0]));
        }
        [Test] public void InvalidReplacementKeepsStaticRenderer()
        {
            var invalid = Own(new GameObject("Invalid")).AddComponent<TowerSpriteSequence>();
            var fallback = Own(new GameObject("Fallback")).AddComponent<SpriteRenderer>();
            Configure(new[] { invalid, sequence, null }, new[] { fallback, source, null });
            Recover(music);
            Assert.That(fallback.enabled, Is.True); Assert.That(animated.enabled, Is.True);
            Assert.That(source.enabled, Is.False);
        }
        [Test] public void ConfigureRejectsMismatchedArraysWithoutLosingBindings()
        {
            Recover(music);
            var error = Assert.Throws<TargetInvocationException>(() => Configure(new[] { sequence, sequence }, new[] { source }));
            Assert.That(error.InnerException, Is.TypeOf<ArgumentException>());
            Call("EvaluateAt", .25f);
            Assert.That(animated.enabled, Is.True); Assert.That(source.enabled, Is.False);
            Assert.That(animated.sprite, Is.SameAs(frames[1]));
        }
        [Test] public void EvaluationPreservesSupportsAndSanitizesTime()
        {
            source.transform.position = new Vector3(3, 4, 0);
            source.transform.rotation = Quaternion.Euler(0, 0, 12);
            source.transform.localScale = new Vector3(2, 3, 1);
            var pos = source.transform.position; var rotation = source.transform.rotation;
            var scale = source.transform.localScale; var material = source.sharedMaterial;
            Recover(music); Call("EvaluateAt", .25f);
            Assert.That(animated.sprite, Is.SameAs(frames[1]));
            foreach (var time in new[] { -1f, float.NaN, float.PositiveInfinity })
            { Call("EvaluateAt", time); Assert.That(animated.sprite, Is.SameAs(frames[0])); }
            Assert.That(source.transform.position, Is.EqualTo(pos)); Assert.That(source.transform.rotation, Is.EqualTo(rotation));
            Assert.That(source.transform.localScale, Is.EqualTo(scale)); Assert.That(source.sharedMaterial, Is.SameAs(material));
        }
        [Test] public void ReconfigureRestoresOldSourcesAndSynchronizesNewLayers()
        {
            Recover(music);
            Configure(Array.Empty<TowerSpriteSequence>(), Array.Empty<SpriteRenderer>());
            Assert.That(animated.enabled, Is.False); Assert.That(source.enabled, Is.True);
        }
    }
}

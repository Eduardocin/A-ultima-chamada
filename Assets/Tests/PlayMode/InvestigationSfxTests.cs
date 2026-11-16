using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Tests
{
    // UI02-SFX: one provisional sound per investigation event.
    public class InvestigationSfxTests
    {
        private readonly List<Object> owned = new List<Object>();
        private InvestigationState state;
        private InvestigationSfx sfx;
        private AudioClip clue, found, recovered;
        private ClueData photo;
        private MemoryData memory;

        private T Own<T>(T obj) where T : Object { owned.Add(obj); return obj; }

        [SetUp]
        public void SetUp()
        {
            state = Own(new GameObject("State")).AddComponent<InvestigationState>();
            clue = Own(AudioClip.Create("SFX_clue", 441, 1, 44100, false));
            found = Own(AudioClip.Create("SFX_memory_found", 441, 1, 44100, false));
            recovered = Own(AudioClip.Create("SFX_memory_recovered", 441, 1, 44100, false));
            photo = Own(ScriptableObject.CreateInstance<ClueData>());
            photo.Initialize("photo", "Fotografia", "");
            memory = Own(ScriptableObject.CreateInstance<MemoryData>());
            memory.Initialize("friendship", "Amizade", "caio", new[] { photo });
            var host = Own(new GameObject("Sfx"));
            host.SetActive(false);
            sfx = host.AddComponent<InvestigationSfx>();
            sfx.Configure(state, host.AddComponent<AudioSource>(), clue, found, recovered);
            host.SetActive(true);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        [Test]
        public void EachEventPlaysItsClipOnce()
        {
            state.DiscoverMemory(memory);
            Assert.That(sfx.LastPlayed, Is.SameAs(found));
            state.DiscoverClue(photo);
            Assert.That(sfx.LastPlayed, Is.SameAs(clue));
            state.TryReconstruct(memory, "caio");
            Assert.That(sfx.LastPlayed, Is.SameAs(recovered));
            Assert.That(sfx.PlayCount, Is.EqualTo(3));
        }

        [Test]
        public void RepeatedClueDoesNotPlayAgain()
        {
            state.DiscoverClue(photo);
            state.DiscoverClue(photo);
            Assert.That(sfx.PlayCount, Is.EqualTo(1));
        }

        [Test]
        public void DisabledComponentStaysSilent()
        {
            sfx.enabled = false;
            state.DiscoverClue(photo);
            Assert.That(sfx.PlayCount, Is.Zero);
        }

        [Test]
        public void MissingClipIsSafe()
        {
            sfx.Configure(state, sfx.GetComponent<AudioSource>(), null, found, recovered);
            Assert.DoesNotThrow(() => state.DiscoverClue(photo));
            Assert.That(sfx.PlayCount, Is.Zero);
        }
    }
}

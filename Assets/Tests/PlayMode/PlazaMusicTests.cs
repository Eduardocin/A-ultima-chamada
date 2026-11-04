using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.Investigation;
using UnityEngine;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // UI03-MUSIC: plaza music gains the memory layer when the memory is recovered.
    // UI03-SILENCE: without a base track the plaza starts with the wind alone.
    public class PlazaMusicTests
    {
        private readonly List<Object> owned = new List<Object>();
        private AudioManager audio;
        private InvestigationState state;
        private MemoryData memory;
        private ClueData photo;
        private AudioClip baseClip, layered, wind, fountain;
        private GameObject host;
        private PlazaMusic music;

        [SetUp]
        public void SetUp()
        {
            audio = AudioManagerTests.Create(owned);
            baseClip = AudioManagerTests.Clip(owned, "base");
            layered = AudioManagerTests.Clip(owned, "layered");
            wind = AudioManagerTests.Clip(owned, "wind");
            fountain = AudioManagerTests.Clip(owned, "fountain");
            var stateObject = new GameObject("State");
            owned.Add(stateObject);
            state = stateObject.AddComponent<InvestigationState>();
            photo = ScriptableObject.CreateInstance<ClueData>();
            owned.Add(photo);
            photo.Initialize("photo", "Fotografia", "");
            memory = ScriptableObject.CreateInstance<MemoryData>();
            owned.Add(memory);
            memory.Initialize("friendship", "Amizade", "caio", new[] { photo });
            host = new GameObject("Music");
            owned.Add(host);
            host.SetActive(false);
            music = host.AddComponent<PlazaMusic>();
            music.Configure(state, memory, audio, baseClip, layered, wind, fountain, 3f);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        private void Recover()
        {
            state.DiscoverMemory(memory);
            state.DiscoverClue(photo);
            Assert.That(state.TryReconstruct(memory, "caio"), Is.True);
        }

        [UnityTest]
        public IEnumerator StartsWithTheBaseAndTheWind()
        {
            host.SetActive(true);
            yield return null;
            Assert.That(audio.CurrentMusic, Is.SameAs(baseClip));
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(wind));
            Assert.That(audio.AmbienceSource.isPlaying, Is.True);
        }

        [UnityTest]
        public IEnumerator RecoveringTheMemoryCrossfadesToTheLayerInPlace()
        {
            host.SetActive(true);
            yield return null;
            audio.CurrentMusicSource.timeSamples = 44100;
            Recover();
            Assert.That(audio.CurrentMusic, Is.SameAs(layered));
            Assert.That(audio.IsFading, Is.True);
            Assert.That(audio.CurrentMusicSource.timeSamples, Is.InRange(44100, 44100 + 4410));
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(fountain), "The fountain runs again.");
        }

        [UnityTest]
        public IEnumerator WithoutABaseTrackStartsWithTheWindAlone()
        {
            music.Configure(state, memory, audio, null, layered, wind, fountain, 4f);
            host.SetActive(true);
            yield return null;
            Assert.That(audio.CurrentMusic, Is.Null);
            Assert.That(audio.CurrentMusicSource.isPlaying, Is.False);
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(wind));
            Assert.That(audio.AmbienceSource.isPlaying, Is.True);
        }

        [UnityTest]
        public IEnumerator WithoutABaseTrackRecoveringFadesTheMusicInFromTheTop()
        {
            music.Configure(state, memory, audio, null, layered, wind, fountain, 4f);
            host.SetActive(true);
            yield return null;
            Recover();
            Assert.That(audio.CurrentMusic, Is.SameAs(layered));
            Assert.That(audio.CurrentMusicSource.timeSamples, Is.LessThan(4410));
            Assert.That(audio.CurrentMusicSource.volume, Is.LessThan(audio.MusicVolume * 0.1f));
            audio.Tick(2f);
            Assert.That(audio.CurrentMusicSource.volume, Is.EqualTo(audio.MusicVolume * 0.5f).Within(0.05f));
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(fountain));
        }

        [UnityTest]
        public IEnumerator AlreadyRecoveredStartsOnTheLayer()
        {
            Recover();
            host.SetActive(true);
            yield return null;
            Assert.That(audio.CurrentMusic, Is.SameAs(layered));
            Assert.That(audio.IsFading, Is.False);
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(fountain));
        }

        [UnityTest]
        public IEnumerator ReenablingCatchesUpWithARecoveryMissedWhileDisabled()
        {
            host.SetActive(true);
            yield return null;
            music.enabled = false;
            Recover();
            Assert.That(audio.CurrentMusic, Is.SameAs(baseClip));
            music.enabled = true;
            Assert.That(audio.CurrentMusic, Is.SameAs(layered));
        }

        [UnityTest]
        public IEnumerator RecoveringAgainChangesNothing()
        {
            host.SetActive(true);
            yield return null;
            Recover();
            var source = audio.CurrentMusicSource;
            Assert.That(state.TryReconstruct(memory, "caio"), Is.False);
            Assert.That(audio.CurrentMusicSource, Is.SameAs(source));
            Assert.That(audio.CurrentMusic, Is.SameAs(layered));
        }
    }
}

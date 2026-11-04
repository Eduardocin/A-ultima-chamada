using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Audio;
using UnityEngine;

namespace UltimaChamada.Tests
{
    // UI03-AUDIO: music crossfade, ambience and effects channels.
    public class AudioManagerTests
    {
        private readonly List<Object> owned = new List<Object>();
        private AudioManager audio;
        private AudioClip a, b, amb, sfx;

        internal static AudioManager Create(List<Object> owned)
        {
            var root = new GameObject("Audio");
            owned.Add(root);
            root.SetActive(false);
            var manager = root.AddComponent<AudioManager>();
            AudioSource Source(string name)
            {
                var child = new GameObject(name);
                child.transform.SetParent(root.transform);
                return child.AddComponent<AudioSource>();
            }
            manager.Configure(Source("MusicA"), Source("MusicB"), Source("AmbienceA"), Source("AmbienceB"), Source("Sfx"));
            root.SetActive(true);
            return manager;
        }

        internal static AudioClip Clip(List<Object> owned, string name, int seconds = 4)
        {
            var clip = AudioClip.Create(name, 44100 * seconds, 1, 44100, false);
            owned.Add(clip);
            return clip;
        }

        [SetUp]
        public void SetUp()
        {
            audio = Create(owned);
            a = Clip(owned, "a"); b = Clip(owned, "b"); amb = Clip(owned, "amb"); sfx = Clip(owned, "sfx", 1);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        [Test]
        public void InstantMusicPlaysAtChannelVolume()
        {
            audio.PlayMusic(a, 0f);
            Assert.That(audio.CurrentMusic, Is.SameAs(a));
            Assert.That(audio.CurrentMusicSource.isPlaying, Is.True);
            Assert.That(audio.CurrentMusicSource.loop, Is.True);
            Assert.That(audio.CurrentMusicSource.volume, Is.EqualTo(audio.MusicVolume).Within(1e-4f));
        }

        [Test]
        public void CrossfadeSwapsTracksLinearly()
        {
            audio.PlayMusic(a, 0f);
            var first = audio.CurrentMusicSource;
            audio.PlayMusic(b, 1f);
            var second = audio.CurrentMusicSource;
            Assert.That(second, Is.Not.SameAs(first));
            audio.Tick(0.5f);
            Assert.That(audio.IsFading, Is.True);
            Assert.That(first.volume, Is.EqualTo(audio.MusicVolume * 0.5f).Within(1e-4f));
            Assert.That(second.volume, Is.EqualTo(audio.MusicVolume * 0.5f).Within(1e-4f));
            audio.Tick(0.6f);
            Assert.That(audio.IsFading, Is.False);
            Assert.That(first.isPlaying, Is.False);
            Assert.That(second.isPlaying, Is.True);
            Assert.That(second.volume, Is.EqualTo(audio.MusicVolume).Within(1e-4f));
            Assert.That(audio.CurrentMusic, Is.SameAs(b));
        }

        [Test]
        public void KeepPositionStartsTheNewTrackWhereTheOldOneWas()
        {
            audio.PlayMusic(a, 0f);
            audio.CurrentMusicSource.timeSamples = 88200;
            audio.PlayMusic(b, 1f, keepPosition: true);
            Assert.That(audio.CurrentMusicSource.timeSamples, Is.InRange(88200, 88200 + 4410));
        }

        [Test]
        public void RequestingTheCurrentTrackDoesNotRestartIt()
        {
            audio.PlayMusic(a, 0f);
            var source = audio.CurrentMusicSource;
            source.timeSamples = 44100;
            audio.PlayMusic(a, 1f);
            Assert.That(audio.CurrentMusicSource, Is.SameAs(source));
            Assert.That(audio.IsFading, Is.False);
            Assert.That(source.timeSamples, Is.GreaterThanOrEqualTo(44100));
        }

        [Test]
        public void ChannelVolumesAndDuckApply()
        {
            audio.PlayMusic(a, 0f);
            audio.PlayAmbience(amb, 0f);
            audio.MusicVolume = 0.8f;
            audio.AmbienceVolume = 0.4f;
            audio.SfxVolume = 0.6f;
            audio.MusicDuck = 0.5f;
            audio.Tick(0f);
            Assert.That(audio.CurrentMusicSource.volume, Is.EqualTo(0.4f).Within(1e-4f));
            Assert.That(audio.AmbienceSource.volume, Is.EqualTo(0.2f).Within(1e-4f));
            Assert.That(audio.SfxSource.volume, Is.EqualTo(0.6f).Within(1e-4f));
        }

        [Test]
        public void DisablingMidFadeFinishesTheFade()
        {
            audio.PlayMusic(a, 0f);
            var first = audio.CurrentMusicSource;
            audio.PlayMusic(b, 2f);
            audio.enabled = false;
            Assert.That(audio.IsFading, Is.False);
            Assert.That(first.isPlaying, Is.False);
            Assert.That(audio.CurrentMusicSource.volume, Is.EqualTo(audio.MusicVolume).Within(1e-4f));
        }

        // UI03-SILENCE: the plaza's music enters from silence on the recovery.
        [Test]
        public void FirstMusicWithAFadeEntersFromSilence()
        {
            audio.PlayMusic(a, 2f);
            Assert.That(audio.CurrentMusicSource.isPlaying, Is.True);
            Assert.That(audio.CurrentMusicSource.volume, Is.EqualTo(0f).Within(1e-4f));
            audio.Tick(1f);
            Assert.That(audio.CurrentMusicSource.volume, Is.EqualTo(audio.MusicVolume * 0.5f).Within(1e-4f));
            audio.Tick(1.1f);
            Assert.That(audio.CurrentMusicSource.volume, Is.EqualTo(audio.MusicVolume).Within(1e-4f));
        }

        [Test]
        public void AmbienceFadesIn()
        {
            audio.PlayAmbience(amb, 2f);
            Assert.That(audio.AmbienceSource.isPlaying, Is.True);
            Assert.That(audio.AmbienceSource.loop, Is.True);
            audio.Tick(1f);
            Assert.That(audio.AmbienceSource.volume, Is.EqualTo(audio.AmbienceVolume * 0.5f).Within(1e-4f));
        }

        [Test]
        public void AmbienceCrossfadesInPlace()
        {
            audio.PlayAmbience(amb, 0f);
            var first = audio.AmbienceSource;
            first.timeSamples = 44100;
            audio.PlayAmbience(b, 2f, keepPosition: true);
            Assert.That(audio.AmbienceSource, Is.Not.SameAs(first));
            Assert.That(audio.AmbienceSource.timeSamples, Is.InRange(44100, 44100 + 4410));
            audio.Tick(1f);
            Assert.That(first.volume, Is.EqualTo(audio.AmbienceVolume * 0.5f).Within(1e-4f));
            audio.Tick(1.1f);
            Assert.That(audio.IsAmbienceFading, Is.False);
            Assert.That(first.isPlaying, Is.False);
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(b));
        }

        [Test]
        public void MusicAndAmbienceIgnoreListenerPauseButEffectsDoNot()
        {
            Assert.That(audio.CurrentMusicSource.ignoreListenerPause, Is.True);
            Assert.That(audio.AmbienceSource.ignoreListenerPause, Is.True);
            Assert.That(audio.SfxSource.ignoreListenerPause, Is.False);
        }

        [Test]
        public void EffectsAreCountedAndNullIsSafe()
        {
            audio.PlaySfx(sfx);
            Assert.That(audio.LastSfx, Is.SameAs(sfx));
            Assert.That(audio.SfxPlayCount, Is.EqualTo(1));
            Assert.DoesNotThrow(() => audio.PlaySfx(null));
            Assert.DoesNotThrow(() => audio.PlayMusic(null, 1f));
            Assert.That(audio.SfxPlayCount, Is.EqualTo(1));
        }
    }
}

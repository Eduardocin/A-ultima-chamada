using NUnit.Framework;
using UltimaChamada.Audio;
using UnityEngine;

namespace UltimaChamada.Tests
{
    // UI08-VOLUME: the player's volumes multiply the scene's, stay within 0–1 and survive a reload.
    public class AudioPreferencesTests
    {
        private float savedMusic, savedSounds;
        private bool hadMusic, hadSounds;

        [SetUp]
        public void Save()
        {
            hadMusic = PlayerPrefs.HasKey(AudioPreferences.MusicKey);
            hadSounds = PlayerPrefs.HasKey(AudioPreferences.SoundsKey);
            savedMusic = PlayerPrefs.GetFloat(AudioPreferences.MusicKey, 1f);
            savedSounds = PlayerPrefs.GetFloat(AudioPreferences.SoundsKey, 1f);
            AudioPreferences.Reload();
        }

        [TearDown]
        public void Restore()
        {
            if (hadMusic) PlayerPrefs.SetFloat(AudioPreferences.MusicKey, savedMusic); else PlayerPrefs.DeleteKey(AudioPreferences.MusicKey);
            if (hadSounds) PlayerPrefs.SetFloat(AudioPreferences.SoundsKey, savedSounds); else PlayerPrefs.DeleteKey(AudioPreferences.SoundsKey);
            PlayerPrefs.Save();
            AudioPreferences.Reload();
        }

        [Test]
        public void EffectiveVolumeMultipliesSceneTimesPlayerTimesDuck()
        {
            Assert.That(AudioPreferences.Effective(0.7f, 0.5f), Is.EqualTo(0.35f).Within(0.0001f));
            Assert.That(AudioPreferences.Effective(0.7f, 0.5f, 0.5f), Is.EqualTo(0.175f).Within(0.0001f));
            Assert.That(AudioPreferences.Effective(2f, -1f), Is.Zero, "Out-of-range inputs are clamped.");
        }

        [Test]
        public void ValuesAreClampedAndSurviveAReload()
        {
            AudioPreferences.Music = 1.7f;
            AudioPreferences.Sounds = 0.3f;
            Assert.That(AudioPreferences.Music, Is.EqualTo(1f));
            AudioPreferences.Reload();
            Assert.That(AudioPreferences.Music, Is.EqualTo(1f));
            Assert.That(AudioPreferences.Sounds, Is.EqualTo(0.3f).Within(0.0001f));
        }

        [Test]
        public void WithoutAPreferenceTheVolumeIsFull()
        {
            PlayerPrefs.DeleteKey(AudioPreferences.MusicKey);
            AudioPreferences.Reload();
            Assert.That(AudioPreferences.Music, Is.EqualTo(1f));
        }

        [Test]
        public void ChangingAVolumeNotifiesOnce()
        {
            var calls = 0;
            void Count() => calls++;
            AudioPreferences.Changed += Count;
            try
            {
                AudioPreferences.Sounds = 0.4f;
                AudioPreferences.Sounds = 0.4f;
                Assert.That(calls, Is.EqualTo(1), "Setting the same value again is not a change.");
            }
            finally
            {
                AudioPreferences.Changed -= Count;
            }
        }
    }
}

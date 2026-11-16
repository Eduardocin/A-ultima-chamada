using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // UI06-TOWER / UI06-THEME (S5-MA-02): the Tower's own audio files, wired as Ui04Setup.ConfigureTower does,
    // before the Tower scene and the final memory exist.
    public class Ui06TowerTests
    {
        private const string Audio = "Assets/Audio/";
        private readonly List<Object> owned = new List<Object>();
        private InvestigationState state;
        private ClueData finalClue, musicClue;
        private MemoryData final, music;
        private AudioManager audio;
        private AudioClip theme, wind, windWithCity;

        [SetUp]
        public void SetUp()
        {
            var stateObject = new GameObject("State");
            owned.Add(stateObject);
            state = stateObject.AddComponent<InvestigationState>();
            finalClue = Clue("tower_photo", "Fotografia");
            musicClue = Clue("fragment_music", "Partitura rasgada");
            final = Memory("final", "Final", "helena", finalClue);
            music = Memory("music", "Música", "dona_marta", musicClue);
            audio = AudioManagerTests.Create(owned);
            theme = Load("Music/MUS_final");
            wind = Load("Ambience/AMB_tower");
            windWithCity = Load("Ambience/AMB_tower_recovered");
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        private ClueData Clue(string id, string title)
        {
            var clue = ScriptableObject.CreateInstance<ClueData>();
            owned.Add(clue);
            clue.Initialize(id, title, "");
            return clue;
        }

        private MemoryData Memory(string id, string title, string owner, ClueData clue)
        {
            var memory = ScriptableObject.CreateInstance<MemoryData>();
            owned.Add(memory);
            memory.Initialize(id, title, owner, new[] { clue });
            return memory;
        }

        private static AudioClip Load(string path)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Audio + path + ".wav");
            Assert.That(clip, Is.Not.Null, "Missing placeholder " + path + " (generate_placeholder_sfx.py tower).");
            return clip;
        }

        private void Music(MemoryPresentation presentation = null)
        {
            var host = new GameObject("TowerAudio");
            owned.Add(host);
            host.SetActive(false);
            var component = host.AddComponent<PlazaMusic>();
            component.Configure(state, final, audio, null, theme, wind, windWithCity, 4f);
            if (presentation != null) component.WaitFor(presentation);
            host.SetActive(true);
        }

        private void Recover(MemoryData memory, ClueData clue, string owner)
        {
            state.DiscoverMemory(memory);
            state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory, owner), Is.True);
        }

        [UnityTest]
        public IEnumerator TheTowerStartsWithTheWindAndTheThemeEntersWithTheFinalMemory()
        {
            Music();
            yield return null;
            Assert.That(audio.CurrentMusic, Is.Null, "Decision 2: the Tower starts without music.");
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(wind));
            Recover(final, finalClue, "helena");
            Assert.That(audio.CurrentMusic, Is.SameAs(theme));
            Assert.That(audio.CurrentMusicSource.volume, Is.LessThan(audio.MusicVolume * 0.1f), "The theme fades in.");
            audio.Tick(2f);
            Assert.That(audio.CurrentMusicSource.volume, Is.EqualTo(audio.MusicVolume * 0.5f).Within(0.05f));
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(windWithCity), "The city below comes back.");
        }

        [UnityTest]
        public IEnumerator AnEarlierMemoryDoesNotStartTheTheme()
        {
            Music();
            yield return null;
            Recover(music, musicClue, "dona_marta");
            Assert.That(audio.CurrentMusic, Is.Null);
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(wind));
        }

        [UnityTest]
        public IEnumerator WithAVideoTheThemeWaitsForIt()
        {
            var interlude = Ui04Rig.Interlude(owned, new Behaviour[0], audio);
            var host = new GameObject("Presentation");
            owned.Add(host);
            host.SetActive(false);
            var presentation = host.AddComponent<MemoryPresentation>();
            presentation.Configure(state, final, null, interlude, Ui04Rig.Clip());
            host.SetActive(true);
            Music(presentation);
            yield return null;

            Recover(final, finalClue, "helena");
            yield return null;
            Assert.That(interlude.IsPlaying, Is.True);
            Assert.That(audio.CurrentMusic, Is.Null, "The theme waits for the video.");
            interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            Assert.That(interlude.IsPlaying, Is.False);
            Assert.That(audio.CurrentMusic, Is.SameAs(theme));
        }

        // UI06-THEME: 16 bars of 3/4 at 80 BPM, so the loop closes on a bar line, and no clipping.
        [Test]
        public void TheThemeLoopsOnWholeBarsWithoutClipping()
        {
            const float bar = 3f * 60f / 80f;
            Assert.That(theme.length / bar, Is.EqualTo(16f).Within(0.01f));
            var samples = new float[theme.samples * theme.channels];
            Assert.That(theme.GetData(samples, 0), Is.True, "The theme must be readable PCM (Ui04Setup import).");
            var peak = 0f;
            foreach (var sample in samples) peak = Mathf.Max(peak, Mathf.Abs(sample));
            Assert.That(peak, Is.GreaterThan(0.3f).And.LessThan(1f));
        }
    }
}

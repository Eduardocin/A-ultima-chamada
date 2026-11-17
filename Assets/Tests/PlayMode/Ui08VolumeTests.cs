#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // UI08 on the real scenes (Ui04Setup): volume sliders in the pause and the title, and the title music.
    public class Ui08VolumeTests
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
            AudioPreferences.Music = 1f;
            AudioPreferences.Sounds = 1f;
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            if (hadMusic) PlayerPrefs.SetFloat(AudioPreferences.MusicKey, savedMusic); else PlayerPrefs.DeleteKey(AudioPreferences.MusicKey);
            if (hadSounds) PlayerPrefs.SetFloat(AudioPreferences.SoundsKey, savedSounds); else PlayerPrefs.DeleteKey(AudioPreferences.SoundsKey);
            PlayerPrefs.Save();
            AudioPreferences.Reload();
            Time.timeScale = 1f;
            AudioListener.pause = false;
            var loaded = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt).ToList();
            foreach (var each in loaded)
                if (each.isLoaded) foreach (var root in each.GetRootGameObjects()) root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("UI08 test cleanup " + Time.frameCount));
            foreach (var each in loaded)
                if (each.isLoaded) yield return SceneManager.UnloadSceneAsync(each);
        }

        private static IEnumerator Load(string path)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
        }

        private static T One<T>() where T : Object
        {
            var found = Object.FindObjectsByType<T>(FindObjectsInactive.Include);
            Assert.That(found.Length, Is.EqualTo(1), typeof(T).Name);
            return found[0];
        }

        private static VolumeSlider Slider(AudioPreferences.Channel channel)
            => Object.FindObjectsByType<VolumeSlider>(FindObjectsInactive.Include).Single(s => s.Channel == channel);

        [UnityTest]
        public IEnumerator ThePauseSliderLowersTheMusicAndTheChoiceCarriesToTheNextScene()
        {
            yield return Load("Assets/Scenes/Cafeteria.unity");
            var audio = One<AudioManager>();
            audio.PlayMusic(AudioClip.Create("probe", 44100, 1, 44100, false), 0f);
            One<PauseMenu>().Pause();
            yield return null;
            var full = audio.CurrentMusicSource.volume;
            Assert.That(full, Is.GreaterThan(0f));
            Slider(AudioPreferences.Channel.Music).Slider.value = 0.5f;
            Assert.That(AudioPreferences.Music, Is.EqualTo(0.5f).Within(0.001f));
            audio.Tick(0f);
            Assert.That(audio.CurrentMusicSource.volume, Is.EqualTo(full * 0.5f).Within(0.01f));
            One<PauseMenu>().Resume();

            yield return Load("Assets/Scenes/PlazaTerrainV2Prototype.unity");
            One<PauseMenu>().Pause(); // the sliders live in the pause panel and sync when it opens
            yield return null;
            Assert.That(Slider(AudioPreferences.Channel.Music).Slider.value, Is.EqualTo(0.5f).Within(0.001f),
                "The pause slider in the next scene shows the saved choice.");
        }

        [UnityTest]
        public IEnumerator TheSoundsSliderLowersTheAmbienceAndEffects()
        {
            yield return Load("Assets/Scenes/PlazaTerrainV2Prototype.unity");
            var audio = One<AudioManager>();
            yield return null;
            var wind = audio.AmbienceSource.volume;
            One<PauseMenu>().Pause();
            yield return null;
            Slider(AudioPreferences.Channel.Sounds).Slider.value = 0.2f;
            audio.Tick(10f); // let the opening ambience fade finish
            Assert.That(audio.SfxSource.volume, Is.EqualTo(0.2f).Within(0.01f));
            Assert.That(audio.AmbienceSource.volume, Is.LessThan(wind + 0.0001f));
            Assert.That(audio.AmbienceSource.volume, Is.EqualTo(audio.AmbienceVolume * 0.2f * audio.MusicDuck).Within(0.01f),
                "Scene volume × player volume × the pause's lowering.");
        }

        [UnityTest]
        public IEnumerator TheTitlePlaysItsMusicAndOpensTheOptions()
        {
            yield return Load("Assets/Scenes/Title.unity");
            var audio = One<AudioManager>();
            Assert.That(audio.CurrentMusic.name, Is.EqualTo("MUS_plaza_base"));
            var options = One<OptionsPanel>();
            Assert.That(options.IsOpen, Is.False);
            options.Open();
            Assert.That(options.IsOpen, Is.True);
            Assert.That(EventSystem.current.currentSelectedGameObject.GetComponent<VolumeSlider>(), Is.Not.Null,
                "Opening selects the first slider for the keyboard.");
            options.Close();
            Assert.That(EventSystem.current.currentSelectedGameObject.name, Is.EqualTo("Options"));
        }

        [UnityTest]
        public IEnumerator PlayingLowersTheMenuMusicUnderTheIntro()
        {
            yield return Load("Assets/Scenes/Title.unity");
            var audio = One<AudioManager>();
            One<TitleMenu>().Play();
            Assert.That(One<VideoInterlude>().IsPlaying, Is.True);
            Assert.That(audio.MusicDuck, Is.Zero, "The menu music gives way to the intro video.");
            One<VideoInterlude>().Skip();
            yield return Ui04Rig.Until(() => SceneManager.GetActiveScene().name == "PlazaTerrainV2Prototype", 30f);
        }
    }
}
#endif

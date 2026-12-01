#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.Video;

namespace UltimaChamada.Tests
{
    // UI10-VOLUME: the sound inside a video follows the player's Music volume.
    public class Ui10VideoVolumeTests
    {
        private readonly List<Object> owned = new List<Object>();
        private float saved;
        private bool had;

        [SetUp]
        public void Save()
        {
            had = PlayerPrefs.HasKey(AudioPreferences.MusicKey);
            saved = PlayerPrefs.GetFloat(AudioPreferences.MusicKey, 1f);
        }

        [TearDown]
        public void Restore()
        {
            Time.timeScale = 1f;
            foreach (var each in owned) if (each != null) Object.DestroyImmediate(each);
            owned.Clear();
            if (had) PlayerPrefs.SetFloat(AudioPreferences.MusicKey, saved); else PlayerPrefs.DeleteKey(AudioPreferences.MusicKey);
            PlayerPrefs.Save();
            AudioPreferences.Reload();
        }

        private VideoPlayer Play(string path, out VideoInterlude interlude)
        {
            var clip = AssetDatabase.LoadAssetAtPath<VideoClip>(path);
            Assert.That(clip, Is.Not.Null, path);
            interlude = Ui04Rig.Interlude(owned, new Behaviour[0], null);
            interlude.Play(clip, null);
            return interlude.GetComponent<VideoPlayer>();
        }

        private const string Memory = "Assets/Video/VID_memory_friendship.webm";

        [UnityTest]
        public IEnumerator TheVideoUsesTheMusicVolumeWhilePlaying([Values(0.3f, 0f, 1f)] float volume)
        {
            AudioPreferences.Music = volume;
            var player = Play(Memory, out var interlude);
            Assert.That(player.canSetDirectAudioVolume, Is.True);
            yield return Ui04Rig.Until(() => player.isPlaying && player.frame > 2, 8f);
            Assert.That(interlude.IsPlaying, Is.True);
            Assert.That(player.frame, Is.GreaterThan(2), "The clip decodes.");
            Assert.That(player.audioTrackCount, Is.EqualTo((ushort)1));
            Assert.That(player.GetDirectAudioVolume(0), Is.EqualTo(volume).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator TheNextVideoUsesTheNewVolume()
        {
            AudioPreferences.Music = 0.3f;
            var player = Play(Memory, out var interlude);
            interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            AudioPreferences.Music = 0.8f;
            interlude.Play(player.clip, null);
            // Unity reports 0 until the clip is prepared, so read it while it plays.
            yield return Ui04Rig.Until(() => player.isPlaying && player.frame > 2, 8f);
            Assert.That(player.frame, Is.GreaterThan(2));
            Assert.That(player.GetDirectAudioVolume(0), Is.EqualTo(0.8f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator AVideoWithoutSoundStillPlays()
        {
            AudioPreferences.Music = 0.3f;
            var player = Play(Ui04Rig.ShortVideo, out _);
            yield return Ui04Rig.Until(() => player.frame > 2, 8f);
            Assert.That(player.frame, Is.GreaterThan(2));
            Assert.That(player.audioTrackCount, Is.EqualTo((ushort)0));
            LogAssert.NoUnexpectedReceived();
        }

        // The spec counts on Options staying out of reach while a video plays: a click there must not land on it.
        [UnityTest]
        public IEnumerator AClickOnOptionsDuringTheIntroDoesNotReachIt()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Title.unity",
                new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
            yield return null;
            var options = Object.FindAnyObjectByType<OptionsPanel>();
            var button = (UnityEngine.UI.Button)new SerializedObject(options).FindProperty("openButton").objectReferenceValue;
            var events = UnityEngine.EventSystems.EventSystem.current;
            var pointer = new UnityEngine.EventSystems.PointerEventData(events)
                { position = RectTransformUtility.WorldToScreenPoint(null, button.transform.position) };
            var hits = new List<UnityEngine.EventSystems.RaycastResult>();
            events.RaycastAll(pointer, hits);
            Assert.That(hits.Count, Is.GreaterThan(0));
            Assert.That(hits[0].gameObject.transform.IsChildOf(button.transform), Is.True, "Before the video the click reaches it.");
            Object.FindAnyObjectByType<TitleMenu>().Play();
            yield return null;
            hits.Clear();
            events.RaycastAll(pointer, hits);
            var interlude = Object.FindAnyObjectByType<VideoInterlude>();
            Assert.That(interlude.IsPlaying, Is.True);
            Assert.That(hits.Count == 0 || !hits[0].gameObject.transform.IsChildOf(button.transform), Is.True,
                "The video covers the button.");
            Assert.That(events.currentSelectedGameObject, Is.Null);
            foreach (var root in button.gameObject.scene.GetRootGameObjects()) root.SetActive(false);
        }
    }
}
#endif

#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.Video;

namespace UltimaChamada.Tests
{
    internal static class Ui04Rig
    {
        public const string ShortVideo = "Assets/Tests/Fixtures/VID_test.webm"; // UI10: 4 s, silent

        public static VideoClip Clip() => AssetDatabase.LoadAssetAtPath<VideoClip>(ShortVideo);

        public static VideoInterlude Interlude(List<Object> owned, Behaviour[] input, AudioManager audio,
            params UnityEngine.InputSystem.InputActionReference[] skip)
        {
            var host = new GameObject("Video", typeof(RectTransform), typeof(Canvas));
            owned.Add(host);
            host.SetActive(false);
            var root = new GameObject("Screen", typeof(RectTransform));
            root.transform.SetParent(host.transform, false);
            var raw = root.AddComponent<RawImage>();
            var player = host.AddComponent<VideoPlayer>();
            var interlude = host.AddComponent<VideoInterlude>();
            interlude.Configure(player, raw, root, skip, input, audio);
            host.SetActive(true);
            return interlude;
        }

        public static IEnumerator Until(System.Func<bool> condition, float seconds)
        {
            for (var t = 0f; t < seconds && !condition(); t += Time.unscaledDeltaTime) yield return null;
        }
    }

    // UI04-VIDEO: the interlude freezes the game, skips on E/Esc after the input flush and always finishes.
    public class VideoInterludeTests : Ui03KeyboardFixture
    {
        private VideoInterlude interlude;
        private PauseMenu pause;
        private int finished;

        [SetUp]
        public void CreateInterlude()
        {
            finished = 0;
            interlude = Ui04Rig.Interlude(owned, new Behaviour[] { router, scene.Interaction }, audio,
                Action("Interact"), Action("Cancel"));
            var host = new GameObject("Pause");
            owned.Add(host);
            host.SetActive(false);
            pause = host.AddComponent<PauseMenu>();
            pause.Configure(Action("Cancel"), scene.Controller, new Behaviour[] { router, scene.Interaction }, audio, null, null, null);
            pause.ConfigureFlow(interlude, null, "");
            host.SetActive(true);
        }

        private void Done() => finished++;

        [Test]
        public void WithoutAClipItFinishesAtOnce()
        {
            interlude.Play(null, Done);
            Assert.That(finished, Is.EqualTo(1));
            Assert.That(interlude.IsPlaying, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [Test]
        public void PlayingFreezesTheGameAndSilencesTheMusic()
        {
            interlude.Play(Ui04Rig.Clip(), Done);
            Assert.That(interlude.IsPlaying, Is.True);
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(router.enabled, Is.False);
            Assert.That(scene.Interaction.enabled, Is.False);
            Assert.That(audio.MusicDuck, Is.Zero);
            Assert.That(finished, Is.Zero);
        }

        // BUG-021: the project's videos share one size, so a texture of another size stands in for the previous clip's.
        [Test]
        public void TheTextureFollowsTheClipSize()
        {
            var clip = Ui04Rig.Clip();
            var field = typeof(VideoInterlude).GetField("target",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var old = new RenderTexture((int)clip.width / 2, (int)clip.height / 2, 0);
            owned.Add(old);
            field.SetValue(interlude, old);
            interlude.Play(clip, Done);
            var texture = interlude.GetComponent<UnityEngine.Video.VideoPlayer>().targetTexture;
            Assert.That(texture.width, Is.EqualTo((int)clip.width));
            Assert.That(texture.height, Is.EqualTo((int)clip.height));
        }

        [Test]
        public void EscSkipsWithoutOpeningThePause()
        {
            interlude.Play(Ui04Rig.Clip(), Done);
            Esc();
            Assert.That(interlude.IsPlaying, Is.False);
            Assert.That(finished, Is.EqualTo(1));
            Assert.That(pause.IsPaused, Is.False, "The Esc that skipped must not pause.");
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(router.enabled, Is.True);
            Assert.That(audio.MusicDuck, Is.EqualTo(1f));
            Esc();
            Assert.That(pause.IsPaused, Is.True, "Esc pauses again once the video is over.");
        }

        [Test]
        public void TheEThatSkipsDoesNotInteract()
        {
            interlude.Play(Ui04Rig.Clip(), Done);
            scene.Refresh();
            E();
            Assert.That(finished, Is.EqualTo(1));
            Assert.That(scene.Controller.IsOpen, Is.False);
            scene.Refresh();
            E();
            Assert.That(scene.Controller.IsOpen, Is.True, "Interaction works again after the video.");
        }

        [Test]
        public void PlayingAgainWhilePlayingSkipsTheSecondVideo()
        {
            interlude.Play(Ui04Rig.Clip(), Done);
            var second = 0;
            interlude.Play(Ui04Rig.Clip(), () => second++);
            Assert.That(second, Is.EqualTo(1));
            Assert.That(interlude.PlayCount, Is.EqualTo(1));
        }
    }

    // UI04-VIDEO: a video that is never skipped ends by itself.
    public class VideoInterludeEndTests
    {
        private readonly List<Object> owned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        [UnityTest]
        public IEnumerator TheVideoEndsOnItsOwn()
        {
            var interlude = Ui04Rig.Interlude(owned, new Behaviour[0], null);
            var finished = 0;
            var clip = Ui04Rig.Clip();
            Assert.That(clip, Is.Not.Null, Ui04Rig.ShortVideo);
            interlude.Play(clip, () => finished++);
            Assert.That(interlude.IsPlaying, Is.True);
            yield return Ui04Rig.Until(() => finished > 0, 9f);
            Assert.That(finished, Is.EqualTo(1));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }
    }

    // UI04-VIDEO (decision 8): the reward waits for the dialogue to close and the memory video to end.
    public class MemoryPresentationTests
    {
        private readonly List<Object> owned = new List<Object>();
        private InvestigationState state;
        private MemoryData memory;
        private ClueData photo;
        private DialogueController dialogue;
        private DialogueData lines;
        private AudioManager audio;

        [SetUp]
        public void SetUp()
        {
            var stateObject = new GameObject("State");
            owned.Add(stateObject);
            state = stateObject.AddComponent<InvestigationState>();
            photo = ScriptableObject.CreateInstance<ClueData>();
            owned.Add(photo);
            photo.Initialize("photo", "Fotografia", "");
            memory = ScriptableObject.CreateInstance<MemoryData>();
            owned.Add(memory);
            memory.Initialize("friendship", "Amizade", "caio", new[] { photo });
            var dialogueObject = new GameObject("Dialogue");
            owned.Add(dialogueObject);
            dialogue = dialogueObject.AddComponent<DialogueController>();
            lines = ScriptableObject.CreateInstance<DialogueData>();
            owned.Add(lines);
            lines.Initialize("Caio", new[] { "Lembro." });
            audio = AudioManagerTests.Create(owned);
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        private MemoryPresentation Create(VideoInterlude interlude, VideoClip clip)
        {
            var host = new GameObject("Presentation");
            owned.Add(host);
            host.SetActive(false);
            var presentation = host.AddComponent<MemoryPresentation>();
            presentation.Configure(state, memory, dialogue, interlude, clip);
            host.SetActive(true);
            return presentation;
        }

        // As in the game: the recovery happens right after the recovery dialogue opens.
        private void RecoverInDialogue()
        {
            Assert.That(dialogue.TryOpen(lines), Is.True);
            state.DiscoverMemory(memory);
            state.DiscoverClue(photo);
            Assert.That(state.TryReconstruct(memory, "caio"), Is.True);
        }

        [Test]
        public void WaitsForTheDialogueToClose()
        {
            var presentation = Create(null, null);
            var presented = 0;
            presentation.Presented += _ => presented++;
            RecoverInDialogue();
            Assert.That(presented, Is.Zero);
            Assert.That(presentation.IsPending, Is.True);
            Assert.That(state.IsPresented(memory), Is.False);
            dialogue.Close();
            Assert.That(presented, Is.EqualTo(1));
            Assert.That(presentation.IsPresented(memory), Is.True);
            Assert.That(state.IsPresented(memory), Is.True);
        }

        [UnityTest]
        public IEnumerator ThenWaitsForTheVideo()
        {
            var interlude = Ui04Rig.Interlude(owned, new Behaviour[0], audio);
            var presentation = Create(interlude, Ui04Rig.Clip());
            var presented = 0;
            presentation.Presented += _ => presented++;
            RecoverInDialogue();
            dialogue.Close();
            Assert.That(interlude.IsPlaying, Is.True);
            Assert.That(state.IsPresented(memory), Is.False);
            Assert.That(presented, Is.Zero);
            interlude.Skip();
            yield return Ui04Rig.Until(() => presented > 0, 2f);
            Assert.That(presented, Is.EqualTo(1));
            Assert.That(state.IsPresented(memory), Is.True);
        }

        [Test]
        public void AlreadyRecoveredCountsAsPresentedWithoutTheVideo()
        {
            state.DiscoverMemory(memory);
            state.DiscoverClue(photo);
            state.TryReconstruct(memory, "caio");
            var interlude = Ui04Rig.Interlude(owned, new Behaviour[0], audio);
            var presentation = Create(interlude, Ui04Rig.Clip());
            Assert.That(presentation.IsPresented(memory), Is.True);
            Assert.That(interlude.PlayCount, Is.Zero);
            Assert.That(state.IsPresented(memory), Is.True);
        }

        [UnityTest]
        public IEnumerator PlazaMusicAndBellWaitForThePresentation()
        {
            var presentation = Create(null, null);
            var musicHost = new GameObject("Music");
            owned.Add(musicHost);
            musicHost.SetActive(false);
            var music = musicHost.AddComponent<PlazaMusic>();
            var layered = AudioManagerTests.Clip(owned, "layered");
            music.Configure(state, memory, audio, null, layered, AudioManagerTests.Clip(owned, "wind"),
                AudioManagerTests.Clip(owned, "fountain"), 4f);
            music.WaitFor(presentation);
            var bell = AudioManagerTests.Clip(owned, "bell", 1);
            var sfx = musicHost.AddComponent<InvestigationSfx>();
            sfx.Configure(state, audio.SfxSource, null, null, bell);
            sfx.WaitFor(presentation);
            musicHost.SetActive(true);
            yield return null;
            RecoverInDialogue();
            Assert.That(audio.CurrentMusic, Is.Null, "No music while the dialogue is open.");
            Assert.That(sfx.PlayCount, Is.Zero, "No bell while the dialogue is open.");
            dialogue.Close();
            Assert.That(audio.CurrentMusic, Is.SameAs(layered));
            Assert.That(sfx.LastPlayed, Is.SameAs(bell));
        }
    }

    // UI04-FADE
    public class SceneFaderTests
    {
        private readonly List<Object> owned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        private SceneFader Create(Behaviour[] input, out CanvasGroup curtain)
        {
            var host = new GameObject("Fader", typeof(RectTransform), typeof(Canvas));
            owned.Add(host);
            host.SetActive(false);
            curtain = host.AddComponent<CanvasGroup>();
            var fader = host.AddComponent<SceneFader>();
            fader.Configure(curtain, 0.2f, input, null);
            host.SetActive(true);
            return fader;
        }

        [UnityTest]
        public IEnumerator TheSceneOpensBlackAndClears()
        {
            Create(new Behaviour[0], out var curtain);
            yield return null;
            Assert.That(curtain.alpha, Is.GreaterThan(0.5f));
            yield return Ui04Rig.Until(() => curtain.alpha <= 0f, 2f);
            Assert.That(curtain.alpha, Is.Zero);
            Assert.That(curtain.blocksRaycasts, Is.False);
        }

        [UnityTest]
        public IEnumerator LeavingDarkensAndDisablesTheInput()
        {
            var input = new GameObject("Input");
            owned.Add(input);
            var behaviour = input.AddComponent<PlazaMusic>();
            var fader = Create(new Behaviour[] { behaviour }, out var curtain);
            yield return Ui04Rig.Until(() => curtain.alpha <= 0f, 2f);
            LogAssert.Expect(LogType.Error, "SceneFader: scene not in the build: Scene that does not exist");
            fader.FadeTo("Scene that does not exist");
            Assert.That(fader.IsLeaving, Is.False, "A scene missing from the build must not black the screen out.");
            Assert.That(behaviour.enabled, Is.True);
            fader.FadeTo("CafeteriaEmBreve");
            Assert.That(fader.IsLeaving, Is.True);
            Assert.That(behaviour.enabled, Is.False);
            Assert.That(curtain.blocksRaycasts, Is.True);
            fader.FadeTo("Title");
            Assert.That(fader.PendingScene, Is.EqualTo("CafeteriaEmBreve"), "A second request is ignored.");
            yield return Ui04Rig.Until(() => SceneManager.GetActiveScene().name == "CafeteriaEmBreve", 5f);
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("CafeteriaEmBreve"));
        }
    }
}
#endif

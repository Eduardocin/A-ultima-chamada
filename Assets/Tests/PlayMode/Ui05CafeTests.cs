using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // UI05-MUSIC (S4-MA-02) and UI05-HUD (S4-MA-04) with the Cafeteria's own audio files and test data,
    // before the Cafeteria scene exists.
    public class Ui05CafeTests
    {
        private const string Audio = "Assets/Audio/";
        private readonly List<Object> owned = new List<Object>();
        private InvestigationState state;
        private ClueData sheet, friendshipClue;
        private MemoryData friendship, music;
        private AudioManager audio;
        private AudioClip gramophone, room, roomWithRecord;

        [SetUp]
        public void SetUp()
        {
            var stateObject = new GameObject("State");
            owned.Add(stateObject);
            state = stateObject.AddComponent<InvestigationState>();
            sheet = ScriptableObject.CreateInstance<ClueData>();
            owned.Add(sheet);
            sheet.Initialize("fragment_music", "Partitura rasgada", "");
            friendshipClue = ScriptableObject.CreateInstance<ClueData>();
            owned.Add(friendshipClue);
            friendshipClue.Initialize("photo", "Fotografia", "");
            music = ScriptableObject.CreateInstance<MemoryData>();
            owned.Add(music);
            music.Initialize("music", "Música", "dona_marta", new[] { sheet });
            friendship = ScriptableObject.CreateInstance<MemoryData>();
            owned.Add(friendship);
            friendship.Initialize("friendship", "Amizade", "caio", new[] { friendshipClue });
            audio = AudioManagerTests.Create(owned);
            gramophone = Load("Music/MUS_cafe_gramophone");
            room = Load("Ambience/AMB_cafe");
            roomWithRecord = Load("Ambience/AMB_cafe_recovered");
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        private static AudioClip Load(string path)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Audio + path + ".wav");
            Assert.That(clip, Is.Not.Null, "Missing placeholder " + path + " (generate_placeholder_sfx.py cafe).");
            return clip;
        }

        // As Ui04Setup wires the Cafeteria: no base track, the gramophone as the recovered music.
        private PlazaMusic Music(MemoryPresentation presentation = null)
        {
            var host = new GameObject("CafeAudio");
            owned.Add(host);
            host.SetActive(false);
            var component = host.AddComponent<PlazaMusic>();
            component.Configure(state, music, audio, null, gramophone, room, roomWithRecord, 4f);
            if (presentation != null) component.WaitFor(presentation);
            host.SetActive(true);
            return component;
        }

        private void RecoverMusic()
        {
            state.DiscoverMemory(music);
            state.DiscoverClue(sheet);
            Assert.That(state.TryReconstruct(music, "dona_marta"), Is.True);
        }

        [UnityTest]
        public IEnumerator TheCafeStartsQuietAndTheGramophoneEntersWithTheMemory()
        {
            Music();
            yield return null;
            Assert.That(audio.CurrentMusic, Is.Null, "Decision 6: no music before the memory.");
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(room));
            RecoverMusic();
            Assert.That(audio.CurrentMusic, Is.SameAs(gramophone));
            // Fading in from silence shows in the volume (IsFading only tracks a crossfade from another track).
            Assert.That(audio.CurrentMusicSource.volume, Is.LessThan(audio.MusicVolume * 0.1f), "The gramophone fades in.");
            audio.Tick(2f);
            Assert.That(audio.CurrentMusicSource.volume, Is.EqualTo(audio.MusicVolume * 0.5f).Within(0.05f));
            Assert.That(audio.AmbienceSource.clip, Is.SameAs(roomWithRecord));
        }

        [UnityTest]
        public IEnumerator RecoveringAnotherMemoryDoesNotStartTheGramophone()
        {
            Music();
            yield return null;
            state.DiscoverMemory(friendship);
            state.DiscoverClue(friendshipClue);
            Assert.That(state.TryReconstruct(friendship, "caio"), Is.True);
            Assert.That(audio.CurrentMusic, Is.Null);
        }

        [UnityTest]
        public IEnumerator WithAVideoTheGramophoneWaitsForIt()
        {
            var interlude = Ui04Rig.Interlude(owned, new Behaviour[0], audio);
            var host = new GameObject("Presentation");
            owned.Add(host);
            host.SetActive(false);
            var presentation = host.AddComponent<MemoryPresentation>();
            presentation.Configure(state, music, null, interlude, Ui04Rig.Clip());
            host.SetActive(true);
            Music(presentation);
            yield return null;

            RecoverMusic();
            yield return null;
            Assert.That(interlude.IsPlaying, Is.True);
            Assert.That(audio.CurrentMusic, Is.Null, "The gramophone waits for the video.");
            interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            Assert.That(interlude.IsPlaying, Is.False);
            Assert.That(audio.CurrentMusic, Is.SameAs(gramophone));
        }

        // UI05-HUD in a running scene: the label follows each clue and each recovery.
        [UnityTest]
        public IEnumerator TheHudFollowsBothMemories()
        {
            var canvas = new GameObject("Hud", typeof(RectTransform), typeof(Canvas));
            owned.Add(canvas);
            canvas.SetActive(false);
            var label = new GameObject("Label", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
            label.transform.SetParent(canvas.transform, false);
            var hud = canvas.AddComponent<InvestigationHudView>();
            hud.Configure(state, label, new[]
            {
                new InvestigationHudView.Entry(friendship, new[] { friendshipClue }),
                new InvestigationHudView.Entry(music, new[] { sheet }, "Objetivo: investigue a cafeteria.")
            });
            canvas.SetActive(true);
            yield return null;
            Assert.That(label.text, Does.Contain("Memória: Amizade — não descoberta"));

            state.DiscoverMemory(friendship);
            state.DiscoverClue(friendshipClue);
            Assert.That(state.TryReconstruct(friendship, "caio"), Is.True);
            Assert.That(label.text, Does.StartWith("Memória: Amizade — recuperada"));
            Assert.That(label.text, Does.EndWith("Objetivo: investigue a cafeteria."));

            state.DiscoverMemory(music);
            state.DiscoverClue(sheet);
            Assert.That(label.text, Does.Contain("[x] Partitura rasgada"));
            Assert.That(label.text, Does.Contain("Memória: Música — pronta para reconstruir"));
        }
    }
}

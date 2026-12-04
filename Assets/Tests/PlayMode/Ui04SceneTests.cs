#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // UI04 wiring on the real scenes, as authored by AgentScripts/Ui04Setup.cs. Loading by name needs the
    // UI04-BUILD scenes in the build settings (Ui02Setup.ConfigureBuild).
    public class Ui04SceneTests
    {
        private const string V2 = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
        private const string Title = "Assets/Scenes/Title.unity";
        private const string Coming = "Assets/Scenes/CafeteriaEmBreve.unity";

        // Leave no scene behind: another player reading the keyboard, or a second global light, would
        // break the tests that follow.
        [UnityTearDown]
        public IEnumerator Unload()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            var loaded = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt).ToList();
            foreach (var each in loaded)
                if (each.isLoaded) foreach (var root in each.GetRootGameObjects()) root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("UI04 test cleanup " + Time.frameCount));
            foreach (var each in loaded)
                if (each.isLoaded) yield return SceneManager.UnloadSceneAsync(each);
        }

        private static IEnumerator Load(string path)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null; // Start
        }

        private static T One<T>() where T : Object
        {
            var found = Object.FindObjectsByType<T>(FindObjectsInactive.Include);
            Assert.That(found.Length, Is.EqualTo(1), typeof(T).Name);
            return found[0];
        }

        private static object Field(Object target, string name)
        {
            var property = new SerializedObject(target).FindProperty(name);
            return property.propertyType == SerializedPropertyType.ObjectReference
                ? property.objectReferenceValue
                : (object)property.stringValue;
        }

        private static MemoryGate NorthGate() => GameObject.Find("ClosedGate").GetComponent<MemoryGate>();

        private static (SpriteRenderer renderer, Sprite before, Sprite after) FirstVisualPair()
        {
            var bindings = new SerializedObject(One<UltimaChamada.World.PlazaNarrativePresentation>())
                .FindProperty("sprites");
            for (var i = 0; i < bindings.arraySize; i++)
            {
                var item = bindings.GetArrayElementAtIndex(i);
                var renderer = item.FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer;
                var before = item.FindPropertyRelative("before").objectReferenceValue as Sprite;
                var after = item.FindPropertyRelative("after").objectReferenceValue as Sprite;
                if (renderer != null && before != null && after != null) return (renderer, before, after);
            }
            Assert.Fail("The plaza needs a valid Before/After visual pair.");
            return default;
        }
        private static SceneExit NorthExit() => GameObject.Find("GateExit").GetComponent<SceneExit>();

        private static IEnumerator WaitForScene(string name, float seconds)
        {
            for (var t = 0f; t < seconds && SceneManager.GetActiveScene().name != name; t += Time.unscaledDeltaTime)
                yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(name));
        }

        [UnityTest]
        public IEnumerator V2StartsWithTheWindAloneAndHasTheFlow()
        {
            yield return Load(V2);
            var audio = One<AudioManager>();
            Assert.That(audio.CurrentMusic, Is.Null);
            Assert.That(audio.AmbienceSource.clip.name, Is.EqualTo("AMB_plaza"));
            Assert.That(audio.AmbienceSource.isPlaying, Is.True);
            var presentation = One<MemoryPresentation>();
            Assert.That(Field(One<PlazaMusic>(), "presentation"), Is.SameAs(presentation));
            Assert.That(Field(One<GateSfx>(), "presentation"), Is.SameAs(presentation));
            Assert.That(Field(One<InvestigationSfx>(), "presentation"), Is.SameAs(presentation));
            Assert.That(Field(One<PauseMenu>(), "interlude"), Is.SameAs(One<VideoInterlude>()));
            Assert.That(Field(One<PauseMenu>(), "titleScene"), Is.EqualTo("Title"));
            Assert.That(One<EventSystem>(), Is.Not.Null);
            var exit = NorthExit();
            Assert.That(exit.Destination, Is.EqualTo("Cafeteria"), "S4-MA-05: the gate leads to the Cafeteria in the build.");
            Assert.That(exit.transform.position.y, Is.GreaterThan(NorthGate().transform.position.y - 0.01f),
                "The exit lies past the north gate.");
        }

        [UnityTest]
        public IEnumerator V2RecoveryWaitsForTheVideoThenRewards()
        {
            yield return Load(V2);
            var audio = One<AudioManager>();
            var state = One<InvestigationState>();
            var dialogue = One<DialogueController>();
            var interlude = One<VideoInterlude>();
            var memory = (MemoryData)Field(NorthGate(), "memory");
            var lines = ScriptableObject.CreateInstance<DialogueData>();
            lines.Initialize("Caio", new[] { "Lembro." });
            state.DiscoverMemory(memory);
            foreach (var clue in memory.RequiredClues) state.DiscoverClue(clue);
            var bell = One<InvestigationSfx>();
            var before = bell.PlayCount;
            var visual = FirstVisualPair();
            Assert.That(visual.renderer.sprite, Is.SameAs(visual.before));
            Assert.That(dialogue.TryOpen(lines), Is.True);
            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True);
            Assert.That(state.IsRecovered(memory), Is.True);
            Assert.That(state.IsPresented(memory), Is.False);
            Assert.That(visual.renderer.sprite, Is.SameAs(visual.before), "The dialogue keeps the plaza in Before.");
            Assert.That(NorthGate().IsOpen, Is.False);
            Assert.That(audio.CurrentMusic, Is.Null, "No music under the recovery dialogue.");
            Assert.That(bell.PlayCount, Is.EqualTo(before), "No bell under the recovery dialogue.");
            dialogue.Close();
            Assert.That(interlude.IsPlaying, Is.True);
            Assert.That(interlude.CurrentClip.name, Is.EqualTo("VID_memory_friendship"));
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(visual.renderer.sprite, Is.SameAs(visual.before), "The running video keeps the plaza in Before.");
            Assert.That(NorthGate().IsOpen, Is.False);
            interlude.Skip();
            yield return Ui04Rig.Until(() => !interlude.IsPlaying, 2f);
            Assert.That(state.IsPresented(memory), Is.True);
            Assert.That(visual.renderer.sprite, Is.SameAs(visual.after), "After starts when the video finishes.");
            Assert.That(NorthGate().IsOpen, Is.True);
            Assert.That(audio.CurrentMusic.name, Is.EqualTo("MUS_plaza_recovered"));
            Assert.That(audio.AmbienceSource.clip.name, Is.EqualTo("AMB_plaza_recovered"));
            Assert.That(One<InvestigationSfx>().LastPlayed.name, Is.EqualTo("SFX_bell_toll"));
            yield return new WaitForSeconds(1.7f);
            Assert.That(audio.LastSfx.name, Is.EqualTo("SFX_gate_open"));
            Object.Destroy(lines);
        }

        [UnityTest]
        public IEnumerator V2NorthBoundaryAndObjectiveFollowTheRecoveredMemories()
        {
            SceneTravelSession.Reset();
            yield return Load(V2);
            var state = One<InvestigationState>();
            var banner = One<ObjectiveBannerView>();
            var label = (TMPro.TMP_Text)Field(banner, "objectiveLabel");
            var friendship = (MemoryData)Field(NorthGate(), "memory");
            var music = AssetDatabase.LoadAssetAtPath<MemoryData>(
                "Assets/ScriptableObjects/Investigation/Cafeteria/Memory_music.asset");
            Assert.That(label.text, Does.Contain("fragmentos"));
            Assert.That(Field(banner, "nextMemory"), Is.SameAs(music));
            foreach (var x in new[] { -4.5f, 0f, 4.5f })
                Assert.That(Physics2D.OverlapPointAll(new Vector2(x, 22.29f))
                    .Any(c => c.enabled && !c.isTrigger), Is.True, $"Closed north boundary at x={x}.");
            var player = GameObject.Find("PlazaPlayer");
            player.GetComponent<UltimaChamada.Player.FoundationInputRouter>().enabled = false;
            var movement = player.GetComponent<UltimaChamada.Player.PlayerMovement>();
            var body = player.GetComponent<Rigidbody2D>();
            foreach (var x in new[] { -4.5f, 4.5f })
            {
                body.position = new Vector2(x, 21.6f);
                movement.SetMoveInput(Vector2.up);
                for (var frame = 0; frame < 30; frame++) yield return new WaitForFixedUpdate();
                Assert.That(body.position.y, Is.LessThan(22.05f), $"Player cannot walk around the locked gate at x={x}.");
                movement.SetMoveInput(Vector2.zero);
            }

            SceneTravelSession.Prepare("PlazaTerrainV2Prototype", "from_cafe",
                new SceneTravelSession.Snapshot(null, new[] { friendship.Id }, new[] { friendship.Id }));
            yield return Load(V2);
            state = One<InvestigationState>();
            banner = One<ObjectiveBannerView>();
            label = (TMPro.TMP_Text)Field(banner, "objectiveLabel");
            Assert.That(label.text, Does.Contain("Cafeteria"));
            Assert.That(NorthGate().IsOpen, Is.True);
            Assert.That(Physics2D.OverlapPointAll(new Vector2(0f, 22.29f))
                .Any(c => c.enabled && !c.isTrigger), Is.False, "The opened gate keeps its center passable.");
            foreach (var x in new[] { -4.5f, 4.5f })
                Assert.That(Physics2D.OverlapPointAll(new Vector2(x, 22.29f))
                    .Any(c => c.enabled && !c.isTrigger), Is.True, $"Side boundary at x={x} remains solid.");

            SceneTravelSession.Prepare("PlazaTerrainV2Prototype", "from_cafe",
                new SceneTravelSession.Snapshot(null, new[] { friendship.Id, music.Id }, new[] { friendship.Id, music.Id }));
            yield return Load(V2);
            label = (TMPro.TMP_Text)Field(One<ObjectiveBannerView>(), "objectiveLabel");
            Assert.That(label.text, Is.EqualTo("Atravesse o portão ao sul, rumo à Torre."));
            SceneTravelSession.Reset();
        }

        [UnityTest]
        public IEnumerator PauseQuitReturnsToTheTitle()
        {
            yield return Load(V2);
            var menu = One<PauseMenu>();
            // Without a fader, Quit falls back to stopping Play Mode, which would abort the whole run.
            Assert.That(Field(menu, "fader"), Is.Not.Null.And.SameAs(One<SceneFader>()));
            menu.Pause();
            menu.Quit();
            Assert.That(menu.IsPaused, Is.False);
            Assert.That(One<SceneFader>().PendingScene, Is.EqualTo("Title"));
            yield return WaitForScene("Title", 5f);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator TitlePlaysTheIntroThenEntersTheV2()
        {
            yield return Load(Title);
            var menu = One<TitleMenu>();
            Assert.That(EventSystem.current.currentSelectedGameObject.name, Is.EqualTo("Play"));
            var interlude = One<VideoInterlude>();
            menu.Play();
            Assert.That(interlude.IsPlaying, Is.True);
            Assert.That(interlude.CurrentClip.name, Is.EqualTo("VID_intro"));
            interlude.Skip();
            yield return WaitForScene("PlazaTerrainV2Prototype", 30f);
        }

        [UnityTest]
        public IEnumerator ComingSoonGoesBackToTheTitle()
        {
            yield return Load(Coming);
            Assert.That(EventSystem.current.currentSelectedGameObject.name, Is.EqualTo("Back"));
            One<SceneButton>().Go();
            yield return WaitForScene("Title", 5f);
        }
    }
}
#endif

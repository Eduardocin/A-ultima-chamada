#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // S02-CLUE, UI01 (memory card + objective), S03-REC, S03-NPC, S03-INTG on the real PracaTeste scene (interaction through PlayerInteraction).
    public class InvestigationFlowTests
    {
        private const string Path = "Assets/Scenes/PracaTeste.unity";
        private Scene scene;
        private PlayerInteraction interaction;
        private Rigidbody2D body;
        private DialogueController dialogue;
        private InvestigationState state;
        private InvestigationNpc caio;
        private ClueObject bench, photo;
        private MemoryPickup letter;
        private MemoryData memory;
        private PlayerMovement movement;
        private MemoryGate gate;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(Path), Is.Not.Null, "Missing PracaTeste scene.");
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Path, new LoadSceneParameters(LoadSceneMode.Single));
            scene = SceneManager.GetSceneByPath(Path);
            interaction = One<PlayerInteraction>();
            body = interaction.GetComponent<Rigidbody2D>();
            dialogue = One<DialogueController>();
            state = One<InvestigationState>();
            var manager = One<ClueManager>();
            Assert.That(manager.CanRegister, Is.True);
            caio = One<InvestigationNpc>();
            var clues = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<ClueObject>(true)).ToArray();
            Assert.That(clues.Length, Is.EqualTo(2));
            Assert.That(clues.All(c => c.GetType() == typeof(ClueObject)), Is.True, "Plaza clues use ClueObject.");
            bench = clues.Single(c => c.name == "ClueBench");
            photo = clues.Single(c => c.name == "CluePhoto");
            foreach (var clue in clues)
                Assert.That(new SerializedObject(clue).FindProperty("clueManager").objectReferenceValue, Is.SameAs(manager));
            letter = One<MemoryPickup>();
            memory = AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Memory_friendship.asset");
            movement = interaction.GetComponent<PlayerMovement>();
            gate = One<MemoryGate>();
            interaction.GetComponent<FoundationInputRouter>().enabled = false;
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            if (scene.IsValid() && scene.isLoaded)
            {
                foreach (var root in scene.GetRootGameObjects()) root.SetActive(false);
                SceneManager.SetActiveScene(SceneManager.CreateScene("Investigation test cleanup"));
                yield return SceneManager.UnloadSceneAsync(scene);
            }
        }

        private T One<T>() where T : Component
        {
            var matches = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).ToArray();
            Assert.That(matches.Length, Is.EqualTo(1), typeof(T).Name);
            return matches[0];
        }

        private IEnumerator GoNextTo(Component target)
        {
            // Approach the gate from inside the plaza; its collider is offset above its sprite origin.
            var collider = target.GetComponent<Collider2D>();
            body.position = target == gate
                ? new Vector2(collider.bounds.center.x, collider.bounds.max.y + 0.45f)
                : (Vector2)target.transform.position + Vector2.down * 0.7f;
            interaction.SetFacingInput(target == gate ? Vector2.down : Vector2.up);
            body.transform.position = body.position;
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();
            interaction.RefreshTarget();
        }

        private IEnumerator Talk(Component target)
        {
            yield return GoNextTo(target);
            Assert.That(interaction.TryInteract(), Is.True, target.name);
            while (dialogue.IsOpen) dialogue.Advance();
        }

        private MemoryCardView Card() => One<MemoryCardView>();

        private string Objective() => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TMPro.TMP_Text>(true))
            .Single(t => t.transform.parent.name == "Objective").text;

        // UI01 anti-goal: no clue counts or "???" anywhere on screen.
        private void AssertNoChecklist()
        {
            foreach (var text in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TMPro.TMP_Text>(true)))
                Assert.That(text.text, Does.Not.Match(@"Pistas \d|\?\?\?|\(\d+/\d+\)"), text.name);
        }

        private SpriteRenderer Renderer(string name) => scene.GetRootGameObjects()
            .SelectMany(r => r.GetComponentsInChildren<SpriteRenderer>(true)).Single(r => r.name == name);

        private IEnumerator WalkThroughGate()
        {
            body.position = new Vector2(gate.transform.position.x, -4.4f);
            body.transform.position = body.position;
            Physics2D.SyncTransforms();
            movement.SetMoveInput(Vector2.down);
            yield return new WaitForSeconds(1.6f);
            movement.SetMoveInput(Vector2.zero);
        }

        [UnityTest]
        public IEnumerator FullPlazaLoopRecoversTheMemoryAndOpensTheGate()
        {
            Assert.That(Card().CurrentMode, Is.EqualTo(MemoryCardView.Mode.Hidden));
            Assert.That(Objective(), Is.EqualTo("Objetivo: explore a praça e procure fragmentos."));
            AssertNoChecklist();
            Assert.That(Renderer("PlazaFountain").sprite.name, Is.EqualTo("Fonte_Normal"));
            Assert.That(Renderer("PlazaLampWest").sprite.name, Is.EqualTo("Poste_Normal"));

            yield return GoNextTo(gate);
            Assert.That(interaction.CurrentTarget.Prompt, Is.EqualTo("Examinar portão"));
            Assert.That(interaction.TryInteract(), Is.True, "Locked gate gives a hint.");
            while (dialogue.IsOpen) dialogue.Advance();
            yield return WalkThroughGate();
            Assert.That(body.position.y, Is.GreaterThan(-5.3f), "A locked gate blocks the south exit.");

            yield return Talk(caio);
            Assert.That(state.ClueCount, Is.EqualTo(0));
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.NoClues));

            yield return Talk(letter);
            Assert.That(state.IsDiscovered(memory), Is.True);
            Assert.That(state.IsRecovered(memory), Is.False);
            Assert.That(state.ClueCount, Is.EqualTo(0));
            Assert.That(Renderer("ClueLetter").enabled, Is.False, "A collected letter disappears.");
            Assert.That(Notification(), Does.Contain("Fragmento encontrado: Amizade"));
            Assert.That(Card().CurrentMode, Is.EqualTo(MemoryCardView.Mode.Expanded), "Discovering the memory opens the card.");
            Assert.That(Card().FilledPieces, Is.EqualTo(0), "Discovery adds no piece; pieces are clues.");
            Assert.That(Card().Phrase, Does.Contain("Uma praça e um sino…"));
            Assert.That(Objective(), Is.EqualTo("Objetivo: continue procurando pistas."));

            yield return Talk(bench);
            Assert.That(state.ClueCount, Is.EqualTo(1));
            yield return Talk(bench);
            Assert.That(state.ClueCount, Is.EqualTo(1), "Re-examining must not duplicate the clue.");
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.Partial));
            Assert.That(Card().FilledPieces, Is.EqualTo(1));
            Assert.That(Objective(), Is.EqualTo("Objetivo: continue procurando pistas."));
            AssertNoChecklist();

            yield return Talk(photo);
            Assert.That(state.ClueCount, Is.EqualTo(2));
            yield return GoNextTo(photo);
            Assert.That(interaction.CurrentTarget, Is.Not.SameAs(photo), "A collected photo stops being interactable.");
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.Ready));
            Assert.That(Card().IsGolden, Is.True);
            Assert.That(Card().FilledPieces, Is.EqualTo(2));
            Assert.That(Objective(), Is.EqualTo("Objetivo: descubra a quem pertence esta memória."));
            AssertNoChecklist();
            Assert.That(Renderer("PlazaFountain").sprite.name, Is.EqualTo("Fonte_Normal"), "No transformation before the memory.");

            yield return GoNextTo(caio);
            Assert.That(interaction.CurrentTarget.Prompt, Is.EqualTo("Mostrar pistas"));
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(dialogue.IsOpen, Is.True);
            while (dialogue.IsOpen) dialogue.Advance();
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.Recovered));
            Card().Tick(3.01f);
            Assert.That(Card().CurrentMode, Is.EqualTo(MemoryCardView.Mode.Hidden));
            Assert.That(Objective(), Does.Contain("portão ao sul"));
            Assert.That(Renderer("PlazaFountain").sprite.name, Is.EqualTo("Fonte_Restaurada"));
            Assert.That(Renderer("PlazaLampWest").sprite.name, Is.EqualTo("Poste_Aceso"));
            Assert.That(Renderer("PlazaLampEast").sprite.name, Is.EqualTo("Poste_Aceso"));
            Assert.That(gate.IsOpen, Is.True);

            yield return WalkThroughGate();
            Assert.That(body.position.y, Is.LessThan(-5.8f), "The open gate lets the player leave toward the Cafeteria.");

            yield return Talk(caio);
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.Recovered));
        }

        [UnityTest]
        public IEnumerator FragmentAndTwoCluesRecoverOnlyThroughCaio()
        {
            Assert.That(memory.RequiredClues.Count, Is.EqualTo(2));
            Assert.That(state.IsDiscovered(memory), Is.False);
            yield return Talk(letter);
            Assert.That(state.IsDiscovered(memory), Is.True);
            Assert.That(state.IsRecovered(memory), Is.False);
            Assert.That(state.ClueCount, Is.Zero);
            Assert.That(gate.IsOpen, Is.False);
            Assert.That(Renderer("ClueLetter").enabled, Is.False);
            Assert.That(Notification(), Does.Contain("Fragmento encontrado: Amizade"));
            yield return GoNextTo(letter);
            Assert.That(interaction.CurrentTarget, Is.Not.SameAs(letter));
            yield return Talk(bench);
            yield return Talk(photo);
            Assert.That(state.ClueCount, Is.EqualTo(2));
            Assert.That(state.IsRecovered(memory), Is.False);
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.Ready));
            yield return Talk(caio);
            Assert.That(state.IsRecovered(memory), Is.True);
            Assert.That(gate.IsOpen, Is.True);
            yield return WalkThroughGate();
            Assert.That(body.position.y, Is.LessThan(-5.8f));
        }

        [UnityTest]
        public IEnumerator CluesBeforeFragmentCannotRecoverAndReloadResetsDiscovery()
        {
            yield return Talk(bench);
            yield return Talk(photo);
            Assert.That(state.CanReconstruct(memory), Is.False);
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.NoClues));
            yield return Talk(caio);
            Assert.That(state.IsRecovered(memory), Is.False);
            Assert.That(gate.IsOpen, Is.False);
            yield return Talk(letter);
            Assert.That(state.CanReconstruct(memory), Is.True);
            yield return Talk(caio);
            Assert.That(state.IsRecovered(memory), Is.True);
            yield return Setup();
            Assert.That(state.IsDiscovered(memory), Is.False);
            Assert.That(state.ClueCount, Is.Zero);
            Assert.That(letter.CanInteract, Is.True);
            Assert.That(Renderer("ClueLetter").enabled, Is.True);
            Assert.That(gate.IsOpen, Is.False);
        }

        private string Notification() => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TMPro.TMP_Text>(true))
            .Single(t => t.transform.parent.name == "Notification").text;

        [UnityTest]
        public IEnumerator ClueIsNotRegisteredWhileAnotherDialogueIsOpen()
        {
            yield return GoNextTo(caio);
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(dialogue.IsOpen, Is.True);
            Assert.That(bench.CanInteract, Is.False);
            bench.Interact();
            Assert.That(state.ClueCount, Is.EqualTo(0));
        }

        // UI02-SFX: sounds are only audible with exactly one active listener in the plaza.
        [Test]
        public void SceneHasExactlyOneActiveAudioListener()
        {
            var listeners = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<AudioListener>(true))
                .Where(l => l.isActiveAndEnabled).ToArray();
            Assert.That(listeners.Length, Is.EqualTo(1));
        }
    }
}
#endif

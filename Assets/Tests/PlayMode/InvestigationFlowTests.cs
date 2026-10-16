#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // S02-CLUE, S02-HUD, S03-REC, S03-NPC, S03-INTG on the real PracaTeste scene (interaction through PlayerInteraction).
    public class InvestigationFlowTests
    {
        private const string Path = "Assets/Scenes/PracaTeste.unity";
        private Scene scene;
        private PlayerInteraction interaction;
        private Rigidbody2D body;
        private DialogueController dialogue;
        private InvestigationState state;
        private InvestigationNpc caio;
        private ClueInteractable bench, photo;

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
            caio = One<InvestigationNpc>();
            var clues = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<ClueInteractable>(true)).ToArray();
            Assert.That(clues.Length, Is.EqualTo(2));
            bench = clues.Single(c => c.name == "ClueBench");
            photo = clues.Single(c => c.name == "CluePhoto");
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
            body.position = (Vector2)target.transform.position + Vector2.down * 0.3f;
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

        private string Hud() => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TMPro.TMP_Text>(true))
            .Single(t => t.transform.parent.name == "InvestigationHud").text;

        [UnityTest]
        public IEnumerator FullInvestigationRecoversTheMemory()
        {
            Assert.That(Hud(), Does.Contain("Pistas 0/2").And.Contain("bloqueada"));

            yield return Talk(caio);
            Assert.That(state.ClueCount, Is.EqualTo(0));
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.NoClues));

            yield return Talk(bench);
            Assert.That(state.ClueCount, Is.EqualTo(1));
            yield return Talk(bench);
            Assert.That(state.ClueCount, Is.EqualTo(1), "Re-examining must not duplicate the clue.");
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.Partial));

            yield return Talk(photo);
            Assert.That(state.ClueCount, Is.EqualTo(2));
            yield return GoNextTo(photo);
            Assert.That(interaction.CurrentTarget, Is.Not.SameAs(photo), "A collected photo stops being interactable.");
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.Ready));
            Assert.That(Hud(), Does.Contain("Pistas 2/2").And.Contain("pronta para reconstruir"));

            yield return GoNextTo(caio);
            Assert.That(interaction.CurrentTarget.Prompt, Is.EqualTo("Mostrar pistas"));
            Assert.That(interaction.TryInteract(), Is.True);
            Assert.That(dialogue.IsOpen, Is.True);
            while (dialogue.IsOpen) dialogue.Advance();
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.Recovered));
            Assert.That(Hud(), Does.Contain("recuperada"));

            yield return Talk(caio);
            Assert.That(caio.CurrentStage, Is.EqualTo(InvestigationNpc.Stage.Recovered));
        }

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
    }
}
#endif

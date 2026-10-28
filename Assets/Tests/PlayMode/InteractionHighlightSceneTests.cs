#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Interaction;
using UltimaChamada.NPC;
using UltimaChamada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    public class InteractionHighlightSceneTests
    {
        private Scene loaded;

        private IEnumerator Load(string path)
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(path), Is.Not.Null);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
            loaded = SceneManager.GetSceneByPath(path);
            Assert.That(loaded.isLoaded, Is.True);
        }

        private T One<T>() where T : Component
        {
            var matches = loaded.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();
            Assert.That(matches.Length, Is.EqualTo(1), typeof(T).Name);
            return matches[0];
        }

        private static Object Reference(Object owner, string field) =>
            new SerializedObject(owner).FindProperty(field).objectReferenceValue;

        private void VerifyWiring()
        {
            var interaction = One<PlayerInteraction>();
            var presenter = One<InteractionHighlightPresenter>();
            Assert.That(Reference(presenter, "interaction"), Is.SameAs(interaction));
            var visible = loaded.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                .Where(component => component is IInteractable
                    && component.GetComponentInChildren<SpriteRenderer>(true) != null)
                .ToArray();
            Assert.That(visible.Length, Is.GreaterThan(0));
            foreach (var target in visible)
            {
                var highlight = target.GetComponent<TargetHighlight>();
                Assert.That(highlight, Is.Not.Null, target.name);
                var source = (SpriteRenderer)Reference(highlight, "sourceRenderer");
                var overlay = (SpriteRenderer)Reference(highlight, "overlayRenderer");
                Assert.That(source, Is.Not.Null, target.name);
                Assert.That(overlay, Is.Not.Null, target.name);
                Assert.That(overlay, Is.Not.SameAs(source), target.name);
                Assert.That(overlay.transform.IsChildOf(source.transform), Is.True, target.name);
                var sortingGroup = source.GetComponent<SortingGroup>();
                Assert.That(sortingGroup, Is.Not.Null, target.name + " should render its glow with its source");
                Assert.That(sortingGroup.sortingLayerID, Is.EqualTo(source.sortingLayerID), target.name);
                Assert.That(sortingGroup.sortingOrder, Is.EqualTo(source.sortingOrder), target.name);
                Assert.That(overlay.enabled, Is.False, target.name);
            }
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            if (!loaded.IsValid() || !loaded.isLoaded) yield break;
            var empty = SceneManager.CreateScene("Highlight test cleanup");
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(loaded);
            loaded = default;
        }

        [UnityTest]
        public IEnumerator FoundationHasHighlightWiring()
        {
            yield return Load("Assets/Scenes/Foundation.unity");
            VerifyWiring();
        }

        [UnityTest]
        public IEnumerator PracaTesteHasHighlightWiring()
        {
            yield return Load("Assets/Scenes/PracaTeste.unity");
            VerifyWiring();
        }

        [UnityTest]
        public IEnumerator FoundationLockAndDialogueClearGlow()
        {
            yield return Load("Assets/Scenes/Foundation.unity");
            var interaction = One<PlayerInteraction>();
            var router = One<FoundationInputRouter>();
            var npc = One<NpcInteractable>();
            var player = interaction.transform;
            player.position = npc.transform.position + Vector3.up * 0.5f;
            Physics2D.SyncTransforms();
            interaction.RefreshTarget();
            Assert.That(interaction.CurrentTarget, Is.SameAs(npc));
            var overlay = (SpriteRenderer)Reference(npc.GetComponent<TargetHighlight>(), "overlayRenderer");
            Assert.That(overlay.enabled, Is.True);
            router.SetExternalLock(true);
            Assert.That(overlay.enabled, Is.False);
            router.SetExternalLock(false);
            interaction.RefreshTarget();
            Assert.That(overlay.enabled, Is.True);
            npc.Interact();
            Assert.That(router.ControlState, Is.EqualTo(PlayerControlState.InDialogue));
            Assert.That(overlay.enabled, Is.False);
        }
    }
}
#endif

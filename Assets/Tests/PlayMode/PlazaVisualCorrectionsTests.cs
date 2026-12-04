#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UltimaChamada.Investigation;
using UltimaChamada.Interaction;
using UltimaChamada.Player;
using UltimaChamada.World;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("PlazaVisualCorrections")]
    public class PlazaVisualCorrectionsTests
    {
        const string ScenePath = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
        Scene scene;
        Transform plaza;

        [UnitySetUp] public IEnumerator Load()
        {
            SceneTravelSession.Reset();
            scene = EditorSceneManager.LoadSceneInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Additive, LocalPhysicsMode.Physics2D));
            yield return null;
            plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza").transform;
            plaza.GetComponentInChildren<PlayerInputReader>().enabled = false;
            plaza.GetComponentInChildren<FoundationInputRouter>().enabled = false;
        }

        [UnityTearDown] public IEnumerator Unload()
        {
            if (scene.IsValid() && scene.isLoaded)
            {
                foreach (var root in scene.GetRootGameObjects()) Object.DestroyImmediate(root);
                yield return SceneManager.UnloadSceneAsync(scene);
            }
            SceneTravelSession.Reset();
        }

        [UnityTest] public IEnumerator FountainFootprintAndLowerFencesKeepTheWalkway()
        {
            var fountain = plaza.Find("Environment/CentralFountain/CentralFountainFootprint")
                .GetComponent<PolygonCollider2D>();
            var gate = plaza.Find("Environment/Dressing/Exit/TowerGate");
            foreach (var aura in plaza.GetComponentsInChildren<ClueAura>(true))
                Assert.That(aura.GetComponentInChildren<MeshRenderer>(true).enabled, Is.False, aura.name + " retained a clue circle");
            Assert.That(fountain.isTrigger, Is.False);
            Assert.That(fountain.bounds.extents.x, Is.GreaterThan(2.1f));
            Assert.That(fountain.bounds.extents.y, Is.GreaterThan(1.4f));
            foreach (var side in new[] { "-2.1", "2.1" })
            {
                var fence = plaza.Find("Environment/Dressing/Exit/LowerFence_" + side);
                Assert.That(fence, Is.Not.Null, side);
                Assert.That(fence.position.x, Is.EqualTo(float.Parse(side, System.Globalization.CultureInfo.InvariantCulture)).Within(.01f));
                Assert.That(fence.position.y, Is.EqualTo(gate.position.y - .02f).Within(.01f));
                Assert.That(fence.GetComponent<BoxCollider2D>().isTrigger, Is.False);
            }
            var player = plaza.GetComponentInChildren<PlayerMovement>();
            player.enabled = false;
            var body = player.GetComponent<Rigidbody2D>();
            var capsule = player.GetComponent<Collider2D>();
            var physics = scene.GetPhysicsScene2D();
            foreach (var approach in new[] { new Vector2(-3.0f, -.67f), new Vector2(2.8f, -.67f) })
            {
                body.position = approach;
                body.linearVelocity = new Vector2(Mathf.Sign(fountain.bounds.center.x - approach.x) * 3f, 0);
                Physics2D.SyncTransforms();
                for (var step = 0; step < 35; step++) physics.Simulate(.02f);
                Assert.That(capsule.Distance(fountain).distance, Is.GreaterThanOrEqualTo(-.015f));
                Assert.That(Mathf.Abs(body.position.x - fountain.bounds.center.x), Is.GreaterThan(2.1f));
            }
            body.position = new Vector2(fountain.bounds.center.x, 1.6f);
            body.linearVelocity = Vector2.down * 3f;
            Physics2D.SyncTransforms();
            for (var step = 0; step < 35; step++) physics.Simulate(.02f);
            Assert.That(capsule.Distance(fountain).distance, Is.GreaterThanOrEqualTo(-.015f));
            Assert.That(body.position.y, Is.GreaterThan(.85f), "Player reached the upper fountain rim");
            body.linearVelocity = Vector2.zero;
            yield return null;
        }

        [UnityTest] public IEnumerator UrnsShopsAndCommercePropsChangeWithRestoration()
        {
            var presenter = plaza.GetComponentInChildren<PlazaNarrativePresentation>();
            var state = plaza.GetComponentInChildren<InvestigationState>();
            var memory = new SerializedObject(presenter).FindProperty("memory").objectReferenceValue as MemoryData;
            var targets = plaza.GetComponentsInChildren<SpriteRenderer>(true)
                .Where(r => r.name.StartsWith("Urn_-26") && (r.transform.parent.name == "Garden" || r.transform.parent.name == "Grid")
                    || r.transform.parent.name.StartsWith("NorthEast3") && r.transform.parent.parent.name == "Grid"
                    || r.transform.parent.name == "Commerce" && (r.name.StartsWith("Crate_") || r.name.StartsWith("Barrel_")))
                .ToArray();
            Assert.That(targets.Length, Is.EqualTo(25));
            foreach (var renderer in targets) Assert.That(AssetDatabase.GetAssetPath(renderer.sprite), Does.Contain("Before"));
            state.Restore(new SceneTravelSession.Snapshot(Array.Empty<string>(), Array.Empty<string>(), new[] { memory.Id }));
            presenter.RefreshPresentation();
            yield return null;
            foreach (var renderer in targets)
                Assert.That(AssetDatabase.GetAssetPath(renderer.sprite), Does.Contain("After"), renderer.transform.parent.name + "/" + renderer.name);
        }

        [UnityTest] public IEnumerator CollectedPhotoDoesNotReappearAfterReturningFromCafeteria()
        {
            var photo = plaza.Find("Narrative/ActorsAndClues/CluePhoto");
            var clue = new SerializedObject(photo.GetComponent<ClueObject>()).FindProperty("clue").objectReferenceValue as ClueData;
            Assert.That(clue, Is.Not.Null);
            SceneTravelSession.Prepare("PlazaTerrainV2Prototype", "", new SceneTravelSession.Snapshot(
                new[] { clue.Id }, Array.Empty<string>(), Array.Empty<string>()));
            foreach (var root in scene.GetRootGameObjects()) Object.DestroyImmediate(root);
            yield return SceneManager.UnloadSceneAsync(scene);
            scene = EditorSceneManager.LoadSceneInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Additive, LocalPhysicsMode.Physics2D));
            yield return null;
            plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza").transform;
            photo = plaza.Find("Narrative/ActorsAndClues/CluePhoto");
            Assert.That(plaza.GetComponentInChildren<InvestigationState>().HasClue(clue), Is.True);
            Assert.That(photo.GetComponent<SpriteRenderer>().enabled, Is.False);
            Assert.That(photo.GetComponent<ClueObject>().CanInteract, Is.False);
            Assert.That(photo.GetComponentInChildren<MeshRenderer>(true).enabled, Is.False);
        }
    }
}
#endif

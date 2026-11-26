#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UltimaChamada.Player;
using UltimaChamada.World;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("VillageV2")]
    public class VillageDressingTests
    {
        const string ScenePath = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
        Scene loaded; Transform plaza;
        [Serializable] public class Pose { public string path; public float[] position, rotation, scale; public string[] materials, colliders; }
        [Serializable] public class Sample { public float x, y; }
        [Serializable] public class Layout { public Pose[] originals; public Sample[] clearRouteSamples; public int originalPoleCount, originalColliderCount, newPoles; }
        Transform Dressing()
        { var t = plaza.Find("Environment/VillageDressing"); Assert.That(t, Is.Not.Null, "VILA-02: village dressing absent from saved V2"); return t; }
        [UnitySetUp] public IEnumerator LoadCurrentV2()
        {
            loaded = EditorSceneManager.LoadSceneInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Additive, LocalPhysicsMode.Physics2D));
            yield return null; plaza = loaded.GetRootGameObjects().Single(g => g.name == "Plaza").transform;
            plaza.GetComponentInChildren<PlayerInputReader>().enabled = false; plaza.GetComponentInChildren<FoundationInputRouter>().enabled = false;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        { if (loaded.IsValid() && loaded.isLoaded) { foreach (var go in loaded.GetRootGameObjects()) Object.DestroyImmediate(go); yield return SceneManager.UnloadSceneAsync(loaded); } }
        [UnityTest] public IEnumerator SavedV2HasCompleteBeforeBindingsAndOwnedAssets()
        {
            var dressing = Dressing(); var presenter = dressing.GetComponent<VillageDecorPresentation>(); Assert.That(presenter, Is.Not.Null);
            var so = new SerializedObject(presenter); var bindings = so.FindProperty("bindings"); Assert.That(bindings.arraySize, Is.GreaterThan(24));
            foreach (string key in new[] { "sourceRenderer", "afterSprite" }) Assert.That(so.FindProperty(key).objectReferenceValue, Is.Not.Null, key);
            for (int i = 0; i < bindings.arraySize; i++)
            {
                var p = bindings.GetArrayElementAtIndex(i); var sr = p.FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer;
                var before = p.FindPropertyRelative("before").objectReferenceValue as Sprite; var after = p.FindPropertyRelative("after").objectReferenceValue as Sprite;
                Assert.That(sr && before && after, Is.True); Assert.That(sr.sprite, Is.SameAs(before));
            }
            Assert.That(AssetDatabase.GetDependencies(ScenePath, true).Any(p => p.StartsWith("Assets/Experiments/")), Is.False);
            foreach (var t in dressing.GetComponentsInChildren<Transform>(true)) Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject), Is.Zero);
            yield return null;
        }
        [UnityTest] public IEnumerator RealLightAndWaterRoundTripInCurrentV2()
        {
            var dressing = Dressing(); var presenter = dressing.GetComponent<VillageDecorPresentation>();
            var source = plaza.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>(); var water = source.GetComponent<FountainWaterEffect>();
            Assert.That(water, Is.Not.Null); var locals = plaza.GetComponentsInChildren<Light2D>(true).Where(l => l.lightType != Light2D.LightType.Global).ToArray(); Assert.That(locals.Length, Is.GreaterThanOrEqualTo(12));
            source.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png"); presenter.RefreshPresentation(); water.RefreshPresentation(); yield return new WaitForSeconds(.2f);
            Assert.That(locals.All(l => l.enabled && l.intensity > 0), Is.True); Assert.That(source.transform.Find("WaterEffects").gameObject.activeSelf, Is.True);
            source.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainBefore.png"); presenter.RefreshPresentation(); water.RefreshPresentation(); yield return null;
            Assert.That(locals.All(l => !l.enabled), Is.True); Assert.That(source.GetComponentsInChildren<ParticleSystem>(true).All(p => !p.isPlaying && p.particleCount == 0), Is.True);
        }
        [UnityTest] public IEnumerator CurrentUserEnvironmentPosesAndBaseMaterialsRemain()
        {
            Dressing(); var layout = JsonUtility.FromJson<Layout>(File.ReadAllText("docs/village-dressing-layout.json")); Assert.That(layout.originals.Length, Is.GreaterThan(100));
            foreach (var entry in layout.originals.Where(e => e.path.StartsWith("Plaza/Environment/")))
            {
                var t = plaza.Find(entry.path.Substring("Plaza/".Length)); Assert.That(t, Is.Not.Null, entry.path);
                Assert.That(Vector3.Distance(t.localPosition, new Vector3(entry.position[0], entry.position[1], entry.position[2])), Is.LessThan(.0001f), entry.path);
                Assert.That(Vector3.Distance(t.localScale, new Vector3(entry.scale[0], entry.scale[1], entry.scale[2])), Is.LessThan(.0001f), entry.path);
                Assert.That(Quaternion.Angle(t.localRotation, new Quaternion(entry.rotation[0], entry.rotation[1], entry.rotation[2], entry.rotation[3])), Is.LessThan(.001f), entry.path);
                Assert.That(t.GetComponents<Renderer>().SelectMany(r => r.sharedMaterials).Select(m => AssetDatabase.GetAssetPath(m)).ToArray(), Is.EqualTo(entry.materials), entry.path);
                Assert.That(t.GetComponents<Collider2D>().Select(c => EditorJsonUtility.ToJson(c)).ToArray(), Is.EqualTo(entry.colliders), entry.path);
            }
            yield return null;
        }
        [UnityTest] public IEnumerator NewSolidsUseBaseAndKeepPreviouslyClearTwoUnitRoutes()
        {
            var dressing = Dressing(); var layout = JsonUtility.FromJson<Layout>(File.ReadAllText("docs/village-dressing-layout.json"));
            Assert.That(layout.newPoles, Is.InRange(0, 4)); Assert.That(layout.originalPoleCount, Is.EqualTo(12));
            var solids = dressing.GetComponentsInChildren<Collider2D>(true); Assert.That(solids.Length, Is.GreaterThan(0));
            foreach (var c in solids) { Assert.That(c, Is.TypeOf<BoxCollider2D>()); Assert.That(((BoxCollider2D)c).size.y, Is.LessThanOrEqualTo(.3f)); Assert.That(c.isTrigger, Is.False); }
            var towerGate = plaza.GetComponentsInChildren<Transform>(true).Single(t => t.name == "TowerGate");
            var towerExit = plaza.GetComponentsInChildren<Transform>(true).Single(t => t.name == "TowerExit");
            var southRightBoundary = plaza.GetComponentsInChildren<Transform>(true).Single(t => t.name == "SouthTowerRightBoundary");
            var entryColliders = towerGate.GetComponentsInChildren<Collider2D>(true).Length
                + towerExit.GetComponentsInChildren<Collider2D>(true).Length
                + southRightBoundary.GetComponents<Collider2D>().Length;
            Assert.That(entryColliders, Is.EqualTo(5), "S06-ENTRY adds the gate, posts, exit trigger, and split south boundary.");
            Assert.That(plaza.GetComponentsInChildren<Collider2D>(true).Length - entryColliders,
                Is.EqualTo(layout.originalColliderCount + solids.Length));
            Assert.That(dressing.GetComponentsInChildren<Rigidbody2D>(true), Is.Empty);
            var hits = new Collider2D[32]; var physics = loaded.GetPhysicsScene2D();
            Assert.That(layout.clearRouteSamples.Length, Is.GreaterThan(100));
            foreach (var p in layout.clearRouteSamples)
            {
                int count = physics.OverlapBox(new Vector2(p.x, p.y), Vector2.one * 1.999f, 0, ContactFilter2D.noFilter, hits);
                Assert.That(hits.Take(count).Any(c => c && !c.isTrigger && !c.GetComponentInParent<PlayerMovement>()), Is.False, "New obstruction at " + p.x + "," + p.y);
            }
            yield return null;
        }
        [UnityTest] public IEnumerator NewSolidContactRetreatAndFrontBehindUseActualV2Player()
        {
            var dressing = Dressing(); var movement = plaza.GetComponentInChildren<PlayerMovement>();
            movement.enabled = false; var body = movement.GetComponent<Rigidbody2D>();
            var playerSprite = movement.GetComponentInChildren<SpriteRenderer>(); var playerCollider = movement.GetComponent<Collider2D>();
            var physics = loaded.GetPhysicsScene2D();
            foreach (var solid in dressing.GetComponentsInChildren<BoxCollider2D>())
            {
                var center = (Vector2)solid.bounds.center;
                // Grouped planters may shield one face. Exercise an actually free approach,
                // including the swept player footprint, rather than always coming from south.
                var playerSize = playerCollider.bounds.size;
                var approach = new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right }.First(direction => {
                    var sweep = new Bounds(center - direction * .9f, new Vector3(Mathf.Abs(direction.x) * 1.8f + playerSize.x, Mathf.Abs(direction.y) * 1.8f + playerSize.y, 1));
                    return plaza.GetComponentsInChildren<Collider2D>().All(other => other == solid || other.isTrigger || other.GetComponentInParent<PlayerMovement>() || !other.bounds.Intersects(sweep));
                });
                body.position = center - approach * 1.8f; body.linearVelocity = approach * 3;
                Physics2D.SyncTransforms(); for (int i = 0; i < 50; i++) physics.Simulate(.02f);
                Assert.That(playerCollider.Distance(solid).distance, Is.LessThan(.03f), "Contact " + solid.name);
                Assert.That(Vector2.Dot(body.position - center, approach), Is.LessThan(0), "Base must block approach " + solid.name);
                body.linearVelocity = -approach * 3; for (int i = 0; i < 15; i++) physics.Simulate(.02f);
                Assert.That(playerCollider.Distance(solid).distance, Is.GreaterThan(.5f), "Retreat " + solid.name);
                body.linearVelocity = Vector2.zero;
                var sprite = solid.GetComponent<SpriteRenderer>();
                body.position = center + Vector2.up * 1.2f; physics.Simulate(.02f); yield return null;
                Assert.That(playerSprite.sortingOrder, Is.LessThan(sprite.sortingOrder), "Behind " + solid.name);
                body.position = center + Vector2.down * 1.2f; physics.Simulate(.02f); yield return null;
                Assert.That(playerSprite.sortingOrder, Is.GreaterThan(sprite.sortingOrder), "Front " + solid.name);
            }
        }
    }
}
#endif

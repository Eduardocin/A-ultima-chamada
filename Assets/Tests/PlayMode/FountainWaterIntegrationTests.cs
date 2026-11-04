#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UltimaChamada.Player;
using UltimaChamada.World;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class FountainWaterIntegrationTests
    {
        const string ScenePath = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
        const string Art = "Assets/Art/Environment/Plaza/LevelDesign/";
        Scene loaded;
        SpriteRenderer source;
        FountainWaterEffect Effect()
        { var effect = source.GetComponent<FountainWaterEffect>(); Assert.That(effect, Is.Not.Null, "WATER-03: saved scene lacks fountain bindings"); return effect; }
        [UnitySetUp] public IEnumerator LoadMap()
        {
            loaded = EditorSceneManager.LoadSceneInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Additive, LocalPhysicsMode.Physics2D));
            yield return null;
            var root = loaded.GetRootGameObjects().Single(g => g.name == "Plaza");
            root.GetComponentInChildren<PlayerInputReader>().enabled = false;
            root.GetComponentInChildren<FoundationInputRouter>().enabled = false;
            source = root.transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>();
        }
        [UnityTearDown] public IEnumerator Cleanup()
        { if (loaded.IsValid() && loaded.isLoaded) { foreach (var go in loaded.GetRootGameObjects()) Object.DestroyImmediate(go); yield return SceneManager.UnloadSceneAsync(loaded); } }
        [UnityTest] public IEnumerator SavedBeforeHasCompleteIndependentBindings()
        {
            var effect = Effect(); var so = new SerializedObject(effect);
            foreach (string field in new[] { "sourceRenderer", "afterSprite", "sortingGroup", "visualsRoot" }) Assert.That(so.FindProperty(field).objectReferenceValue, Is.Not.Null, field);
            foreach (string field in new[] { "overlayRenderers", "particles" })
            { var p = so.FindProperty(field); Assert.That(p.arraySize, Is.GreaterThan(0)); for (int i = 0; i < p.arraySize; i++) Assert.That(p.GetArrayElementAtIndex(i).objectReferenceValue, Is.Not.Null, field); }
            Assert.That(source.sprite, Is.SameAs(AssetDatabase.LoadAssetAtPath<Sprite>(Art + "LDFountainBefore.png")));
            Assert.That(source.transform.Find("WaterEffects").gameObject.activeSelf, Is.False);
            Assert.That(AssetDatabase.GetDependencies(ScenePath, true).Any(p => p.StartsWith("Assets/Experiments/")), Is.False);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/FountainWaterEffects.prefab");
            Assert.That(prefab, Is.Not.Null); Assert.That(prefab.GetComponentsInChildren<UnityEngine.Camera>(true), Is.Empty);
            Assert.That(prefab.GetComponentsInChildren<SpriteRenderer>(true).Length, Is.EqualTo(2));
            yield return null;
        }
        [UnityTest] public IEnumerator AfterUsesLargeSplashesAndBeforeClearsThem()
        {
            var effect = Effect(); var visual = source.transform.Find("WaterEffects");
            var emitters = visual.GetComponentsInChildren<ParticleSystem>(true); Assert.That(emitters.Length, Is.EqualTo(3));
            source.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "LDFountainAfter.png"); effect.RefreshPresentation();
            yield return new WaitForSeconds(.4f);
            Assert.That(visual.gameObject.activeSelf, Is.True);
            foreach (var ps in emitters)
            { Assert.That(ps.isPlaying, Is.True); Assert.That(ps.particleCount, Is.GreaterThan(0)); Assert.That(ps.main.startSize.constantMin, Is.EqualTo(.07f).Within(.0001f)); Assert.That(ps.main.startSize.constantMax, Is.EqualTo(.13f).Within(.0001f)); }
            Assert.That(visual.Find("FallingWater").GetComponent<SpriteRenderer>().sharedMaterial.GetFloat("_SplashScale"), Is.EqualTo(1.6f));
            source.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "LDFountainBefore.png"); effect.RefreshPresentation();
            yield return null; Assert.That(visual.gameObject.activeSelf, Is.False);
            foreach (var ps in emitters) { Assert.That(ps.isPlaying, Is.False); Assert.That(ps.particleCount, Is.Zero); }
        }
        [UnityTest] public IEnumerator BaseMaterialFootprintAndLocalDepthArePreserved()
        {
            var effect = Effect(); var material = source.sharedMaterial;
            Assert.That(AssetDatabase.GetAssetPath(material), Is.EqualTo("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat"));
            var colliders = source.GetComponentsInChildren<Collider2D>(true);
            Assert.That(colliders.Length, Is.EqualTo(1)); var footprint = EditorJsonUtility.ToJson(colliders[0]);
            var visual = source.transform.Find("WaterEffects"); Assert.That(visual.GetComponentsInChildren<Collider2D>(true), Is.Empty);
            Assert.That(visual.GetComponentsInChildren<Rigidbody2D>(true), Is.Empty);
            source.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "LDFountainAfter.png"); effect.RefreshPresentation(); yield return null;
            Assert.That(source.sharedMaterial, Is.SameAs(material)); Assert.That(EditorJsonUtility.ToJson(colliders[0]), Is.EqualTo(footprint));
            var group = source.GetComponent<UnityEngine.Rendering.SortingGroup>(); Assert.That(group.sortingOrder, Is.EqualTo(source.sortingOrder));
            Assert.That(visual.localPosition, Is.EqualTo(Vector3.zero)); Assert.That(visual.localScale, Is.EqualTo(Vector3.one));
            foreach (var t in source.GetComponentsInChildren<Transform>(true)) Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject), Is.Zero);
        }
    }
}
#endif

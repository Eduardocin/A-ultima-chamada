#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class FountainWaterEffectTests
    {
        GameObject root, visuals;
        SpriteRenderer source;
        Sprite before, after;
        SortingGroup group;
        SpriteRenderer[] overlays;
        ParticleSystem[] particles;
        MonoBehaviour effect;

        [SetUp] public void CreateFixture()
        {
            var type = Type.GetType("UltimaChamada.World.FountainWaterEffect, UltimaChamada.Runtime");
            Assert.That(type, Is.Not.Null, "WATER-03: local presentation component is absent");
            before = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainBefore.png");
            after = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png");
            Assert.That(before && after, Is.True);
            root = new GameObject("WaterFixture");
            source = root.AddComponent<SpriteRenderer>(); source.sprite = before;
            root.AddComponent<BoxCollider2D>();
            group = root.AddComponent<SortingGroup>();
            visuals = new GameObject("WaterEffects"); visuals.transform.SetParent(root.transform, false);
            overlays = Enumerable.Range(0, 2).Select(i => {
                var go = new GameObject("Overlay" + i); go.transform.SetParent(visuals.transform, false);
                return go.AddComponent<SpriteRenderer>();
            }).ToArray();
            particles = Enumerable.Range(0, 3).Select(i => {
                var go = new GameObject("Drops" + i); go.transform.SetParent(visuals.transform, false);
                var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = ps.main; main.startSpeed = 0; main.startLifetime = 1;
                // This isolated fixture has no camera; visibility culling must not suspend simulation.
                main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
                var emission = ps.emission; emission.rateOverTime = 30;
                return ps;
            }).ToArray();
            effect = (MonoBehaviour)root.AddComponent(type);
            Set("sourceRenderer", source); Set("afterSprite", after); Set("sortingGroup", group); Set("visualsRoot", visuals);
            var so = new SerializedObject(effect);
            BindArray(so, "overlayRenderers", overlays); BindArray(so, "particles", particles); so.ApplyModifiedPropertiesWithoutUndo();
            Refresh();
        }
        static void BindArray(SerializedObject so, string name, Object[] values)
        { var p = so.FindProperty(name); Assert.That(p, Is.Not.Null, name); p.arraySize = values.Length; for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; }
        void Set(string name, Object value)
        { var so = new SerializedObject(effect); var p = so.FindProperty(name); Assert.That(p, Is.Not.Null, name); p.objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        void Refresh() => effect.GetType().GetMethod("RefreshPresentation").Invoke(effect, null);
        void AssertStopped()
        { Assert.That(visuals.activeSelf, Is.False); foreach (var ps in particles) { Assert.That(ps.isPlaying, Is.False); Assert.That(ps.particleCount, Is.Zero); } }
        [TearDown] public void DestroyFixture() { if (root) Object.DestroyImmediate(root); }

        [UnityTest] public IEnumerator BeforeKeepsBaseArtAndPhysicsWithoutWater()
        {
            var material = source.sharedMaterial; var collider = root.GetComponent<BoxCollider2D>(); var bounds = collider.bounds;
            yield return null; AssertStopped(); Assert.That(source.sprite, Is.SameAs(before));
            Assert.That(source.sharedMaterial, Is.SameAs(material)); Assert.That(collider.bounds, Is.EqualTo(bounds));
            Assert.That(root.GetComponentsInChildren<Collider2D>(true).Length, Is.EqualTo(1));
        }
        [UnityTest] public IEnumerator AfterEmitsAndReturningBeforeClearsLivingDrops()
        {
            source.sprite = after; Refresh(); yield return new WaitForSeconds(.25f);
            Assert.That(visuals.activeSelf, Is.True); Assert.That(particles.All(p => p.isPlaying && p.particleCount > 0), Is.True);
            Assert.That(overlays.All(r => r.sprite == after), Is.True);
            source.sprite = before; Refresh(); AssertStopped(); yield return null; AssertStopped();
        }
        [UnityTest] public IEnumerator UnknownMissingOrDisabledPresentationFailsClosed()
        {
            source.sprite = after; Refresh(); yield return new WaitForSeconds(.1f);
            source.sprite = null; Refresh(); AssertStopped();
            source.sprite = after; Refresh(); Set("afterSprite", null); Refresh(); AssertStopped();
            Set("afterSprite", after); Refresh(); effect.enabled = false; AssertStopped(); Assert.That(group.enabled, Is.False);
            effect.enabled = true; Refresh(); yield return null;
            Assert.That(visuals.activeSelf && group.enabled, Is.True);
            Set("sourceRenderer", null); Refresh(); AssertStopped();
        }
        [UnityTest] public IEnumerator WholeFountainTracksSourceDepthWithoutChangingBaseOrder()
        {
            source.sprite = after;
            foreach (int order in new[] { 123, -400 })
            {
                source.sortingOrder = order; Refresh(); yield return null;
                Assert.That(source.sortingOrder, Is.EqualTo(order)); Assert.That(group.sortingOrder, Is.EqualTo(order));
                Assert.That(group.sortingLayerID, Is.EqualTo(source.sortingLayerID));
                for (int i = 0; i < overlays.Length; i++) Assert.That(overlays[i].sortingOrder, Is.EqualTo(order + i + 1));
                foreach (var ps in particles) Assert.That(ps.GetComponent<ParticleSystemRenderer>().sortingOrder, Is.EqualTo(order + 3));
            }
        }
    }
}
#endif

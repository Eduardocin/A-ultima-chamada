#if UNITY_EDITOR
using System;
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("VillageV2")]
    public class VillageDecorPresentationTests
    {
        GameObject root;
        SpriteRenderer source, plant, pole;
        Sprite before, after;
        Light2D light;
        MonoBehaviour presentation;

        [SetUp] public void Fixture()
        {
            var type = Type.GetType("UltimaChamada.World.VillageDecorPresentation, UltimaChamada.Runtime");
            Assert.That(type, Is.Not.Null, "VILA-05: presentation component absent");
            before = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainBefore.png");
            after = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png");
            Assert.That(before && after, Is.True);
            root = new GameObject("VillageFixture"); source = root.AddComponent<SpriteRenderer>(); source.sprite = before;
            plant = Child("Plant", new Vector3(2, 1)); pole = Child("Pole", new Vector3(-2, 1));
            pole.gameObject.AddComponent<BoxCollider2D>().size = new Vector2(.28f, .28f);
            var emitter = new GameObject("Light"); emitter.transform.SetParent(pole.transform, false);
            light = emitter.AddComponent<Light2D>(); light.lightType = Light2D.LightType.Point; light.enabled = false;
            presentation = (MonoBehaviour)root.AddComponent(type);
            var so = new SerializedObject(presentation); so.FindProperty("sourceRenderer").objectReferenceValue = source;
            so.FindProperty("afterSprite").objectReferenceValue = after;
            var bindings = so.FindProperty("bindings"); bindings.arraySize = 2;
            Bind(bindings.GetArrayElementAtIndex(0), plant, null); Bind(bindings.GetArrayElementAtIndex(1), pole, light);
            so.ApplyModifiedPropertiesWithoutUndo(); Refresh();
        }
        SpriteRenderer Child(string name, Vector3 position)
        { var go = new GameObject(name); go.transform.SetParent(root.transform, false); go.transform.localPosition = position; var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = after; return sr; }
        void Bind(SerializedProperty p, SpriteRenderer sr, Light2D emitter)
        { p.FindPropertyRelative("renderer").objectReferenceValue = sr; p.FindPropertyRelative("before").objectReferenceValue = before; p.FindPropertyRelative("after").objectReferenceValue = after; p.FindPropertyRelative("light").objectReferenceValue = emitter; }
        void Set(string name, Object value)
        { var so = new SerializedObject(presentation); so.FindProperty(name).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        void Refresh() => presentation.GetType().GetMethod("RefreshPresentation").Invoke(presentation, null);
        [TearDown] public void Cleanup() { if (root) Object.DestroyImmediate(root); }
        [UnityTest] public IEnumerator BeforeRestoresPairedSpritesAndSwitchesLightOff()
        {
            plant.sprite = after; pole.sprite = after; light.enabled = true; Refresh(); yield return null;
            Assert.That(plant.sprite, Is.SameAs(before)); Assert.That(pole.sprite, Is.SameAs(before)); Assert.That(light.enabled, Is.False);
        }
        [UnityTest] public IEnumerator AfterLightsRealEmitterAndReversesWithoutAccumulation()
        {
            source.sprite = after; Refresh(); yield return null;
            Assert.That(plant.sprite, Is.SameAs(after)); Assert.That(pole.sprite, Is.SameAs(after)); Assert.That(light.enabled, Is.True);
            source.sprite = before; Refresh(); yield return null;
            Assert.That(plant.sprite, Is.SameAs(before)); Assert.That(pole.sprite, Is.SameAs(before)); Assert.That(light.enabled, Is.False);
            Assert.That(root.GetComponentsInChildren<Light2D>(true).Length, Is.EqualTo(1));
        }
        [UnityTest] public IEnumerator InvalidSourcePairOwnerOrDisabledComponentFailsClosed()
        {
            source.sprite = after; Refresh(); Assert.That(light.enabled, Is.True);
            Set("sourceRenderer", null); Refresh(); Assert.That(light.enabled, Is.False);
            Set("sourceRenderer", source); source.enabled = false; Refresh(); Assert.That(light.enabled, Is.False);
            source.enabled = true; pole.enabled = false; Refresh(); Assert.That(light.enabled, Is.False);
            pole.enabled = true; Refresh(); Assert.That(light.enabled, Is.True);
            var so = new SerializedObject(presentation); var p = so.FindProperty("bindings").GetArrayElementAtIndex(1).FindPropertyRelative("after"); p.objectReferenceValue = null; so.ApplyModifiedPropertiesWithoutUndo(); Refresh();
            Assert.That(light.enabled, Is.False); Assert.That(pole.sprite, Is.SameAs(before));
            p.objectReferenceValue = after; so.ApplyModifiedPropertiesWithoutUndo(); Refresh(); Assert.That(light.enabled, Is.True);
            presentation.enabled = false; yield return null; Assert.That(light.enabled, Is.False); Assert.That(plant.sprite, Is.SameAs(before));
        }
        [UnityTest] public IEnumerator PresentationPreservesSupportMaterialPhysicsAndDepth()
        {
            var position = pole.transform.localPosition; var material = pole.sharedMaterial; var collider = pole.GetComponent<BoxCollider2D>();
            pole.sortingOrder = -400; light.transform.localPosition = new Vector3(0, .2f);
            var geometry = EditorJsonUtility.ToJson(collider);
            foreach (var sprite in new[] { after, before, after, before })
            {
                source.sprite = sprite; Refresh(); yield return null;
                Assert.That(pole.transform.localPosition, Is.EqualTo(position)); Assert.That(pole.sharedMaterial, Is.SameAs(material));
                Assert.That(pole.sortingOrder, Is.EqualTo(-400)); Assert.That(EditorJsonUtility.ToJson(collider), Is.EqualTo(geometry));
                Assert.That(light.transform.localPosition, Is.EqualTo(new Vector3(0, .2f))); Assert.That(source.sprite, Is.SameAs(sprite));
            }
        }
    }
}
#endif

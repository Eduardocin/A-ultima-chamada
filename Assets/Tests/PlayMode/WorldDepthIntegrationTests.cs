#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UltimaChamada.World;

namespace UltimaChamada.Tests
{
    [Category("PlazaInfrastructure")]
    public class WorldDepthIntegrationTests
    {
        GameObject actor, scenery;
        [UnityTest] public IEnumerator CrossingFeetChangesOcclusionAndNullRendererIsSafe()
        {
            actor=new GameObject("Actor"); scenery=new GameObject("Scenery");
            var a=actor.AddComponent<SpriteRenderer>(); var b=scenery.AddComponent<SpriteRenderer>();
            Bind(actor,a); Bind(scenery,b);
            actor.transform.position=Vector3.up; yield return null;
            Assert.That(a.sortingOrder, Is.LessThan(b.sortingOrder));
            actor.transform.position=Vector3.down; yield return null;
            Assert.That(a.sortingOrder, Is.GreaterThan(b.sortingOrder));
            var data=new SerializedObject(actor.GetComponent<WorldDepthOrder>());data.FindProperty("targetRenderer").objectReferenceValue=null;data.ApplyModifiedPropertiesWithoutUndo();
            var original=a.sortingOrder; actor.transform.position=Vector3.up; yield return null;
            Assert.That(a.sortingOrder, Is.EqualTo(original));
        }
        static void Bind(GameObject go, SpriteRenderer sr)
        {
            var d=new SerializedObject(go.AddComponent<WorldDepthOrder>());
            d.FindProperty("feetAnchor").objectReferenceValue=go.transform;d.FindProperty("targetRenderer").objectReferenceValue=sr;d.ApplyModifiedPropertiesWithoutUndo();
        }
        [TearDown] public void Cleanup(){if(actor) Object.DestroyImmediate(actor); if(scenery) Object.DestroyImmediate(scenery);}
    }
}
#endif

#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UltimaChamada.Camera;

namespace UltimaChamada.Tests
{
    [Category("PlazaInfrastructure")]
    public class PlazaCameraIntegrationTests
    {
        GameObject cameraObject, target;
        [UnityTest] public IEnumerator FollowsTargetKeepsDepthAndRespondsToAspect()
        {
            cameraObject = new GameObject("Test camera"); cameraObject.transform.position = new Vector3(0,0,-10);
            var camera = cameraObject.AddComponent<UnityEngine.Camera>(); camera.orthographic = true; camera.orthographicSize=7.5f; camera.aspect=16f/9;
            target = new GameObject("Target"); target.transform.position=new Vector3(31,23,10);
            var follow=cameraObject.AddComponent<PlazaCameraFollow>();
            var data=new SerializedObject(follow); data.FindProperty("target").objectReferenceValue=target.transform; data.ApplyModifiedPropertiesWithoutUndo();
            yield return null; yield return null;
            Assert.That(camera.transform.position.x, Is.EqualTo(18.666667f).Within(.001));
            Assert.That(camera.transform.position.y, Is.EqualTo(16.5f).Within(.001));
            camera.aspect=4f/3; yield return null;
            Assert.That(camera.transform.position.x, Is.EqualTo(22).Within(.001));
            target.transform.position = new Vector3(-10,-8,20); yield return null;
            Assert.That(camera.transform.position, Is.EqualTo(new Vector3(-10,-8,-10)));
        }
        [UnityTest] public IEnumerator MissingTargetPreservesPosition()
        {
            cameraObject = new GameObject("No target"); cameraObject.transform.position = new Vector3(3,4,-10);
            cameraObject.AddComponent<PlazaCameraFollow>(); yield return null;
            Assert.That(cameraObject.transform.position, Is.EqualTo(new Vector3(3,4,-10)));
        }
        [TearDown] public void Cleanup() { if(cameraObject) Object.DestroyImmediate(cameraObject); if(target) Object.DestroyImmediate(target); }
    }
}
#endif

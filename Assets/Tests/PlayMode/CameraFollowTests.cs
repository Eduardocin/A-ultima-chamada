using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UltimaChamada.Camera;
using UnityEngine;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    public class CameraFollowTests
    {
        private readonly List<GameObject> objects = new List<GameObject>();
        private Transform cameraTransform;
        private CameraFollow follow;

        private Transform CreateObject(string name, Vector3 position)
        {
            var instance = new GameObject(name);
            objects.Add(instance);
            instance.transform.position = position;
            return instance.transform;
        }

        private void CreateCamera(Vector3 position)
        {
            cameraTransform = CreateObject("Camera follow test", position);
            var camera = cameraTransform.gameObject.AddComponent<UnityEngine.Camera>();
            camera.orthographic = true;
            camera.enabled = false;
            follow = cameraTransform.gameObject.AddComponent<CameraFollow>();
        }

        private void AssertPosition(Vector3 expected)
        {
            Assert.That(Vector3.Distance(cameraTransform.position, expected),
                Is.LessThanOrEqualTo(0.001f),
                $"Expected {expected}, got {cameraTransform.position}");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var instance in objects)
            {
                if (instance != null) Object.DestroyImmediate(instance);
            }
            objects.Clear();
        }

        [UnityTest]
        public IEnumerator FollowsXYAndPreservesInitialZ()
        {
            CreateCamera(new Vector3(0f, 0f, -10f));
            var target = CreateObject("Target", new Vector3(4f, 3f, 7f));
            follow.SetTarget(target);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(4f, 3f, -10f));

            target.position = new Vector3(-2f, 5f, -4f);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(-2f, 5f, -10f));
        }

        [UnityTest]
        public IEnumerator AppliesConfiguredXYOffset()
        {
            CreateCamera(new Vector3(0f, 0f, -10f));
            typeof(CameraFollow).GetField("offset", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(follow, new Vector2(2f, -1f));
            var target = CreateObject("Target", new Vector3(4f, 3f, 7f));
            follow.SetTarget(target);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(6f, 2f, -10f));

            target.position = new Vector3(-2f, 5f, 7f);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(0f, 4f, -10f));
        }

        [UnityTest]
        public IEnumerator RoomLimitsUseLiveViewportAndKeepOffsetAndDepth()
        {
            CreateCamera(new Vector3(0, 0, -10));
            var camera = cameraTransform.GetComponent<UnityEngine.Camera>();
            camera.orthographicSize = 5.4f;
            camera.aspect = 16f / 9f;
            typeof(CameraFollow).GetField("offset", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(follow, new Vector2(1, 1));
            var target = CreateObject("Room target", new Vector3(30,30,7));
            follow.SetTarget(target);
            follow.SetRoomBounds(new Rect(-12,-8,24,16));
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(2.4f,2.6f,-10));
            camera.aspect = 4f / 3f;
            target.position = new Vector3(-30,-30,7);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(-4.8f,-2.6f,-10));
            target.position = Vector3.zero;
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(1,1,-10));
            follow.ClearRoomBounds();
            target.position = new Vector3(30,30,7);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(31,31,-10));
        }

        [UnityTest]
        public IEnumerator MissingTargetKeepsCameraPosition()
        {
            CreateCamera(new Vector3(2f, 3f, -8f));
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(2f, 3f, -8f));
        }

        [UnityTest]
        public IEnumerator DestroyedTargetKeepsLastPosition()
        {
            CreateCamera(new Vector3(0f, 0f, -10f));
            var target = CreateObject("Target", new Vector3(4f, 3f, 7f));
            follow.SetTarget(target);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(4f, 3f, -10f));

            Object.Destroy(target.gameObject);
            yield return null;
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(4f, 3f, -10f));
        }

        [UnityTest]
        public IEnumerator SwitchingAndClearingTargetPreservesDepth()
        {
            CreateCamera(new Vector3(0f, 0f, -10f));
            var first = CreateObject("First target", new Vector3(4f, 3f, 7f));
            var second = CreateObject("Second target", new Vector3(-3f, 6f, 20f));
            follow.SetTarget(first);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(4f, 3f, -10f));

            follow.SetTarget(second);
            AssertPosition(new Vector3(4f, 3f, -10f));
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(-3f, 6f, -10f));

            follow.SetTarget(null);
            second.position = new Vector3(10f, 12f, 30f);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(-3f, 6f, -10f));
        }

        [UnityTest]
        public IEnumerator ReenableResumesWithoutRecapturingDepth()
        {
            CreateCamera(new Vector3(0f, 0f, -10f));
            var target = CreateObject("Target", new Vector3(4f, 3f, 7f));
            follow.SetTarget(target);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(4f, 3f, -10f));

            follow.enabled = false;
            target.position = new Vector3(-2f, 5f, 7f);
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(4f, 3f, -10f));

            cameraTransform.position = new Vector3(4f, 3f, -20f);
            follow.enabled = true;
            yield return new WaitForEndOfFrame();
            AssertPosition(new Vector3(-2f, 5f, -10f));
        }
    }
}

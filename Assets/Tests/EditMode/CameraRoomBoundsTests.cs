using NUnit.Framework;
using UltimaChamada.Camera;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class CameraRoomBoundsTests
    {
        // Removing viewport extents or clamping the wrong axis must fail these cases.
        [TestCase(-30f, 0f, 1.7777778f, -2.4f, 0f)]
        [TestCase(30f, 0f, 1.7777778f, 2.4f, 0f)]
        [TestCase(0f, 30f, 1.7777778f, 0f, 2.6f)]
        [TestCase(0f, -30f, 1.7777778f, 0f, -2.6f)]
        [TestCase(30f, 30f, 1.3333333f, 4.8f, 2.6f)]
        [TestCase(-30f, -30f, 1.3333333f, -4.8f, -2.6f)]
        [TestCase(1f, 1f, 1.3333333f, 1f, 1f)]
        public void ViewportFitsRoom(float x, float y, float aspect, float wantX, float wantY)
        {
            var result = CameraFollow.ClampToRoom(new Vector2(x, y), new Rect(-12,-8,24,16), 5.4f, aspect);
            Assert.That(result.x, Is.EqualTo(wantX).Within(0.0001f));
            Assert.That(result.y, Is.EqualTo(wantY).Within(0.0001f));
        }

        [Test]
        public void OversizedViewportCentersOnlyTheOverflowingAxis()
        {
            var result = CameraFollow.ClampToRoom(new Vector2(30,30), new Rect(2,-20,4,40), 5, 2);
            Assert.That(result, Is.EqualTo(new Vector2(4,15)));
            Assert.That(CameraFollow.ClampToRoom(new Vector2(-50,80), new Rect(2,3,4,6), 5, 2),
                Is.EqualTo(new Vector2(4,6)));
        }
    }
}

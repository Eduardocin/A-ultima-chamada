using NUnit.Framework;
using UltimaChamada.Camera;
using UnityEngine;

namespace UltimaChamada.Tests
{
    [Category("PlazaInfrastructure")]
    public class PlazaCameraFollowTests
    {
        private static readonly Rect Map = new Rect(-32, -24, 64, 48);
        [Test] public void CenterIsUnchangedAndDepthPreserved()
            => Assert.That(PlazaCameraFollow.ClampToMap(new Vector3(0,0,8), Map, 7.5f, 16f/9, -10), Is.EqualTo(new Vector3(0,0,-10)));
        [TestCase(1,1,16f/9,18.666667f)] [TestCase(-1,1,16f/9,18.666667f)]
        [TestCase(1,-1,16f/9,18.666667f)] [TestCase(-1,-1,16f/9,18.666667f)]
        [TestCase(1,1,4f/3,22)] [TestCase(-1,1,4f/3,22)]
        [TestCase(1,-1,4f/3,22)] [TestCase(-1,-1,4f/3,22)]
        public void ClampsEveryCorner(int x, int y, float aspect, float limit)
        {
            var result = PlazaCameraFollow.ClampToMap(new Vector3(x*31,y*23,2), Map,7.5f,aspect,-10);
            Assert.That(result.x, Is.EqualTo(x*limit).Within(.001));
            Assert.That(result.y, Is.EqualTo(y*16.5f).Within(.001));
            Assert.That(result.z, Is.EqualTo(-10));
        }
        [Test] public void OversizedViewportCentersOnlyAffectedAxis()
        {
            var result = PlazaCameraFollow.ClampToMap(new Vector3(31,23,0),Map,30,1,-10);
            Assert.That(result, Is.EqualTo(new Vector3(2,0,-10)));
            Assert.That(PlazaCameraFollow.ClampToMap(Vector3.one,Map,40,2,-10), Is.EqualTo(new Vector3(0,0,-10)));
        }
    }
}

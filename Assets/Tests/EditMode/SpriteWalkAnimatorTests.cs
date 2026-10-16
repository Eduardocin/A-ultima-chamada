using System.Linq;
using NUnit.Framework;
using UltimaChamada.Player;
using UnityEngine;
using Facing = UltimaChamada.Player.SpriteWalkAnimator.Facing;

namespace UltimaChamada.Tests
{
    public class SpriteWalkAnimatorTests
    {
        [TestCase(1f, 0f, Facing.Right)]
        [TestCase(-1f, 0f, Facing.Left)]
        [TestCase(0f, 1f, Facing.Up)]
        [TestCase(0f, -1f, Facing.Down)]
        public void AxisVelocityPicksMatchingRow(float x, float y, Facing expected)
        {
            Assert.That(SpriteWalkAnimator.SelectFacing(new Vector2(x, y), Facing.Down), Is.EqualTo(expected));
        }

        [Test]
        public void StoppingKeepsLastFacing()
        {
            Assert.That(SpriteWalkAnimator.SelectFacing(Vector2.zero, Facing.Left), Is.EqualTo(Facing.Left));
        }

        [Test]
        public void DiagonalKeepsCurrentVerticalFacing()
        {
            Assert.That(SpriteWalkAnimator.SelectFacing(new Vector2(1f, 1f), Facing.Up), Is.EqualTo(Facing.Up));
            Assert.That(SpriteWalkAnimator.SelectFacing(new Vector2(1f, 1f), Facing.Left), Is.EqualTo(Facing.Right));
        }

        [Test]
        public void FrontAndBackAlternateLegsByMirroringTheStride()
        {
            foreach (var facing in new[] { Facing.Down, Facing.Up })
            {
                var steps = new[] { 0, 1, 2, 3 }.Select(i => SpriteWalkAnimator.WalkStep(facing, i)).ToArray();
                Assert.That(steps[0], Is.EqualTo((1, false)));
                Assert.That(steps[2], Is.EqualTo((1, true)), "The second stride must use the other leg.");
                Assert.That(steps[1], Is.EqualTo((0, false)));
                Assert.That(steps[3], Is.EqualTo((0, false)));
            }
        }

        [Test]
        public void SideViewsNeverMirrorAndWrapAround()
        {
            foreach (var facing in new[] { Facing.Left, Facing.Right })
                for (var i = -4; i < 8; i++)
                    Assert.That(SpriteWalkAnimator.WalkStep(facing, i).flip, Is.False);
            Assert.That(SpriteWalkAnimator.WalkStep(Facing.Right, 4), Is.EqualTo(SpriteWalkAnimator.WalkStep(Facing.Right, 0)));
        }
    }
}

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
    }
}

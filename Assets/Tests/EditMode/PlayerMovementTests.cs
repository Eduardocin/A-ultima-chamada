using NUnit.Framework;
using UltimaChamada.Player;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class PlayerMovementTests
    {
        [Test]
        public void DiagonalHasSameSpeedAsAxis()
        {
            Assert.That(PlayerMovement.CalculateVelocity(Vector2.right, 3f).magnitude, Is.EqualTo(3f).Within(0.001f));
            Assert.That(PlayerMovement.CalculateVelocity(Vector2.one, 3f).magnitude, Is.EqualTo(3f).Within(0.001f));
        }

        [Test]
        public void ReleaseStopsMovement()
        {
            Assert.That(PlayerMovement.CalculateVelocity(Vector2.zero, 3f), Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void SmallInputKeepsItsMagnitude()
        {
            Assert.That(PlayerMovement.CalculateVelocity(new Vector2(0.25f, 0f), 3f).x, Is.EqualTo(0.75f).Within(0.001f));
        }
    }
}

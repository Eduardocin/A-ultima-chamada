using System.Collections;
using NUnit.Framework;
using UltimaChamada.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    public class PlayerMovementPhysicsTests
    {
        private Scene scene;
        private GameObject player;
        private PlayerMovement movement;
        private Rigidbody2D body;

        [SetUp]
        public void SetUp()
        {
            scene = SceneManager.CreateScene("Movement physics test", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
            player = new GameObject("Player");
            SceneManager.MoveGameObjectToScene(player, scene);
            body = player.AddComponent<Rigidbody2D>();
            player.AddComponent<BoxCollider2D>();
            movement = player.AddComponent<PlayerMovement>();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            foreach (var root in scene.GetRootGameObjects()) Object.DestroyImmediate(root);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        private void Step(Vector2 input, int count)
        {
            for (var i = 0; i < count; i++)
            {
                movement.SetMoveInput(input);
                movement.SendMessage("FixedUpdate");
                scene.GetPhysicsScene2D().Simulate(0.02f);
            }
        }

        private void CreateObstacle()
        {
            var obstacle = new GameObject("Obstacle");
            SceneManager.MoveGameObjectToScene(obstacle, scene);
            obstacle.AddComponent<BoxCollider2D>().size = Vector2.one * 2f;
        }

        [TestCase(1f, 0f)]
        [TestCase(-1f, 0f)]
        [TestCase(0f, 1f)]
        [TestCase(0f, -1f)]
        public void SolidFacesBlockAndAllowRetreat(float x, float y)
        {
            CreateObstacle();
            var outward = new Vector2(x, y);
            body.position = outward * 3f;
            Step(-outward, 100);
            Assert.That(Vector2.Dot(body.position, outward), Is.GreaterThanOrEqualTo(1.45f));
            var contactPosition = body.position;
            Step(outward, 25);
            Assert.That(Vector2.Dot(body.position - contactPosition, outward), Is.GreaterThan(1f));
        }

        [TestCase(1f, 1f)]
        [TestCase(-1f, 1f)]
        [TestCase(1f, -1f)]
        [TestCase(-1f, -1f)]
        public void SolidCornersBlockAndAllowRetreat(float x, float y)
        {
            CreateObstacle();
            var outward = new Vector2(x, y).normalized;
            body.position = new Vector2(x, y) * 3f;
            for (var i = 0; i < 100; i++)
            {
                Step(-outward, 1);
                // Sliding along either face is valid; the player must stay outside the box.
                Assert.That(Mathf.Max(Mathf.Abs(body.position.x), Mathf.Abs(body.position.y)),
                    Is.GreaterThanOrEqualTo(1.45f));
            }
            var contactPosition = body.position;
            Step(outward, 25);
            Assert.That(Vector2.Dot(body.position - contactPosition, outward), Is.GreaterThan(1f));
        }

        [TestCase(30)]
        [TestCase(60)]
        [TestCase(144)]
        public void SpeedDoesNotDependOnRenderRate(int renderRate)
        {
            var previousFrame = -1;
            for (var step = 0; step < 50; step++)
            {
                var frame = Mathf.FloorToInt(step * 0.02f * renderRate);
                if (frame != previousFrame) movement.SetMoveInput(Vector2.right);
                previousFrame = frame;
                movement.SendMessage("FixedUpdate");
                scene.GetPhysicsScene2D().Simulate(0.02f);
            }
            Assert.That(body.position.x, Is.EqualTo(3f).Within(0.05f));
            Assert.That(body.position.y, Is.EqualTo(0f).Within(0.05f));
        }

        [Test]
        public void DisabledControlsStopImmediately()
        {
            Step(Vector2.right, 1);
            movement.SetControlEnabled(false);
            Assert.That(movement.ControlEnabled, Is.False);
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
            Step(Vector2.up, 1);
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
            movement.SetControlEnabled(true);
            Step(Vector2.up, 1);
            Assert.That(body.linearVelocity.y, Is.EqualTo(3f).Within(0.001f));
        }

        [Test]
        public void DisablingComponentStopsAndClearsMovement()
        {
            Step(Vector2.right, 1);
            movement.enabled = false;
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
            movement.enabled = true;
            movement.SendMessage("FixedUpdate");
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void ReleaseHasNoDriftOrGravity()
        {
            Step(Vector2.right, 10);
            var stoppedAt = body.position;
            Step(Vector2.zero, 50);
            Assert.That(Vector2.Distance(body.position, stoppedAt), Is.LessThan(0.001f));
        }
    }
}

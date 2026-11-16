#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UltimaChamada.Player;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    // Local physics scenes need one simulation AFTER the runtime FixedUpdate callbacks per tick.
    [DefaultExecutionOrder(1000)]
    public sealed class EliasLocalPhysicsDriver : MonoBehaviour
    {
        public PhysicsScene2D physics;
        public int TickCount { get; private set; }
        void FixedUpdate() { if (physics.IsValid()) { physics.Simulate(Time.fixedDeltaTime); TickCount++; } }
    }

    public class EliasWalkTests
    {
        Scene scene;
        PlayerMovement movement;
        Rigidbody2D body;
        SpriteRenderer renderer;
        Component animator;
        PhysicsScene2D physics;
        EliasLocalPhysicsDriver physicsDriver;
        // Free-movement checks need clear space; the plaza dressing can block the old route.
        // The wall test below creates its own obstacle in this isolated part of the same scene.
        readonly Vector2 start = new Vector2(0, -100);

        [UnitySetUp]
        public IEnumerator LoadV2()
        {
            scene = EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/PlazaTerrainV2Prototype.unity",
                new LoadSceneParameters(LoadSceneMode.Additive, LocalPhysicsMode.Physics2D));
            yield return null;
            var plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza");
            movement = plaza.GetComponentInChildren<PlayerMovement>();
            movement.GetComponent<FoundationInputRouter>().enabled = false;
            movement.GetComponent<PlayerInputReader>().enabled = false;
            body = movement.GetComponent<Rigidbody2D>();
            renderer = movement.GetComponent<SpriteRenderer>();
            animator = movement.GetComponent("EliasWalkAnimator");
            Assert.That(animator, Is.Not.Null, "ELIAS-06: caminhada ainda não integrada ao player da V2");
            physics = scene.GetPhysicsScene2D();
            var driver = new GameObject("EliasLocalPhysicsDriver");
            SceneManager.MoveGameObjectToScene(driver, scene);
            physicsDriver = driver.AddComponent<EliasLocalPhysicsDriver>();
            physicsDriver.physics = physics;
            movement.transform.position = start;
            body.position = start;
            animator.gameObject.SetActive(false);
            animator.gameObject.SetActive(true);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (!scene.IsValid() || !scene.isLoaded) yield break;
            foreach (var root in scene.GetRootGameObjects()) Object.DestroyImmediate(root);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        T State<T>(string property) => (T)animator.GetType().GetProperty(property).GetValue(animator);
        string Facing => animator.GetType().GetProperty("Facing").GetValue(animator).ToString();

        IEnumerator Step(Vector2 input)
        {
            movement.SetMoveInput(input);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            yield return null;
        }

        [UnityTest]
        public IEnumerator FourDirectionsCycleAllFramesAndStopFacingLastDirection()
        {
            foreach (var pair in new[] { (Vector2.down, "Down"), (Vector2.left, "Left"),
                         (Vector2.right, "Right"), (Vector2.up, "Up") })
            {
                movement.transform.position = start; body.position = start;
                animator.gameObject.SetActive(false); animator.gameObject.SetActive(true);
                var seen = new HashSet<Sprite>();
                int firstTick = physicsDriver.TickCount;
                for (int i = 0; i < 14; i++)
                {
                    yield return Step(pair.Item1);
                    Assert.That(Facing, Is.EqualTo(pair.Item2),
                        $"Direction={pair.Item2}, step={i}, position={body.position}, velocity={body.linearVelocity}, physicsTicks={physicsDriver.TickCount - firstTick}");
                    Assert.That(State<bool>("IsWalking"), Is.True);
                    Assert.That(renderer.sprite, Is.Not.Null);
                    Assert.That(renderer.flipX || renderer.flipY, Is.False, "ELIAS-01: corpo espelhado");
                    seen.Add(renderer.sprite);
                }
                Assert.That(seen.Count, Is.EqualTo(4), "ELIAS-02: fases ausentes em " + pair.Item2);
                // The final rendered frame may include extra FixedUpdates. Measure actual physics time.
                float expectedDistance = 5f * Time.fixedDeltaTime * (physicsDriver.TickCount - firstTick);
                Assert.That(Vector2.Distance(body.position, start), Is.EqualTo(expectedDistance).Within(.05f), "ELIAS-06: velocidade alterada");
                yield return Step(Vector2.zero);
                Assert.That(State<bool>("IsWalking"), Is.False);
                Assert.That(Facing, Is.EqualTo(pair.Item2));
                Assert.That(renderer.sprite.name, Does.Contain("Idle"));
                var idle = renderer.sprite;
                yield return Step(Vector2.zero);
                Assert.That(renderer.sprite, Is.SameAs(idle));
            }
        }

        [UnityTest]
        public IEnumerator DiagonalTieKeepsPreviousAxisAndReenableResetsSampling()
        {
            yield return Step(Vector2.right);
            yield return Step(Vector2.one);
            Assert.That(Facing, Is.EqualTo("Right"));
            yield return Step(Vector2.up);
            yield return Step(Vector2.one);
            Assert.That(Facing, Is.EqualTo("Up"));
            movement.SetMoveInput(Vector2.zero); body.linearVelocity = Vector2.zero;
            animator.gameObject.SetActive(false); body.position += Vector2.right * 10;
            animator.gameObject.SetActive(true);
            yield return Step(Vector2.zero);
            Assert.That(State<bool>("IsWalking"), Is.False);
            Assert.That(State<int>("FrameIndex"), Is.EqualTo(0));
            Assert.That(Facing, Is.EqualTo("Up"));
        }

        [UnityTest]
        public IEnumerator SolidWallStopsBothMovementAndWalkAndAllowsLeaving()
        {
            var obstacle = new GameObject("EliasWalkTestWall");
            SceneManager.MoveGameObjectToScene(obstacle, scene);
            obstacle.transform.position = start + Vector2.up;
            var wall = obstacle.AddComponent<BoxCollider2D>(); wall.size = new Vector2(3, .2f);
            Physics2D.SyncTransforms();
            for (int i = 0; i < 28; i++) yield return Step(Vector2.up);
            Assert.That(body.position.y, Is.LessThan(start.y + 1));
            Assert.That(movement.GetComponent<Collider2D>().Distance(wall).distance, Is.LessThan(.03f));
            Assert.That(State<bool>("IsWalking"), Is.False, "ELIAS-06: caminha parado contra parede");
            var stopped = body.position;
            for (int i = 0; i < 5; i++) yield return Step(Vector2.down);
            Assert.That(body.position.y, Is.LessThan(stopped.y - .4f));
            Assert.That(State<bool>("IsWalking"), Is.True);
            Assert.That(Facing, Is.EqualTo("Down"));
        }
    }
}
#endif

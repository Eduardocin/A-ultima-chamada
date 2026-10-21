#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Camera;
using UltimaChamada.Player;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.Tilemaps;

namespace UltimaChamada.Tests
{
    public class FoundationRoomTests
    {
        private Scene scene;
        private Rigidbody2D body;
        private PlayerMovement movement;
        private UnityEngine.Camera camera;
        private TilemapCollider2D walls;

        private T One<T>() where T:Component => scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).Single();
        [UnitySetUp] public IEnumerator Setup()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Foundation.unity",new LoadSceneParameters(LoadSceneMode.Single));
            scene=SceneManager.GetActiveScene();
            movement=One<PlayerMovement>(); body=movement.GetComponent<Rigidbody2D>(); camera=One<UnityEngine.Camera>();
            One<FoundationInputRouter>().enabled=false; One<PlayerInputReader>().enabled=false;
            walls=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<TilemapCollider2D>()).SingleOrDefault();
        }
        [UnityTearDown] public IEnumerator Teardown()
        {
            foreach(var root in scene.GetRootGameObjects()) root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("Room cleanup"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [Test] public void SavedWallsMergeIntoSolidComposite()
        {
            Assert.That(walls,Is.Not.Null,"FE-03 requires a persisted TilemapCollider2D.");
            Assert.That(walls.compositeOperation,Is.EqualTo(Collider2D.CompositeOperation.Merge));
            var composite=walls.GetComponent<CompositeCollider2D>();
            Assert.That(composite,Is.Not.Null); Assert.That(composite.isTrigger,Is.False);
            Assert.That(composite.pathCount,Is.GreaterThan(0));
            Assert.That(walls.attachedRigidbody.bodyType,Is.EqualTo(RigidbodyType2D.Static));
            Assert.That(walls.GetComponent<Tilemap>().GetUsedTilesCount(),Is.GreaterThan(0));
        }

        private void Place(Vector2 position)
        {
            movement.SetMoveInput(Vector2.zero); body.linearVelocity=Vector2.zero;
            body.position=position; body.transform.position=position; Physics2D.SyncTransforms();
        }
        private IEnumerator Ticks(int count)
        {
            for(var i=0;i<count;i++) yield return new WaitForFixedUpdate();
        }

        [UnityTest] public IEnumerator FacesCornersAndTileSeamsBlockAndAllowRetreat()
        {
            Assert.That(walls,Is.Not.Null);
            var starts=new[]{new Vector2(10.5f,0.25f),new Vector2(-10.5f,0.25f),new Vector2(0.25f,6.5f),new Vector2(0.25f,-6.5f),
                new Vector2(10.5f,6.5f),new Vector2(-10.5f,6.5f),new Vector2(10.5f,-6.5f),new Vector2(-10.5f,-6.5f)};
            var directions=new[]{Vector2.right,Vector2.left,Vector2.up,Vector2.down,new Vector2(1,1),new Vector2(-1,1),new Vector2(1,-1),new Vector2(-1,-1)};
            for(var i=0;i<starts.Length;i++)
            {
                Place(starts[i]); movement.SetMoveInput(directions[i]); yield return Ticks(40);
                var bounds=body.GetComponent<BoxCollider2D>().bounds;
                Assert.That(bounds.max.x,Is.LessThanOrEqualTo(11.8f),"east case "+i);
                Assert.That(bounds.min.x,Is.GreaterThanOrEqualTo(-11.8f),"west case "+i);
                Assert.That(bounds.max.y,Is.LessThanOrEqualTo(7.8f),"north case "+i);
                Assert.That(bounds.min.y,Is.GreaterThanOrEqualTo(-7.8f),"south case "+i);
                var distance=body.GetComponent<BoxCollider2D>().Distance(walls.GetComponent<CompositeCollider2D>()).distance;
                Assert.That(distance,Is.InRange(-0.05f,0.1f),"must reach the wall, case "+i);
                var contact=body.position; movement.SetMoveInput(-directions[i]); yield return Ticks(12);
                Assert.That(Vector2.Dot(body.position-contact,-directions[i].normalized),Is.GreaterThan(0.3f),"retreat case "+i);
            }
        }

        [UnityTest] public IEnumerator SavedCameraLimitsContainViewportAtEveryRoomEdge()
        {
            var originalSize=camera.orthographicSize;
            foreach(var aspect in new[]{16f/9f,4f/3f})
            {
                camera.aspect=aspect;
                foreach(var position in new[]{new Vector2(11,7),new Vector2(-11,7),new Vector2(11,-7),new Vector2(-11,-7)})
                {
                    Place(position); yield return new WaitForEndOfFrame();
                    var p=camera.transform.position;
                    Assert.That(p.x-camera.orthographicSize*aspect,Is.GreaterThanOrEqualTo(-12.251f));
                    Assert.That(p.x+camera.orthographicSize*aspect,Is.LessThanOrEqualTo(12.251f));
                    Assert.That(p.y-camera.orthographicSize,Is.GreaterThanOrEqualTo(-8.251f));
                    Assert.That(p.y+camera.orthographicSize,Is.LessThanOrEqualTo(8.251f));
                    Assert.That(p.z,Is.EqualTo(-10f)); Assert.That(camera.orthographicSize,Is.EqualTo(originalSize));
                }
            }
        }
    }
}
#endif

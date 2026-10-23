#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UltimaChamada.Player;
using UltimaChamada.World;
using Object=UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("PlazaDressing")]
    public class PlazaDressingIntegrationTests
    {
        Scene loaded, isolated;
        GameObject player, clone;
        [Serializable] public class Slice {public string id,decision,destination;public bool required;}
        [Serializable] public class Catalog {public Slice[] slices;}
        [Serializable] public class Route {public Vector2[] points;}
        [Serializable] public class Routes {public Route[] routes;}
        [SetUp] public void Setup(){isolated=SceneManager.CreateScene("Dressing isolated contact",new CreateSceneParameters(LocalPhysicsMode.Physics2D));}
        [UnitySetUp] public IEnumerator LoadMap()
        {
            loaded=EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/PlazaExplorationPrototype.unity",new LoadSceneParameters(LoadSceneMode.Additive,LocalPhysicsMode.Physics2D));yield return null;
        }
        Transform Dressing()
        {
            var root=loaded.GetRootGameObjects().Single(r=>r.name=="Plaza").transform.Find("Environment/Dressing");
            Assert.That(root,Is.Not.Null,"Approved dressing subtree must exist in saved map");return root;
        }
        [UnityTest] public IEnumerator DressingContainsRequiredFamiliesAndValidReferences()
        {
            var root=Dressing();var sprites=root.GetComponentsInChildren<SpriteRenderer>(true);
            var catalog=JsonUtility.FromJson<Catalog>(File.ReadAllText("docs/plaza-dressing-slices.json"));
            foreach(var slice in catalog.slices.Where(s=>s.required))
            {Assert.That(slice.decision,Is.EqualTo("accepted"),slice.id);Assert.That(sprites.Any(sr=>AssetDatabase.GetAssetPath(sr.sprite)==slice.destination),Is.True,"Missing "+slice.id);}
            foreach(string region in new[]{"Fountain","Garden","Commerce","Investigation","Exit"})Assert.That(root.Find(region),Is.Not.Null,region);
            foreach(var t in root.GetComponentsInChildren<Transform>(true))Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject),Is.Zero,t.name);
            foreach(var sr in sprites)
            {
                Assert.That(sr.sprite,Is.Not.Null);Assert.That(sr.transform.lossyScale.x,Is.EqualTo(sr.transform.lossyScale.y).Within(.0001));
                var depth=sr.GetComponent<WorldDepthOrder>();Assert.That(depth,Is.Not.Null,sr.name);
                var data=new SerializedObject(depth);Assert.That(data.FindProperty("feetAnchor").objectReferenceValue,Is.EqualTo(sr.transform));Assert.That(data.FindProperty("targetRenderer").objectReferenceValue,Is.EqualTo(sr));
                Assert.That(sr.GetComponent<Collider2D>(),Is.Not.Null,sr.name+" requires base footprint");
            }
            yield return null;
        }
        [UnityTest] public IEnumerator DressedDestinationsKeepTwoUnitRoutes()
        {
            Dressing();Physics2D.SyncTransforms();var physics=loaded.GetPhysicsScene2D();var hits=new Collider2D[64];var filter=new ContactFilter2D().NoFilter();
            var routes=JsonUtility.FromJson<Routes>(File.ReadAllText("docs/plaza-level-design-layout.json")).routes;
            foreach(var route in routes)for(int segment=1;segment<route.points.Length;segment++)
            {
                var from=route.points[segment-1];var to=route.points[segment];int steps=Mathf.CeilToInt(Vector2.Distance(from,to)/.5f);
                for(int i=0;i<=steps;i++)
                {
                    var point=Vector2.Lerp(from,to,(float)i/steps);int count=physics.OverlapBox(point,new Vector2(2,2),0,filter,hits);
                    Assert.That(count,Is.LessThan(hits.Length),"Contact query overflow");
                    for(int j=0;j<count;j++)Assert.That(hits[j].attachedRigidbody,Is.Not.Null,$"Solid {hits[j].name} blocks two-unit route at {point}");
                }
            }
            var gate=Dressing().Find("Exit/ClosedGate").GetComponent<SpriteRenderer>();Assert.That(gate.bounds.max.y,Is.LessThanOrEqualTo(24),"Gate artwork outside map");yield return null;
        }
        [UnityTest] public IEnumerator DressingFootprintsCollideAndPermitRetreat()
        {
            var solids=Dressing().GetComponentsInChildren<Collider2D>();Assert.That(solids.Length,Is.GreaterThan(10));
            player=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/PlazaPlayer.prefab"));player.GetComponent<PlayerInputReader>().enabled=false;player.GetComponent<FoundationInputRouter>().enabled=false;SceneManager.MoveGameObjectToScene(player,isolated);
            var body=player.GetComponent<Rigidbody2D>();var capsule=player.GetComponent<Collider2D>();var movement=player.GetComponent<PlayerMovement>();var physics=isolated.GetPhysicsScene2D();
            foreach(var original in solids)
            {
                clone=Object.Instantiate(original.gameObject);SceneManager.MoveGameObjectToScene(clone,isolated);clone.transform.position=Vector3.zero;clone.transform.localScale=original.transform.lossyScale;Physics2D.SyncTransforms();var solid=clone.GetComponent<Collider2D>();
                foreach(var outward in new[]{Vector2.left,Vector2.right,Vector2.up,Vector2.down,new Vector2(1,1).normalized})
                {
                    float radius=Mathf.Max(solid.bounds.extents.x,solid.bounds.extents.y);body.position=(Vector2)solid.bounds.center+outward*(radius+.8f)-capsule.offset;
                    for(int i=0;i<60;i++){movement.SetMoveInput(-outward);movement.SendMessage("FixedUpdate");physics.Simulate(.02f);Assert.That(capsule.Distance(solid).distance,Is.GreaterThanOrEqualTo(-.035f),original.name);}
                    var start=body.position;for(int i=0;i<12;i++){movement.SetMoveInput(outward);movement.SendMessage("FixedUpdate");physics.Simulate(.02f);}
                    Assert.That(Vector2.Dot(body.position-start,outward),Is.GreaterThan(.2f),"Cannot retreat from "+original.name);
                }
                Object.DestroyImmediate(clone);clone=null;
            }
            yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(clone)Object.DestroyImmediate(clone);if(player)Object.DestroyImmediate(player);
            if(loaded.IsValid()&&loaded.isLoaded){foreach(var root in loaded.GetRootGameObjects())Object.DestroyImmediate(root);yield return SceneManager.UnloadSceneAsync(loaded);}if(isolated.IsValid()&&isolated.isLoaded)yield return SceneManager.UnloadSceneAsync(isolated);
        }
    }
}
#endif

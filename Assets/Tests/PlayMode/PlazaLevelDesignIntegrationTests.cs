#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.Tilemaps;
using UltimaChamada.Player;
using UltimaChamada.Camera;
using Object=UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("PlazaLevelDesign")]
    public class PlazaLevelDesignIntegrationTests
    {
        Scene loaded;
        Transform root;
        [Serializable] public class Route {public string id;public Vector2[] points;}
        [Serializable] public class Layout {public Route[] routes;}
        [UnitySetUp] public IEnumerator LoadMap()
        {
            loaded=EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/PlazaExplorationPrototype.unity",new LoadSceneParameters(LoadSceneMode.Additive,LocalPhysicsMode.Physics2D));
            yield return null;root=loaded.GetRootGameObjects().Single(g=>g.name=="Plaza").transform;
            foreach(var movement in root.GetComponentsInChildren<PlayerMovement>()){movement.GetComponent<PlayerInputReader>().enabled=false;movement.GetComponent<FoundationInputRouter>().enabled=false;}
        }
        [UnityTest] public IEnumerator RevisedPlazaSeparatesSurfacesAndKeepsSharedReferences()
        {
            Assert.That(root.Find("LayoutRevision_LD01"),Is.Not.Null,"Approved level-design revision not authored");
            var ground=root.Find("Grid/Ground").GetComponent<Tilemap>();
            foreach(string name in new[]{"Ground","Paths","GroundDetails"})
            {
                var layer=root.Find("Grid/"+name);Assert.That(layer,Is.Not.Null,name);
                Assert.That(layer.GetComponent<Tilemap>(),Is.Not.Null);Assert.That(layer.GetComponent<TilemapRenderer>(),Is.Not.Null);
                Assert.That(layer.GetComponents<Collider2D>(),Is.Empty,"Decorative surface must not collide");
            }
            Assert.That(ground.cellBounds.position,Is.EqualTo(new Vector3Int(-32,-24,0)));Assert.That(ground.cellBounds.size,Is.EqualTo(new Vector3Int(64,48,1)));
            int cells=0;foreach(var p in ground.cellBounds.allPositionsWithin)if(ground.HasTile(p))cells++;
            Assert.That(cells,Is.EqualTo(3072));
            Assert.That(ground.GetComponentInParent<Grid>().cellSize,Is.EqualTo(Vector3.one));
            var player=root.GetComponentInChildren<PlayerMovement>();
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/PlazaPlayer.prefab");Assert.That(prefab,Is.Not.Null);
            Assert.That(player.GetComponent<CapsuleCollider2D>().size,Is.EqualTo(prefab.GetComponent<CapsuleCollider2D>().size));
            Assert.That(new SerializedObject(player).FindProperty("speed").floatValue,Is.EqualTo(5));
            var camera=root.GetComponentInChildren<UnityEngine.Camera>();Assert.That(camera.orthographicSize,Is.EqualTo(7.5f));
            var follow=new SerializedObject(camera.GetComponent<PlazaCameraFollow>());Assert.That(follow.FindProperty("target").objectReferenceValue,Is.EqualTo(player.transform));
            var input=new SerializedObject(player.GetComponent<PlayerInputReader>());
            foreach(string field in new[]{"moveAction","interactAction","cancelAction"})Assert.That(AssetDatabase.GetAssetPath(input.FindProperty(field).objectReferenceValue),Is.EqualTo("Assets/Settings/FoundationControls.inputactions"));
            foreach(var t in root.GetComponentsInChildren<Transform>(true))Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject),Is.Zero,t.name);
            yield return null;
        }
        [UnityTest] public IEnumerator RevisedPlazaRoutesAreConnectedAndTwoUnitsWide()
        {
            Assert.That(root.Find("LayoutRevision_LD01"),Is.Not.Null,"Approved level-design revision not authored");
            var paths=root.Find("Grid/Paths").GetComponent<Tilemap>();
            var layout=JsonUtility.FromJson<Layout>(File.ReadAllText("docs/plaza-level-design-layout.json"));
            var visited=new HashSet<Vector3Int>();var queue=new Queue<Vector3Int>();var start=paths.WorldToCell(new Vector2(0,-18));
            Assert.That(paths.HasTile(start),Is.True,"Spawn must connect to the visible path");visited.Add(start);queue.Enqueue(start);
            var directions=new[]{Vector3Int.left,Vector3Int.right,Vector3Int.up,Vector3Int.down};
            while(queue.Count>0){var cell=queue.Dequeue();foreach(var direction in directions){var next=cell+direction;if(paths.HasTile(next)&&visited.Add(next))queue.Enqueue(next);}}
            Physics2D.SyncTransforms();var physics=loaded.GetPhysicsScene2D();var hits=new Collider2D[128];var filter=ContactFilter2D.noFilter;
            foreach(var route in layout.routes)for(int segment=1;segment<route.points.Length;segment++)
            {
                var a=route.points[segment-1];var b=route.points[segment];int steps=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(a,b)/.5f));
                for(int i=0;i<=steps;i++)
                {
                    var point=Vector2.Lerp(a,b,(float)i/steps);Assert.That(visited.Contains(paths.WorldToCell(point)),Is.True,$"Disconnected visible route {route.id} at {point}");
                    int count=physics.OverlapBox(point,new Vector2(2,2),0,filter,hits);Assert.That(count,Is.LessThan(hits.Length),"Query overflow");
                    for(int j=0;j<count;j++)Assert.That(hits[j].attachedRigidbody,Is.Not.Null,$"{route.id}: {hits[j].name} blocks 2-unit corridor at {point}");
                }
            }
            yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {if(loaded.IsValid()&&loaded.isLoaded){foreach(var go in loaded.GetRootGameObjects())Object.DestroyImmediate(go);yield return SceneManager.UnloadSceneAsync(loaded);}loaded=default;}
    }
}
#endif

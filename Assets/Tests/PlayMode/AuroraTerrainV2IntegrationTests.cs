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
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.Tilemaps;
using UltimaChamada.Player;
using UltimaChamada.Camera;
using Object=UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("AuroraTerrainV2")]
    public class AuroraTerrainV2IntegrationTests
    {
        Scene loaded; Transform root;
        [Serializable] public class Route {public string id; public Vector2[] points;}
        [Serializable] public class Routes {public Route[] routes;}
        [UnitySetUp] public IEnumerator LoadMap()
        {
            loaded=EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/PlazaTerrainV2Prototype.unity",new LoadSceneParameters(LoadSceneMode.Additive,LocalPhysicsMode.Physics2D));
            yield return null;
            root=loaded.GetRootGameObjects().Single(g=>g.name=="Plaza").transform;
            root.GetComponentInChildren<PlayerInputReader>().enabled=false;
            root.GetComponentInChildren<FoundationInputRouter>().enabled=false;
        }
        Tilemap Ground()
        {
            Assert.That(root.Find("AuroraTerrainV2Revision"),Is.Not.Null,"FULL-01: full expansion marker absent");
            return root.Find("Grid/TerrainV2Ground").GetComponent<Tilemap>();
        }
        static bool IsGreen(Tilemap map,Vector3Int cell)=>map.GetTile(cell)&&!map.GetTile(cell).name.StartsWith("Stone_");
        [UnityTest] public IEnumerator FullMapHasSevenConnectedBedsAndPavedFountain()
        {
            var map=Ground();
            Assert.That(map.cellBounds.position,Is.EqualTo(new Vector3Int(-32,-24,0)));
            Assert.That(map.cellBounds.size,Is.EqualTo(new Vector3Int(64,48,1)));
            Assert.That(map.GetComponent<TilemapRenderer>().enabled,Is.True);
            Assert.That(map.GetComponents<Collider2D>(),Is.Empty);
            Assert.That(map.GetComponentInParent<Grid>().cellSize,Is.EqualTo(Vector3.one));
            var green=new HashSet<Vector3Int>();
            foreach(var p in map.cellBounds.allPositionsWithin)
            {
                Assert.That(map.HasTile(p),Is.True,"FULL-01 hole at "+p);
                Assert.That(AssetDatabase.GetAssetPath(map.GetTile(p)),Does.Contain("/AuroraTerrainV2/Before/"));
                if(IsGreen(map,p))green.Add(p);
                if(Mathf.Abs(p.x+.5f)<4&&Mathf.Abs(p.y+.5f)<4)Assert.That(IsGreen(map,p),Is.False,"FULL-02 green disk under fountain");
            }
            int beds=0;
            var directions=new[]{Vector3Int.up,Vector3Int.right,Vector3Int.down,Vector3Int.left};
            while(green.Count>0)
            {
                int cells=0; var queue=new Queue<Vector3Int>();var first=green.First();green.Remove(first);queue.Enqueue(first);
                while(queue.Count>0){var p=queue.Dequeue();cells++;foreach(var d in directions)if(green.Remove(p+d))queue.Enqueue(p+d);}
                Assert.That(cells,Is.GreaterThanOrEqualTo(4),"FULL-02 fragmented bed");beds++;
            }
            Assert.That(beds,Is.EqualTo(9),"FULL-02's seven original beds plus the two gardens approved by JAR-02/03");
            foreach(string name in new[]{"Ground","Paths","GroundDetails"})Assert.That(root.Find("Grid/"+name).GetComponent<TilemapRenderer>().enabled,Is.False,"Legacy terrain still visible");
            Assert.That(root.Find("Environment/SurfaceGeometry").gameObject.activeSelf,Is.False);
            yield return null;
        }
        [UnityTest] public IEnumerator ApprovedRoutesRemainPavedAndTwoUnitsWide()
        {
            var map=Ground();var routes=JsonUtility.FromJson<Routes>(File.ReadAllText("docs/plaza-level-design-layout.json"));
            var visited=new HashSet<Vector3Int>();var queue=new Queue<Vector3Int>();var start=map.WorldToCell(new Vector2(0,-18));visited.Add(start);queue.Enqueue(start);
            Assert.That(IsGreen(map,start),Is.False);
            while(queue.Count>0){var p=queue.Dequeue();foreach(var d in new[]{Vector3Int.up,Vector3Int.right,Vector3Int.down,Vector3Int.left}){var q=p+d;if(map.HasTile(q)&&!IsGreen(map,q)&&visited.Add(q))queue.Enqueue(q);}}
            Physics2D.SyncTransforms();var physics=loaded.GetPhysicsScene2D();var hits=new Collider2D[128];
            foreach(var route in routes.routes)for(int s=1;s<route.points.Length;s++)
            {
                var a=route.points[s-1];var b=route.points[s];int steps=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(a,b)/.5f));
                for(int i=0;i<=steps;i++)
                {
                    var point=Vector2.Lerp(a,b,(float)i/steps);Assert.That(visited.Contains(map.WorldToCell(point)),Is.True,"FULL-04 disconnected paving "+route.id+" at "+point);
                    int count=physics.OverlapBox(point,new Vector2(2,2),0,ContactFilter2D.noFilter,hits);Assert.That(count,Is.LessThan(hits.Length));
                    for(int j=0;j<count;j++)if(!hits[j].isTrigger)Assert.That(hits[j].attachedRigidbody,Is.Not.Null,"FULL-04 blocked corridor "+route.id+" by "+hits[j].name+" at "+point);
                }
            }
            yield return null;
        }
        [UnityTest] public IEnumerator OnlyApprovedShrubsAndProtectedPlayerReferencesRemain()
        {
            Ground();var shrubs=root.Find("AuroraTerrainV2Revision").GetComponentsInChildren<SpriteRenderer>(true).Where(s=>s.sprite&&(AssetDatabase.GetAssetPath(s.sprite).Contains("Shrub")||AssetDatabase.GetAssetPath(s.sprite).Contains("Hedge"))).ToArray();
            Assert.That(shrubs.Length,Is.GreaterThan(0),"FULL-03: the V2 expansion keeps its approved point shrub");
            foreach(var s in shrubs){Assert.That(AssetDatabase.GetAssetPath(s.sprite),Is.EqualTo("Assets/Art/Environment/AuroraTerrainV2/Before/Shrubs/Shrub_00.png"));Assert.That(s.transform.lossyScale,Is.EqualTo(Vector3.one));Assert.That(s.GetComponent<BoxCollider2D>(),Is.Not.Null);}
            Assert.That(root.Find("AuroraTerrainV2Sample"),Is.Null);
            var player=root.GetComponentInChildren<PlayerMovement>();Assert.That(new SerializedObject(player).FindProperty("speed").floatValue,Is.EqualTo(5));
            var camera=root.GetComponentInChildren<UnityEngine.Camera>();Assert.That(camera.orthographicSize,Is.EqualTo(7.5f));
            Assert.That(new SerializedObject(camera.GetComponent<PlazaCameraFollow>()).FindProperty("target").objectReferenceValue,Is.EqualTo(player.transform));
            var input=new SerializedObject(player.GetComponent<PlayerInputReader>());foreach(string f in new[]{"moveAction","interactAction","cancelAction"})Assert.That(AssetDatabase.GetAssetPath(input.FindProperty(f).objectReferenceValue),Is.EqualTo("Assets/Settings/FoundationControls.inputactions"));
            foreach(var t in root.GetComponentsInChildren<Transform>(true))Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject),Is.Zero,t.name);
            yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {if(loaded.IsValid()&&loaded.isLoaded){foreach(var go in loaded.GetRootGameObjects())Object.DestroyImmediate(go);yield return SceneManager.UnloadSceneAsync(loaded);}loaded=default;}
    }
}
#endif

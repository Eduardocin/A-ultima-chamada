#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.Tilemaps;
using UltimaChamada.Player;
using UltimaChamada.World;
using Object=UnityEngine.Object;
namespace UltimaChamada.Tests
{
    public class CentralRouteBordersTests
    {
        Scene scene;Transform plaza;
        [UnitySetUp]public IEnumerator Load(){scene=EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/PlazaTerrainV2Prototype.unity",new LoadSceneParameters(LoadSceneMode.Additive,LocalPhysicsMode.Physics2D));yield return null;plaza=scene.GetRootGameObjects().Single(g=>g.name=="Plaza").transform;plaza.GetComponentInChildren<FoundationInputRouter>().enabled=false;plaza.GetComponentInChildren<PlayerInputReader>().enabled=false;}
        [UnityTearDown]public IEnumerator Cleanup(){if(scene.IsValid()&&scene.isLoaded){foreach(var g in scene.GetRootGameObjects())Object.DestroyImmediate(g);yield return SceneManager.UnloadSceneAsync(scene);}}
        Transform Root(){var root=plaza.Find("Environment/VillageDressing/CentralRouteBorders");Assert.That(root,Is.Not.Null,"CENT-01 central groups absent");return root;}
        [UnityTest]public IEnumerator FourCentralArmsKeepPavementAndWideSideOpenings()
        {
            var root=Root();foreach(string arm in new[]{"North","South","East","West"})Assert.That(root.Cast<Transform>().Count(t=>t.name.StartsWith(arm)),Is.GreaterThanOrEqualTo(2),arm);
            var solids=root.GetComponentsInChildren<Collider2D>();Assert.That(solids.Length,Is.GreaterThan(12));Assert.That(root.GetComponentsInChildren<Rigidbody2D>(),Is.Empty);
            var map=plaza.Find("Grid/TerrainV2Ground").GetComponent<Tilemap>();int paved=0;
            foreach(var cell in map.cellBounds.allPositionsWithin)
            {
                var tile=map.GetTile(cell);if(!tile||!AssetDatabase.GetAssetPath(tile).Contains("/Stone/"))continue;var c=map.GetColor(cell);
                bool ring=Mathf.Abs(c.r-.72f)<.005f&&Mathf.Abs(c.g-.68f)<.005f&&Mathf.Abs(c.b-.70f)<.005f;
                if(c.r<.9f&&!ring)continue; // Before: path, court and the darker walkable ring.
                paved++;var center=map.GetCellCenterWorld(cell);var bounds=new Bounds(center,new Vector3(.999f,.999f,1));
                foreach(var solid in solids)Assert.That(solid.bounds.Intersects(bounds),Is.False,"New obstacle in clear pavement "+cell+" "+solid.name);
            }
            Assert.That(paved,Is.GreaterThan(700));
            var physics=scene.GetPhysicsScene2D();var hits=new Collider2D[32];
            // Broad lateral openings between the selected groups; no continuous side fences.
            foreach(float x in new[]{-3.8f,3.8f})foreach(float y in new[]{-11f,6.5f})
            {int n=physics.OverlapBox(new Vector2(x,y),Vector2.one*1.999f,0,ContactFilter2D.noFilter,hits);Assert.That(hits.Take(n).Any(h=>h&&h.transform.IsChildOf(root)),Is.False,"Lateral opening "+x+","+y);}
            foreach(float x in new[]{-11.5f,11.5f}){int n=physics.OverlapBox(new Vector2(x,-2.8f),Vector2.one*1.999f,0,ContactFilter2D.noFilter,hits);Assert.That(hits.Take(n).Any(h=>h&&h.transform.IsChildOf(root)),Is.False,"East/west opening "+x);}
            yield return null;
        }
        [UnityTest]public IEnumerator DecorationsRoundTripAndSolidBasesBlockAndRelease()
        {
            var root=Root();var presenter=plaza.GetComponentInChildren<VillageDecorPresentation>();
            var bindings=new SerializedObject(presenter).FindProperty("bindings");
            var bound=Enumerable.Range(0,bindings.arraySize).Select(i=>bindings.GetArrayElementAtIndex(i).FindPropertyRelative("renderer").objectReferenceValue).ToHashSet();
            var renderers=root.GetComponentsInChildren<SpriteRenderer>().Where(sr=>bound.Contains(sr)).ToArray();Assert.That(renderers.Length,Is.GreaterThan(30));
            var before=renderers.ToDictionary(sr=>sr,sr=>sr.sprite);var transforms=root.GetComponentsInChildren<Transform>().ToDictionary(t=>t,t=>t.position);var source=plaza.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>();var initial=source.sprite;
            source.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png");presenter.RefreshPresentation();yield return null;
            foreach(var sr in renderers)Assert.That(sr.sprite,Is.Not.SameAs(before[sr]),sr.name);foreach(var t in transforms)Assert.That(t.Key.position,Is.EqualTo(t.Value));
            source.sprite=initial;presenter.RefreshPresentation();yield return null;foreach(var sr in renderers)Assert.That(sr.sprite,Is.SameAs(before[sr]),sr.name);
            var movement=plaza.GetComponentInChildren<PlayerMovement>();movement.enabled=false;var body=movement.GetComponent<Rigidbody2D>();var pc=movement.GetComponent<Collider2D>();var physics=scene.GetPhysicsScene2D();
            var wall=root.GetComponentsInChildren<BoxCollider2D>().Where(c=>c.name.StartsWith("Wall")).OrderByDescending(c=>c.transform.position.y).First();var center=(Vector2)wall.bounds.center;
            body.position=center+Vector2.down*1.2f;body.linearVelocity=Vector2.up*3;Physics2D.SyncTransforms();for(int i=0;i<50;i++)physics.Simulate(.02f);Assert.That(pc.Distance(wall).distance,Is.LessThan(.03f));Assert.That(body.position.y,Is.LessThan(center.y));
            body.linearVelocity=Vector2.down*3;for(int i=0;i<15;i++)physics.Simulate(.02f);Assert.That(pc.Distance(wall).distance,Is.GreaterThan(.5f));body.linearVelocity=Vector2.zero;
        }
    }
}
#endif

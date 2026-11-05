#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UltimaChamada.Player;
using UltimaChamada.World;
using Object=UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("Buildings")]
    public class PlazaBuildingsTests
    {
        Scene loaded;Transform root;
        [UnitySetUp] public IEnumerator LoadMap()
        {
            loaded=EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/PlazaTerrainV2Prototype.unity",new LoadSceneParameters(LoadSceneMode.Additive,LocalPhysicsMode.Physics2D));
            yield return null;root=loaded.GetRootGameObjects().Single(g=>g.name=="Plaza").transform;
            root.GetComponentInChildren<PlayerInputReader>().enabled=false;root.GetComponentInChildren<FoundationInputRouter>().enabled=false;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {if(loaded.IsValid()&&loaded.isLoaded){foreach(var go in loaded.GetRootGameObjects())Object.DestroyImmediate(go);yield return SceneManager.UnloadSceneAsync(loaded);}loaded=default;}
        Transform[] Buildings()
        {var parent=root.Find("Environment/Buildings");Assert.That(parent,Is.Not.Null,"BLD-03/04/05: buildings absent");return parent.Cast<Transform>().ToArray();}
        static Bounds BoundsOf(Transform t)
        {var renderers=t.GetComponentsInChildren<SpriteRenderer>();Assert.That(renderers,Is.Not.Empty);var b=renderers[0].bounds;foreach(var r in renderers.Skip(1))b.Encapsulate(r.bounds);return b;}
        static string Composition(Transform t)=>string.Join("|",t.GetComponentsInChildren<SpriteRenderer>().OrderBy(r=>r.name).Select(r=>r.name+":"+AssetDatabase.GetAssetPath(r.sprite)));
        [UnityTest] public IEnumerator ElevenBuildingsInApprovedBands()
        {
            var buildings=Buildings();Assert.That(buildings.Length,Is.EqualTo(11));
            var commerce=buildings.Where(t=>t.position.y<14).OrderBy(t=>t.position.x).ToArray();var north=buildings.Where(t=>t.position.y>=14).OrderBy(t=>t.position.x).ToArray();
            Assert.That(commerce.Length,Is.EqualTo(5));Assert.That(north.Length,Is.EqualTo(6));
            foreach(var t in commerce){Assert.That(t.position.y,Is.InRange(10.75f,11.25f));Assert.That(t.position.x,Is.InRange(12f,29.5f));}
            foreach(var t in north)Assert.That(t.position.y,Is.InRange(16.55f,17.05f),"BLD-05 revised by user 2026-10-26");
            var cafeteria=north.Where(t=>t.name.Contains("Cafeteria")).ToArray();Assert.That(cafeteria.Length,Is.EqualTo(1));Assert.That(cafeteria[0].position.x,Is.GreaterThan(0));
            foreach(var row in new[]{commerce,north})for(int i=1;i<row.Length;i++)Assert.That(Composition(row[i]),Is.Not.EqualTo(Composition(row[i-1])),"Repeated adjacent combination");
            yield return null;
        }
        [UnityTest] public IEnumerator NoOverlapAndInsideMap()
        {
            var buildings=Buildings();foreach(var t in buildings){var b=BoundsOf(t);Assert.That(b.min.x,Is.GreaterThanOrEqualTo(-32));Assert.That(b.max.x,Is.LessThanOrEqualTo(32));Assert.That(b.max.y,Is.LessThanOrEqualTo(24.001f));}
            foreach(bool north in new[]{false,true})
            {
                var row=buildings.Where(t=>(t.position.y>=14)==north).OrderBy(t=>t.position.x).ToArray();
                for(int i=1;i<row.Length;i++)Assert.That(BoundsOf(row[i]).min.x-BoundsOf(row[i-1]).max.x,Is.GreaterThanOrEqualTo(.0999f),"BLD-04/05 gap");
            }
            var west=buildings.Where(t=>t.position.y>=14&&t.position.x<0).OrderByDescending(t=>t.position.x).First();var east=buildings.Where(t=>t.position.y>=14&&t.position.x>0).OrderBy(t=>t.position.x).First();
            Assert.That(BoundsOf(west).max.x,Is.LessThanOrEqualTo(-3));Assert.That(BoundsOf(east).min.x,Is.GreaterThanOrEqualTo(3));yield return null;
        }
        [UnityTest] public IEnumerator OnlyBaseCollides()
        {
            foreach(var t in Buildings())
            {
                var colliders=t.GetComponentsInChildren<Collider2D>();Assert.That(colliders.Length,Is.EqualTo(1));Assert.That(colliders[0].transform,Is.EqualTo(t));
                var box=colliders[0] as BoxCollider2D;Assert.That(box,Is.Not.Null);Assert.That(box.size.y,Is.EqualTo(1).Within(.001f));Assert.That(box.offset.y,Is.EqualTo(.5f).Within(.001f));
                Assert.That(box.size.x,Is.EqualTo(BoundsOf(t).size.x-.2f).Within(.001f));Assert.That(box.OverlapPoint((Vector2)t.position+Vector2.up*2.5f),Is.False);
                foreach(var r in t.GetComponentsInChildren<SpriteRenderer>())
                {
                    var order=r.GetComponent<WorldDepthOrder>();Assert.That(order,Is.Not.Null);var so=new SerializedObject(order);
                    Assert.That(so.FindProperty("feetAnchor").objectReferenceValue,Is.EqualTo(t));Assert.That(so.FindProperty("targetRenderer").objectReferenceValue,Is.EqualTo(r));
                }
                foreach(var child in t.GetComponentsInChildren<Transform>(true))Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject),Is.Zero);
            }
            yield return null;
        }
        [UnityTest] public IEnumerator ReplacedObjectsAreGone()
        {
            Buildings();foreach(string path in new[]{"Environment/Dressing/Commerce/WestStorefront","Environment/Dressing/Commerce/EastStorefront","Environment/Landscape/EastTree41","Environment/Landscape/EastTree43","Environment/Landscape/NorthTree8","Environment/Landscape/NorthTree10","Environment/Landscape/NorthTree12","Environment/Landscape/NorthTree14"})Assert.That(root.Find(path),Is.Null,path);
            foreach(string name in new[]{"WestHouseVolume","EastHouseVolume"})Assert.That(root.Find("Environment/Landscape/"+name),Is.Null,"BLD-04 old gray facade: "+name);
            foreach(string x in new[]{"4.2","6.3","8.4","10.5","12.6"})foreach(string sign in new[]{"","-"})Assert.That(root.Find("Environment/Dressing/Exit/Fence_"+sign+x),Is.Null,"Covered fence");
            foreach(string id in new[]{"ClosedGate","Fence_-2.1","Fence_2.1"})Assert.That(root.Find("Environment/Dressing/Exit/"+id),Is.Not.Null);
            yield return null;
        }
        [UnityTest] public IEnumerator CommercePathReachesMiddleShop()
        {var middle=Buildings().Where(t=>t.position.y<14).OrderBy(t=>t.position.x).ElementAt(2);Assert.That(Vector2.Distance(new Vector2(20,8),middle.position),Is.LessThanOrEqualTo(3.5f));yield return null;}
        [UnityTest] public IEnumerator SavedSceneUsesBeforeBuildingSprites()
        {foreach(var t in Buildings())foreach(var r in t.GetComponentsInChildren<SpriteRenderer>()){Assert.That(r.sprite,Is.Not.Null);Assert.That(AssetDatabase.GetAssetPath(r.sprite),Does.Contain("/Buildings/Before/"));}yield return null;}
        // Bounds include transparent roof gables. Visible pixels must meet at each roof module's center.
        static float OpaqueEdge(Sprite sprite,float x,bool top)
        {
            var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
            try
            {
                Assert.That(texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(sprite))),Is.True);
                int col=Mathf.Clamp(Mathf.RoundToInt(sprite.pivot.x+x*sprite.pixelsPerUnit),0,texture.width-1);var pixels=texture.GetPixels32();
                for(int i=0;i<texture.height;i++){int y=top?texture.height-1-i:i;if(pixels[y*texture.width+col].a>=128)return (y+(top?1:0)-sprite.pivot.y)/sprite.pixelsPerUnit;}
                Assert.Fail("Empty column: "+sprite.name);return 0;
            }
            finally{Object.DestroyImmediate(texture);}
        }
        [UnityTest] public IEnumerator RoofsMeetVisibleFacadeAtModuleCenters()
        {
            foreach(var t in Buildings())
            {
                var facade=t.Find("Storefront").GetComponent<SpriteRenderer>();
                foreach(var roof in t.GetComponentsInChildren<SpriteRenderer>().Where(r=>r.name.StartsWith("Roof")))
                {
                    float facadeTop=OpaqueEdge(facade.sprite,roof.transform.localPosition.x,true);
                    float roofBottom=roof.transform.localPosition.y+OpaqueEdge(roof.sprite,0,false);
                    Assert.That(roofBottom-facadeTop,Is.LessThanOrEqualTo(.065f),"BLD-03 floating roof: "+t.name+"/"+roof.name);
                }
            }
            yield return null;
        }
    }
}
#endif

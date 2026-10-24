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
using Object=UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("AuroraGround")]
    public class AuroraGroundHierarchyTests
    {
        [Serializable] public class Court {public float[] center; public float radius,ringWidth;}
        [Serializable] public class PathSpec {public string route; public float width; public int fromPoint;}
        [Serializable] public class TintSet {public float[] periphery,path,court,ring;}
        [Serializable] public class Tints {public TintSet Before,After;}
        [Serializable] public class Manifest {public Court court; public PathSpec[] paths; public Tints tints;}

        const string ManifestPath="docs/aurora-ground-hierarchy-layout.json";
        static readonly string[] Classes={"periphery","path","court","ring"};
        static readonly Vector3Int[] Directions={Vector3Int.up,Vector3Int.right,Vector3Int.down,Vector3Int.left};
        Scene loaded; Transform root;

        [UnitySetUp] public IEnumerator LoadMap()
        {
            loaded=EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/PlazaTerrainV2Prototype.unity",new LoadSceneParameters(LoadSceneMode.Additive,LocalPhysicsMode.Physics2D));
            yield return null;
            root=loaded.GetRootGameObjects().Single(g=>g.name=="Plaza").transform;
            root.GetComponentInChildren<PlayerInputReader>().enabled=false;
            root.GetComponentInChildren<FoundationInputRouter>().enabled=false;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {if(loaded.IsValid()&&loaded.isLoaded){foreach(var go in loaded.GetRootGameObjects())Object.DestroyImmediate(go);yield return SceneManager.UnloadSceneAsync(loaded);}loaded=default;}

        static Manifest Load()=>JsonUtility.FromJson<Manifest>(File.ReadAllText(ManifestPath));
        static Color Rgb(float[] c)=>new Color(c[0],c[1],c[2],1);
        static Color[] Palette(TintSet t)=>new[]{Rgb(t.periphery),Rgb(t.path),Rgb(t.court),Rgb(t.ring)};
        static float Distance(Color a,Color b)=>new Vector3(a.r-b.r,a.g-b.g,a.b-b.b).magnitude;
        Tilemap Ground()
        {
            Assert.That(root.Find("AuroraTerrainV2Revision"),Is.Not.Null,"FULL-01: expansion marker absent");
            return root.Find("Grid/TerrainV2Ground").GetComponent<Tilemap>();
        }
        static bool IsGreen(Tilemap map,Vector3Int p)=>map.GetTile(p)&&!map.GetTile(p).name.StartsWith("Stone_");
        // Nearest manifest tint of the stored cell color; "green" for vegetation cells.
        static string Class(Tilemap map,Vector3Int p,Color[] palette)
        {
            if(IsGreen(map,p))return "green";
            var color=map.GetColor(p);int best=0;
            for(int i=1;i<palette.Length;i++)if(Distance(color,palette[i])<Distance(color,palette[best]))best=i;
            return Classes[best];
        }
        static bool Paved(string c)=>c=="path"||c=="court"||c=="ring";
        static IEnumerable<Vector3Int> Cells(){for(int x=-32;x<32;x++)for(int y=-24;y<24;y++)yield return new Vector3Int(x,y,0);}
        static float SegmentDistance(Vector2 p,Vector2 a,Vector2 b)
        {var ab=b-a;float t=ab.sqrMagnitude==0?0:Mathf.Clamp01(Vector2.Dot(p-a,ab)/ab.sqrMagnitude);return Vector2.Distance(p,a+t*ab);}
        static Vector2[] RoutePoints(string id,int from)
        {
            var routes=JsonUtility.FromJson<AuroraTerrainV2IntegrationTests.Routes>(File.ReadAllText("docs/plaza-level-design-layout.json"));
            return routes.routes.Single(r=>r.id==id).points.Skip(from).ToArray();
        }
        static HashSet<Vector3Int> Flood(Tilemap map,Vector3Int start,Color[] palette)
        {
            var seen=new HashSet<Vector3Int>{start};var queue=new Queue<Vector3Int>();queue.Enqueue(start);
            while(queue.Count>0){var p=queue.Dequeue();foreach(var d in Directions){var q=p+d;if(map.HasTile(q)&&Paved(Class(map,q,palette))&&seen.Add(q))queue.Enqueue(q);}}
            return seen;
        }

        [UnityTest] public IEnumerator CourtIsACompleteSymmetricDiscWithOneCellRing()
        {
            var m=Load();var map=Ground();var palette=Palette(m.tints.Before);float R=m.court.radius,band=R-m.court.ringWidth;
            foreach(var p in Cells())
            {
                string c=Class(map,p,palette);if(c=="green")continue;
                float r=new Vector2(p.x+.5f,p.y+.5f).magnitude;
                if(r<=R)Assert.That(c,Is.EqualTo(r>band?"ring":"court"),"GROUND-02 wrong class at "+p);
                else Assert.That(c,Is.Not.EqualTo("court").And.Not.EqualTo("ring"),"GROUND-02 court spills at "+p);
                if(c=="court"||c=="ring")
                {
                    Assert.That(Class(map,new Vector3Int(-p.x-1,p.y,0),palette),Is.EqualTo(c),"GROUND-02 asymmetric in x at "+p);
                    Assert.That(Class(map,new Vector3Int(p.x,-p.y-1,0),palette),Is.EqualTo(c),"GROUND-02 asymmetric in y at "+p);
                }
            }
            yield return null;
        }
        [UnityTest] public IEnumerator EntryAxisIsFourToSixCellsWideAndReachesCourt()
        {
            var m=Load();var map=Ground();var palette=Palette(m.tints.Before);
            foreach(int y in new[]{-16,-12,-8})
            {
                Assert.That(Paved(Class(map,new Vector3Int(0,y,0),palette))&&Paved(Class(map,new Vector3Int(-1,y,0),palette)),Is.True,"GROUND-01 axis not paved at y="+y);
                int width=0;for(int x=0;x<32&&Paved(Class(map,new Vector3Int(x,y,0),palette));x++)width++;
                for(int x=-1;x>=-32&&Paved(Class(map,new Vector3Int(x,y,0),palette));x--)width++;
                Assert.That(width,Is.InRange(4,6),"GROUND-01 axis width at y="+y);
            }
            var reached=Flood(map,map.WorldToCell(new Vector3(0,-18,0)),palette);
            Assert.That(reached.Contains(new Vector3Int(0,-6,0)),Is.True,"GROUND-01 spawn does not reach the court");
            yield return null;
        }
        // Paved run through cell c along +step and from c-step along -step.
        static int Run(Tilemap map,Vector3Int c,Vector3Int step,Color[] palette)
        {
            int n=0;for(var p=c;n<64&&Paved(Class(map,p,palette));p+=step)n++;
            for(var p=c-step;n<64&&Paved(Class(map,p,palette));p-=step)n++;
            return n;
        }
        [UnityTest] public IEnumerator BranchesAreTwoToFourCellsWide()
        {
            var m=Load();var map=Ground();var palette=Palette(m.tints.Before);
            var samples=new (string id,Vector3Int cell,Vector3Int step)[]
            {
                ("Jardim",new Vector3Int(-12,0,0),Vector3Int.up),("Comercio east",new Vector3Int(12,0,0),Vector3Int.up),
                ("Comercio north",new Vector3Int(20,5,0),Vector3Int.right),("Estar sudeste",new Vector3Int(18,-14,0),Vector3Int.right),
                ("Investigacao",new Vector3Int(-9,-18,0),Vector3Int.up)
            };
            foreach(var s in samples)Assert.That(Run(map,s.cell,s.step,palette),Is.InRange(2,4),"GROUND-01 branch width: "+s.id);
            yield return null;
        }
        [UnityTest] public IEnumerator EveryRegionConnectsToCourt()
        {
            var m=Load();var map=Ground();var palette=Palette(m.tints.Before);
            var reached=Flood(map,new Vector3Int(0,-6,0),palette);
            Assert.That(reached.Contains(new Vector3Int(-28,-20,0)),Is.False,"GROUND-01 paving must not flood the periphery");
            foreach(string id in new[]{"Jardim","Comercio","Investigacao","Estar sudeste"})
            {
                var end=RoutePoints(id,0).Last();
                Assert.That(reached.Contains(map.WorldToCell(new Vector3(end.x,end.y,0))),Is.True,"GROUND-01 region not connected: "+id);
            }
            yield return null;
        }
        [UnityTest] public IEnumerator GreenCellsStayOutOfPavedFootprints()
        {
            var m=Load();var map=Ground();
            foreach(var p in Cells())
            {
                if(!IsGreen(map,p))continue;
                var center=new Vector2(p.x+.5f,p.y+.5f);
                Assert.That(center.magnitude,Is.GreaterThan(m.court.radius),"GROUND-03 grass inside court at "+p);
                foreach(var spec in m.paths)
                {
                    var pts=RoutePoints(spec.route,spec.fromPoint);
                    for(int i=1;i<pts.Length;i++)Assert.That(SegmentDistance(center,pts[i-1],pts[i]),Is.GreaterThan(spec.width/2),"GROUND-03 grass on path "+spec.route+" at "+p);
                }
                int mask=0;for(int d=0;d<4;d++)if(IsGreen(map,p+Directions[d]))mask|=1<<d;
                string expected=mask==15?"Grass_":"GrassOnStoneCurbed_"+mask.ToString("00");
                Assert.That(map.GetTile(p).name,Does.StartWith(expected),"GROUND-03 curb mask at "+p);
            }
            yield return null;
        }
        [UnityTest] public IEnumerator SurfaceTiersAreVisuallyDistinct()
        {
            var m=Load();var map=Ground();var palette=Palette(m.tints.Before);
            for(int a=0;a<4;a++)for(int b=a+1;b<4;b++)Assert.That(Distance(palette[a],palette[b]),Is.GreaterThanOrEqualTo(.08f),"GROUND-04 manifest tints too close: "+Classes[a]+"/"+Classes[b]);
            var sums=new Dictionary<string,Vector3>();var counts=new Dictionary<string,int>();
            foreach(string c in Classes){sums[c]=Vector3.zero;counts[c]=0;}
            foreach(var p in Cells())
            {
                string c=Class(map,p,palette);if(c=="green")continue;
                var col=map.GetColor(p);sums[c]+=new Vector3(col.r,col.g,col.b);counts[c]++;
            }
            foreach(string c in Classes)Assert.That(counts[c],Is.GreaterThan(0),"GROUND-04 no cell for class "+c);
            for(int a=0;a<4;a++)for(int b=a+1;b<4;b++)Assert.That((sums[Classes[a]]/counts[Classes[a]]-sums[Classes[b]]/counts[Classes[b]]).magnitude,Is.GreaterThanOrEqualTo(.08f),"GROUND-04 scene tiers too close: "+Classes[a]+"/"+Classes[b]);
            yield return null;
        }
        [UnityTest] public IEnumerator SavedSceneUsesBeforeTintsForEachClass()
        {
            var m=Load();var map=Ground();var t=m.tints.Before;int tiles=0;
            foreach(var p in Cells()){Assert.That(map.HasTile(p),Is.True,"hole at "+p);tiles++;Assert.That(AssetDatabase.GetAssetPath(map.GetTile(p)),Does.Contain("/AuroraTerrainV2/Before/"));}
            Assert.That(tiles,Is.EqualTo(3072));
            var expected=new Dictionary<Vector3Int,float[]>
            {
                {new Vector3Int(-28,-20,0),t.periphery},{new Vector3Int(0,-12,0),t.path},{new Vector3Int(0,-1,0),t.court},{new Vector3Int(5,0,0),t.ring}
            };
            foreach(var pair in expected)Assert.That(Distance(map.GetColor(pair.Key),Rgb(pair.Value)),Is.LessThan(.004f),"stored tint at "+pair.Key);
            yield return null;
        }
    }
}
#endif

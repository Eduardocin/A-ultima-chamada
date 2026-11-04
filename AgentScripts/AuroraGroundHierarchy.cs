using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object=UnityEngine.Object;

// Editor-only authoring entry points for GROUND-01..04, run with `unity command run_script`; self-contained (run_script compiles one file).
// Tilemap.SetColor per cell: Paint(state) in AuroraTerrainV2World clears colors, so call Tint(state) after any Paint.
public static class AuroraGroundHierarchy
{
    const string Scene="Assets/Scenes/PlazaTerrainV2Prototype.unity";
    const string Manifest="docs/aurora-ground-hierarchy-layout.json";
    const string RouteFile="docs/plaza-level-design-layout.json";
    const string GroundPath="Plaza/Grid/TerrainV2Ground";
    const string MarkerPath="Plaza/AuroraTerrainV2Revision";
    static readonly string[] Classes={"periphery","path","court","ring"};
    static void Require(bool valid,string message){if(!valid)throw new InvalidOperationException(message);}
    static float Num(JToken t)=>(float)t;
    static Color Rgb(JToken c)=>new Color(Num(c[0]),Num(c[1]),Num(c[2]),1);
    static IEnumerable<Vector3Int> Cells(){for(int x=-32;x<32;x++)for(int y=-24;y<24;y++)yield return new Vector3Int(x,y,0);}
    static float SegmentDistance(Vector2 p,Vector2 a,Vector2 b)
    {var ab=b-a;float t=ab.sqrMagnitude==0?0:Mathf.Clamp01(Vector2.Dot(p-a,ab)/ab.sqrMagnitude);return Vector2.Distance(p,a+t*ab);}

    sealed class Geometry
    {
        public Vector2 Center; public float Radius,RingWidth; public List<(Vector2[] Points,float Width)> Paths=new List<(Vector2[],float)>(); public JObject Layout;
    }
    static Geometry Load()
    {
        var layout=JObject.Parse(File.ReadAllText(Manifest));var routes=JObject.Parse(File.ReadAllText(RouteFile))["routes"];
        var g=new Geometry{Layout=layout,Center=new Vector2(Num(layout["court"]["center"][0]),Num(layout["court"]["center"][1])),Radius=Num(layout["court"]["radius"]),RingWidth=Num(layout["court"]["ringWidth"])};
        foreach(var spec in layout["paths"])
        {
            var route=routes.Single(r=>(string)r["id"]==(string)spec["route"]);
            var points=route["points"].Skip((int)spec["fromPoint"]).Select(p=>new Vector2(Num(p["x"]),Num(p["y"]))).ToArray();
            Require(points.Length>=2,"Path needs two points: "+spec["route"]);g.Paths.Add((points,Num(spec["width"])));
        }
        return g;
    }
    static string Classify(Geometry g,Vector3Int cell)
    {
        var center=new Vector2(cell.x+.5f,cell.y+.5f);float r=Vector2.Distance(center,g.Center);
        if(r<=g.Radius)return r>g.Radius-g.RingWidth?"ring":"court";
        foreach(var path in g.Paths)for(int i=1;i<path.Points.Length;i++)if(SegmentDistance(center,path.Points[i-1],path.Points[i])<=path.Width/2)return "path";
        return "periphery";
    }
    public static HashSet<Vector3Int> PavedCells(){var g=Load();return new HashSet<Vector3Int>(Cells().Where(c=>Classify(g,c)!="periphery"));}
    static Tilemap Ground(){var go=GameObject.Find(GroundPath);Require(go,"Open the V2 copy: "+Scene);return go.GetComponent<Tilemap>();}
    static bool IsGreen(TileBase tile)=>!tile.name.StartsWith("Stone_");
    static string State()
    {
        var marker=GameObject.Find(MarkerPath);Require(marker,"Revision marker absent");
        return marker.transform.Cast<Transform>().Single(t=>t.name.StartsWith("Presentation_")).name.Substring("Presentation_".Length);
    }

    // Tile.flags defaults to LockColor, which makes the tilemap restore the asset color (white) on load; only Stone tiles carry class tints.
    static IEnumerable<Tile> StoneTiles()
    {
        foreach(string state in new[]{"Before","After"})for(int i=0;i<12;i++)
        {var tile=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Tiles/AuroraTerrainV2/"+state+"/Stone/Stone_"+i.ToString("00")+".asset");Require(tile,"Missing Stone tile "+state+i);yield return tile;}
    }
    static void UnlockStoneTiles()
    {
        bool changed=false;
        foreach(var tile in StoneTiles())if(tile.flags!=TileFlags.None){tile.flags=TileFlags.None;EditorUtility.SetDirty(tile);changed=true;}
        if(changed)AssetDatabase.SaveAssets();
    }

    public static string Tint(string state)
    {
        Require(state=="Before"||state=="After","Before or After required");
        var g=Load();var ground=Ground();var tints=Classes.ToDictionary(c=>c,c=>Rgb(g.Layout["tints"][state][c]));int stone=0;
        foreach(var cell in Cells())
        {
            var tile=ground.GetTile(cell);Require(tile,"Terrain hole at "+cell);
            ground.SetTileFlags(cell,TileFlags.None);
            if(IsGreen(tile)){ground.SetColor(cell,Color.white);continue;}
            ground.SetColor(cell,tints[Classify(g,cell)]);stone++;
        }
        return "Tinted "+stone+" stone cells for "+state;
    }
    public static string Validate(string state)
    {
        foreach(var tile in StoneTiles())Require(tile.flags==TileFlags.None,"Stone tile still locks color: "+AssetDatabase.GetAssetPath(tile));
        var g=Load();var ground=Ground();var counts=Classes.ToDictionary(c=>c,c=>0);int green=0;
        foreach(var cell in Cells())
        {
            var tile=ground.GetTile(cell);Require(tile,"Terrain hole at "+cell);
            string cls=Classify(g,cell);
            if(IsGreen(tile))
            {
                Require(cls=="periphery","Grass on paved cell "+cell);Require(ground.GetColor(cell)==Color.white,"Grass tinted at "+cell);green++;continue;
            }
            Require(Distance(ground.GetColor(cell),Rgb(g.Layout["tints"][state][cls]))<.004f,"Stale tint at "+cell+" ("+cls+")");counts[cls]++;
        }
        return "PASS "+state+": "+string.Join(", ",counts.Select(p=>p.Key+"="+p.Value))+", grass="+green;
    }
    static float Distance(Color a,Color b)=>new Vector3(a.r-b.r,a.g-b.g,a.b-b.b).magnitude;

    // Everything outside the ground tilemap, with instance ids normalised, so Apply can prove it only touched ground colors.
    static string Snapshot()
    {
        var ground=GameObject.Find(GroundPath).transform;var sb=new StringBuilder();
        foreach(var root in SceneManager.GetActiveScene().GetRootGameObjects())
        foreach(var t in root.GetComponentsInChildren<Transform>(true))
        {
            if(t==ground)continue;
            sb.Append(t.name).Append(t.position).Append(t.gameObject.activeSelf);
            foreach(var c in t.GetComponents<Component>())sb.Append(c?Regex.Replace(EditorJsonUtility.ToJson(c),"\"instanceID\"\\s*:\\s*-?[0-9]+","\"instanceID\":0"):"MISSING");
        }
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString())));
    }
    // Temporary-camera render (not the live Game View). overview: whole 64x48 map; groundOnly hides every sprite during the render.
    public static string Capture(string label,float x,float y,bool overview,bool groundOnly)
    {
        Require(label.All(c=>char.IsLetterOrDigit(c)||c=='-'),"Invalid capture label");
        const string folder="docs/evidence/aurora-terrain-v2/world/ground-hierarchy";Directory.CreateDirectory(folder);
        var source=GameObject.Find("Plaza/PlazaCamera").GetComponent<Camera>();var go=new GameObject("Ground temporary camera"){hideFlags=HideFlags.HideAndDontSave};
        var camera=go.AddComponent<Camera>();camera.CopyFrom(source);camera.enabled=false;
        int w=overview?1600:1920,h=overview?1200:1080;camera.aspect=(float)w/h;camera.orthographicSize=overview?25.5f:source.orthographicSize;
        float halfH=camera.orthographicSize,halfW=halfH*camera.aspect;
        if(!overview){x=Mathf.Clamp(x,-32+halfW,32-halfW);y=Mathf.Clamp(y,-24+halfH,24-halfH);}
        camera.transform.position=new Vector3(x,y,source.transform.position.z);
        var sprites=groundOnly?SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<SpriteRenderer>(true)).Where(s=>s.enabled).ToList():new List<SpriteRenderer>();
        var target=RenderTexture.GetTemporary(w,h,24);var previous=RenderTexture.active;Texture2D pixels=null;
        try
        {
            foreach(var s in sprites)s.enabled=false;
            camera.targetTexture=target;camera.Render();RenderTexture.active=target;
            pixels=new Texture2D(w,h,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,w,h),0,0);pixels.Apply();
            File.WriteAllBytes(folder+"/"+label+".png",pixels.EncodeToPNG());
        }
        finally
        {
            foreach(var s in sprites)if(s)s.enabled=true;
            camera.targetTexture=null;RenderTexture.active=previous;if(pixels)Object.DestroyImmediate(pixels);RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(go);
        }
        return "Rendered "+label+" at ("+x+","+y+") "+w+"x"+h;
    }
    public static string Apply()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode,"Exit Play Mode");
        for(int i=0;i<SceneManager.sceneCount;i++)Require(!SceneManager.GetSceneAt(i).isDirty,"Dirty scene preserved");
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=Scene)scene=EditorSceneManager.OpenScene(Scene);
        string before=Snapshot();string state=State();
        try
        {
            UnlockStoneTiles();Tint(state);string result=Validate(state);Require(Snapshot()==before,"Non-ground content changed");
            EditorSceneManager.MarkSceneDirty(scene);Require(EditorSceneManager.SaveScene(scene),"Save failed");
            return result+"; scene saved";
        }
        catch{EditorSceneManager.OpenScene(Scene);throw;}
    }
}

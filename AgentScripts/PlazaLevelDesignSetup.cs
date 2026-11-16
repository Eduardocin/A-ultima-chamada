using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering;
using UltimaChamada.World;
using Object=UnityEngine.Object;

// Standalone Editor authoring. The saved scene has no JSON/runtime dependency.
public static class PlazaLevelDesignSetup
{
    const string ScenePath="Assets/Scenes/PlazaExplorationPrototype.unity";
    const string Manifest="docs/plaza-level-design-layout.json";
    const string Folder="Assets/Art/Environment/Plaza/LevelDesign";
    const string Evidence="docs/evidence/plaza-level-design";
    static JObject Point(float x,float y)=>new JObject{["x"]=x,["y"]=y};
    static Vector2 V(JToken p)=>new Vector2((float)p["x"],(float)p["y"]);
    static string Hash(string path){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","");}
    static void ValidateRevision(JObject layout)
    {
        if((string)layout["revision"]!="LD01"||(int)layout["width"]!=64||(int)layout["height"]!=48||V(layout["origin"])!=new Vector2(-32,-24)||V(layout["spawn"])!=new Vector2(0,-18))throw new InvalidOperationException("Divergent revision manifest");
        foreach(var p in layout["placements"])
        {var go=GameObject.Find((string)p["path"]);if(!go||!go.activeInHierarchy||Vector2.Distance(go.transform.position,V(p["position"]))>.001f||Vector3.Distance(go.transform.lossyScale,Vector3.one)>.001f||Quaternion.Angle(go.transform.rotation,Quaternion.identity)>.001f)throw new InvalidOperationException("Divergent revision placement "+p["id"]);
            if((string)layout["phase"]=="art"&&(string)p["artKind"]!="compositeBuilding"){var sr=go.GetComponent<SpriteRenderer>();if(!sr||!sr.enabled||AssetDatabase.GetAssetPath(sr.sprite)!=(string)p["artSprite"])throw new InvalidOperationException("Divergent revision art "+p["id"]);}}
    }
    public static string CheckSafeReruns()
    {
        Guard();var layout=JObject.Parse(File.ReadAllText(Manifest));ValidateRevision(layout);string sceneHash=Hash(ScenePath),metaHash=Hash(ScenePath+".meta");int objects=GameObject.Find("Plaza").GetComponentsInChildren<Transform>(true).Length;
        ApplyArt();ApplyBlockout();if(Hash(ScenePath)!=sceneHash||Hash(ScenePath+".meta")!=metaHash||objects!=GameObject.Find("Plaza").GetComponentsInChildren<Transform>(true).Length)throw new InvalidOperationException("Rerun changed revision");
        bool dirtyRefused=false,divergentRefused=false;var active=SceneManager.GetActiveScene();var temp=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        try{EditorSceneManager.MarkSceneDirty(temp);try{ApplyArt();}catch(InvalidOperationException){dirtyRefused=true;}}finally{EditorSceneManager.CloseScene(temp,true);SceneManager.SetActiveScene(active);}
        byte[] manifest=File.ReadAllBytes(Manifest);try{layout["placements"][0]["position"]["x"]=(float)layout["placements"][0]["position"]["x"]+1;File.WriteAllText(Manifest,layout.ToString());try{ApplyArt();}catch(InvalidOperationException){divergentRefused=true;}}finally{File.WriteAllBytes(Manifest,manifest);}
        if(!dirtyRefused||!divergentRefused||Hash(ScenePath)!=sceneHash||Hash(ScenePath+".meta")!=metaHash)throw new InvalidOperationException("Unsafe rerun/guard");return "PASS: equivalent reruns unchanged; dirty scene and divergent manifest refused; bytes/GUID/count preserved";
    }
    static void Guard()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode");
        for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Dirty scene preserved");
        if(SceneManager.GetActiveScene().path!=ScenePath)throw new InvalidOperationException("Open saved plaza");
    }
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    static JObject ProtectedSnapshot()
    {
        var data=new JObject();
        foreach(string name in new[]{"Plaza/PlazaPlayer","Plaza/PlazaCamera","Plaza/Boundaries","Plaza/UI"})
        foreach(var t in GameObject.Find(name).GetComponentsInChildren<Transform>(true))
        {
            var objects=new List<Object>{t.gameObject};objects.AddRange(t.GetComponents<Component>().Where(c=>c.GetType().FullName!="UnityEngine.Rendering.Universal.UniversalAdditionalCameraData"));
            for(int i=0;i<objects.Count;i++)
            {
                var obj=objects[i];var value=JObject.Parse(Regex.Replace(EditorJsonUtility.ToJson(obj),"\"instanceID\"\\s*:\\s*(-?[0-9]+)","\"instanceID\":0"));
                var refs=new JObject();var serialized=new SerializedObject(obj);var p=serialized.GetIterator();
                while(p.Next(true))if(p.propertyType==SerializedPropertyType.ObjectReference&&!(obj is GameObject&&p.objectReferenceValue&&p.objectReferenceValue.GetType().FullName=="UnityEngine.Rendering.Universal.UniversalAdditionalCameraData"))refs[p.propertyPath]=GlobalObjectId.GetGlobalObjectIdSlow(p.objectReferenceValue).ToString();
                value["$references"]=refs;data[PathOf(t)+"#"+i]=value;
            }
        }
        return data;
    }
    public static string CaptureProtectedSnapshot()
    {
        Guard();var data=ProtectedSnapshot();string path=Evidence+"/protected-objects.json";
        if(File.Exists(path)&&!JToken.DeepEquals(JObject.Parse(File.ReadAllText(path)),data))throw new InvalidOperationException("Protected snapshot diverged");
        if(!File.Exists(path))File.WriteAllText(path,data.ToString());return "Protected "+data.Count+" component records";
    }
    public static string CheckProtectedSnapshot()
    {
        var expected=JObject.Parse(File.ReadAllText(Evidence+"/protected-objects.json"));var actual=ProtectedSnapshot();
        if(!JToken.DeepEquals(expected,actual))throw new InvalidOperationException("Protected shared objects changed: "+string.Join(",",expected.Properties().Where(p=>!JToken.DeepEquals(p.Value,actual[p.Name])).Select(p=>p.Name).Take(5)));
        return "Protected player/camera/perimeter/HUD unchanged";
    }
    public static string ValidatePhysicalScale()
    {
        var layout=JObject.Parse(File.ReadAllText(Manifest));
        foreach(var p in layout["placements"])
        {
            var go=GameObject.Find((string)p["path"]);
            if(!go||Vector3.Distance(go.transform.lossyScale,Vector3.one)>.0001f)throw new InvalidOperationException("Non-unit environment transform: "+p["id"]+" "+(go?go.transform.lossyScale.ToString():"missing"));
        }
        return "PASS: all environment transforms unit scale; rendering dimensions do not shrink footprints";
    }
    public static string NormalizeBlockoutTransforms()
    {
        Guard();CheckProtectedSnapshot();var layout=JObject.Parse(File.ReadAllText(Manifest));Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();
        try
        {
            foreach(var p in layout["placements"]){var t=GameObject.Find((string)p["path"]).transform;Undo.RecordObject(t,"Normalize blockout dimensions");t.localScale=Vector3.one;}
            Physics2D.SyncTransforms();ValidatePhysicalScale();ValidateRoutes(layout);CheckProtectedSnapshot();Undo.FlushUndoRecordObjects();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());Undo.CollapseUndoOperations(undo);return ValidatePhysicalScale();
        }
        catch{Undo.RevertAllDownToGroup(undo);throw;}
    }
    public static string InitializeLayout()
    {
        Guard();if(File.Exists(Manifest))return "Existing manifest preserved";
        var source=JObject.Parse(File.ReadAllText("docs/plaza-exploration-layout.json"));var placements=new JArray();
        foreach(var sr in GameObject.Find("Plaza/Environment").GetComponentsInChildren<SpriteRenderer>(true))
        {
            var bounds=sr.sprite.bounds.size;
            placements.Add(new JObject{["id"]=sr.name,["path"]=PathOf(sr.transform),["sourceSprite"]=AssetDatabase.GetAssetPath(sr.sprite),["position"]=Point(sr.transform.position.x,sr.transform.position.y),["previousPosition"]=Point(sr.transform.position.x,sr.transform.position.y),["size"]=Point(bounds.x,bounds.y),["category"]=sr.name.Contains("Tree")?"tree":sr.name.Contains("Wall")?"wall":sr.name.Contains("Storefront")?"building":"prop"});
        }
        Action<string,float,float> move=(id,x,y)=>{var p=placements.Single(t=>(string)t["id"]==id);p["position"]=Point(x,y);};
        move("CentralBench-6_-5",-9,-7);move("CentralBench-6_5",-9,7);move("CentralBench6_-5",9,-7);move("CentralBench6_5",9,7);
        move("GardenTree-23_12",-21,11);move("GardenTree-17_12",-16,17.2f);move("GardenTree-23_6",-28,11);
        placements.Single(t=>(string)t["id"]=="GardenTree-23_12")["size"]=Point(5.2f,5.5f);
        placements.Single(t=>(string)t["id"]=="CentralFountain")["size"]=Point(4,3.766f);
        var lamps=placements.Where(p=>((string)p["id"]).StartsWith("Lamp")).ToArray();
        var lampPositions=new[]{new Vector2(-4,-18),new Vector2(-4,-11),new Vector2(-6,8.2f),new Vector2(-4,15),new Vector2(-4,20),new Vector2(4,-18),new Vector2(4,-11),new Vector2(6,8.2f),new Vector2(4,15),new Vector2(4,20)};
        for(int i=0;i<lamps.Length;i++)lamps[i]["position"]=Point(lampPositions[i].x,lampPositions[i].y);
        foreach(var p in placements.Where(p=>((string)p["path"]).Contains("/Dressing/Fountain/")))
        {var v=V(p["position"]);p["position"]=Point(Mathf.Sign(v.x)*(v.y<0?11.5f:10.8f),Mathf.Sign(v.y)*7.5f);}
        foreach(var p in placements.Where(p=>((string)p["path"]).Contains("/Dressing/Garden/")))
        {
            var v=V(p["position"]);string sprite=(string)p["sourceSprite"];
            if(sprite.Contains("Wall"))v.y=19.2f;
            if(sprite.Contains("Shrub"))v.x=v.x<-20?-29:-10.5f;
            if(sprite.Contains("Urn")){v.y=17.1f;if(v.x<-24)v.x=-27;else if(v.x>-17)v.x=-11;}
            if(sprite.Contains("Planter"))v=v.x<-20?new Vector2(-23.5f,5.5f):new Vector2(-11,10);
            p["position"]=Point(v.x,v.y);
        }
        foreach(var p in placements.Where(p=>((string)p["path"]).Contains("/Dressing/Commerce/")&&((string)p["sourceSprite"]).Contains("Wall")))p["position"]["y"]=20.3f;
        move("WestStorefront",15.5f,11);move("EastStorefront",24.5f,11);
        var routes=(JArray)source["routes"].DeepClone();
        var ring=new JArray();for(int i=0;i<=32;i++){float a=-Mathf.PI/2+i*Mathf.PI*2/32;ring.Add(Point(Mathf.Round(Mathf.Cos(a)*6*1000)/1000,Mathf.Round(Mathf.Sin(a)*6*1000)/1000));}
        routes.Add(new JObject{["id"]="Anel da fonte",["points"]=ring});
        routes.Add(Route("Circuito do jardim",-20,8,-25,8,-25,15,-13.5f,15,-13.5f,5,-20,5,-20,8));
        routes.Add(Route("Estar sudeste",0,-18,18,-18,18,-10,20,-10,20,0));
        var paths=new JArray();foreach(var r in routes)paths.Add(new JObject{["id"]=r["id"].DeepClone(),["width"]=((string)r["id"]).Contains("Anel")?4:3.5f,["points"]=r["points"].DeepClone()});
        paths.Add(new JObject{["id"]="Eixo sul",["width"]=4,["points"]=Route("",0,-22,0,-6)["points"]});
        paths.Add(new JObject{["id"]="Eixo norte",["width"]=4,["points"]=Route("",0,6,0,21)["points"]});
        var surfaces=new JArray
        {
            Surface("Garden","soil",new[]{-30f,2,-10,2,-9,7,-10,20,-26,21,-30,18}),
            Surface("Commerce","court",new[]{10f,3,30,3,30,20,12,20,10,16}),
            Surface("Investigation","court",new[]{-29f,-20,-11,-20,-10,-12,-13,-7,-27,-7,-30,-12}),
            Surface("Terrace","court",new[]{11f,-20,29,-20,30,-14,28,-6,15,-6,10,-12})
        };
        var treeSprite=(string)placements.Single(p=>(string)p["id"]=="GardenTree-17_12")["sourceSprite"];
        var shrubSprite=(string)placements.First(p=>((string)p["sourceSprite"]).Contains("Shrub"))["sourceSprite"];
        var hedgeSprite=(string)placements.First(p=>((string)p["sourceSprite"]).Contains("Hedge"))["sourceSprite"];
        var wallSprite=(string)placements.First(p=>((string)p["sourceSprite"]).Contains("StoneWall"))["sourceSprite"];
        var benchSprite=(string)placements.First(p=>((string)p["sourceSprite"]).Contains("Bench"))["sourceSprite"];
        Add(placements,"GardenMemoryBench",benchSprite,-23,5.5f,1.73f,.9f,1.62f,.4f,"prop");
        Add(placements,"TerraceBenchA",benchSprite,23,-9,1.73f,.9f,1.62f,.4f,"prop");
        Add(placements,"TerraceBenchB",benchSprite,13.5f,-15,1.73f,.9f,1.62f,.4f,"prop");
        Add(placements,"WestHouseVolume",null,15.5f,11,6.4f,6,6.4f,1.1f,"building");
        Add(placements,"EastHouseVolume",null,24.5f,11,6.4f,6,6.4f,1.1f,"building");
        int serial=0;
        foreach(float x in new[]{-29f,-25,-21,-17,-13,-9,9,13,17,21,25,29})
        {
            Add(placements,"NorthTree"+serial++,treeSprite,x,21.2f,3.39f,3.58f,1.25f,.65f,"tree");
            Add(placements,"SouthTree"+serial++,treeSprite,x,-22,3.39f,3.58f,1.25f,.65f,"tree");
        }
        foreach(float y in new[]{-19f,-15,-11,-7,-3,1,5,9,13,17})
        {
            Add(placements,"WestTree"+serial++,treeSprite,-30,y,3.39f,3.58f,1.25f,.65f,"tree");
            Add(placements,"EastTree"+serial++,treeSprite,30,y,3.39f,3.58f,1.25f,.65f,"tree");
        }
        foreach(var center in new[]{new Vector2(-24,-8.5f),new Vector2(-13,-8.5f),new Vector2(-27,-16),new Vector2(25,-15),new Vector2(13,-8),new Vector2(26,-7)})
        {
            Add(placements,"BedTree"+serial++,treeSprite,center.x,center.y,3.39f,3.58f,1.25f,.65f,"tree");
            foreach(float dx in new[]{-1.2f,0,1.2f})Add(placements,"BedShrub"+serial++,shrubSprite,center.x+dx,center.y-.5f,1.1f,1.08f,.7f,.3f,"shrub");
        }
        foreach(float x in new[]{-27f,-24,-21,-18,-15,12,15,21,24,27})
        {
            Add(placements,"SouthBedHedge"+serial++,hedgeSprite,x,-20.6f,1.29f,.98f,1.1f,.3f,"shrub");
        }
        foreach(float x in new[]{-27f,-24.9f,-22.8f,-20.7f,-14.1f,-12f,12f,14.1f,22.8f,24.9f,27f})
            Add(placements,"CourtWall"+serial++,wallSprite,x,-6.5f,2.08f,.74f,2,.3f,"wall");
        var result=new JObject{["revision"]="LD01",["phase"]="blockout",["width"]=64,["height"]=48,["origin"]=Point(-32,-24),["spawn"]=Point(0,-18),["regions"]=source["regions"].DeepClone(),["surfaces"]=surfaces,["paths"]=paths,["routes"]=routes,["placements"]=placements};
        File.WriteAllText(Manifest,result.ToString());return "Manifest created: "+placements.Count+" placements, "+routes.Count+" circulation routes";
    }
    static JObject Route(string id,params float[] xy){var p=new JArray();for(int i=0;i<xy.Length;i+=2)p.Add(Point(xy[i],xy[i+1]));return new JObject{["id"]=id,["points"]=p};}
    static JObject Surface(string id,string role,float[] xy)=>new JObject{["id"]=id,["role"]=role,["polygon"]=Route("",xy)["points"]};
    static void Add(JArray list,string id,string sprite,float x,float y,float w,float h,float fw,float fh,string category)
    {list.Add(new JObject{["id"]=id,["path"]="Plaza/Environment/Landscape/"+id,["sourceSprite"]=sprite,["position"]=Point(x,y),["size"]=Point(w,h),["category"]=category,["footprint"]=new JObject{["size"]=Point(fw,fh),["offset"]=Point(0,fh/2)}});}
    static GameObject Child(string name,Transform parent)
    {var go=new GameObject(name);go.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(go,"Plaza level design");return go;}
    static Sprite EnsureBlockSprite()
    {
        Directory.CreateDirectory(Folder);string path=Folder+"/Blockout.png";
        if(!File.Exists(path)){var t=new Texture2D(4,4,TextureFormat.RGBA32,false);t.SetPixels(Enumerable.Repeat(Color.white,16).ToArray());t.Apply();File.WriteAllBytes(path,t.EncodeToPNG());Object.DestroyImmediate(t);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);}
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=4;imp.filterMode=FilterMode.Point;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.Uncompressed;
        var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=new Vector2(.5f,0);settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);imp.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static Color Hex(string hex){Color c;ColorUtility.TryParseHtmlString(hex,out c);return c;}
    static float Segment(Vector2 p,Vector2 a,Vector2 b){var d=b-a;return Vector2.Distance(p,a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude)));}
    static bool Inside(Vector2 p,JArray polygon)
    {bool inside=false;for(int i=0,j=polygon.Count-1;i<polygon.Count;j=i++){var a=V(polygon[i]);var b=V(polygon[j]);if((a.y>p.y)!=(b.y>p.y)&&p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;}return inside;}
    static bool OnPath(Vector2 p,JObject layout)
    {
        foreach(var path in layout["paths"]){var points=path["points"].ToArray();for(int i=1;i<points.Length;i++)if(Segment(p,V(points[i-1]),V(points[i]))<(float)path["width"]/2)return true;}
        return false;
    }
    static void PaintStableBlockout(JObject layout,Sprite sprite)
    {
        var colors=new Dictionary<string,Color>{{"Ground",Hex("#47524B")},{"Soil",Hex("#34463B")},{"Court",Hex("#78786C")},{"Border",Hex("#273B32")},{"Path",Hex("#B7AD96")},{"Bed",Hex("#394C3A")}};
        var tiles=new Dictionary<string,Tile>();
        foreach(var entry in colors)
        {
            string path=Folder+"/Blockout"+entry.Key+".asset";var tile=AssetDatabase.LoadAssetAtPath<Tile>(path);
            if(!tile){tile=ScriptableObject.CreateInstance<Tile>();tile.sprite=sprite;tile.color=entry.Value;tile.colliderType=Tile.ColliderType.None;tile.flags=TileFlags.LockColor;AssetDatabase.CreateAsset(tile,path);}
            tiles[entry.Key]=tile;
        }
        var ground=GameObject.Find("Plaza/Grid/Ground").GetComponent<Tilemap>();var paths=GameObject.Find("Plaza/Grid/Paths").GetComponent<Tilemap>();var details=GameObject.Find("Plaza/Grid/GroundDetails").GetComponent<Tilemap>();
        foreach(var map in new[]{ground,paths,details}){Undo.RecordObject(map,"Persistent blockout surfaces");map.ClearAllTiles();map.tileAnchor=new Vector3(.5f,0,0);}
        for(int x=-32;x<32;x++)for(int y=-24;y<24;y++)
        {
            var cell=new Vector3Int(x,y,0);var p=new Vector2(x+.5f,y+.5f);string role="Ground";
            foreach(var surface in layout["surfaces"])if(Inside(p,(JArray)surface["polygon"]))role=(string)surface["role"]=="soil"?"Soil":"Court";
            if(x==-32||x==31||y==-24||y==23)role="Border";
            ground.SetTile(cell,tiles[role]);if(OnPath(p,layout))paths.SetTile(cell,tiles["Path"]);
            if(p.magnitude>2.5f&&p.magnitude<3.6f)details.SetTile(cell,tiles["Bed"]);
        }
        AssetDatabase.SaveAssets();
    }
    public static string RepaintPersistentBlockout()
    {
        Guard();var layout=JObject.Parse(File.ReadAllText(Manifest));if((string)layout["phase"]!="blockout")throw new InvalidOperationException("Art revision active; blockout repaint refused");CheckProtectedSnapshot();PaintStableBlockout(layout,AssetDatabase.LoadAssetAtPath<Sprite>(Folder+"/Blockout.png"));
        Undo.FlushUndoRecordObjects();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());return "Material colours stored on Tile assets rather than transient per-cell overrides";
    }
    public static string ApplyBlockout()
    {
        Guard();CheckProtectedSnapshot();var layout=JObject.Parse(File.ReadAllText(Manifest));
        if(GameObject.Find("Plaza/LayoutRevision_LD01")){ValidateRevision(layout);return "Existing revision preserved; use validation";}
        if((string)layout["phase"]!="blockout")throw new InvalidOperationException("Divergent revision marker/phase");
        if(!File.Exists("Logs/PlazaLevelDesign/Backup/PlazaExplorationPrototype.unity"))throw new InvalidOperationException("Backup missing");
        var sprite=EnsureBlockSprite();var grid=GameObject.Find("Plaza/Grid").transform;
        var tile=AssetDatabase.LoadAssetAtPath<Tile>(Folder+"/Blockout.asset");if(!tile){tile=ScriptableObject.CreateInstance<Tile>();tile.sprite=sprite;tile.colliderType=Tile.ColliderType.None;AssetDatabase.CreateAsset(tile,Folder+"/Blockout.asset");}
        Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Plaza LD01 blockout");Undo.RegisterFullObjectHierarchyUndo(GameObject.Find("Plaza"),"Plaza LD01");
        try
        {
            Child("LayoutRevision_LD01",GameObject.Find("Plaza").transform);var landscape=Child("Landscape",GameObject.Find("Plaza/Environment").transform);
            foreach(string name in new[]{"Paths","GroundDetails"}){var go=Child(name,grid);go.AddComponent<Tilemap>();go.AddComponent<TilemapRenderer>().sortingOrder=name=="Paths"?-19990:-19980;}
            var ground=GameObject.Find("Plaza/Grid/Ground").GetComponent<Tilemap>();var paths=GameObject.Find("Plaza/Grid/Paths").GetComponent<Tilemap>();var details=GameObject.Find("Plaza/Grid/GroundDetails").GetComponent<Tilemap>();
            ground.ClearAllTiles();paths.tileAnchor=new Vector3(.5f,0,0);ground.tileAnchor=new Vector3(.5f,0,0);details.tileAnchor=new Vector3(.5f,0,0);
            for(int x=-32;x<32;x++)for(int y=-24;y<24;y++)
            {
                var cell=new Vector3Int(x,y,0);var p=new Vector2(x+.5f,y+.5f);Color color=Hex("#47524B");
                foreach(var surface in layout["surfaces"])if(Inside(p,(JArray)surface["polygon"]))color=(string)surface["role"]=="soil"?Hex("#34463B"):Hex("#78786C");
                if(x==-32||x==31||y==-24||y==23)color=Hex("#273B32");
                ground.SetTile(cell,tile);ground.SetTileFlags(cell,TileFlags.None);ground.SetColor(cell,color);
                if(OnPath(p,layout)){paths.SetTile(cell,tile);paths.SetTileFlags(cell,TileFlags.None);paths.SetColor(cell,Hex("#B7AD96"));}
                if(p.magnitude>2.5f&&p.magnitude<3.6f){details.SetTile(cell,tile);details.SetTileFlags(cell,TileFlags.None);details.SetColor(cell,Hex("#394C3A"));}
            }
            foreach(var p in layout["placements"])
            {
                var go=GameObject.Find((string)p["path"]);if(!go)go=Child((string)p["id"],landscape.transform);
                go.transform.position=V(p["position"]);var sr=go.GetComponent<SpriteRenderer>();if(!sr)sr=go.AddComponent<SpriteRenderer>();
                sr.sprite=sprite;sr.drawMode=SpriteDrawMode.Sliced;sr.size=V(p["size"]);sr.color=Hex((string)p["category"]=="tree"?"#6A775A":(string)p["category"]=="building"?"#76758A":(string)p["category"]=="wall"?"#5C6870":"#9B8565");
                go.transform.localScale=Vector3.one;
                var order=go.GetComponent<WorldDepthOrder>();if(!order)order=go.AddComponent<WorldDepthOrder>();var data=new SerializedObject(order);data.FindProperty("feetAnchor").objectReferenceValue=go.transform;data.FindProperty("targetRenderer").objectReferenceValue=sr;data.FindProperty("tiePriority").intValue=2;data.ApplyModifiedPropertiesWithoutUndo();sr.sortingOrder=WorldDepthOrder.CalculateOrder(go.transform.position.y,2);
                if(p["footprint"]!=null){var c=go.GetComponent<BoxCollider2D>();if(!c)c=go.AddComponent<BoxCollider2D>();c.size=V(p["footprint"]["size"]);c.offset=V(p["footprint"]["offset"]);}
            }
            PaintStableBlockout(layout,sprite);Physics2D.SyncTransforms();ValidateRoutes(layout);CheckProtectedSnapshot();Undo.FlushUndoRecordObjects();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());Undo.CollapseUndoOperations(undo);
            return "Blockout saved: separated surfaces, grouped volumes and connected paths; visual review required";
        }
        catch{Undo.RevertAllDownToGroup(undo);throw;}
    }
    static void ValidateRoutes(JObject layout)
    {
        var hits=new Collider2D[128];var filter=ContactFilter2D.noFilter;var failures=new Dictionary<string,string>();
        foreach(var route in layout["routes"]){var points=route["points"].ToArray();for(int segment=1;segment<points.Length;segment++)
        {var a=V(points[segment-1]);var b=V(points[segment]);int steps=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(a,b)/.5f));for(int i=0;i<=steps;i++)
        {var p=Vector2.Lerp(a,b,(float)i/steps);int count=Physics2D.OverlapBox(p,new Vector2(2,2),0,filter,hits);if(count>=hits.Length)throw new InvalidOperationException("Query overflow");for(int j=0;j<count;j++)if(!hits[j].attachedRigidbody&&!failures.ContainsKey(hits[j].name))failures[hits[j].name]=route["id"]+": "+hits[j].name+" at "+p;}}}
        if(failures.Count>0)throw new InvalidOperationException("Blocked corridors: "+string.Join("; ",failures.Values));
    }
    public static string CaptureOverview()
    {
        var source=GameObject.Find("Plaza/PlazaCamera").GetComponent<UnityEngine.Camera>();var go=new GameObject("LD temporary overview");go.hideFlags=HideFlags.HideAndDontSave;var camera=go.AddComponent<UnityEngine.Camera>();camera.CopyFrom(source);camera.enabled=false;camera.transform.position=new Vector3(0,0,-10);camera.orthographicSize=25.5f;
        var target=RenderTexture.GetTemporary(1600,1200,24);var previous=RenderTexture.active;Texture2D pixels=null;
        try{camera.targetTexture=target;camera.Render();RenderTexture.active=target;pixels=new Texture2D(1600,1200,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,1600,1200),0,0);pixels.Apply();File.WriteAllBytes(Evidence+"/"+(string)JObject.Parse(File.ReadAllText(Manifest))["phase"]+"-overview.png",pixels.EncodeToPNG());}
        finally{camera.targetTexture=null;RenderTexture.active=previous;if(pixels)Object.DestroyImmediate(pixels);RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(go);}
        return "Overview captured; temporary camera removed";
    }
    static Sprite Reviewed(string id)
    {
        var entry=JObject.Parse(File.ReadAllText("docs/plaza-level-design-slices.json"))["slices"].Single(s=>(string)s["id"]==id);
        if((string)entry["decision"]!="accepted")throw new InvalidOperationException("Unreviewed art "+id);
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>((string)entry["destination"]);if(!sprite)throw new InvalidOperationException("Missing art "+id);return sprite;
    }
    static Tile ArtTile(string name,Sprite sprite,Color color)
    {
        string path=Folder+"/"+name+".asset";var tile=AssetDatabase.LoadAssetAtPath<Tile>(path);
        if(!tile){tile=ScriptableObject.CreateInstance<Tile>();tile.sprite=sprite;tile.color=color;tile.colliderType=Tile.ColliderType.None;tile.flags=TileFlags.LockColor;AssetDatabase.CreateAsset(tile,path);}
        return tile;
    }
    static Material GroundMaterial(string name,Texture texture,Color tint)
    {
        string path=Folder+"/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(material)return material;
        var shader=Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");if(!shader)throw new InvalidOperationException("Existing 2D unlit shader unavailable");
        material=new Material(shader);material.mainTexture=texture;material.SetColor("_Color",tint);AssetDatabase.CreateAsset(material,path);return material;
    }
    static void GroundMesh(string name,Transform parent,List<Vector3> vertices,List<int> indices,Material material,int order)
    {
        string path=Folder+"/"+name+".asset";var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);bool created=!mesh;if(!mesh)mesh=new Mesh{name=name};else mesh.Clear();mesh.SetVertices(vertices);mesh.SetTriangles(indices,0);mesh.SetUVs(0,vertices.Select(v=>new Vector2(v.x,v.y)).ToList());mesh.RecalculateBounds();
        if(created)AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);
        var go=Child(name,parent);go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.sortingOrder=order;
    }
    static void Annulus(string name,Transform parent,float inner,float outer,Material material,int order)
    {
        var vertices=new List<Vector3>();var indices=new List<int>();const int segments=128;
        for(int i=0;i<=segments;i++){float a=i*2*Mathf.PI/segments;var direction=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);vertices.Add(direction*inner);vertices.Add(direction*outer);if(i<segments){int n=i*2;indices.AddRange(new[]{n,n+1,n+3,n,n+3,n+2});}}
        GroundMesh(name,parent,vertices,indices,material,order);
    }
    static void Strips(string name,Transform parent,JObject layout,float extra,Material material,int order)
    {
        var vertices=new List<Vector3>();var indices=new List<int>();
        foreach(var path in layout["paths"])
        {
            if((string)path["id"]=="Anel da fonte")continue;
            var points=path["points"].ToArray();float width=(float)path["width"]+extra;
            for(int i=1;i<points.Length;i++)
            {Vector2 a=V(points[i-1]),b=V(points[i]);var direction=(b-a).normalized;var normal=new Vector2(-direction.y,direction.x)*width/2;int n=vertices.Count;
                vertices.Add(a-normal);vertices.Add(a+normal);vertices.Add(b+normal);vertices.Add(b-normal);indices.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});}
            foreach(var point in points){var center=V(point);int n=vertices.Count;vertices.Add(center);const int sides=32;for(int j=0;j<=sides;j++){float angle=j*2*Mathf.PI/sides;vertices.Add(center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*width/2);if(j<sides)indices.AddRange(new[]{n,n+j+1,n+j+2});}}
        }
        GroundMesh(name,parent,vertices,indices,material,order);
    }
    public static string RefineComposition()
    {
        Guard();CheckProtectedSnapshot();var layout=JObject.Parse(File.ReadAllText(Manifest));if((string)layout["phase"]!="art")throw new InvalidOperationException("Art phase required");
        if(layout["refinement"]!=null)return "Existing refinement preserved";
        Undo.IncrementCurrentGroup();int operation=Undo.GetCurrentGroup();Undo.RegisterFullObjectHierarchyUndo(GameObject.Find("Plaza"),"Refine LD01");
        try {
        var geo=GameObject.Find("Plaza/Environment/SurfaceGeometry").transform;var pathMat=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/LDPathMaterial.mat");var borderMat=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/LDBorderMaterial.mat");
        foreach(string name in new[]{"PathStone","PathBorders"})Undo.DestroyObjectImmediate(geo.Find(name).gameObject);
        Strips("PathBorders",geo,layout,.35f,borderMat,-19994);Strips("PathStone",geo,layout,0,pathMat,-19990);
        var ground=GameObject.Find("Plaza/Grid/Ground").GetComponent<Tilemap>();var soil=AssetDatabase.LoadAssetAtPath<Tile>(Folder+"/LDSoilBase.asset");var landscape=GameObject.Find("Plaza/Environment/Landscape").transform;int serial=0;
        var islands=new[]{new Vector2(-7.5f,14.5f),new Vector2(7.5f,14.5f),new Vector2(-7.5f,-12),new Vector2(7.5f,-12)};
        foreach(var center in islands)
        {
            for(int x=-32;x<32;x++)for(int y=-24;y<24;y++){var point=new Vector2(x+.5f,y+.5f);var delta=point-center;if(delta.x*delta.x/9+delta.y*delta.y/30<1&&!OnPath(point,layout))ground.SetTile(new Vector3Int(x,y,0),soil);}
            foreach(float dy in new[]{-3f,1f,4f})AddArtPlacement(layout,landscape,"IslandTree"+serial++,"Assets/Art/Environment/Plaza/Vegetation/CherryTreeBeforeRestored.png",center+new Vector2(0,dy),new Vector2(1.1f,.6f),"tree");
            foreach(float dy in new[]{-4.5f,-1.5f,1.5f,4.5f})foreach(float dx in new[]{-1.8f,1.8f})AddArtPlacement(layout,landscape,"IslandShrub"+serial++,AssetDatabase.GetAssetPath(Reviewed(serial%2==0?"LDDryShrubAlternate":"LDDryShrubNarrow")),center+new Vector2(dx,dy),new Vector2(.6f,.3f),"shrub");
        }
        // Continuous garden hedges sit on the soil perimeter rather than in the walking loop.
        foreach(float x in new[]{-27f,-25f,-23f,-21f,-19f,-17f,-15f,-13f})AddArtPlacement(layout,landscape,"GardenHedge"+serial++,AssetDatabase.GetAssetPath(Reviewed("LDLongHedge")),new Vector2(x,18.1f),new Vector2(1.8f,.3f),"hedge");
        foreach(float y in new[]{4f,6f,8f,10f,12f,14f,16f})AddArtPlacement(layout,landscape,"GardenSideHedge"+serial++,AssetDatabase.GetAssetPath(Reviewed("LDLongHedge")),new Vector2(-28.5f,y),new Vector2(1.8f,.3f),"hedge");
        // Small shrubs frame the fountain base without entering the four-unit annular walkway.
        foreach(var point in new[]{new Vector2(-2.3f,-.6f),new Vector2(2.3f,-.6f),new Vector2(-1.6f,-2),new Vector2(0,-2.4f),new Vector2(1.6f,-2)})AddArtPlacement(layout,landscape,"FountainBedShrub"+serial++,AssetDatabase.GetAssetPath(Reviewed("LDDryShrubAlternate")),point,new Vector2(.6f,.25f),"shrub");
        Physics2D.SyncTransforms();ValidateRoutes(layout);CheckProtectedSnapshot();Undo.FlushUndoRecordObjects();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());if(!EditorSceneManager.SaveScene(SceneManager.GetActiveScene()))throw new IOException("Save failed");layout["refinement"]="bounded planting islands, continuous hedges and round joins";File.WriteAllText(Manifest,layout.ToString());AssetDatabase.SaveAssets();Undo.CollapseUndoOperations(operation);return "Composition refined: "+serial+" grouped plants, curved path joins; physics routes checked";
        }catch{Undo.RevertAllDownToGroup(operation);throw;}
    }
    static void AddArtPlacement(JObject layout,Transform parent,string id,string spritePath,Vector2 position,Vector2 size,string category)
    {
        var go=Child(id,parent);go.transform.position=position;var sr=go.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);go.transform.localScale=Vector3.one;sr.sortingOrder=WorldDepthOrder.CalculateOrder(position.y,2);var depth=go.AddComponent<WorldDepthOrder>();var data=new SerializedObject(depth);data.FindProperty("feetAnchor").objectReferenceValue=go.transform;data.FindProperty("targetRenderer").objectReferenceValue=sr;data.FindProperty("tiePriority").intValue=2;data.ApplyModifiedPropertiesWithoutUndo();var c=go.AddComponent<BoxCollider2D>();c.size=size;c.offset=new Vector2(0,size.y/2);
        ((JArray)layout["placements"]).Add(new JObject{["id"]=id,["path"]=PathOf(go.transform),["sourceSprite"]=spritePath,["artSprite"]=spritePath,["position"]=Point(position.x,position.y),["category"]=category,["size"]=Point(sr.sprite.bounds.size.x,sr.sprite.bounds.size.y),["footprint"]=new JObject{["size"]=Point(size.x,size.y),["offset"]=Point(c.offset.x,c.offset.y)}});
    }
    static void Building(GameObject root)
    {
        Object.DestroyImmediate(root.GetComponent<WorldDepthOrder>());Object.DestroyImmediate(root.GetComponent<SpriteRenderer>());
        var group=root.AddComponent<SortingGroup>();group.sortingOrder=WorldDepthOrder.CalculateOrder(root.transform.position.y,1);
        for(int column=-1;column<=1;column++)
        {
            for(int row=0;row<2;row++)Part(root.transform,"Wall"+column+"_"+row,Reviewed("LDWallPanel"),new Vector2(column*2.02f,row*1.62f),0);
            Part(root.transform,"Gable"+column,Reviewed(column<0?"LDRoofLeft":"LDRoofRight"),new Vector2(column*2.02f,3.1f),2);
            if(column!=0)Part(root.transform,"Window"+column,Reviewed("LDWindow"),new Vector2(column*2.02f,1.25f),1);
        }
        Part(root.transform,"ShopSign",Reviewed("LDShopSign"),new Vector2(2.8f,1.15f),3);
    }
    static void Part(Transform parent,string name,Sprite sprite,Vector2 position,int order)
    {var go=Child(name,parent);go.transform.localPosition=position;var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;go.transform.localScale=Vector3.one;}
    public static string ApplyArt()
    {
        Guard();CheckProtectedSnapshot();var layout=JObject.Parse(File.ReadAllText(Manifest));
        if((string)layout["revision"]!="LD01"||!GameObject.Find("Plaza/LayoutRevision_LD01"))throw new InvalidOperationException("Validated LD01 blockout required");
        if((string)layout["phase"]=="art"){ValidateRevision(layout);return "Existing art preserved; validate instead of overwriting";}
        if(GameObject.Find("Plaza/Environment/SurfaceGeometry"))throw new InvalidOperationException("Partial or divergent art preserved");
        var stone=Reviewed("LDStoneNeutralA");var fountain=Reviewed("LDFountainBefore");var hero=Reviewed("LDHeroTreeBefore");
        Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();Undo.RegisterFullObjectHierarchyUndo(GameObject.Find("Plaza"),"Plaza LD01 art");
        try
        {
            int shrub=0;
            foreach(var p in layout["placements"])
            {
                var go=GameObject.Find((string)p["path"]);if((string)p["category"]=="building"&&p["sourceSprite"].Type==JTokenType.Null){Building(go);p["artKind"]="compositeBuilding";continue;}
                var sr=go.GetComponent<SpriteRenderer>();var sprite=AssetDatabase.LoadAssetAtPath<Sprite>((string)p["sourceSprite"]);
                if((string)p["id"]=="CentralFountain")sprite=fountain;
                if((string)p["id"]=="GardenTree-23_12")sprite=hero;
                if((string)p["category"]=="shrub")sprite=Reviewed(shrub++%2==0?"LDDryShrubAlternate":"LDDryShrubNarrow");
                if(!sprite)throw new InvalidOperationException("Missing source for "+p["id"]);
                sr.drawMode=SpriteDrawMode.Simple;sr.sprite=sprite;sr.color=Color.white;sr.ResetLocalBounds();go.transform.localScale=Vector3.one;p["artSprite"]=AssetDatabase.GetAssetPath(sprite);
            }
            var ground=GameObject.Find("Plaza/Grid/Ground").GetComponent<Tilemap>();var paths=GameObject.Find("Plaza/Grid/Paths").GetComponent<Tilemap>();var details=GameObject.Find("Plaza/Grid/GroundDetails").GetComponent<Tilemap>();
            var neutral=ArtTile("LDGroundStone",stone,Hex("#96968D"));var court=ArtTile("LDCourtStone",stone,Hex("#C3B9A3"));var soil=ArtTile("LDSoilBase",AssetDatabase.LoadAssetAtPath<Sprite>(Folder+"/Blockout.png"),Hex("#3C4032"));var coverage=ArtTile("LDPathCoverage",stone,new Color(1,1,1,0));
            ground.ClearAllTiles();paths.ClearAllTiles();details.ClearAllTiles();
            for(int x=-32;x<32;x++)for(int y=-24;y<24;y++)
            {
                var cell=new Vector3Int(x,y,0);var point=new Vector2(x+.5f,y+.5f);var tile=neutral;
                foreach(var surface in layout["surfaces"])if(Inside(point,(JArray)surface["polygon"]))tile=(string)surface["role"]=="soil"?soil:court;
                if(x<-30||x>29||y<-22||y>21)tile=soil;ground.SetTile(cell,tile);if(OnPath(point,layout))paths.SetTile(cell,coverage);
            }
            var geo=Child("SurfaceGeometry",GameObject.Find("Plaza/Environment").transform).transform;
            var importer=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(stone));importer.wrapMode=TextureWrapMode.Repeat;importer.SaveAndReimport();stone=Reviewed("LDStoneNeutralA");
            var pavement=GroundMaterial("LDPathMaterial",stone.texture,Hex("#D6C5A4"));var border=GroundMaterial("LDBorderMaterial",stone.texture,Hex("#65665F"));var central=GroundMaterial("LDCentralMaterial",stone.texture,Hex("#BBB7AA"));var soilMaterial=GroundMaterial("LDSoilMaterial",Texture2D.whiteTexture,Hex("#3C4032"));
            Strips("PathBorders",geo,layout,.35f,border,-19994);Annulus("CircleBorder",geo,0,8.2f,border,-19994);
            Strips("PathStone",geo,layout,0,pavement,-19990);Annulus("CircleCourt",geo,0,8,central,-19990);Annulus("CircleInnerBorder",geo,3.25f,3.5f,border,-19985);Annulus("FountainBed",geo,0,3.25f,soilMaterial,-19984);
            var extra=new JObject{["id"]="TerraceMarketStall",["path"]="Plaza/Environment/Landscape/TerraceMarketStall",["sourceSprite"]=AssetDatabase.GetAssetPath(Reviewed("LDMarketStall")),["artSprite"]=AssetDatabase.GetAssetPath(Reviewed("LDMarketStall")),["position"]=Point(24,-13),["size"]=Point(4.14f,2.95f),["category"]="stall",["footprint"]=new JObject{["size"]=Point(3.8f,.8f),["offset"]=Point(0,.4f)}};
            var stall=Child("TerraceMarketStall",GameObject.Find("Plaza/Environment/Landscape").transform);stall.transform.position=V(extra["position"]);var stallRenderer=stall.AddComponent<SpriteRenderer>();stallRenderer.sprite=Reviewed("LDMarketStall");stall.transform.localScale=Vector3.one;stallRenderer.sortingOrder=WorldDepthOrder.CalculateOrder(-13,2);
            var depth=stall.AddComponent<WorldDepthOrder>();var depthData=new SerializedObject(depth);depthData.FindProperty("feetAnchor").objectReferenceValue=stall.transform;depthData.FindProperty("targetRenderer").objectReferenceValue=stallRenderer;depthData.FindProperty("tiePriority").intValue=2;depthData.ApplyModifiedPropertiesWithoutUndo();var collider=stall.AddComponent<BoxCollider2D>();collider.size=new Vector2(3.8f,.8f);collider.offset=new Vector2(0,.4f);((JArray)layout["placements"]).Add(extra);
            Physics2D.SyncTransforms();ValidateRoutes(layout);CheckProtectedSnapshot();AssetDatabase.SaveAssets();Undo.FlushUndoRecordObjects();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());if(!EditorSceneManager.SaveScene(SceneManager.GetActiveScene()))throw new IOException("Save refused");layout["phase"]="art";File.WriteAllText(Manifest,layout.ToString());Undo.CollapseUndoOperations(undo);
            return "Art saved: neutral paving, curved circulation, Before vegetation, composite shop buildings and terrace stall";
        }
        catch{Undo.RevertAllDownToGroup(undo);throw;}
    }
    public static string RestoreStorefrontSprites()
    {
        Guard();CheckProtectedSnapshot();var layout=JObject.Parse(File.ReadAllText(Manifest));int restored=0;
        foreach(var p in layout["placements"].Where(p=>(string)p["artKind"]=="compositeBuilding"&&p["sourceSprite"].Type!=JTokenType.Null))
        {
            var go=GameObject.Find((string)p["path"]);foreach(var child in go.transform.Cast<Transform>().ToArray())Object.DestroyImmediate(child.gameObject);Object.DestroyImmediate(go.GetComponent<SortingGroup>());
            var sr=go.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>((string)p["sourceSprite"]);go.transform.localScale=Vector3.one;sr.sortingOrder=WorldDepthOrder.CalculateOrder(go.transform.position.y,2);var depth=go.AddComponent<WorldDepthOrder>();var data=new SerializedObject(depth);data.FindProperty("feetAnchor").objectReferenceValue=go.transform;data.FindProperty("targetRenderer").objectReferenceValue=sr;data.FindProperty("tiePriority").intValue=2;data.ApplyModifiedPropertiesWithoutUndo();p["artSprite"]=p["sourceSprite"].DeepClone();((JObject)p).Remove("artKind");restored++;
        }
        if(restored>0){Undo.FlushUndoRecordObjects();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());File.WriteAllText(Manifest,layout.ToString());}return "Restored "+restored+" original storefronts ahead of the separate building volumes";
    }
    public static string ApplyLocalGroundDetails()
    {
        Guard();CheckProtectedSnapshot();var layout=JObject.Parse(File.ReadAllText(Manifest));ValidateRevision(layout);var details=GameObject.Find("Plaza/Grid/GroundDetails").GetComponent<Tilemap>();if(layout["groundDetails"]!=null)return "Existing local details preserved";
        var steps=ArtTile("LDLocalSteps",Reviewed("LDStoneSteps"),Color.white);var leaves=ArtTile("LDLocalLeafStone",AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/Terrain/PlazaStoneFloor.png"),Color.white);
        var entries=new JArray();foreach(var p in new[]{new Vector2Int(-20,2),new Vector2Int(-18,-17),new Vector2Int(18,-17)}){details.SetTile(new Vector3Int(p.x,p.y,0),steps);entries.Add(new JObject{["x"]=p.x,["y"]=p.y,["tile"]="LDLocalSteps"});}
        foreach(var p in new[]{new Vector2Int(-23,4),new Vector2Int(-24,4),new Vector2Int(-12,6),new Vector2Int(-13,-8),new Vector2Int(14,19),new Vector2Int(28,7),new Vector2Int(26,-19),new Vector2Int(-26,-19)}){details.SetTile(new Vector3Int(p.x,p.y,0),leaves);entries.Add(new JObject{["x"]=p.x,["y"]=p.y,["tile"]="LDLocalLeafStone"});}
        Undo.FlushUndoRecordObjects();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());layout["groundDetails"]=entries;File.WriteAllText(Manifest,layout.ToString());return "11 localized ground details; shallow steps are decorative, with no elevation mechanic/collision";
    }
    public static string FinishCourtyards()
    {
        Guard();CheckProtectedSnapshot();var layout=JObject.Parse(File.ReadAllText(Manifest));ValidateRevision(layout);if(layout["courtyardFinish"]!=null)return "Existing courtyard finish preserved";
        Undo.IncrementCurrentGroup();int operation=Undo.GetCurrentGroup();Undo.RegisterFullObjectHierarchyUndo(GameObject.Find("Plaza"),"Finish plaza courtyards");
        try
        {
            var landscape=GameObject.Find("Plaza/Environment/Landscape").transform;int serial=0;
            string props="Assets/Art/Environment/Plaza/Props/",plants="Assets/Art/Environment/Plaza/Vegetation/",wall="Assets/Art/Environment/Plaza/Structures/PlazaStoneWallBefore.png";
            foreach(var point in new[]{new Vector2(-17,11),new Vector2(-16.5f,8),new Vector2(-16,12)})AddArtPlacement(layout,landscape,"GardenBedPlant"+serial++,plants+"PlazaDryPlanterBefore.png",point,new Vector2(1.1f,.4f),"planter");
            foreach(float x in new[]{12f,14.1f,16.2f,23.8f,25.9f,28f})AddArtPlacement(layout,landscape,"CommerceCourtWall"+serial++,wall,new Vector2(x,3.1f),new Vector2(2,.3f),"wall");
            foreach(var point in new[]{new Vector2(14.5f,5),new Vector2(25.5f,5),new Vector2(-24.5f,-15)})AddArtPlacement(layout,landscape,"CourtBench"+serial++,props+"PlazaBenchBefore.png",point,new Vector2(2,.7f),"bench");
            foreach(var point in new[]{new Vector2(12.5f,5),new Vector2(27.5f,5),new Vector2(-26.5f,-14),new Vector2(-12.5f,-13)})AddArtPlacement(layout,landscape,"CourtPlanter"+serial++,plants+"PlazaDryPlanterBefore.png",point,new Vector2(1.1f,.4f),"planter");
            foreach(float x in new[]{-26f,-24f,-22f})AddArtPlacement(layout,landscape,"InvestigationHedge"+serial++,AssetDatabase.GetAssetPath(Reviewed("LDLongHedge")),new Vector2(x,-10.1f),new Vector2(1.8f,.3f),"hedge");
            foreach(var point in new[]{new Vector2(12.3f,10),new Vector2(28,10),new Vector2(26.8f,-14)})AddArtPlacement(layout,landscape,"CourtBarrel"+serial++,props+"PlazaWoodenBarrelBefore.png",point,new Vector2(.6f,.4f),"barrel");
            AddArtPlacement(layout,landscape,"MarketSupportCrate",props+"PlazaWoodenCrateBefore.png",new Vector2(22,-14.5f),new Vector2(.7f,.4f),"crate");serial++;
            Physics2D.SyncTransforms();ValidateRoutes(layout);CheckProtectedSnapshot();
            foreach(var pair in new[]{new{path="LDPathMaterial",color=new Color(1.8f,1.6f,1.25f,1)},new{path="LDCentralMaterial",color=new Color(1.6f,1.5f,1.3f,1)}}){var mat=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/"+pair.path+".mat");Undo.RecordObject(mat,"Paving material contrast");mat.SetColor("_Color",pair.color);EditorUtility.SetDirty(mat);}
            Undo.FlushUndoRecordObjects();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());layout["courtyardFinish"]="garden interior planting, commerce seating and walls, investigation bench group and market supports";File.WriteAllText(Manifest,layout.ToString());Undo.CollapseUndoOperations(operation);return "Finished "+serial+" grouped courtyard objects and clearer paving material contrast; corridors checked";
        }catch{Undo.RevertAllDownToGroup(operation);throw;}
    }
}

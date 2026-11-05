using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UltimaChamada.World;
using Object=UnityEngine.Object;

// Autocontained Editor authoring for BLD-03..06; never called by runtime gameplay.
public static class PlazaBuildings
{
    const string ScenePath="Assets/Scenes/PlazaTerrainV2Prototype.unity",LayoutPath="docs/plaza-buildings-layout.json",SlicesPath="docs/plaza-buildings-slices.json";
    const string ParentPath="Plaza/Environment/Buildings",PrefabFolder="Assets/Prefabs/Buildings/",Evidence="docs/evidence/buildings-3a";
    static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
    static JObject Layout()=>JObject.Parse(File.ReadAllText(LayoutPath));
    static Dictionary<string,JToken> Slices()=>((JArray)JObject.Parse(File.ReadAllText(SlicesPath))["slices"]).ToDictionary(s=>(string)s["id"]);
    static string PrefabPath(string variant)=>PrefabFolder+variant+".prefab";
    static JToken Slice(Dictionary<string,JToken> slices,string id,string state)
    {
        Require(slices.TryGetValue(id+"Before",out var before)&&(string)before["decision"]=="accepted","Unapproved slice: "+id);
        var slice=state=="Before"?before:slices[(string)before["pair"]];Require((string)slice["decision"]=="accepted","Unapproved pair: "+id);return slice;
    }
    static Sprite Sprite(Dictionary<string,JToken> slices,string id,string state)
    {var s=AssetDatabase.LoadAssetAtPath<Sprite>((string)Slice(slices,id,state)["destination"]);Require(s,"Missing sprite: "+id+state);return s;}
    static float Height(Dictionary<string,JToken> slices,string id)=>Mathf.Max(Sprite(slices,id,"Before").bounds.size.y,Sprite(slices,id,"After").bounds.size.y);
    static float OpaqueEdge(Sprite sprite,float x,bool top)
    {
        var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
        try
        {
            Require(texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(sprite))),"Unreadable sprite: "+sprite.name);
            int col=Mathf.Clamp(Mathf.RoundToInt(sprite.pivot.x+x*sprite.pixelsPerUnit),0,texture.width-1);var pixels=texture.GetPixels32();
            for(int i=0;i<texture.height;i++){int y=top?texture.height-1-i:i;if(pixels[y*texture.width+col].a>=128)return (y+(top?1:0)-sprite.pivot.y)/sprite.pixelsPerUnit;}
            throw new InvalidOperationException("Empty seating column: "+sprite.name);
        }
        finally{Object.DestroyImmediate(texture);}
    }
    static float SeatHeight(Dictionary<string,JToken> slices,string store,string roof,float x)
    {
        float y=float.MaxValue;
        foreach(string state in new[]{"Before","After"})y=Mathf.Min(y,OpaqueEdge(Sprite(slices,store,state),x,true)-OpaqueEdge(Sprite(slices,roof,state),0,false));
        return y-.025f; // small overlap at the visible contact, fixed across both states
    }
    static string PathOf(Transform t)
    {string path=t.name;while(t.parent){t=t.parent;path=t.name+"/"+path;}return path;}
    static Bounds BoundsOf(GameObject go)
    {var rs=go.GetComponentsInChildren<SpriteRenderer>(true);Require(rs.Length>0,"No renderers: "+go.name);var b=rs[0].bounds;foreach(var r in rs.Skip(1))b.Encapsulate(r.bounds);return b;}
    static SpriteRenderer AddPart(GameObject root,Dictionary<string,JToken> slices,string name,string id,float x,float y,int tie)
    {
        var child=new GameObject(name);child.transform.SetParent(root.transform,false);child.transform.localPosition=new Vector3(x,y,0);
        var renderer=child.AddComponent<SpriteRenderer>();renderer.sprite=Sprite(slices,id,"Before");renderer.sortingOrder=WorldDepthOrder.CalculateOrder(root.transform.position.y,tie);
        var order=child.AddComponent<WorldDepthOrder>();var so=new SerializedObject(order);so.FindProperty("feetAnchor").objectReferenceValue=root.transform;so.FindProperty("targetRenderer").objectReferenceValue=renderer;so.FindProperty("tiePriority").intValue=tie;so.ApplyModifiedPropertiesWithoutUndo();return renderer;
    }
    // Compare the intended content, including prefab-internal references, before allowing reuse.
    static string Signature(GameObject go)
    {
        var array=new JArray();
        foreach(var t in go.GetComponentsInChildren<Transform>(true))
        {
            var item=new JObject{["path"]=t==go.transform?".":AnimationUtility.CalculateTransformPath(t,go.transform),["position"]=t.localPosition.ToString("R"),["rotation"]=t.localRotation.ToString("R"),["scale"]=t.localScale.ToString("R"),["active"]=t.gameObject.activeSelf,["components"]=new JArray(t.GetComponents<Component>().Select(c=>c?c.GetType().FullName:"MISSING"))};
            var sr=t.GetComponent<SpriteRenderer>();if(sr)item["renderer"]=new JObject{["sprite"]=AssetDatabase.GetAssetPath(sr.sprite),["order"]=sr.sortingOrder,["layer"]=sr.sortingLayerID,["color"]=sr.color.ToString(),["material"]=AssetDatabase.GetAssetPath(sr.sharedMaterial)};
            var box=t.GetComponent<BoxCollider2D>();if(box)item["box"]=new JObject{["size"]=box.size.ToString("R"),["offset"]=box.offset.ToString("R"),["trigger"]=box.isTrigger};
            var depth=t.GetComponent<WorldDepthOrder>();if(depth){var so=new SerializedObject(depth);item["depth"]=new JObject{["feet"]=AnimationUtility.CalculateTransformPath((Transform)so.FindProperty("feetAnchor").objectReferenceValue,go.transform),["renderer"]=AnimationUtility.CalculateTransformPath(((SpriteRenderer)so.FindProperty("targetRenderer").objectReferenceValue).transform,go.transform),["tie"]=so.FindProperty("tiePriority").intValue};}
            array.Add(item);
        }
        return array.ToString(Newtonsoft.Json.Formatting.None);
    }
    public static string BuildPrefabs()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode,"Exit Play Mode");var layout=Layout();var slices=Slices();Directory.CreateDirectory(PrefabFolder);AssetDatabase.Refresh();
        var preview=EditorSceneManager.NewPreviewScene();int created=0,reused=0;
        try
        {
            foreach(var variant in layout["variants"])
            {
                string id=(string)variant["id"],store=(string)variant["storefront"];var go=new GameObject("Building_"+id);SceneManager.MoveGameObjectToScene(go,preview);
                try
                {
                    AddPart(go,slices,"Storefront",store,0,0,0);float height=Height(slices,store);
                    var roofs=variant["roof"].Select(t=>(string)t).ToArray();float total=roofs.Sum(r=>Sprite(slices,r,"Before").bounds.size.x),edge=-total/2;
                    for(int i=0;i<roofs.Length;i++){float width=Sprite(slices,roofs[i],"Before").bounds.size.x,x=edge+width/2;AddPart(go,slices,"Roof"+i,roofs[i],x,SeatHeight(slices,store,roofs[i],x),1);edge+=width;}
                    string chimney=(string)variant["chimney"];if(chimney!=null)AddPart(go,slices,"Chimney",chimney,total*.12f,height+.1f,0);
                    string extra=(string)variant["extra"];float storeWidth=Sprite(slices,store,"Before").bounds.size.x,extraWidth=Sprite(slices,extra,"Before").bounds.size.x;
                    float extraX=Mathf.Max(0,(storeWidth-extraWidth)/2-.08f),extraY=(string)Slice(slices,extra,"Before")["role"]=="banner"?.75f:1.85f;
                    AddPart(go,slices,"Extra",extra,extraX,extraY,2);
                    var b=BoundsOf(go);var collider=go.AddComponent<BoxCollider2D>();collider.size=new Vector2(b.size.x-.2f,1);collider.offset=new Vector2(0,.5f);
                    string path=PrefabPath(id);var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if(existing){Require(Signature(existing)==Signature(go),"Refusing to overwrite different prefab: "+path);reused++;}
                    else{Require(!File.Exists(path),"Existing unimported prefab preserved: "+path);Require(PrefabUtility.SaveAsPrefabAsset(go,path),"Prefab save failed: "+id);created++;}
                }
                finally{Object.DestroyImmediate(go);}
            }
        }
        finally{EditorSceneManager.ClosePreviewScene(preview);}
        return "BLD-03: "+created+" prefabs created, "+reused+" identical prefabs reused; "+ValidatePrefabs();
    }
    public static string ValidatePrefabs()
    {
        int n=0;foreach(var v in Layout()["variants"])
        {
            var go=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath((string)v["id"]));Require(go,"Missing prefab: "+v["id"]);
            var cols=go.GetComponentsInChildren<Collider2D>(true);Require(cols.Length==1&&cols[0].gameObject==go&&cols[0] is BoxCollider2D,"Base collider: "+go.name);
            foreach(var t in go.GetComponentsInChildren<Transform>(true))Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"Missing script: "+go.name);
            foreach(var sr in go.GetComponentsInChildren<SpriteRenderer>(true)){Require(sr.sprite&&sr.sharedMaterial,"Missing renderer reference: "+go.name);var depth=sr.GetComponent<WorldDepthOrder>();Require(depth,"Missing depth order: "+sr.name);var so=new SerializedObject(depth);Require(so.FindProperty("feetAnchor").objectReferenceValue==go.transform&&so.FindProperty("targetRenderer").objectReferenceValue==sr,"Depth references: "+sr.name);}
            n++;
        }
        return n+" prefabs validated";
    }
    // Controlled visual correction of this phase's generated prefabs, preserving their GUIDs.
    public static string SeatRoofs()
    {
        CleanScene();ValidatePrefabs();var slices=Slices();int n=0;
        foreach(var variant in Layout()["variants"])
        {
            string path=PrefabPath((string)variant["id"]);var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                foreach(var part in Parts(variant))Require(root.transform.Find(part.name).GetComponent<SpriteRenderer>().sprite==Sprite(slices,part.id,"Before"),"Prefab content drift: "+path);
                int i=0;foreach(var id in variant["roof"]){var roof=root.transform.Find("Roof"+i++);var p=roof.localPosition;p.y=SeatHeight(slices,(string)variant["storefront"],(string)id,p.x);roof.localPosition=p;n++;}
                Require(PrefabUtility.SaveAsPrefabAsset(root,path),"Seating save failed: "+path);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        return "Seated "+n+" roof modules by opaque contact in both states; prefab GUIDs preserved";
    }
    static string[] RemovedPaths()
    {
        var paths=new List<string>{"Plaza/Environment/Dressing/Commerce/WestStorefront","Plaza/Environment/Dressing/Commerce/EastStorefront"};
        foreach(string name in new[]{"EastTree41","EastTree43","NorthTree8","NorthTree10","NorthTree12","NorthTree14"})paths.Add("Plaza/Environment/Landscape/"+name);
        foreach(string name in new[]{"WestHouseVolume","EastHouseVolume"})paths.Add("Plaza/Environment/Landscape/"+name);
        foreach(string x in new[]{"4.2","6.3","8.4","10.5","12.6"})foreach(string sign in new[]{"","-"})paths.Add("Plaza/Environment/Dressing/Exit/Fence_"+sign+x);
        return paths.ToArray();
    }
    static Scene CleanScene()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode,"Exit Play Mode");for(int i=0;i<SceneManager.sceneCount;i++)Require(!SceneManager.GetSceneAt(i).isDirty,"Dirty scene preserved");
        var scene=SceneManager.GetActiveScene();return scene.path==ScenePath?scene:EditorSceneManager.OpenScene(ScenePath);
    }
    static string Snapshot()
    {
        var omitted=RemovedPaths();var sb=new StringBuilder();
        foreach(var root in SceneManager.GetActiveScene().GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true))
        {
            string path=PathOf(t);if(path==ParentPath||path.StartsWith(ParentPath+"/")||omitted.Any(p=>path==p||path.StartsWith(p+"/")))continue;
            sb.Append(path).Append(t.localPosition.ToString("R")).Append(t.localRotation.ToString("R")).Append(t.localScale.ToString("R")).Append(t.gameObject.activeSelf);
            foreach(var c in t.GetComponents<Component>())if(!(c is Transform))sb.Append(c?EditorJsonUtility.ToJson(c):"MISSING");
        }
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()))).Replace("-","");
    }
    public static string Place()
    {
        var scene=CleanScene();bool existing=GameObject.Find(ParentPath);
        if(existing&&RemovedPaths().All(path=>!GameObject.Find(path)))return "Existing placement preserved; "+Validate("Before");
        ValidatePrefabs();var layout=Layout();var protectedBefore=Snapshot();if(!existing)foreach(string path in RemovedPaths())Require(GameObject.Find(path),"Expected replacement absent: "+path);
        try
        {
            if(!existing)
            {
                var parent=new GameObject("Buildings");parent.transform.SetParent(GameObject.Find("Plaza/Environment").transform,false);
                foreach(var placement in layout["instances"])
                {
                    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath((string)placement["variant"]));var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent.transform);
                    go.name=(string)placement["id"];go.transform.position=new Vector3((float)placement["x"],(float)placement["y"],0);
                }
            }
            foreach(string path in RemovedPaths()){var old=GameObject.Find(path);if(old)Object.DestroyImmediate(old);}
            Present("Before");Physics2D.SyncTransforms();string result=Validate("Before");Require(Snapshot()==protectedBefore,"Protected scene content changed");
            Directory.CreateDirectory(Evidence);File.WriteAllText(Evidence+"/preservation-placement.json",new JObject{["before"]=protectedBefore,["after"]=Snapshot(),["equal"]=true,["removedPaths"]=new JArray(RemovedPaths())}.ToString());
            EditorSceneManager.MarkSceneDirty(scene);Require(EditorSceneManager.SaveScene(scene),"Scene save failed");return result+"; protected content unchanged; saved Before";
        }
        catch{EditorSceneManager.OpenScene(ScenePath);throw;}
    }
    static IEnumerable<(JToken placement,Transform root,JToken variant)> Instances()
    {
        var layout=Layout();var parent=GameObject.Find(ParentPath);Require(parent,"Buildings absent");Require(parent.transform.childCount==11,"Building count");
        foreach(var p in layout["instances"]){var t=parent.transform.Find((string)p["id"]);Require(t,"Missing building: "+p["id"]);yield return(p,t,layout["variants"].Single(v=>(string)v["id"]==(string)p["variant"]));}
    }
    static IEnumerable<(string name,string id)> Parts(JToken variant)
    {
        yield return("Storefront",(string)variant["storefront"]);int i=0;foreach(var roof in variant["roof"])yield return("Roof"+i++,(string)roof);
        if(variant["chimney"]!=null)yield return("Chimney",(string)variant["chimney"]);yield return("Extra",(string)variant["extra"]);
    }
    public static string Present(string state)
    {
        Require(state=="Before"||state=="After","Before or After required");Require(!EditorApplication.isPlayingOrWillChangePlaymode,"Editor presentation only");var slices=Slices();int n=0;
        foreach(var instance in Instances())foreach(var part in Parts(instance.variant))
        {
            var sr=instance.root.Find(part.name).GetComponent<SpriteRenderer>();sr.sprite=Sprite(slices,part.id,state);var so=new SerializedObject(sr.GetComponent<WorldDepthOrder>());sr.sortingOrder=WorldDepthOrder.CalculateOrder(instance.root.position.y,so.FindProperty("tiePriority").intValue);n++;
        }
        return n+" building renderers presented as "+state+" (not saved)";
    }
    public static string Validate(string state)
    {
        Require(state=="Before"||state=="After","Before or After required");var slices=Slices();var all=Instances().ToList();int cafeteria=0;
        foreach(var instance in all)
        {
            var t=instance.root;var p=instance.placement;Require(Vector2.Distance(t.position,new Vector2((float)p["x"],(float)p["y"]))<.001f,"Placement drift: "+t.name);
            Require(t.localScale==Vector3.one,"Scale changed: "+t.name);var bounds=BoundsOf(t.gameObject);Require(bounds.min.x>=-32&&bounds.max.x<=32&&bounds.max.y<=24.001f,"Outside map: "+t.name);
            Require(t.position.y<14?t.position.y>=10.75f&&t.position.y<=11.25f:t.position.y>=16.55f&&t.position.y<=17.05f,"Approved band: "+t.name);
            if((bool)p["cafeteria"]){cafeteria++;Require(t.position.x>0&&t.name.Contains("Cafeteria"),"Cafeteria identity");}
            var cols=t.GetComponentsInChildren<Collider2D>(true);Require(cols.Length==1&&cols[0].transform==t&&cols[0] is BoxCollider2D,"Base collider: "+t.name);var box=(BoxCollider2D)cols[0];
            Require(Mathf.Abs(box.size.y-1)<.001f&&Mathf.Abs(box.offset.y-.5f)<.001f&&Mathf.Abs(box.size.x-(bounds.size.x-.2f))<.001f,"Collider footprint: "+t.name);
            foreach(var part in Parts(instance.variant)){var sr=t.Find(part.name).GetComponent<SpriteRenderer>();Require(sr.sprite==Sprite(slices,part.id,state),"Wrong state: "+t.name+"/"+part.name);Require(sr.GetComponent<WorldDepthOrder>(),"Missing depth order");}
        }
        Require(cafeteria==1,"Expected one Cafeteria");
        foreach(bool north in new[]{false,true})
        {
            var row=all.Where(i=>(i.root.position.y>=14)==north).OrderBy(i=>i.root.position.x).ToList();Require(row.Count==(north?6:5),"Row count");
            for(int i=1;i<row.Count;i++){Require(BoundsOf(row[i].root.gameObject).min.x-BoundsOf(row[i-1].root.gameObject).max.x>=.0999f,"Overlapping neighbors");Require((string)row[i].placement["variant"]!=(string)row[i-1].placement["variant"],"Repeated neighbors");}
        }
        foreach(var i in all.Where(i=>i.root.position.y>=14))Require(i.root.position.x<0?BoundsOf(i.root.gameObject).max.x<=-3:BoundsOf(i.root.gameObject).min.x>=3,"Gate corridor");
        foreach(string path in RemovedPaths())Require(!GameObject.Find(path),"Old object remains: "+path);
        foreach(string name in new[]{"ClosedGate","Fence_-2.1","Fence_2.1"})Require(GameObject.Find("Plaza/Environment/Dressing/Exit/"+name),"Protected gate absent");
        var middle=all.Where(i=>i.root.position.y<14).OrderBy(i=>i.root.position.x).ElementAt(2).root;Require(Vector2.Distance(middle.position,new Vector2(20,8))<=3.5f,"Commerce approach");
        return "PASS "+state+": 11 buildings, approved bands, bounds, spacing, gate corridor, base colliders, sprites and removed objects";
    }
    public static string Build(){BuildPrefabs();return Place();}
    public static string CaptureViews(string state)
    {
        Validate(state);string label=state.ToLowerInvariant();
        return Capture(label+"-north",0,16.5f,false)+"; "+Capture(label+"-commerce",20,11,false)+"; "+Capture(label+"-overview",0,0,true);
    }
    public static string Capture(string label,float x,float y,bool overview)
    {
        Require(label.All(c=>char.IsLetterOrDigit(c)||c=='-'),"Invalid capture label");Directory.CreateDirectory(Evidence);var scene=SceneManager.GetActiveScene();bool dirty=scene.isDirty;
        var source=GameObject.Find("Plaza/PlazaCamera").GetComponent<Camera>();var go=new GameObject("Buildings temporary camera"){hideFlags=HideFlags.HideAndDontSave};var camera=go.AddComponent<Camera>();camera.CopyFrom(source);camera.enabled=false;
        int width=overview?1600:1920,height=overview?1200:1080;camera.aspect=(float)width/height;camera.orthographicSize=overview?25.5f:7.5f;
        if(!overview){float halfH=camera.orthographicSize,halfW=halfH*camera.aspect;x=Mathf.Clamp(x,-32+halfW,32-halfW);y=Mathf.Clamp(y,-24+halfH,24-halfH);}
        camera.transform.position=new Vector3(x,y,source.transform.position.z);var target=RenderTexture.GetTemporary(width,height,24);var previous=RenderTexture.active;Texture2D pixels=null;
        try{camera.targetTexture=target;camera.Render();RenderTexture.active=target;pixels=new Texture2D(width,height,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,width,height),0,0);pixels.Apply();File.WriteAllBytes(Evidence+"/"+label+".png",pixels.EncodeToPNG());}
        finally{camera.targetTexture=null;RenderTexture.active=previous;if(pixels)Object.DestroyImmediate(pixels);RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(go);}
        Require(scene.isDirty==dirty,"Capture dirtied scene");return "Rendered "+label+" "+width+"x"+height;
    }
}

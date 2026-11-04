using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UltimaChamada.World;
using Object=UnityEngine.Object;

// Editor-only authoring entry points compiled by Pipeline; no scene/runtime dependency.
public static class AuroraTerrainV2World
{
    public const string Scene="Assets/Scenes/PlazaTerrainV2Prototype.unity";
    public const string Evidence="docs/evidence/aurora-terrain-v2/world";
    const string Manifest="docs/aurora-terrain-v2-world-layout.json";
    const string Work="Logs/AuroraTerrainV2World";
    const string Root="Plaza/AuroraTerrainV2Revision";
    const string Tiles="Assets/Tiles/AuroraTerrainV2/";
    const string Art="Assets/Art/Environment/AuroraTerrainV2/";
    const string ObjectStates="docs/aurora-terrain-v2-object-states.json";
    static readonly string[] Zones={"Base","NW","NE","SW","SE"};
    static readonly Vector3Int[] Directions={Vector3Int.up,Vector3Int.right,Vector3Int.down,Vector3Int.left};
    static JObject Layout()=>JObject.Parse(File.ReadAllText(Manifest));
    static string Hash(string path){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","");}
    static void Require(bool valid,string message){if(!valid)throw new InvalidOperationException(message);}
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    static GameObject Child(string name,Transform parent){var go=new GameObject(name);go.transform.SetParent(parent,false);return go;}
    public static void EditGuard()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode,"Exit Play Mode");
        for(int i=0;i<SceneManager.sceneCount;i++)Require(!SceneManager.GetSceneAt(i).isDirty,"Dirty scene preserved");
        Require(SceneManager.GetActiveScene().path==Scene,"Open the saved V2 copy");
    }
    public static JObject Protected()
    {
        string guid=AssetDatabase.AssetPathToGUID(SceneManager.GetActiveScene().path);var result=new JObject();
        foreach(string path in new[]{"Plaza/PlazaPlayer","Plaza/PlazaCamera","Plaza/Boundaries","Plaza/UI"})
        foreach(var t in GameObject.Find(path).GetComponentsInChildren<Transform>(true))
        foreach(var obj in new Object[]{t.gameObject}.Concat(t.GetComponents<Component>().Cast<Object>()))
        {
            Require(obj,"Missing protected component");
            var data=JObject.Parse(Regex.Replace(EditorJsonUtility.ToJson(obj),"\"instanceID\"\\s*:\\s*-?[0-9]+","\"instanceID\":0"));
            var refs=new JObject();var so=new SerializedObject(obj);var p=so.GetIterator();
            while(p.Next(true))if(p.propertyType==SerializedPropertyType.ObjectReference)refs[p.propertyPath]=GlobalObjectId.GetGlobalObjectIdSlow(p.objectReferenceValue).ToString().Replace(guid,"SCENE_GUID");
            data["$references"]=refs;result[PathOf(t)+":"+obj.GetType().FullName]=data;
        }
        return result;
    }
    static void Guard()
    {
        EditGuard();
        var baseline=JArray.Parse(File.ReadAllText(Work+"/protected-files.json"));
        foreach(var record in baseline)Require(Hash((string)record["path"])==(string)record["sha256"],"Protected file changed: "+record["path"]);
        if(File.Exists(Evidence+"/authoring-state.json"))
        {
            var state=JObject.Parse(File.ReadAllText(Evidence+"/authoring-state.json"));
            Require(Hash(Scene)==(string)state["sceneHash"],"Saved scene diverged; preserved");
            Require(Hash(Manifest)==(string)state["manifestHash"],"Manifest diverged; preserved");
            if(state["objectStatesHash"]!=null)Require(Hash(ObjectStates)==(string)state["objectStatesHash"],"Object-state bindings diverged; preserved");
            Require(JToken.DeepEquals(Protected(),JObject.Parse(File.ReadAllText(Evidence+"/protected-components.json"))),"Protected components diverged");
        }
        else Require(Hash(Scene)==Hash(Work+"/sample-before-expansion.unity"),"Sample baseline diverged; preserved");
    }
    static Tile Tile(string state,string group,int index)
    {
        string prefix=group=="Overlays"?"StoneDetail":group;
        var tile=AssetDatabase.LoadAssetAtPath<Tile>(Tiles+state+"/"+group+"/"+prefix+"_"+index.ToString("00")+".asset");
        Require(tile&&tile.sprite&&tile.colliderType==UnityEngine.Tilemaps.Tile.ColliderType.None,"Missing/nondecorative tile "+state+group+index);return tile;
    }
    static int Variant(int x,int y)
    {unchecked{uint h=(uint)(x*73856093)^(uint)(y*19349663)^20261023u;h^=h>>13;h*=1274126177u;h^=h>>16;return h%10<8?(int)(h%4):4+(int)((h>>4)%8);}}
    static Vector2 Point(JToken p)=>new Vector2((float)p["x"],(float)p["y"]);
    static float SegmentDistance(Vector2 p,Vector2 a,Vector2 b)
    {var ab=b-a;float t=ab.sqrMagnitude==0?0:Mathf.Clamp01(Vector2.Dot(p-a,ab)/ab.sqrMagnitude);return Vector2.Distance(p,a+t*ab);}
    public static Dictionary<string,HashSet<Vector3Int>> Beds()
    {
        var layout=Layout();var result=new Dictionary<string,HashSet<Vector3Int>>();
        foreach(var bed in layout["beds"])
        {
            var cells=new HashSet<Vector3Int>();
            foreach(var row in bed["rows"])for(int x=(int)row[1];x<=(int)row[2];x++)
            {
                int y=(int)row[0];var center=new Vector2(x+.5f,y+.5f);bool route=false;
                foreach(var r in layout["routes"])for(int i=1;i<r["points"].Count();i++)if(SegmentDistance(center,Point(r["points"][i-1]),Point(r["points"][i]))<(float)layout["routeClearance"])route=true;
                if(!route)cells.Add(new Vector3Int(x,y,0));
            }
            Require(cells.Count>=4,"Bed erased by route "+bed["id"]);result.Add((string)bed["id"],cells);
        }
        return result;
    }
    static HashSet<string> Applied()=>new HashSet<string>(GameObject.Find(Root).GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Zone_")).Select(t=>t.name.Substring(5)));
    public static string State()=>GameObject.Find(Root).transform.Find("Presentation_After")?"After":"Before";
    public static void Paint(string state)
    {
        Require(state=="Before"||state=="After","Before or After required");
        var applied=Applied();var layout=Layout();var beds= Beds();var green=new HashSet<Vector3Int>();
        foreach(var bed in layout["beds"])if(applied.Contains((string)bed["zone"]))green.UnionWith(beds[(string)bed["id"]]);
        var ground=GameObject.Find("Plaza/Grid/TerrainV2Ground").GetComponent<Tilemap>();
        var details=GameObject.Find("Plaza/Grid/TerrainV2Details").GetComponent<Tilemap>();ground.ClearAllTiles();details.ClearAllTiles();
        for(int x=-32;x<32;x++)for(int y=-24;y<24;y++)
        {
            var p=new Vector3Int(x,y,0);int mask=0;for(int d=0;d<4;d++)if(green.Contains(p+Directions[d]))mask|=1<<d;
            ground.SetTile(p,green.Contains(p)?Tile(state,mask==15?"Grass":"GrassOnStoneCurbed",mask==15?Variant(x,y):mask):Tile(state,"Stone",Variant(x,y)));
        }
        foreach(var pair in layout["overlays"])
        {
            var p=new Vector3Int((int)pair[0],(int)pair[1],0);
            if(green.Any(c=>Vector3Int.Distance(p,c)<2.1f)&&!green.Contains(p))details.SetTile(p,Tile(state,"Overlays",Math.Abs(p.x+p.y)%3));
        }
        foreach(var sr in GameObject.Find(Root).GetComponentsInChildren<SpriteRenderer>(true))sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+state+"/Shrubs/Shrub_00.png");
        if(GameObject.Find(Root).transform.Find("ObjectStates_FountainTrees"))PaintObjects(state);
        var marker=GameObject.Find(Root).transform.Cast<Transform>().Single(t=>t.name.StartsWith("Presentation_"));marker.name="Presentation_"+state;
        ground.CompressBounds();details.CompressBounds();
    }
    static void PaintObjects(string state)
    {
        var pairs=(JArray)JObject.Parse(File.ReadAllText(ObjectStates))["pairs"];
        foreach(var sr in GameObject.Find("Plaza/Environment").GetComponentsInChildren<SpriteRenderer>(true))
        {
            if(sr.GetComponentInParent<FountainWaterEffect>()&&!sr.GetComponent<FountainWaterEffect>())continue;
            string path=AssetDatabase.GetAssetPath(sr.sprite);var pair=pairs.FirstOrDefault(p=>(string)p["Before"]==path||(string)p["After"]==path);
            if(pair!=null){var sprite=AssetDatabase.LoadAssetAtPath<Sprite>((string)pair[state]);Require(sprite,"Missing object-state sprite "+pair[state]);sr.sprite=sprite;}
        }
        foreach(var effect in GameObject.Find("Plaza/Environment").GetComponentsInChildren<FountainWaterEffect>(true))effect.RefreshPresentation();
        foreach(var effect in GameObject.Find("Plaza/Environment").GetComponentsInChildren<VillageDecorPresentation>(true))effect.RefreshPresentation();
    }
    static void DeriveImport(string source,string destination,Sprite before,bool matchWidth)
    {
        if(File.Exists(destination))throw new InvalidOperationException("Existing derivative preserved: "+destination);
        Require(AssetDatabase.CopyAsset(source,destination),"Copy failed "+source);
        var importer=(TextureImporter)AssetImporter.GetAtPath(destination);var factory=new SpriteDataProviderFactories();factory.Init();
        var provider=factory.GetSpriteEditorDataProviderFromObject(importer);Require(provider!=null,"Missing sprite provider");provider.InitSpriteEditorDataProvider();
        var capability=provider.GetDataProvider<ISpriteFrameEditCapability>();Require(capability!=null&&capability.GetEditCapability().HasCapability(EEditCapability.EditPivot),"Pivot editing unsupported");
        var after=AssetDatabase.LoadAssetAtPath<Sprite>(destination);importer.spritePixelsPerUnit=matchWidth?after.rect.width/(before.rect.width/before.pixelsPerUnit):before.pixelsPerUnit;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=before.pivot/before.rect.size;settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);
        importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
        Require(Hash(source)==Hash(destination),"Derivative changed source pixels");
    }
    static void SaveAuthoringState()
    {
        var state=new JObject{["sceneHash"]=Hash(Scene),["manifestHash"]=Hash(Manifest),["zones"]=new JArray(Applied()),["presentation"]="Before"};
        if(GameObject.Find(Root).transform.Find("ObjectStates_FountainTrees"))state["objectStatesHash"]=Hash(ObjectStates);
        File.WriteAllText(Evidence+"/authoring-state.json",state.ToString());
    }
    public static string IntegrateObjectStates()
    {
        Guard();Require(Applied().Count==5,"Finish terrain zones first");
        if(GameObject.Find(Root).transform.Find("ObjectStates_FountainTrees"))return "Already integrated; "+Validate();
        const string old="Assets/Art/Environment/Plaza/";var pairs=new JArray
        {
            new JObject{["Before"]=old+"LevelDesign/LDFountainBefore.png",["After"]=old+"LevelDesign/LDFountainAfter.png",["count"]=1,["source"]=old+"Structures/PlazaFountainAfter.png"},
            new JObject{["Before"]=old+"LevelDesign/LDHeroTreeBefore.png",["After"]=old+"LevelDesign/LDHeroTreeAfter.png",["count"]=1,["source"]=old+"Vegetation/CherryTreeAfterRestored.png"},
            new JObject{["Before"]=old+"Vegetation/CherryTreeBeforeRestored.png",["After"]=old+"Vegetation/CherryTreeAfterRestored.png",["count"]=64}
        };
        foreach(var pair in pairs)
        {
            var before=AssetDatabase.LoadAssetAtPath<Sprite>((string)pair["Before"]);Require(before,"Missing Before "+pair["Before"]);
            if(pair["source"]!=null)DeriveImport((string)pair["source"],(string)pair["After"],before,(int)pair["count"]==1&&((string)pair["Before"]).Contains("Fountain"));
            var after=AssetDatabase.LoadAssetAtPath<Sprite>((string)pair["After"]);Require(after,"Missing After "+pair["After"]);
            Require(Vector2.Distance(before.pivot/before.rect.size,after.pivot/after.rect.size)<.0001f,"Object pivot differs");
            Require(Mathf.Abs(before.bounds.size.x-after.bounds.size.x)<.0001f,"Object width differs");
            pair["beforeSha256"]=Hash((string)pair["Before"]);pair["afterSha256"]=Hash((string)pair["After"]);pair["beforeWorldHeight"]=before.bounds.size.y;pair["afterWorldHeight"]=after.bounds.size.y;
        }
        File.WriteAllText(ObjectStates,new JObject{["revision"]="FULL-05-fountain-trees",["pairs"]=pairs,["note"]="Source PNG bytes unchanged; derivatives only align import width/foot pivot. Existing transforms and colliders unchanged."}.ToString());
        var scene=SceneManager.GetActiveScene();string geometry=Geometry();var core=Protected();
        try
        {
            Child("ObjectStates_FountainTrees",GameObject.Find(Root).transform);Paint("Before");Validate();Paint("After");Validate();Require(Geometry()==geometry&&JToken.DeepEquals(core,Protected()),"Object states changed geometry/core");Paint("Before");
            EditorSceneManager.MarkSceneDirty(scene);Require(EditorSceneManager.SaveScene(scene),"Object-state marker save failed");SaveAuthoringState();
        }
        catch{EditorSceneManager.OpenScene(Scene);throw;}
        return "Bound fountain + 65 trees to existing Before/After pairs; source pixels, supports and physics preserved";
    }
    static void AddShrub(JToken placement)
    {
        Require((string)placement["sprite"]=="Shrub_00","Unreviewed shrub rejected");
        var go=Child((string)placement["id"],GameObject.Find(Root).transform);go.transform.position=new Vector2((float)placement["x"],(float)placement["y"]);
        var sr=go.AddComponent<SpriteRenderer>();sr.sortingOrder=WorldDepthOrder.CalculateOrder(go.transform.position.y,2);
        var order=go.AddComponent<WorldDepthOrder>();var data=new SerializedObject(order);data.FindProperty("feetAnchor").objectReferenceValue=go.transform;data.FindProperty("targetRenderer").objectReferenceValue=sr;data.FindProperty("tiePriority").intValue=2;data.ApplyModifiedPropertiesWithoutUndo();
        var collider=go.AddComponent<BoxCollider2D>();collider.size=new Vector2(.7f,.35f);collider.offset=new Vector2(0,.175f);
    }
    public static string ApplyZone(string zone)
    {
        Guard();Require(Zones.Contains(zone),"Unknown zone");Directory.CreateDirectory(Evidence);
        if(GameObject.Find(Root)&&Applied().Contains(zone))return "Already applied; "+Validate();
        int index=Array.IndexOf(Zones,zone);Require(index==0||GameObject.Find(Root)&&Applied().Contains(Zones[index-1]),"Apply zones in approved order");
        foreach(string state in new[]{"Before","After"}){for(int i=0;i<12;i++){Tile(state,"Stone",i);Tile(state,"Grass",i);}for(int i=0;i<16;i++)Tile(state,"GrassOnStoneCurbed",i);for(int i=0;i<8;i++)Tile(state,"Overlays",i);Require(AssetDatabase.LoadAssetAtPath<Sprite>(Art+state+"/Shrubs/Shrub_00.png"),"Approved sprite absent");}
        Beds();var protectedBefore=Protected();var scene=SceneManager.GetActiveScene();
        try
        {
            if(zone=="Base")
            {
                File.WriteAllText(Evidence+"/protected-components.json",protectedBefore.ToString());
                var sample=GameObject.Find("Plaza/AuroraTerrainV2Sample");Require(sample,"Expected sample missing");Object.DestroyImmediate(sample);
                var removed=new JArray();
                foreach(var sr in GameObject.Find("Plaza/Environment").GetComponentsInChildren<SpriteRenderer>(true))
                {
                    string path=AssetDatabase.GetAssetPath(sr.sprite);if(!path.Contains("Shrub")&&!path.Contains("Hedge"))continue;
                    removed.Add(new JObject{["object"]=PathOf(sr.transform),["sprite"]=path,["colliders"]=sr.GetComponentsInChildren<Collider2D>(true).Length});Object.DestroyImmediate(sr.gameObject);
                }
                File.WriteAllText(Evidence+"/removed-vegetation.json",removed.ToString());
                foreach(string name in new[]{"Ground","Paths","GroundDetails"})GameObject.Find("Plaza/Grid/"+name).GetComponent<TilemapRenderer>().enabled=false;
                GameObject.Find("Plaza/Environment/SurfaceGeometry").SetActive(false);
                var root=Child("AuroraTerrainV2Revision",GameObject.Find("Plaza").transform);Child("Presentation_Before",root.transform);
            }
            Child("Zone_"+zone,GameObject.Find(Root).transform);
            foreach(var p in Layout()["shrubs"].Where(p=>(string)p["zone"]==zone))AddShrub(p);
            Paint("Before");Validate();Require(JToken.DeepEquals(protectedBefore,Protected()),"Protected components changed");
            EditorSceneManager.MarkSceneDirty(scene);Require(EditorSceneManager.SaveScene(scene),"Save failed");
            SaveAuthoringState();
        }
        catch{EditorSceneManager.OpenScene(Scene);throw;}
        Capture(zone);return Validate();
    }
    public static string Validate()
    {
        Require(SceneManager.GetActiveScene().path==Scene&&GameObject.Find(Root),"Wrong scene/marker");
        var ground=GameObject.Find("Plaza/Grid/TerrainV2Ground").GetComponent<Tilemap>();
        Require(ground.cellBounds.position==new Vector3Int(-32,-24,0)&&ground.cellBounds.size==new Vector3Int(64,48,1),"Bounds differ");
        int count=0;foreach(var p in ground.cellBounds.allPositionsWithin)if(ground.HasTile(p))count++;Require(count==3072,"Terrain holes");
        var protectedBefore=JObject.Parse(File.ReadAllText(Evidence+"/protected-components.json"));if(!EditorApplication.isPlaying)Require(JToken.DeepEquals(protectedBefore,Protected()),"Protected references changed");
        var beds=Beds();var green=new HashSet<Vector3Int>();foreach(var b in Layout()["beds"])if(Applied().Contains((string)b["zone"]))green.UnionWith(beds[(string)b["id"]]);
        foreach(var p in ground.cellBounds.allPositionsWithin)
        {
            int mask=0;for(int i=0;i<4;i++)if(green.Contains(p+Directions[i]))mask|=1<<i;
            Require(ground.GetTile(p)==(green.Contains(p)?Tile(State(),mask==15?"Grass":"GrassOnStoneCurbed",mask==15?Variant(p.x,p.y):mask):Tile(State(),"Stone",Variant(p.x,p.y))),"Terrain mismatch at "+p);
        }
        foreach(var b in beds.Values)
        {
            var seen=new HashSet<Vector3Int>();var queue=new Queue<Vector3Int>();var start=b.First();queue.Enqueue(start);seen.Add(start);
            while(queue.Count>0){var p=queue.Dequeue();foreach(var d in Directions)if(b.Contains(p+d)&&seen.Add(p+d))queue.Enqueue(p+d);}
            Require(seen.Count==b.Count,"Disconnected bed");
        }
        var root=GameObject.Find("Plaza");
        foreach(var t in root.GetComponentsInChildren<Transform>(true))Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"Missing script "+t.name);
        foreach(var s in root.GetComponentsInChildren<SpriteRenderer>(true))
        {Require(s.sprite,"Missing sprite "+s.name);if(s.GetComponentInParent<VillageDecorPresentation>())continue;string p=AssetDatabase.GetAssetPath(s.sprite);if(p.Contains("Shrub")||p.Contains("Hedge"))Require(p==Art+State()+"/Shrubs/Shrub_00.png","Rejected vegetation "+p);}
        if(GameObject.Find(Root).transform.Find("ObjectStates_FountainTrees"))
        foreach(var pair in JObject.Parse(File.ReadAllText(ObjectStates))["pairs"])
        {
            var before=AssetDatabase.LoadAssetAtPath<Sprite>((string)pair["Before"]);var after=AssetDatabase.LoadAssetAtPath<Sprite>((string)pair["After"]);
            Require(before&&after&&before!=after,"Object state pair missing");
            Require(Hash((string)pair["Before"])==(string)pair["beforeSha256"]&&Hash((string)pair["After"])==(string)pair["afterSha256"],"Object state pixels changed");
            Require(Vector2.Distance(before.pivot/before.rect.size,after.pivot/after.rect.size)<.0001f&&Mathf.Abs(before.bounds.size.x-after.bounds.size.x)<.0001f,"Object state support/width changed");
            Require(Mathf.Abs(before.bounds.size.y-(float)pair["beforeWorldHeight"])<.0001f&&Mathf.Abs(after.bounds.size.y-(float)pair["afterWorldHeight"])<.0001f,"Object state import height changed");
            string path=(string)pair[State()];Require(root.GetComponentsInChildren<SpriteRenderer>(true).Count(s=>(!s.GetComponentInParent<FountainWaterEffect>()||s.GetComponent<FountainWaterEffect>())&&AssetDatabase.GetAssetPath(s.sprite)==path)==(int)pair["count"],"Wrong fountain/tree state "+path);
        }
        Require(ground.GetComponent<TilemapRenderer>().enabled&&ground.GetComponents<Collider2D>().Length==0,"Ground visibility/collision");
        return "PASS: 3072 cells; "+Applied().Count+"/5 zones; "+green.Count+" green cells; paired state "+State()+"; protected components unchanged";
    }
    public static string Capture(string label)
    {
        Require(!label.Any(c=>!char.IsLetterOrDigit(c)&&c!='-'),"Invalid capture label");Directory.CreateDirectory(Evidence);
        var source=GameObject.Find("Plaza/PlazaCamera").GetComponent<UnityEngine.Camera>();var go=new GameObject("V2 temporary camera");go.hideFlags=HideFlags.HideAndDontSave;
        var camera=go.AddComponent<UnityEngine.Camera>();camera.CopyFrom(source);camera.enabled=false;
        Vector2 point=label.StartsWith("NW")?new Vector2(-21,11):label.StartsWith("NE")?new Vector2(20,10):label.StartsWith("SW")?new Vector2(-23,-12):label.StartsWith("SE")?new Vector2(20,-13):Vector2.zero;
        bool overview=label.StartsWith("overview");int w=overview?1600:1280,h=overview?1200:720;
        camera.transform.position=new Vector3(point.x,point.y,-10);camera.orthographicSize=overview?25.5f:7.5f;camera.aspect=(float)w/h;
        var target=RenderTexture.GetTemporary(w,h,24);var previous=RenderTexture.active;Texture2D pixels=null;
        try{camera.targetTexture=target;camera.Render();RenderTexture.active=target;pixels=new Texture2D(w,h,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,w,h),0,0);pixels.Apply();File.WriteAllBytes(Evidence+"/"+label+"-"+State().ToLowerInvariant()+".png",pixels.EncodeToPNG());}
        finally{camera.targetTexture=null;RenderTexture.active=previous;if(pixels)Object.DestroyImmediate(pixels);RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(go);}
        return "Rendered inspection "+label+" (temporary camera, not live Game View)";
    }
    static string Geometry()=>string.Join("|",GameObject.Find("Plaza").GetComponentsInChildren<Collider2D>(true).OrderBy(c=>PathOf(c.transform)).Select(c=>PathOf(c.transform)+":"+EditorJsonUtility.ToJson(c)+":"+c.transform.position));
    static void CaptureGroundPass()
    {
        var sprites=GameObject.Find("Plaza").GetComponentsInChildren<SpriteRenderer>(true).ToDictionary(s=>s,s=>s.enabled);
        try{foreach(var s in sprites.Keys)s.enabled=false;foreach(string zone in Zones)Capture(zone+"-ground");}
        finally{foreach(var pair in sprites)if(pair.Key)pair.Key.enabled=pair.Value;}
    }
    public static string CheckStates()
    {
        Guard();Validate();string geometry=Geometry();var core=Protected();
        try
        {
            Paint("After");Validate();Require(Geometry()==geometry&&JToken.DeepEquals(core,Protected()),"After changed geometry/core");Capture("overview");
            foreach(string zone in Zones)Capture(zone);CaptureGroundPass();
            Paint("Before");Validate();Require(Geometry()==geometry,"Before changed geometry");Capture("overview");CaptureGroundPass();
            File.WriteAllText(Evidence+"/states.json",new JObject{["status"]="passed",["geometryEqual"]=true,["coreEqual"]=true,["restoredFountainAndTrees"]=GameObject.Find(Root).transform.Find("ObjectStates_FountainTrees")?66:0,["bedCells"]=new JObject(Beds().Select(p=>new JProperty(p.Key,p.Value.Count))),["zones"]=new JArray(Applied())}.ToString());
        }
        finally{EditorSceneManager.OpenScene(Scene);}
        return "PASS: states have identical cells/colliders/core; saved Before reopened";
    }
}

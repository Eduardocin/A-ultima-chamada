using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UltimaChamada.Player;
using UltimaChamada.World;
using Object=UnityEngine.Object;

// A deliberately limited visual experiment; no runtime dependency on this script or JSON.
public static class AuroraTerrainV2Sample
{
    const string Original="Assets/Scenes/PlazaExplorationPrototype.unity";
    const string Scene="Assets/Scenes/PlazaTerrainV2Prototype.unity";
    const string Art="Assets/Art/Environment/AuroraTerrainV2/";
    const string Tiles="Assets/Tiles/AuroraTerrainV2/";
    const string Evidence="docs/evidence/aurora-terrain-v2";
    const string Root="Plaza/AuroraTerrainV2Sample";
    static readonly RectInt Area=new RectInt(-17,-5,12,10);
    static readonly Vector3Int[] Directions={Vector3Int.up,Vector3Int.right,Vector3Int.down,Vector3Int.left};
    static HashSet<Vector3Int> Bed()
    {
        var cells=new HashSet<Vector3Int>();foreach(int x in new[]{-15,-14,-13})cells.Add(new Vector3Int(x,2,0));for(int x=-16;x<=-11;x++)cells.Add(new Vector3Int(x,3,0));for(int x=-15;x<=-12;x++)cells.Add(new Vector3Int(x,4,0));return cells;
    }
    static int Mask(Vector3Int p,HashSet<Vector3Int> cells)
    {int mask=0;for(int i=0;i<Directions.Length;i++)if(cells.Contains(p+Directions[i]))mask|=1<<i;return mask;}
    public static string TestMaskContract()
    {
        var c=Vector3Int.zero;
        foreach(var pair in new[]{new{p=new Vector3Int(0,1,0),expected=1},new{p=new Vector3Int(1,0,0),expected=2},new{p=new Vector3Int(0,-1,0),expected=4},new{p=new Vector3Int(-1,0,0),expected=8}})if(Mask(c,new HashSet<Vector3Int>{pair.p})!=pair.expected)throw new InvalidOperationException("NESW axes reversed");
        if(Mask(c,new HashSet<Vector3Int>())!=0||Mask(c,new HashSet<Vector3Int>(Directions))!=15||Mask(c,new HashSet<Vector3Int>{Vector3Int.up,Vector3Int.down})!=5)throw new InvalidOperationException("Mask contract failed");return "PASS: N=1 E=2 S=4 W=8, isolated=0, interior=15, north-south=5";
    }
    static void EditGuard()
    {if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode");for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Dirty scene preserved");}
    static GameObject Child(string name,Transform parent){var go=new GameObject(name);go.transform.SetParent(parent,false);return go;}
    static Tile Tile(string state,string group,int index)
    {string prefix=group=="Overlays"?"StoneDetail":group;var tile=AssetDatabase.LoadAssetAtPath<Tile>(Tiles+state+"/"+group+"/"+prefix+"_"+index.ToString("00")+".asset");if(!tile)throw new InvalidOperationException("Missing tile "+state+"/"+group+"/"+index);return tile;}
    static int Variant(int x,int y)
    {unchecked{uint h=(uint)(x*73856093)^(uint)(y*19349663)^20261023u;h^=h>>13;h*=1274126177u;h^=h>>16;return h%10<8?(int)(h%4):4+(int)((h>>4)%8);}}
    static string State()=>GameObject.Find(Root).transform.GetChild(0).name.Substring("Presentation_".Length);
    static void Paint(string state)
    {
        if(state!="Before"&&state!="After")throw new ArgumentException("Before or After required");
        var ground=GameObject.Find("Plaza/Grid/TerrainV2Ground").GetComponent<Tilemap>();var details=GameObject.Find("Plaza/Grid/TerrainV2Details").GetComponent<Tilemap>();var bed=Bed();ground.ClearAllTiles();details.ClearAllTiles();
        for(int x=Area.xMin;x<Area.xMax;x++)for(int y=Area.yMin;y<Area.yMax;y++)
        {var p=new Vector3Int(x,y,0);int mask=Mask(p,bed);ground.SetTile(p,bed.Contains(p)?Tile(state,mask==15?"Grass":"GrassOnStoneCurbed",mask==15?Variant(x,y):mask):Tile(state,"Stone",Variant(x,y)));}
        foreach(var p in new[]{new Vector3Int(-15,1,0),new Vector3Int(-13,1,0),new Vector3Int(-11,2,0)})details.SetTile(p,Tile(state,"Overlays",Math.Abs(p.x)%3));
        foreach(var sr in GameObject.Find(Root).GetComponentsInChildren<SpriteRenderer>())sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+state+"/Shrubs/"+sr.gameObject.name+".png");GameObject.Find(Root).transform.GetChild(0).name="Presentation_"+state;
        ground.CompressBounds();details.CompressBounds();
    }
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    static JObject Anchors()
    {
        string guid=AssetDatabase.AssetPathToGUID(SceneManager.GetActiveScene().path);var result=new JObject();
        foreach(string path in new[]{"Plaza/PlazaPlayer","Plaza/PlazaCamera","Plaza/Boundaries","Plaza/UI","Plaza/Environment"})foreach(var t in GameObject.Find(path).GetComponentsInChildren<Transform>(true))
        foreach(var obj in new Object[]{t.gameObject}.Concat(t.GetComponents<Component>().Cast<Object>()))
        {
            if(!obj)throw new InvalidOperationException("Missing original script");var data=JObject.Parse(Regex.Replace(EditorJsonUtility.ToJson(obj),"\"instanceID\"\\s*:\\s*-?[0-9]+","\"instanceID\":0"));var refs=new JObject();var s=new SerializedObject(obj);var p=s.GetIterator();while(p.Next(true))if(p.propertyType==SerializedPropertyType.ObjectReference)refs[p.propertyPath]=GlobalObjectId.GetGlobalObjectIdSlow(p.objectReferenceValue).ToString().Replace(guid,"SCENE_GUID");data["$references"]=refs;result[PathOf(t)+":"+obj.GetType().FullName]=data;
        }
        return result;
    }
    public static string Create()
    {
        EditGuard();TestMaskContract();Directory.CreateDirectory(Evidence);
        foreach(string state in new[]{"Before","After"}){for(int i=0;i<12;i++){Tile(state,"Stone",i);Tile(state,"Grass",i);}for(int i=0;i<16;i++)Tile(state,"GrassOnStoneCurbed",i);for(int i=0;i<3;i++)Tile(state,"Overlays",i);}
        JObject anchors;
        if(File.Exists(Scene))
        {
            EditorSceneManager.OpenScene(Scene);if(GameObject.Find(Root))return "Existing experiment preserved; "+Validate();
            if(!File.ReadAllBytes(Scene).SequenceEqual(File.ReadAllBytes(Original)))throw new InvalidOperationException("Unmarked divergent scene preserved");anchors=JObject.Parse(File.ReadAllText(Evidence+"/anchors-original.json"));
        }
        else
        {
            if(SceneManager.GetActiveScene().path!=Original)throw new InvalidOperationException("Open original saved plaza before copying");anchors=Anchors();File.WriteAllText(Evidence+"/anchors-original.json",anchors.ToString());
            if(!AssetDatabase.CopyAsset(Original,Scene))throw new IOException("Scene copy failed");EditorSceneManager.OpenScene(Scene);
        }
        if(!JToken.DeepEquals(anchors,Anchors()))throw new InvalidOperationException("Copied anchors differ");
        var root=Child("AuroraTerrainV2Sample",GameObject.Find("Plaza").transform);Child("Presentation_Before",root.transform);
        foreach(string name in new[]{"TerrainV2Ground","TerrainV2Details"}){var go=Child(name,GameObject.Find("Plaza/Grid").transform);go.AddComponent<Tilemap>().tileAnchor=new Vector3(.5f,.5f,0);go.AddComponent<TilemapRenderer>().sortingOrder=name=="TerrainV2Ground"?-19950:-19940;}
        foreach(var placement in new[]{new{id="Shrub_00",p=new Vector2(-14.7f,3)},new{id="Shrub_02",p=new Vector2(-11.8f,3.1f)}})
        {
            var go=Child(placement.id,root.transform);go.transform.position=placement.p;var sr=go.AddComponent<SpriteRenderer>();sr.sortingOrder=WorldDepthOrder.CalculateOrder(placement.p.y,2);var order=go.AddComponent<WorldDepthOrder>();var data=new SerializedObject(order);data.FindProperty("feetAnchor").objectReferenceValue=go.transform;data.FindProperty("targetRenderer").objectReferenceValue=sr;data.FindProperty("tiePriority").intValue=2;data.ApplyModifiedPropertiesWithoutUndo();var collider=go.AddComponent<BoxCollider2D>();collider.size=new Vector2(.7f,.35f);collider.offset=new Vector2(0,.175f);
        }
        Paint("Before");EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());if(!EditorSceneManager.SaveScene(SceneManager.GetActiveScene()))throw new IOException("Sample save failed");AssetDatabase.SaveAssets();return Validate();
    }
    public static string Validate()
    {
        if(SceneManager.GetActiveScene().path!=Scene)throw new InvalidOperationException("Wrong experiment scene");TestMaskContract();var root=GameObject.Find(Root);if(!root)throw new InvalidOperationException("Sample marker absent");var ground=GameObject.Find("Plaza/Grid/TerrainV2Ground").GetComponent<Tilemap>();var details=GameObject.Find("Plaza/Grid/TerrainV2Details").GetComponent<Tilemap>();var state=State();int count=0;var bed=Bed();
        for(int x=Area.xMin;x<Area.xMax;x++)for(int y=Area.yMin;y<Area.yMax;y++){var p=new Vector3Int(x,y,0);int mask=Mask(p,bed);var expected=bed.Contains(p)?Tile(state,mask==15?"Grass":"GrassOnStoneCurbed",mask==15?Variant(x,y):mask):Tile(state,"Stone",Variant(x,y));if(ground.GetTile(p)!=expected)throw new InvalidOperationException("Wrong sample tile/mask "+p);count++;}
        if(count!=120||ground.cellBounds.size!=new Vector3Int(12,10,1)||ground.GetComponents<Collider2D>().Length!=0||details.GetComponents<Collider2D>().Length!=0||root.GetComponentsInChildren<Collider2D>().Length!=2||root.GetComponentsInChildren<SpriteRenderer>().Any(s=>!s.sprite||s.transform.lossyScale!=Vector3.one||s.sprite.pixelsPerUnit!=64))throw new InvalidOperationException("Sample geometry/import contract failed");
        if(!EditorApplication.isPlaying&&!JToken.DeepEquals(JObject.Parse(File.ReadAllText(Evidence+"/anchors-original.json")),Anchors()))throw new InvalidOperationException("Original anchors/components changed in copy");
        return "PASS: 120 terrain cells, 13-cell shaped bed, NESW transitions, two independent shrubs; original anchors preserved";
    }
    static string CollisionGeometry()
    {return string.Join("|",GameObject.Find("Plaza").GetComponentsInChildren<Collider2D>(true).OrderBy(c=>PathOf(c.transform)).Select(c=>PathOf(c.transform)+":"+EditorJsonUtility.ToJson(c)+":"+c.transform.position));}
    public static string CheckStates()
    {
        EditGuard();Validate();string original=State(),collisions=CollisionGeometry();try{Paint("After");Validate();if(CollisionGeometry()!=collisions)throw new InvalidOperationException("After changed collision");Paint("Before");Validate();if(CollisionGeometry()!=collisions)throw new InvalidOperationException("Before changed collision");}finally{Paint(original);EditorSceneManager.OpenScene(Scene);}
        File.WriteAllText(Evidence+"/sample-validation.json",new JObject{["status"]="passed",["terrainCells"]=120,["bedCells"]=13,["shrubObjects"]=2,["stateGeometryEqual"]=true,["originalAnchorsEqual"]=true}.ToString());return "PASS: Before/After masks, sprites and collider geometry; no state mutation saved";
    }
    public static string SaveBeforePresentation()
    {
        EditGuard();if(SceneManager.GetActiveScene().path!=Scene||!GameObject.Find(Root))throw new InvalidOperationException("Open existing sample");if(!JToken.DeepEquals(JObject.Parse(File.ReadAllText(Evidence+"/anchors-original.json")),Anchors()))throw new InvalidOperationException("Original anchors changed; refused");Paint("Before");Validate();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());if(!EditorSceneManager.SaveScene(SceneManager.GetActiveScene()))throw new IOException("Save failed");return "Saved Before sample with compressed actual cell bounds";
    }
    public static string SetAspect()
    {
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;var assembly=typeof(Editor).Assembly;var type=assembly.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(type);var selected=type.GetProperty("selectedSizeIndex",flags);if(SessionState.GetInt("AuroraV2OriginalAspect",-1)<0)SessionState.SetInt("AuroraV2OriginalAspect",(int)selected.GetValue(view));
        var sizes=assembly.GetType("UnityEditor.GameViewSizes").GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.FlattenHierarchy).GetValue(null);var group=sizes.GetType().GetMethod("GetGroup").Invoke(sizes,new[]{Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});var texts=(string[])group.GetType().GetMethod("GetDisplayTexts").Invoke(group,null);int index=Array.FindIndex(texts,s=>s.StartsWith("16:9 "));if(index<0)throw new InvalidOperationException("16:9 preset absent");selected.SetValue(view,index);view.Repaint();return "Selected real Game View 16:9";
    }
    public static string RestoreAspect()
    {
        int index=SessionState.GetInt("AuroraV2OriginalAspect",-1);if(index>=0){var type=typeof(Editor).Assembly.GetType("UnityEditor.GameView");type.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(EditorWindow.GetWindow(type),index);SessionState.SetInt("AuroraV2OriginalAspect",-1);}return "Restored Game View preset";
    }
    public static string CapturePlayState(string state)
    {
        if(!EditorApplication.isPlaying||!GameObject.Find(Root))throw new InvalidOperationException("Play the experiment scene first");string collisions=CollisionGeometry();Paint(state);if(CollisionGeometry()!=collisions)throw new InvalidOperationException("Presentation changed physics");
        var movement=GameObject.Find("Plaza/PlazaPlayer").GetComponent<PlayerMovement>();var body=movement.GetComponent<Rigidbody2D>();bool control=movement.ControlEnabled,background=Application.runInBackground;movement.SetControlEnabled(false);body.position=new Vector2(-10,-2);body.linearVelocity=Vector2.zero;Application.runInBackground=true;int first=Time.frameCount;float start=Time.time;bool captured=false;EditorApplication.CallbackFunction tick=null;
        tick=()=>
        {
            try
            {
                if(!EditorApplication.isPlaying)throw new InvalidOperationException("Preview interrupted");if(Time.frameCount-first<4||Time.time<=start)return;
                if(!captured){ScreenCapture.CaptureScreenshot(Evidence+"/sample-"+state.ToLowerInvariant()+".png");captured=true;return;}
                if(!File.Exists(Evidence+"/sample-"+state.ToLowerInvariant()+".png"))return;
                var camera=GameObject.Find("Plaza/PlazaCamera").GetComponent<UnityEngine.Camera>();File.WriteAllText(Evidence+"/capture-"+state.ToLowerInvariant()+".json",new JObject{["status"]="completed",["presentation"]=state,["firstFrame"]=first,["lastFrame"]=Time.frameCount,["elapsed"]=Time.time-start,["aspect"]=camera.aspect,["orthographicSize"]=camera.orthographicSize,["playerX"]=body.position.x,["playerY"]=body.position.y,["captureMethod"]="real Game View; controlled position for visual comparison, not a navigation tour"}.ToString());EditorApplication.update-=tick;movement.SetControlEnabled(control);Application.runInBackground=background;
            }
            catch(Exception ex){EditorApplication.update-=tick;if(movement)movement.SetControlEnabled(control);Application.runInBackground=background;File.WriteAllText(Evidence+"/capture-"+state.ToLowerInvariant()+".json",new JObject{["status"]="failed",["error"]=ex.Message}.ToString());}
        };
        EditorApplication.update+=tick;return "Capturing "+state+" after advancing frames; live presentation changes are discarded on exit";
    }
}

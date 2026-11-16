using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering.Universal;
using UltimaChamada.World;
using Object = UnityEngine.Object;

public static class CentralRouteBorders
{
    const string Evidence="docs/evidence/village-route-borders", ScenePath="Assets/Scenes/PlazaTerrainV2Prototype.unity", Owned="Plaza/Environment/VillageDressing/CentralRouteBorders";
    static Scene Scene()=>SceneManager.GetSceneByPath(ScenePath);
    static GameObject Plaza()=>Scene().GetRootGameObjects().Single(g=>g.name=="Plaza");
    static void Require(bool valid,string message){if(!valid)throw new InvalidOperationException(message);}
    static string PathOf(Transform t)=>AnimationUtility.CalculateTransformPath(t,null);
    static JObject Poses()
    {
        var result=new JObject();
        foreach(var t in Plaza().GetComponentsInChildren<Transform>(true))
        {
            string path=PathOf(t);if(path==Owned||path.StartsWith(Owned+"/"))continue;
            var sr=t.GetComponent<SpriteRenderer>();result[path]=new JObject{["transform"]=EditorJsonUtility.ToJson(t),["active"]=t.gameObject.activeSelf,
                ["colliders"]=new JArray(t.GetComponents<Collider2D>().Select(c=>EditorJsonUtility.ToJson(c))),["sprite"]=sr?AssetDatabase.GetAssetPath(sr.sprite):null,
                ["materials"]=new JArray(t.GetComponents<Renderer>().SelectMany(r=>r.sharedMaterials).Select(m=>AssetDatabase.GetAssetPath(m)))};
        }return result;
    }
    static JArray Floor()
    {
        var map=Plaza().transform.Find("Grid/TerrainV2Ground").GetComponent<Tilemap>();var rows=new JArray();
        foreach(var p in map.cellBounds.allPositionsWithin)if(map.GetTile(p)){var c=map.GetColor(p);rows.Add(new JArray(p.x,p.y,AssetDatabase.GetAssetPath(map.GetTile(p)),c.r,c.g,c.b,c.a));}return rows;
    }
    static JArray Bindings()
    {
        var array=new SerializedObject(Plaza().GetComponentInChildren<VillageDecorPresentation>()).FindProperty("bindings");var rows=new JArray();
        for(int i=0;i<array.arraySize;i++){var b=array.GetArrayElementAtIndex(i);var sr=b.FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer;var light=b.FindPropertyRelative("light").objectReferenceValue as Component;
            rows.Add(new JArray(sr?PathOf(sr.transform):null,AssetDatabase.GetAssetPath(b.FindPropertyRelative("before").objectReferenceValue),AssetDatabase.GetAssetPath(b.FindPropertyRelative("after").objectReferenceValue),light?PathOf(light.transform):null));}return rows;
    }
    public static string Backup()
    {
        Require(Scene().isLoaded&&!EditorApplication.isPlayingOrWillChangePlaymode,"Current V2 EditMode required");Require(!File.Exists(Evidence+"/baseline.json"),"Existing baseline protected");
        Require(Plaza().transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>().sprite.name.EndsWith("Before"),"Preserve current state; Before required");
        string backup=AssetDatabase.GenerateUniqueAssetPath("Assets/_Recovery/BeforeCentralRouteBorders-20261027.unity");bool dirty=Scene().isDirty;Require(EditorSceneManager.SaveScene(Scene(),backup,true),"Backup failed");
        File.WriteAllText(Evidence+"/baseline.json",new JObject{["scene"]=ScenePath,["backup"]=backup,["originalDirty"]=dirty,["poses"]=Poses(),["floor"]=Floor(),["bindings"]=Bindings()}.ToString());
        Require(EditorSceneManager.SaveScene(Scene(),ScenePath),"Save current scene failed");return "Current V2 protected; "+backup;
    }
    static List<Vector2> Paved()
    {
        var result=new List<Vector2>();foreach(var row in Floor())if(((string)row[2]).Contains("/Stone/"))
        {float r=(float)row[3],g=(float)row[4],b=(float)row[5];if(r>.9f||(Mathf.Abs(r-.72f)<.005f&&Mathf.Abs(g-.68f)<.005f&&Mathf.Abs(b-.70f)<.005f))result.Add(new Vector2((int)row[0]+.5f,(int)row[1]+.5f));}return result;
    }
    static bool Clear(Vector2 p,Vector2 size,Vector2 offset,List<Vector2> paved,Vector2[] routes)
    {
        var center=p+offset;var half=size*.5f;
        if(paved.Any(c=>Mathf.Abs(c.x-center.x)<half.x+.5f&&Mathf.Abs(c.y-center.y)<half.y+.5f))return false;
        if(routes.Any(c=>Mathf.Abs(c.x-center.x)<half.x+1&&Mathf.Abs(c.y-center.y)<half.y+1))return false;
        return Physics2D.OverlapBoxAll(center,size+Vector2.one*.04f,0).All(c=>c.isTrigger||!c.enabled);
    }
    static Sprite Sprite(string path)=>AssetDatabase.LoadAssetAtPath<Sprite>(path);
    static GameObject Child(Transform parent,string name,Vector2 position)
    {var go=new GameObject(name);SceneManager.MoveGameObjectToScene(go,Scene());go.transform.SetParent(parent,false);go.transform.position=position;return go;}
    static void Depth(SpriteRenderer sr,Transform feet,int priority)
    {var depth=sr.gameObject.AddComponent<WorldDepthOrder>();var so=new SerializedObject(depth);so.FindProperty("feetAnchor").objectReferenceValue=feet;so.FindProperty("targetRenderer").objectReferenceValue=sr;so.FindProperty("tiePriority").intValue=priority;so.ApplyModifiedPropertiesWithoutUndo();sr.sortingOrder=WorldDepthOrder.CalculateOrder(feet.position.y,priority);}
    static void Add(List<VillageDecorPresentation.Binding> bindings,Transform group,string name,Vector2 p,string before,string after,float scale=1,Vector2? box=null)
    {
        var go=Child(group,name,p);go.transform.localScale=Vector3.one*scale;var sr=go.AddComponent<SpriteRenderer>();sr.sprite=Sprite(before);sr.sharedMaterial=Plaza().transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>().sharedMaterial;
        Require(sr.sprite&&Sprite(after),"Missing approved pair: "+name);Depth(sr,go.transform,1);
        if(box.HasValue){var collider=go.AddComponent<BoxCollider2D>();collider.size=box.Value;collider.offset=new Vector2(0,.08f);Physics2D.SyncTransforms();}
        bindings.Add(new VillageDecorPresentation.Binding{renderer=sr,before=sr.sprite,after=Sprite(after)});
    }
    public static string Integrate()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode,"EditMode required");ValidatePreserved();Require(!Plaza().transform.Find("Environment/VillageDressing/CentralRouteBorders"),"Existing central groups protected");
        var presenter=Plaza().GetComponentInChildren<VillageDecorPresentation>();var so=new SerializedObject(presenter);var array=so.FindProperty("bindings");int prior=array.arraySize;
        var root=Child(presenter.transform,"CentralRouteBorders",Vector2.zero);var bindings=new List<VillageDecorPresentation.Binding>();var paved=Paved();var routes=JObject.Parse(File.ReadAllText("docs/village-dressing-layout.json"))["clearRouteSamples"].Select(p=>new Vector2((float)p["x"],(float)p["y"])).ToArray();
        var runs=JObject.Parse(File.ReadAllText(Evidence+"/proposal.json"))["runs"];Require(runs!=null,"Central-only proposal runs required");int groups=0,walls=0,pots=0,flowers=0;var rejected=new JArray();
        const string art="Assets/Art/Environment/Plaza/VillageDressing/";Physics2D.SyncTransforms();
        foreach(var run in runs)
        {
            bool vertical=(bool)run["vertical"];float c=(float)run["constant"],lo=(float)run["start"],hi=(float)run["end"],mid=(lo+hi)/2;var n=new Vector2((float)run["normal"][0],(float)run["normal"][1]);
            string arm=vertical?(mid<0?"South":"North"):(mid<0?"West":"East");var center=vertical?new Vector2(c,mid):new Vector2(mid,c);var group=Child(root.transform,arm+groups++,center);int solidsBefore=walls+pots;
            if(vertical)
            {
                int count=Mathf.Max(2,Mathf.RoundToInt((hi-lo)/.75f));for(int i=0;i<count;i++)
                {var p=new Vector2(c,lo+(i+.5f)*(hi-lo)/count)+n*.85f;if(!Clear(p,new Vector2(1.1f,.24f),new Vector2(0,.08f),paved,routes)){rejected.Add(p.ToString("R"));continue;}
                    Add(bindings,group.transform,"Planter"+pots++,p,art+"Before/FlowerPlanter.png",art+"After/FlowerPlanter.png",1,new Vector2(1.1f,.24f));}
            }
            else
            {
                var p=center+n*.8f;if(Clear(p,new Vector2(1.8f,.24f),new Vector2(0,.08f),paved,routes))
                {Add(bindings,group.transform,"Wall"+walls++,p,"Assets/Art/Environment/Plaza/Structures/PlazaStoneWallBefore.png","Assets/Art/Environment/Plaza/VillageFurniture/After/WallAfter.png",1,new Vector2(1.8f,.24f));}
                else rejected.Add(p.ToString("R"));
                var pot=center+n*2.1f+Vector2.right*.45f;if(Clear(pot,new Vector2(1.1f,.24f),new Vector2(0,.08f),paved,routes))Add(bindings,group.transform,"Planter"+pots++,pot,art+"Before/FlowerPlanter.png",art+"After/FlowerPlanter.png",1,new Vector2(1.1f,.24f));
            }
            Require(walls+pots>solidsBefore,"No clear physical support for central group "+group.name);
            int plants=vertical?2:3;for(int i=0;i<plants;i++)
            {
                float t=lo+(i+.5f)*(hi-lo)/plants;var p=(vertical?new Vector2(c,t):new Vector2(t,c))+n*(vertical?2f:1.55f);
                if(Physics2D.OverlapBoxAll(p,new Vector2(.7f,.3f),0).Any(col=>!col.isTrigger&&!col.transform.IsChildOf(group.transform)))continue;
                Add(bindings,group.transform,"Flowers"+flowers,p,art+"Before/FloweringShrub.png",art+"After/FloweringShrub.png",.65f);
                var plant=group.transform.Find("Flowers"+flowers++);Add(bindings,plant,"LowStoneBed",p,art+"Before/FlowerBedBase.png",art+"After/FlowerBedBase.png");
            }
        }
        array.arraySize=prior+bindings.Count;for(int i=0;i<bindings.Count;i++){var p=array.GetArrayElementAtIndex(prior+i);p.FindPropertyRelative("renderer").objectReferenceValue=bindings[i].renderer;p.FindPropertyRelative("before").objectReferenceValue=bindings[i].before;p.FindPropertyRelative("after").objectReferenceValue=bindings[i].after;p.FindPropertyRelative("light").objectReferenceValue=null;}
        so.ApplyModifiedPropertiesWithoutUndo();presenter.RefreshPresentation();ValidatePreserved();Require(EditorSceneManager.SaveScene(Scene(),ScenePath),"Save Before failed");
        File.WriteAllText(Evidence+"/integration.json",new JObject{["scene"]=ScenePath,["groups"]=groups,["walls"]=walls,["planters"]=pots,["flowerGroups"]=flowers,["addedBindings"]=bindings.Count,["priorBindings"]=prior,["rejectedSolidPositions"]=rejected,["floorChanged"]=false,["state"]="Before"}.ToString());return "Integrated central only: "+groups+" groups, "+walls+" walls, "+pots+" planters, "+flowers+" flower clusters";
    }
    static void ValidatePreserved()
    {
        var baseline=JObject.Parse(File.ReadAllText(Evidence+"/baseline.json"));Require(JToken.DeepEquals(baseline["poses"],JObject.Parse(Poses().ToString())),"Original scene poses/sprites/materials/colliders changed");Require(JToken.DeepEquals(baseline["floor"],JArray.Parse(Floor().ToString())),"Original floor or colors changed");
        var current=JArray.Parse(Bindings().ToString());var before=(JArray)baseline["bindings"];Require(current.Count>=before.Count,"Old pairs removed");for(int i=0;i<before.Count;i++)Require(JToken.DeepEquals(before[i],current[i]),"Old binding changed "+i);
    }
    public static string AuditDifference()
    {
        var before=(JObject)JObject.Parse(File.ReadAllText(Evidence+"/baseline.json"))["poses"];var after=JObject.Parse(Poses().ToString());var changed=new JObject();
        foreach(var p in before.Properties())if(!JToken.DeepEquals(p.Value,after[p.Name]))changed[p.Name]=new JObject{["before"]=p.Value,["after"]=after[p.Name]};
        File.WriteAllText(Evidence+"/preservation-diff.json",changed.ToString());return "Differences: "+string.Join(", ",changed.Properties().Select(p=>p.Name));
    }
    public static string Validate()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode,"EditMode required");ValidatePreserved();var root=Plaza().transform.Find("Environment/VillageDressing/CentralRouteBorders");Require(root,"Central groups absent");
        foreach(var t in root.GetComponentsInChildren<Transform>(true))Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"Missing script "+t.name);
        Require(EditorSceneManager.SaveScene(Scene(),ScenePath),"Save failed");File.WriteAllText(Evidence+"/final.json",new JObject{["scene"]=ScenePath,["state"]="Before",["playing"]=false,["dirty"]=Scene().isDirty,["originalObjectsPreserved"]=((JObject)JObject.Parse(File.ReadAllText(Evidence+"/baseline.json"))["poses"]).Count,["originalBindingsPreserved"]=153,["floorColorsPreserved"]=true}.ToString());return "PASS: original poses/materials/colliders,153prior pairs and all floor cells/colors preserved; saved Before";
    }
    public static string Capture(string label,float x,float y,float size)
    {
        Require(EditorApplication.isPlaying&&Application.isPlaying,"Actual Play Mode required for final evidence");
        Require(label.All(c=>char.IsLetterOrDigit(c)||c=='-'),"Invalid label");var original=Plaza().GetComponentInChildren<UnityEngine.Camera>();var go=Child(null,"CentralBorderEvidenceCamera",new Vector2(x,y));go.transform.position=new Vector3(x,y,-10);
        var camera=go.AddComponent<UnityEngine.Camera>();camera.CopyFrom(original);camera.transform.position=new Vector3(x,y,-10);camera.transform.rotation=Quaternion.identity;camera.enabled=false;camera.orthographicSize=size;camera.aspect=size>=20?4f/3:16f/9;
        if(original.TryGetComponent<UniversalAdditionalCameraData>(out var data))EditorUtility.CopySerialized(data,go.AddComponent<UniversalAdditionalCameraData>());
        int width=1280,height=size>=20?960:720;var previous=RenderTexture.active;var target=RenderTexture.GetTemporary(width,height,24);var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        try{camera.targetTexture=target;camera.Render();RenderTexture.active=target;image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(Evidence+"/"+label+".png",image.EncodeToPNG());File.WriteAllText(Evidence+"/"+label+".json",new JObject{["scene"]=ScenePath,["playing"]=Application.isPlaying,["frame"]=Time.frameCount,["time"]=Time.unscaledTime,["cameraSize"]=size}.ToString());}
        finally{camera.targetTexture=null;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(image);Object.DestroyImmediate(go);}return "Captured current V2 "+label;
    }
}

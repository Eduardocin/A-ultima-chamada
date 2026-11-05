using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UltimaChamada.Player;
using UltimaChamada.Camera;
using UltimaChamada.World;
using UnityEngine.Rendering;

public static class PlazaLevelDesignValidation
{
    static JObject Layout()=>JObject.Parse(File.ReadAllText("docs/plaza-level-design-layout.json"));
    public static string ValidateArt()
    {
        ValidateShared();var layout=Layout();if((string)layout["phase"]!="art")throw new InvalidOperationException("Art not applied");
        var geometry=GameObject.Find("Plaza/Environment/SurfaceGeometry");if(!geometry||geometry.GetComponentsInChildren<MeshRenderer>().Length!=6)throw new InvalidOperationException("Missing ground geometry");
        foreach(var renderer in geometry.GetComponentsInChildren<MeshRenderer>(true))if(!renderer.enabled||!renderer.gameObject.activeInHierarchy||!renderer.sharedMaterial||!renderer.GetComponent<MeshFilter>().sharedMesh||renderer.GetComponent<Collider2D>()||renderer.transform.position!=Vector3.zero||renderer.transform.lossyScale!=Vector3.one||Quaternion.Angle(renderer.transform.rotation,Quaternion.identity)>.001f||renderer.sharedMaterial.GetColor("_Color").a<.99f)throw new InvalidOperationException("Invalid ground geometry");
        foreach(var p in layout["placements"])
        {
            var go=GameObject.Find((string)p["path"]);var position=new Vector3((float)p["position"]["x"],(float)p["position"]["y"],0);if(Vector3.Distance(go.transform.position,position)>.001f)throw new InvalidOperationException("Moved prop "+p["id"]);
            if((string)p["artKind"]=="compositeBuilding")
            {var group=go.GetComponent<SortingGroup>();if(!group||!group.enabled||group.sortingOrder!=WorldDepthOrder.CalculateOrder(position.y,1)||go.GetComponentsInChildren<SpriteRenderer>().Any(s=>!s.enabled||!s.sprite))throw new InvalidOperationException("Invalid building");}
            else
            {var sr=go.GetComponent<SpriteRenderer>();var depth=go.GetComponent<WorldDepthOrder>();if(!sr||!sr.enabled||AssetDatabase.GetAssetPath(sr.sprite)!=(string)p["artSprite"]||sr.drawMode!=SpriteDrawMode.Simple||sr.color!=Color.white||!depth||!depth.enabled)throw new InvalidOperationException("Wrong art/renderer/depth "+p["id"]);
                var data=new SerializedObject(depth);if(data.FindProperty("feetAnchor").objectReferenceValue!=go.transform||data.FindProperty("targetRenderer").objectReferenceValue!=sr||sr.sortingOrder!=WorldDepthOrder.CalculateOrder(position.y,data.FindProperty("tiePriority").intValue))throw new InvalidOperationException("Wrong depth anchor/order "+p["id"]);}
            if(p["footprint"]!=null){var c=go.GetComponent<BoxCollider2D>();if(!c||!c.enabled||c.isTrigger||c.attachedRigidbody||Vector2.Distance(c.size,new Vector2((float)p["footprint"]["size"]["x"],(float)p["footprint"]["size"]["y"]))>.001f)throw new InvalidOperationException("Invalid footprint "+p["id"]);}
        }
        CheckGroundCoverage();return "PASS: art, physical placement, actual ground coverage and shared references valid";
    }
    public static string CheckGroundCoverage()
    {
        var triangles=new List<Vector2[]>();foreach(string name in new[]{"PathStone","CircleCourt"})
        {var go=GameObject.Find("Plaza/Environment/SurfaceGeometry/"+name);if(!go)throw new InvalidOperationException("Missing visible path geometry");var mesh=go.GetComponent<MeshFilter>().sharedMesh;var vertices=mesh.vertices;var indices=mesh.triangles;for(int i=0;i<indices.Length;i+=3)triangles.Add(new[]{(Vector2)go.transform.TransformPoint(vertices[indices[i]]),(Vector2)go.transform.TransformPoint(vertices[indices[i+1]]),(Vector2)go.transform.TransformPoint(vertices[indices[i+2]])});}
        int count=0;foreach(var route in Layout()["routes"]){var points=route["points"].ToArray();for(int segment=1;segment<points.Length;segment++)
        {var a=new Vector2((float)points[segment-1]["x"],(float)points[segment-1]["y"]);var b=new Vector2((float)points[segment]["x"],(float)points[segment]["y"]);int steps=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(a,b)/.5f));for(int i=0;i<=steps;i++)for(int ox=-1;ox<=1;ox++)for(int oy=-1;oy<=1;oy++)
        {var point=Vector2.Lerp(a,b,(float)i/steps)+new Vector2(ox,oy);if(!triangles.Any(t=>InTriangle(point,t[0],t[1],t[2])))throw new InvalidOperationException("Visible paving gap on "+route["id"]+" at "+point);count++;}}}
        return "PASS: "+count+" samples of two-unit routes covered by actual rendered triangles";
    }
    static float Cross(Vector2 a,Vector2 b,Vector2 p)=>(b.x-a.x)*(p.y-a.y)-(b.y-a.y)*(p.x-a.x);
    static bool InTriangle(Vector2 p,Vector2 a,Vector2 b,Vector2 c)
    {if(Mathf.Abs(Cross(a,b,c))<.000001f)return false;float x=Cross(a,b,p),y=Cross(b,c,p),z=Cross(c,a,p);return x>=-.0001f&&y>=-.0001f&&z>=-.0001f||x<=.0001f&&y<=.0001f&&z<=.0001f;}
    public static string CheckRejectsBadData()
    {
        ValidateArt();var camera=GameObject.Find("Plaza/PlazaCamera").GetComponent<PlazaCameraFollow>();var router=GameObject.Find("Plaza/PlazaPlayer").GetComponent<FoundationInputRouter>();var tree=GameObject.Find("Plaza/Environment/GardenTree-23_12");var depth=tree.GetComponent<WorldDepthOrder>();var perimeter=GameObject.Find("Plaza/Boundaries").GetComponentInChildren<BoxCollider2D>();var hud=GameObject.Find("Plaza/UI").GetComponentInChildren<Canvas>();var sr=tree.GetComponent<SpriteRenderer>();int passed=0;
        Action<string,Action,Action> check=(name,mutate,restore)=>{bool rejected=false;try{mutate();try{ValidateArt();}catch(InvalidOperationException){rejected=true;}}finally{restore();}if(!rejected)throw new InvalidOperationException("Validator accepted mutation: "+name);passed++;};
        Action<UnityEngine.Object,string,UnityEngine.Object> assign=(obj,field,value)=>{var data=new SerializedObject(obj);data.FindProperty(field).objectReferenceValue=value;data.ApplyModifiedPropertiesWithoutUndo();};
        var target=new SerializedObject(camera).FindProperty("target").objectReferenceValue;
        try
        {
            check("camera target",()=>assign(camera,"target",null),()=>assign(camera,"target",target));
            check("router disabled",()=>router.enabled=false,()=>router.enabled=true);
            check("feet anchor",()=>assign(depth,"feetAnchor",null),()=>assign(depth,"feetAnchor",tree.transform));
            check("perimeter disabled",()=>perimeter.enabled=false,()=>perimeter.enabled=true);
            check("HUD disabled",()=>hud.enabled=false,()=>hud.enabled=true);
            var sprite=sr.sprite;check("wrong state sprite",()=>sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/Blockout.png"),()=>sr.sprite=sprite);
            check("inactive group",()=>tree.transform.parent.gameObject.SetActive(false),()=>tree.transform.parent.gameObject.SetActive(true));
            check("renderer disabled",()=>sr.enabled=false,()=>sr.enabled=true);
            check("depth disabled",()=>depth.enabled=false,()=>depth.enabled=true);
            check("rotated object",()=>tree.transform.rotation=Quaternion.Euler(0,0,10),()=>tree.transform.rotation=Quaternion.identity);
            var mesh=GameObject.Find("Plaza/Environment/SurfaceGeometry/PathStone").GetComponent<MeshRenderer>();check("hidden path mesh",()=>mesh.enabled=false,()=>mesh.enabled=true);
            ValidateArt();File.WriteAllText("docs/evidence/plaza-level-design/mutations.json",new JObject{["status"]="passed",["mutations"]=passed,["savedMutations"]=false}.ToString());return "PASS: "+passed+" actual reversible mutations rejected";
        }
        finally{UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/PlazaExplorationPrototype.unity",UnityEditor.SceneManagement.OpenSceneMode.Single);}
    }
    public static string ValidateBlockout()
    {
        ValidateShared();var ground=GameObject.Find("Plaza/Grid/Ground").GetComponent<Tilemap>();var paths=GameObject.Find("Plaza/Grid/Paths").GetComponent<Tilemap>();
        var soil=ground.GetColor(new Vector3Int(-21,11,0));var road=paths.GetColor(new Vector3Int(0,-18,0));
        if(Vector3.Distance(new Vector3(soil.r,soil.g,soil.b),new Vector3(road.r,road.g,road.b))<.15f)throw new InvalidOperationException("Blockout surfaces lost their material contrast after reload");
        return "PASS: saved blockout has distinct surfaces, unit transforms and protected gameplay references";
    }
    static void ValidateShared()
    {
        ValidateProtected();
        if(SceneManager.GetActiveScene().path!="Assets/Scenes/PlazaExplorationPrototype.unity")throw new InvalidOperationException("Wrong scene");
        var root=GameObject.Find("Plaza").transform;if(!root.Find("LayoutRevision_LD01"))throw new InvalidOperationException("Missing LD01 marker");
        foreach(string name in new[]{"Ground","Paths","GroundDetails"})if(!root.Find("Grid/"+name)||!root.Find("Grid/"+name).GetComponent<Tilemap>())throw new InvalidOperationException("Surface missing");
        var ground=root.Find("Grid/Ground").GetComponent<Tilemap>();int count=0;foreach(var p in ground.cellBounds.allPositionsWithin)if(ground.HasTile(p))count++;
        if(count!=3072||ground.cellBounds.size!=new Vector3Int(64,48,1)||ground.GetComponentInParent<Grid>().cellSize!=Vector3.one)throw new InvalidOperationException("Wrong ground dimensions");
        var player=root.GetComponentInChildren<PlayerMovement>();if(new SerializedObject(player).FindProperty("speed").floatValue!=5||PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(player.gameObject)!="Assets/Prefabs/Player/PlazaPlayer.prefab")throw new InvalidOperationException("Player prefab/speed changed");
        var camera=root.GetComponentInChildren<UnityEngine.Camera>();if(!camera.orthographic||camera.orthographicSize!=7.5f||new SerializedObject(camera.GetComponent<PlazaCameraFollow>()).FindProperty("target").objectReferenceValue!=player.transform)throw new InvalidOperationException("Camera changed");
        foreach(var p in Layout()["placements"])
        {
            var go=GameObject.Find((string)p["path"]);if(!go||!go.activeInHierarchy||Vector3.Distance(go.transform.lossyScale,Vector3.one)>.0001f||Quaternion.Angle(go.transform.rotation,Quaternion.identity)>.001f)throw new InvalidOperationException("Invalid placement state/scale "+p["id"]);
        }
        foreach(var t in root.GetComponentsInChildren<Transform>(true))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0||t.GetComponent<Collider>())throw new InvalidOperationException("Missing script/3D physics");
    }
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    static void ValidateProtected()
    {
        var expected=JObject.Parse(File.ReadAllText("docs/evidence/plaza-level-design/protected-objects.json"));var actual=new JObject();
        foreach(string name in new[]{"Plaza/PlazaPlayer","Plaza/PlazaCamera","Plaza/Boundaries","Plaza/UI"})
        {
            var go=GameObject.Find(name);if(!go)throw new InvalidOperationException("Protected group missing/inactive "+name);
            foreach(var t in go.GetComponentsInChildren<Transform>(true))
            {
                var objects=new List<UnityEngine.Object>{t.gameObject};objects.AddRange(t.GetComponents<Component>().Where(c=>c.GetType().FullName!="UnityEngine.Rendering.Universal.UniversalAdditionalCameraData"));
                for(int i=0;i<objects.Count;i++)
                {
                    var obj=objects[i];var json=JObject.Parse(Regex.Replace(EditorJsonUtility.ToJson(obj),"\"instanceID\"\\s*:\\s*(-?[0-9]+)","\"instanceID\":0"));var refs=new JObject();var data=new SerializedObject(obj);var p=data.GetIterator();
                    while(p.Next(true))if(p.propertyType==SerializedPropertyType.ObjectReference&&!(obj is GameObject&&p.objectReferenceValue&&p.objectReferenceValue.GetType().FullName=="UnityEngine.Rendering.Universal.UniversalAdditionalCameraData"))refs[p.propertyPath]=GlobalObjectId.GetGlobalObjectIdSlow(p.objectReferenceValue).ToString();
                    json["$references"]=refs;actual[PathOf(t)+"#"+i]=json;
                }
            }
        }
        if(!JToken.DeepEquals(expected,actual))throw new InvalidOperationException("Protected player/camera/perimeter/HUD changed");
    }
}

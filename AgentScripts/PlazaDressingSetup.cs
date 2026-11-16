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
using UltimaChamada.World;
using Object=UnityEngine.Object;

public static class PlazaDressingSetup
{
    const string ScenePath="Assets/Scenes/PlazaExplorationPrototype.unity";
    const string RootPath="Plaza/Environment/Dressing";
    const string SnapshotPath="docs/evidence/plaza-dressing/original-objects.json";
    static JObject Layout()=>JObject.Parse(File.ReadAllText("docs/plaza-dressing-layout.json"));
    static JArray Slices()=> (JArray)JObject.Parse(File.ReadAllText("docs/plaza-dressing-slices.json"))["slices"];
    static Vector2 V(JToken v)=>new Vector2((float)v["x"],(float)v["y"]);
    static string Hash(string path){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","");}
    static void Guard()
    {
        if(GameObject.Find("Plaza/LayoutRevision_LD01"))throw new InvalidOperationException("LD01 revision active; historical authoring refused");
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode first");
        for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Dirty scene preserved; authoring refused");
        if(SceneManager.GetActiveScene().path!=ScenePath)throw new InvalidOperationException("Open saved plaza first");
    }
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    static JObject Snapshot()
    {
        var result=new JObject();
        foreach(var t in SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).OrderBy(t=>PathOf(t)))
        {
            string path=PathOf(t);if(path==RootPath||path.StartsWith(RootPath+"/",StringComparison.Ordinal))continue;
            var objects=new List<Object>{t.gameObject};objects.AddRange(t.GetComponents<Component>());
            for(int i=0;i<objects.Count;i++)
            {
                var obj=objects[i];if(!obj)throw new InvalidOperationException("Missing original component");
                string json=EditorJsonUtility.ToJson(obj);
                json=Regex.Replace(json,"\"instanceID\"\\s*:\\s*(-?[0-9]+)","\"instanceID\":0");
                var data=JObject.Parse(json);var references=new JObject();var serialized=new SerializedObject(obj);var property=serialized.GetIterator();
                while(property.Next(true))if(property.propertyType==SerializedPropertyType.ObjectReference&&!(obj is Transform&&property.propertyPath.StartsWith("m_Children",StringComparison.Ordinal)))references[property.propertyPath]=GlobalObjectId.GetGlobalObjectIdSlow(property.objectReferenceValue).ToString();
                data["$references"]=references;
                if(obj is Transform)foreach(var value in data.Properties().Select(p=>p.Value).OfType<JObject>())value.Remove("m_Children");
                result[path+"#"+i+":"+obj.GetType().FullName]=data;
            }
        }
        return result;
    }
    public static string CaptureBaseline()
    {
        Guard();if(GameObject.Find(RootPath))throw new InvalidOperationException("Capture baseline before dressing");
        var snapshot=Snapshot();if(File.Exists(SnapshotPath)&&!JToken.DeepEquals(JObject.Parse(File.ReadAllText(SnapshotPath)),snapshot))throw new InvalidOperationException("Divergent baseline preserved");
        if(!File.Exists(SnapshotPath))File.WriteAllText(SnapshotPath,snapshot.ToString());return "Captured "+snapshot.Count+" original object/component records";
    }
    static void CheckOriginals()
    {
        var expected=JObject.Parse(File.ReadAllText(SnapshotPath));var actual=Snapshot();
        if(!JToken.DeepEquals(expected,actual))
        {
            var changed=expected.Properties().Where(p=>!JToken.DeepEquals(p.Value,actual[p.Name])).Select(p=>p.Name).Concat(actual.Properties().Where(p=>expected[p.Name]==null).Select(p=>p.Name));
            throw new InvalidOperationException("Original objects changed: "+string.Join(", ",changed.Take(6)));
        }
    }
    static void ValidateInputs(JArray props,JArray slices)
    {
        if(props.Select(p=>(string)p["id"]).Distinct().Count()!=props.Count)throw new InvalidOperationException("Duplicate instance IDs");
        if(slices.Any(s=>(bool)s["required"]&&(string)s["decision"]!="accepted"))throw new InvalidOperationException("Required sprites missing");
        foreach(var p in props)
        {
            string id=(string)p["id"],region=(string)p["region"];
            if(string.IsNullOrEmpty(id)||id.Contains("/")||!new[]{"Fountain","Garden","Commerce","Investigation","Exit"}.Contains(region))throw new InvalidOperationException("Invalid instance/group");
            var slice=slices.Single(s=>(string)s["id"]==(string)p["spriteId"]);
            if((string)slice["decision"]!="accepted"||Hash((string)slice["destination"])!=(string)slice["derivedSha256"]||!AssetDatabase.LoadAssetAtPath<Sprite>((string)slice["destination"]))throw new InvalidOperationException("Invalid sprite "+slice["id"]);
            if((float)p["uniformScale"]<=0||Mathf.Abs(V(p["position"]).x)>31||Mathf.Abs(V(p["position"]).y)>23)throw new InvalidOperationException("Invalid placement");
            if((string)p["footprint"]["shape"]!="box"||V(p["footprint"]["size"]).x<=0||V(p["footprint"]["size"]).y<=0)throw new InvalidOperationException("Invalid footprint");
        }
    }
    public static string ApplyDressing()
    {
        Guard();var props=(JArray)Layout()["props"];var slices=Slices();ValidateInputs(props,slices);CheckOriginals();
        if(GameObject.Find(RootPath))return "Existing dressing preserved. "+ValidateDressing();
        if(!File.Exists("Logs/PlazaDressing/Backup/PlazaExplorationPrototype.unity"))throw new InvalidOperationException("Scene backup missing");
        var parent=GameObject.Find("Plaza/Environment");if(!parent)throw new InvalidOperationException("Missing Environment");GameObject root=null;
        try
        {
            root=new GameObject("Dressing");root.transform.SetParent(parent.transform,false);
            var groups=new Dictionary<string,Transform>();foreach(string name in new[]{"Fountain","Garden","Commerce","Investigation","Exit"}){var go=new GameObject(name);go.transform.SetParent(root.transform,false);groups[name]=go.transform;}
            foreach(var p in props)
            {
                var slice=slices.Single(s=>(string)s["id"]==(string)p["spriteId"]);
                var go=new GameObject((string)p["id"]);go.transform.SetParent(groups[(string)p["region"]],false);go.transform.position=V(p["position"]);go.transform.localScale=Vector3.one*(float)p["uniformScale"];
                var sr=go.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>((string)slice["destination"]);sr.sortingOrder=WorldDepthOrder.CalculateOrder(go.transform.position.y,2);
                var order=go.AddComponent<WorldDepthOrder>();var data=new SerializedObject(order);data.FindProperty("feetAnchor").objectReferenceValue=go.transform;data.FindProperty("targetRenderer").objectReferenceValue=sr;data.FindProperty("tiePriority").intValue=2;data.ApplyModifiedPropertiesWithoutUndo();
                var c=go.AddComponent<BoxCollider2D>();c.size=V(p["footprint"]["size"]);c.offset=V(p["footprint"]["offset"]);
            }
            ValidateDressing();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());if(!EditorSceneManager.SaveScene(SceneManager.GetActiveScene()))throw new IOException("Scene save failed");
            return ValidateDressing();
        }
        catch{if(root)Object.DestroyImmediate(root);throw;}
    }
    public static string ValidateDressing()
    {
        if(SceneManager.GetActiveScene().path!=ScenePath)throw new InvalidOperationException("Wrong scene");
        var root=GameObject.Find(RootPath);if(!root)throw new InvalidOperationException("Dressing missing");
        var props=(JArray)Layout()["props"];var slices=Slices();ValidateInputs(props,slices);
        if(root.transform.childCount!=5||root.GetComponentsInChildren<SpriteRenderer>(true).Length!=props.Count||root.GetComponentsInChildren<Collider2D>(true).Length!=props.Count)throw new InvalidOperationException("Dressing hierarchy/count changed");
        foreach(var t in root.GetComponentsInChildren<Transform>(true))
        {
            if(!t.gameObject.activeSelf||!t.gameObject.activeInHierarchy||Quaternion.Angle(t.localRotation,Quaternion.identity)>.001f)throw new InvalidOperationException("Inactive/rotated dressing");
            if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)!=0||t.GetComponent<Collider>())throw new InvalidOperationException("Broken component/3D physics");
        }
        foreach(var p in props)
        {
            var t=root.transform.Find((string)p["region"]+"/"+(string)p["id"]);if(!t||Vector2.Distance(t.position,V(p["position"]))>.0001f||Vector3.Distance(t.lossyScale,Vector3.one*(float)p["uniformScale"])>.0001f)throw new InvalidOperationException("Missing/moved/scaled dressing");
            var sr=t.GetComponent<SpriteRenderer>();var slice=slices.Single(s=>(string)s["id"]==(string)p["spriteId"]);
            if(!sr||!sr.enabled||AssetDatabase.GetAssetPath(sr.sprite)!=(string)slice["destination"])throw new InvalidOperationException("Wrong/disabled dressing sprite");
            var c=t.GetComponent<BoxCollider2D>();if(!c||!c.enabled||c.isTrigger||c.attachedRigidbody||c.size!=V(p["footprint"]["size"])||c.offset!=V(p["footprint"]["offset"]))throw new InvalidOperationException("Invalid base footprint");
            var order=t.GetComponent<WorldDepthOrder>();if(!order||!order.enabled)throw new InvalidOperationException("Missing/disabled depth order");var data=new SerializedObject(order);
            if(data.FindProperty("feetAnchor").objectReferenceValue!=t||data.FindProperty("targetRenderer").objectReferenceValue!=sr||data.FindProperty("tiePriority").intValue!=2)throw new InvalidOperationException("Wrong depth references");
        }
        foreach(var s in slices.Where(s=>(bool)s["required"]))if(!props.Any(p=>(string)p["spriteId"]==(string)s["id"]))throw new InvalidOperationException("Missing mandatory family");
        var gate=root.transform.Find("Exit/ClosedGate").GetComponent<SpriteRenderer>();if(gate.bounds.max.y>24)throw new InvalidOperationException("Gate outside northern viewport");CheckOriginals();
        return "PASS: "+props.Count+" new objects in five regions; required sprites, footprints, depth and original-object snapshot valid";
    }
    public static string CheckDivergentStatesRejected()
    {
        Guard();ValidateDressing();var root=GameObject.Find(RootPath);var group=root.transform.Find("Commerce").gameObject;
        var prop=group.transform.GetChild(0).gameObject;var sprite=prop.GetComponent<SpriteRenderer>();var depth=prop.GetComponent<WorldDepthOrder>();
        var accepted=new List<string>();int rejected=0;string sceneHash=Hash(ScenePath);
        Action<string,Action,Action> check=(name,mutate,restore)=>
        {
            try{mutate();try{ValidateDressing();accepted.Add(name);}catch(InvalidOperationException){rejected++;}}
            finally{restore();}
        };
        check("inactive group",()=>group.SetActive(false),()=>group.SetActive(true));
        check("inactive prop",()=>prop.SetActive(false),()=>prop.SetActive(true));
        check("disabled sprite",()=>sprite.enabled=false,()=>sprite.enabled=true);
        check("disabled depth",()=>depth.enabled=false,()=>depth.enabled=true);
        check("rotated prop",()=>prop.transform.localRotation=Quaternion.Euler(0,0,10),()=>prop.transform.localRotation=Quaternion.identity);
        ValidateDressing();if(Hash(ScenePath)!=sceneHash||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Mutation cleanup changed clean scene");
        if(accepted.Count>0)throw new InvalidOperationException("Divergent states accepted: "+string.Join(", ",accepted));
        return "PASS: "+rejected+" divergent active/enabled/rotation states rejected; originals restored without saving";
    }
    public static string CheckSafeReruns()
    {
        Guard();string sceneHash=Hash(ScenePath),guid=Hash(ScenePath+".meta");ApplyDressing();if(Hash(ScenePath)!=sceneHash||Hash(ScenePath+".meta")!=guid)throw new InvalidOperationException("Rerun changed saved scene/GUID");
        var active=SceneManager.GetActiveScene();var temp=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);bool refused=false;
        try{EditorSceneManager.MarkSceneDirty(temp);try{ApplyDressing();}catch(InvalidOperationException){refused=true;}}finally{EditorSceneManager.CloseScene(temp,true);SceneManager.SetActiveScene(active);}
        if(!refused)throw new InvalidOperationException("Dirty scene was not protected");return "PASS: rerun preserved scene bytes/GUID; dirty scene rejected";
    }
}

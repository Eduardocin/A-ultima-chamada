using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object=UnityEngine.Object;

public static class AuroraTerrainV2WorldValidation
{
    const string Scene="Assets/Scenes/PlazaTerrainV2Prototype.unity";
    const string Evidence="docs/evidence/aurora-terrain-v2/world";
    static Type World=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("AuroraTerrainV2World")).Last(t=>t!=null);
    static object Call(string name,params object[] args)
    {try{return World.GetMethod(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,args);}catch(TargetInvocationException ex){throw ex.InnerException;}}
    static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    static JObject Environment(Scene scene,HashSet<string> removed)
    {
        var env=scene.GetRootGameObjects().Single(g=>g.name=="Plaza").transform.Find("Environment");
        var result=new JObject();string guid=AssetDatabase.AssetPathToGUID(scene.path);
        foreach(var t in env.GetComponentsInChildren<Transform>(true))
        {
            string path=PathOf(t);if(path.StartsWith("Plaza/Environment/SurfaceGeometry")||removed.Any(r=>path==r||path.StartsWith(r+"/")))continue;
            var components=new JObject();
            foreach(var obj in new Object[]{t.gameObject}.Concat(t.GetComponents<Component>().Cast<Object>()))
            {
                var data=JObject.Parse(System.Text.RegularExpressions.Regex.Replace(EditorJsonUtility.ToJson(obj),"\"instanceID\"\\s*:\\s*-?[0-9]+","\"instanceID\":0"));
                var refs=new JObject();var so=new SerializedObject(obj);var p=so.GetIterator();
                // Removed shrubs necessarily change their parents' child arrays. Each retained
                // child's own parent, transform and components are still compared independently.
                while(p.Next(true))if(p.propertyType==SerializedPropertyType.ObjectReference&&!(obj is Transform&&p.propertyPath.StartsWith("m_Children")))refs[p.propertyPath]=GlobalObjectId.GetGlobalObjectIdSlow(p.objectReferenceValue).ToString().Replace(guid,"SCENE_GUID");
                data["$refs"]=refs;components[obj.GetType().FullName]=data;
            }
            result[path]=components;
        }
        return result;
    }
    static string ExpectRefusal(Action action,string text)
    {try{action();}catch(Exception ex){Require(ex.Message.Contains(text),"Wrong refusal: "+ex.Message);return ex.Message;}throw new InvalidOperationException("Guard accepted "+text);}
    public static string Run()
    {
        Call("EditGuard");Call("Validate");var report=new JObject();var copy=SceneManager.GetActiveScene();
        string manifest="docs/aurora-terrain-v2-world-layout.json",state=Evidence+"/authoring-state.json",bindings="docs/aurora-terrain-v2-object-states.json";byte[] data=File.ReadAllBytes(manifest),savedState=File.ReadAllBytes(state),sceneBytes=File.ReadAllBytes(Scene),bindingBytes=File.ReadAllBytes(bindings);
        try
        {
            EditorSceneManager.MarkSceneDirty(copy);report["dirtySceneRefused"]=ExpectRefusal(()=>Call("Guard"),"Dirty scene preserved");EditorSceneManager.OpenScene(Scene);
            File.WriteAllText(manifest,File.ReadAllText(manifest)+"\n ");report["divergentManifestRefused"]=ExpectRefusal(()=>Call("Guard"),"Manifest diverged");File.WriteAllBytes(manifest,data);
            File.WriteAllText(bindings,File.ReadAllText(bindings)+"\n ");report["divergentObjectBindingsRefused"]=ExpectRefusal(()=>Call("Guard"),"Object-state bindings diverged");File.WriteAllBytes(bindings,bindingBytes);
            var changed=JObject.Parse(File.ReadAllText(state));changed["sceneHash"]="invalid-test-hash";File.WriteAllText(state,changed.ToString());report["divergentSceneRefused"]=ExpectRefusal(()=>Call("Guard"),"Saved scene diverged");File.WriteAllBytes(state,savedState);
            Call("ApplyZone","SE");Require(sceneBytes.SequenceEqual(File.ReadAllBytes(Scene)),"Reapplication changed scene bytes");report["reapplicationUnchanged"]=true;
            int pairs=0;
            foreach(string guid in AssetDatabase.FindAssets("t:Sprite",new[]{"Assets/Art/Environment/AuroraTerrainV2/Before"}))
            {
                string path=AssetDatabase.GUIDToAssetPath(guid);var before=AssetDatabase.LoadAssetAtPath<Sprite>(path);var after=AssetDatabase.LoadAssetAtPath<Sprite>(path.Replace("/Before/","/After/"));
                Require(before&&after&&before.rect.size==after.rect.size&&before.pivot==after.pivot&&before.pixelsPerUnit==64&&after.pixelsPerUnit==64,"Sprite pair geometry "+path);
                foreach(string source in new[]{path,path.Replace("/Before/","/After/")})
                {var importer=(TextureImporter)AssetImporter.GetAtPath(source);Require(importer.filterMode==FilterMode.Point&&!importer.mipmapEnabled&&importer.textureCompression==TextureImporterCompression.Uncompressed,"Import changed "+source);}
                pairs++;
            }
            Require(pairs==73,"Unexpected imported pair count");report["spritePairs"]=pairs;
            var removed=new HashSet<string>(JArray.Parse(File.ReadAllText(Evidence+"/removed-vegetation.json")).Select(p=>(string)p["object"]));
            var current=SceneManager.GetActiveScene();var actual=Environment(current,removed);var original=EditorSceneManager.OpenScene("Assets/Scenes/PlazaExplorationPrototype.unity",OpenSceneMode.Additive);
            try
            {
                var expected=Environment(original,removed);var differences=new JArray();
                foreach(var p in expected.Properties())if(!JToken.DeepEquals(p.Value,actual[p.Name]))differences.Add(p.Name);
                if(differences.Count>0)File.WriteAllText(Evidence+"/environment-differences.json",new JObject(differences.Select(p=>new JProperty((string)p,new JObject{["expected"]=expected[(string)p],["actual"]=actual[(string)p]}))).ToString());
                Require(differences.Count==0&&actual.Count==expected.Count,"Retained environment changed: "+differences);
                report["retainedEnvironmentObjects"]=expected.Count;report["retainedEnvironmentEqual"]=true;
            }
            finally{EditorSceneManager.CloseScene(original,true);SceneManager.SetActiveScene(current);}
            foreach(var c in GameObject.Find("Plaza").GetComponentsInChildren<Collider2D>(true))Require(!removed.Any(p=>PathOf(c.transform)==p||PathOf(c.transform).StartsWith(p+"/")),"Removed vegetation collider survived");
            report["removedVegetationCollidersAbsent"]=true;report["status"]="passed";
            File.WriteAllText(Evidence+"/integration-validation.json",report.ToString());return report.ToString();
        }
        finally
        {
            File.WriteAllBytes(manifest,data);File.WriteAllBytes(state,savedState);File.WriteAllBytes(bindings,bindingBytes);
            if(SceneManager.GetActiveScene().path==Scene)EditorSceneManager.OpenScene(Scene);
        }
    }
}

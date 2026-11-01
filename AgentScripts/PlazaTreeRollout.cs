using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UltimaChamada.EditorTools;
using UltimaChamada.World;
using UltimaChamada.Investigation;
using Object=UnityEngine.Object;

// Editor authoring for ARV-01..04; never a runtime dependency.
public static class PlazaTreeRollout
{
    const string Evidence="docs/evidence/plaza-tree-rollout/";
    static Scene Scene()=>SceneManager.GetSceneByPath(PlazaPresentation.ScenePath);
    static GameObject Plaza()=>Scene().GetRootGameObjects().Single(g=>g.name=="Plaza");
    static Camera View()=>Plaza().transform.Find("PlazaCamera").GetComponent<Camera>();
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
    static (Sprite before,Sprite after)[] Pairs()=>JObject.Parse(File.ReadAllText("Assets/Editor/Aurora/PlazaPresentationPairs.json"))["pairs"]
        .Where(p=>((string)p["before"]).Contains("LDHeroTreeBefore")||((string)p["before"]).Contains("CherryTreeBeforeRestored"))
        .Select(p=>(AssetDatabase.LoadAssetAtPath<Sprite>((string)p["before"]),AssetDatabase.LoadAssetAtPath<Sprite>((string)p["after"]))).ToArray();
    static SpriteRenderer[] Trees(){var pairs=Pairs();return Plaza().GetComponentsInChildren<SpriteRenderer>(true).Where(r=>pairs.Any(p=>r.sprite==p.before||r.sprite==p.after)).OrderBy(r=>PathOf(r.transform),StringComparer.Ordinal).ToArray();}
    static string ColliderJson(Collider2D c){var j=JObject.Parse(EditorJsonUtility.ToJson(c));foreach(var v in j.Properties().Select(p=>p.Value).OfType<JObject>())v.Remove("m_SpriteTilingProperty");return j.ToString(Formatting.None);}
    static JObject Protected()=>new JObject { ["cameraSize"]=View().orthographicSize,["transforms"]=new JArray(Plaza().GetComponentsInChildren<Transform>(true).Where(t=>t.name!="TreePetals").Select(t=>new JObject { ["path"]=PathOf(t).Replace("/Presentation_Before","/Presentation_After"),["position"]=t.localPosition.ToString("R"),["rotation"]=t.localRotation.ToString("R"),["scale"]=t.localScale.ToString("R"),["colliders"]=new JArray(t.GetComponents<Collider2D>().Select(ColliderJson)) })) };
    static void Set(Object c,string field,Object value){Undo.RecordObject(c,"Wire plaza trees");var so=new SerializedObject(c);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedProperties();}
    public static string Inspect()=>JsonConvert.SerializeObject(new {loaded=Scene().isLoaded,dirty=Scene().isDirty,playing=Application.isPlaying,treeCount=Trees().Length,effects=Plaza().GetComponentsInChildren<TreeBreezeEffect>(true).Length,materials=Trees().GroupBy(r=>r.sharedMaterial).Select(g=>new {name=g.Key?g.Key.name:"null",shader=g.Key?g.Key.shader.name:"null",count=g.Count()}),families=Trees().GroupBy(r=>r.sprite.name).Select(g=>new{name=g.Key,count=g.Count()})});
    public static string Apply()
    {
        Require(!Application.isPlaying&&Scene().isLoaded,"Loaded V2 in Edit Mode required");
        Directory.CreateDirectory(Evidence);Require(!File.Exists(Evidence+"baseline.json"),"Rollout baseline already exists; inspect rather than duplicate");
        var trees=Trees();var pairs=Pairs();Require(trees.Length>1&&pairs.Length==2&&pairs.All(p=>p.before&&p.after),"Tree pairs missing");
        var sample=Plaza().GetComponentsInChildren<TreeBreezeEffect>(true).Single();var template=new SerializedObject(sample).FindProperty("petals").objectReferenceValue as ParticleSystem;
        Require(template,"Sample emitter missing");var initial=PlazaPresentation.GetState(Scene());
        string backup="Assets/_Recovery/BeforeTreeRollout-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".unity";Require(EditorSceneManager.SaveScene(Scene(),backup,true),"Cannot back up live scene");
        var baseline=Protected();File.WriteAllText(Evidence+"baseline.json",baseline.ToString());File.WriteAllText(Evidence+"preview.txt",initial);
        var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/Environment/TreeBreeze.shader");Require(shader&&!ShaderUtil.ShaderHasError(shader),"Breeze shader invalid");
        var materials=new Dictionary<Material,Material>();int index=0;var manifest=new JArray();
        foreach(var tree in trees){
            var original=tree.sharedMaterial;Require(original,"Tree material absent: "+PathOf(tree.transform));
            if(original.shader!=shader){if(!materials.TryGetValue(original,out var material)){material=new Material(shader){name="TreeBreezeRollout"+materials.Count};material.CopyPropertiesFromMaterial(original);material.SetFloat("_BreezeUv",0);material.SetFloat("_CanopyStart",.43f);AssetDatabase.CreateAsset(material,"Assets/Materials/PlazaLifeSample/TreeBreezeRollout"+materials.Count+".mat");materials.Add(original,material);}Undo.RecordObject(tree,"Apply approved tree breeze");tree.sharedMaterial=material;if(PrefabUtility.IsPartOfPrefabInstance(tree))PrefabUtility.RecordPrefabInstancePropertyModifications(tree);}
            var effect=tree.GetComponent<TreeBreezeEffect>();var particles=effect?new SerializedObject(effect).FindProperty("petals").objectReferenceValue as ParticleSystem:null;
            if(!particles){var node=Object.Instantiate(template.gameObject,tree.transform);Undo.RegisterCreatedObjectUndo(node,"Add local tree petals");node.name="TreePetals";particles=node.GetComponent<ParticleSystem>();particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var bounds=tree.bounds;node.transform.position=new Vector3(bounds.center.x,bounds.min.y+bounds.size.y*.73f,tree.transform.position.z);var shape=particles.shape;shape.scale=new Vector3(bounds.size.x*.55f,.28f,.01f);}
            particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var emission=particles.emission;emission.rateOverTime=.22f;var main=particles.main;main.maxParticles=6;main.playOnAwake=false;particles.useAutoRandomSeed=false;particles.randomSeed=(uint)(1437+index*37);
            if(!effect)effect=Undo.AddComponent<TreeBreezeEffect>(tree.gameObject);var pair=pairs.Single(p=>tree.sprite==p.before||tree.sprite==p.after);
            Set(effect,"sourceRenderer",tree);Set(effect,"beforeSprite",pair.before);Set(effect,"afterSprite",pair.after);Set(effect,"petals",particles);Set(effect,"viewCamera",View());
            var data=new SerializedObject(effect);data.FindProperty("phaseOffset").floatValue=index*2.399963f;data.FindProperty("windSpeed").floatValue=.88f+(index%7)*.04f;data.ApplyModifiedProperties();effect.RefreshPresentation();
            manifest.Add(new JObject { ["path"]=PathOf(tree.transform),["before"]=AssetDatabase.GetAssetPath(pair.before),["after"]=AssetDatabase.GetAssetPath(pair.after),["phase"]=index*2.399963f,["speed"]=.88f+(index%7)*.04f });index++;
        }
        Require(JToken.DeepEquals(baseline,Protected()),"Original transforms/colliders/camera changed");
        Require(Plaza().GetComponentsInChildren<TreeBreezeEffect>(true).Length==trees.Length,"Effect count does not match trees");
        File.WriteAllText(Evidence+"trees.json",manifest.ToString());File.WriteAllText(Evidence+"authoring.json",new JObject{["trees"]=trees.Length,["newEffects"]=trees.Length-1,["newMaterialVariants"]=materials.Count,["backup"]=backup,["preview"]=initial,["originalTransformsCollidersCameraPreserved"]=true}.ToString());
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(Scene());Require(EditorSceneManager.SaveScene(Scene()),"Save rollout failed");return Inspect();
    }
    public static string IsolateEliasAnimator()
    {
        Require(!Application.isPlaying&&Scene().isLoaded,"Edit Mode required");
        const string source="Assets/Scripts/Player/SpriteWalkAnimator.cs",target="Assets/Scripts/Player/EliasWalkAnimator.cs";
        Require(File.Exists(source)&&!File.Exists(target),"Animator already isolated or source missing");
        Require(EditorSceneManager.SaveScene(Scene()),"Cannot preserve scene before type rename");
        var text=File.ReadAllText(source);var renamed=text.Replace("public sealed class SpriteWalkAnimator","public sealed class EliasWalkAnimator");Require(text!=renamed,"Expected class declaration missing");
        AssetDatabase.StartAssetEditing();
        try {File.WriteAllText(source,renamed);var error=AssetDatabase.MoveAsset(source,target);Require(string.IsNullOrEmpty(error),error);}
        finally {AssetDatabase.StopAssetEditing();}
        AssetDatabase.Refresh();return "Elias animator isolated under its own class/file; original V2 MonoScript GUID preserved; animation algorithm unchanged.";
    }
}

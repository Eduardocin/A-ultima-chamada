using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UltimaChamada.EditorTools;
using UltimaChamada.Player;
using UltimaChamada.World;
using UltimaChamada.Investigation;
using Object = UnityEngine.Object;

// Local Editor authoring and one consolidated Play observation for VIDA-01..04.
public static class PlazaLifeSample
{
    const string Evidence="docs/evidence/plaza-life-sample/";
    const string Work="Logs/PlazaLifeSample/";
    const string TreePath="Environment/VillageDressing/FloralBorders/BedTree60";
    const string FramesAsset="Assets/Art/Characters/Elias/Presentation/EliasVisual135.asset";
    static void Require(bool ok,string message) { if(!ok)throw new InvalidOperationException(message); }
    static Scene Scene()=>SceneManager.GetSceneByPath(PlazaPresentation.ScenePath);
    static GameObject Plaza()=>Scene().GetRootGameObjects().Single(g=>g.name=="Plaza");
    static PlayerMovement Player()=>Plaza().GetComponentInChildren<PlayerMovement>(true);
    static SpriteRenderer Tree()=>Plaza().transform.Find(TreePath).GetComponent<SpriteRenderer>();
    static Camera Camera()=>Plaza().transform.Find("PlazaCamera").GetComponent<Camera>();
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    static void Folder(string path) { if(AssetDatabase.IsValidFolder(path))return;int split=path.LastIndexOf('/');Folder(path.Substring(0,split));AssetDatabase.CreateFolder(path.Substring(0,split),path.Substring(split+1)); }
    static string Physical(Component c)
    {
        var json=JObject.Parse(EditorJsonUtility.ToJson(c));
        foreach(var value in json.Properties().Select(p=>p.Value).OfType<JObject>())value.Remove("m_SpriteTilingProperty");
        return Regex.Replace(json.ToString(Formatting.None),"\"instanceID\":-?[0-9]+","\"instanceID\":0");
    }
    static JObject Protected()
    {
        var player=Player();var tree=Tree();
        return new JObject { ["playerTransform"]=Physical(player.transform),["playerBody"]=Physical(player.GetComponent<Rigidbody2D>()),
            ["playerMovement"]=Physical(player),["playerColliders"]=new JArray(player.GetComponents<Collider2D>().Select(Physical)),
            ["camera"]=Physical(Camera()),["treeTransform"]=Physical(tree.transform),["treeColliders"]=new JArray(tree.GetComponents<Collider2D>().Select(Physical)),
            ["originalTransforms"]=new JArray(Plaza().GetComponentsInChildren<Transform>(true).Where(t=>t.name!="SamplePetals").Select(t=>new JObject {
                ["path"]=PathOf(t).Replace("/Presentation_Before","/Presentation_After"),["position"]=t.localPosition.ToString("R"),["rotation"]=t.localRotation.ToString("R"),["scale"]=t.localScale.ToString("R") })) };
    }
    static void Set(Object component,string field,Object value)
    { Undo.RecordObject(component,"Wire life sample");var data=new SerializedObject(component);data.FindProperty(field).objectReferenceValue=value;data.ApplyModifiedProperties();if(PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component); }
    static void Render(string path,float x,float y,float size,int width=800,int height=600)
    {
        var go=new GameObject("Life sample temporary camera") {hideFlags=HideFlags.HideAndDontSave};var camera=go.AddComponent<Camera>();camera.CopyFrom(Camera());camera.enabled=false;
        camera.transform.position=new Vector3(x,y,Camera().transform.position.z);camera.orthographicSize=size;camera.aspect=(float)width/height;
        var rt=RenderTexture.GetTemporary(width,height,24);var previous=RenderTexture.active;Texture2D pixels=null;
        try { camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;pixels=new Texture2D(width,height,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,width,height),0,0);pixels.Apply();File.WriteAllBytes(path,pixels.EncodeToPNG()); }
        finally {camera.targetTexture=null;RenderTexture.active=previous;if(pixels)Object.DestroyImmediate(pixels);RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(go);}
    }
    public static string Apply()
    {
        Require(Scene().isLoaded&&!Application.isPlaying&&!Scene().isDirty,"Saved V2 in Edit Mode required; preserve unsaved edits first");
        Require(!Tree().GetComponent<TreeBreezeEffect>()&&!File.Exists(FramesAsset),"Existing sample preserved; do not duplicate");
        Directory.CreateDirectory(Evidence);Directory.CreateDirectory(Work);
        Require(!File.Exists(Work+"before.unity"),"Existing sample backup preserved");File.Copy(PlazaPresentation.ScenePath,Work+"before.unity");
        File.WriteAllText(Evidence+"protected-before.json",Protected().ToString());File.WriteAllText(Evidence+"preview.txt",PlazaPresentation.GetState(Scene()));
        var camera=Camera();Render(Evidence+"elias-original.png",camera.transform.position.x,camera.transform.position.y,camera.orthographicSize,1280,720);
        var animator=Player().GetComponent<EliasWalkAnimator>();var data=new SerializedObject(animator);
        var sourceFrames=new List<Sprite>();foreach(string direction in new[]{"down","left","right","up"}){
            var group=data.FindProperty(direction);sourceFrames.Add(group.FindPropertyRelative("idle").objectReferenceValue as Sprite);
            var walk=group.FindPropertyRelative("walk");for(int i=0;i<walk.arraySize;i++)sourceFrames.Add(walk.GetArrayElementAtIndex(i).objectReferenceValue as Sprite);
        }
        Require(sourceFrames.Count==20&&sourceFrames.All(s=>s),"Expected 20 accepted player frames");
        Folder("Assets/Art/Characters/Elias/Presentation");Folder("Assets/Materials/PlazaLifeSample");
        var replacements=new Dictionary<Sprite,Sprite>();var manifest=new JArray();
        foreach(var source in sourceFrames.Distinct()){
            var result=Sprite.Create(source.texture,source.rect,source.pivot/source.rect.size,source.pixelsPerUnit/1.35f,0,SpriteMeshType.FullRect);result.name=source.name;
            if(replacements.Count==0)AssetDatabase.CreateAsset(result,FramesAsset);else AssetDatabase.AddObjectToAsset(result,FramesAsset);
            result.name=source.name;EditorUtility.SetDirty(result); // CreateAsset initially uses the file stem for the main object's name.
            replacements.Add(source,result);manifest.Add(new JObject { ["name"]=source.name,["source"]=AssetDatabase.GetAssetPath(source),["sourcePpu"]=source.pixelsPerUnit,["newPpu"]=result.pixelsPerUnit,["factor"]=result.bounds.size.y/source.bounds.size.y,["pivot"]=result.pivot.ToString("R") });
        }
        Undo.RecordObject(animator,"Enlarge Elias presentation");data.Update();foreach(string direction in new[]{"down","left","right","up"}){
            var group=data.FindProperty(direction);var idle=group.FindPropertyRelative("idle");idle.objectReferenceValue=replacements[(Sprite)idle.objectReferenceValue];
            var walk=group.FindPropertyRelative("walk");for(int i=0;i<walk.arraySize;i++){var frame=walk.GetArrayElementAtIndex(i);frame.objectReferenceValue=replacements[(Sprite)frame.objectReferenceValue];}
        }data.ApplyModifiedProperties();
        var playerRenderer=Player().GetComponent<SpriteRenderer>();Undo.RecordObject(playerRenderer,"Enlarge Elias presentation");playerRenderer.sprite=replacements[playerRenderer.sprite];PrefabUtility.RecordPrefabInstancePropertyModifications(playerRenderer);
        var breezeShader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/Environment/TreeBreeze.shader");var petalShader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/Environment/Petal.shader");
        Require(breezeShader&&petalShader&&!ShaderUtil.ShaderHasError(breezeShader)&&!ShaderUtil.ShaderHasError(petalShader),"Sample shader missing/failed compilation");
        var tree=Tree();var material=new Material(breezeShader){name="SampleTreeBreeze"};if(tree.sharedMaterial)material.CopyPropertiesFromMaterial(tree.sharedMaterial);
        material.SetFloat("_BreezeUv",0);material.SetFloat("_CanopyStart",.43f);AssetDatabase.CreateAsset(material,"Assets/Materials/PlazaLifeSample/TreeBreeze.mat");
        var petalMaterial=new Material(petalShader){name="SamplePetals"};AssetDatabase.CreateAsset(petalMaterial,"Assets/Materials/PlazaLifeSample/Petals.mat");
        Undo.RecordObject(tree,"Set local tree breeze material");tree.sharedMaterial=material;if(PrefabUtility.IsPartOfPrefabInstance(tree))PrefabUtility.RecordPrefabInstancePropertyModifications(tree);
        var node=new GameObject("SamplePetals");Undo.RegisterCreatedObjectUndo(node,"Add sample petals");node.transform.SetParent(tree.transform,false);
        var bounds=tree.bounds;node.transform.position=new Vector3(bounds.center.x,bounds.min.y+bounds.size.y*.73f,tree.transform.position.z);
        var particles=Undo.AddComponent<ParticleSystem>(node);particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=particles.main;main.loop=true;main.playOnAwake=false;main.duration=6;main.startLifetime=new ParticleSystem.MinMaxCurve(4,6);main.startSpeed=0;
        main.startSize=new ParticleSystem.MinMaxCurve(.045f,.075f);main.startRotation=new ParticleSystem.MinMaxCurve(0,Mathf.PI);main.startColor=Color.white;main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=12;main.gravityModifier=0;
        var emission=particles.emission;emission.rateOverTime=.7f;var shape=particles.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(bounds.size.x*.55f,.28f,.01f);
        var velocity=particles.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.World;velocity.x=new ParticleSystem.MinMaxCurve(.07f,.15f);velocity.y=new ParticleSystem.MinMaxCurve(-.28f,-.18f);velocity.z=new ParticleSystem.MinMaxCurve(0,0);
        var rotation=particles.rotationOverLifetime;rotation.enabled=true;rotation.z=.45f;
        var color=particles.colorOverLifetime;color.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(new Color(1f,.67f,.8f),0),new GradientColorKey(new Color(1f,.78f,.86f),1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.85f,.2f),new GradientAlphaKey(.65f,.75f),new GradientAlphaKey(0,1)});color.color=gradient;
        var particleRenderer=particles.GetComponent<ParticleSystemRenderer>();particleRenderer.sharedMaterial=petalMaterial;particleRenderer.renderMode=ParticleSystemRenderMode.Billboard;particleRenderer.shadowCastingMode=ShadowCastingMode.Off;particleRenderer.receiveShadows=false;
        var effect=Undo.AddComponent<TreeBreezeEffect>(tree.gameObject);Set(effect,"sourceRenderer",tree);
        Set(effect,"beforeSprite",AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/Vegetation/CherryTreeBeforeRestored.png"));
        Set(effect,"afterSprite",AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/Vegetation/CherryTreeAfterRestored.png"));Set(effect,"petals",particles);effect.RefreshPresentation();
        Require(JToken.DeepEquals(Protected(),JObject.Parse(File.ReadAllText(Evidence+"protected-before.json"))),"Protected physics/camera/layout changed");
        File.WriteAllText(Evidence+"elias-frames.json",manifest.ToString());AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(Scene());Require(EditorSceneManager.SaveScene(Scene()),"Cannot save sample");
        Render(Evidence+"elias-enlarged.png",camera.transform.position.x,camera.transform.position.y,camera.orthographicSize,1280,720);
        return "VIDA sample saved: 20 frames at 1.35x; same physics/camera/layout; one tree, <=12 petals, 0.7/s After only.";
    }
    public static string ValidateSaved()
    {
        Require(!Application.isPlaying,"Exit Play Mode before checking saved scene");
        var expected=JObject.Parse(File.ReadAllText(Evidence+"protected-before.json"));var actual=Protected();
        var changed=expected.Properties().Where(p=>!JToken.DeepEquals(p.Value,actual[p.Name])).Select(p=>p.Name).ToArray();
        Require(changed.Length==0,"Protected changes: "+string.Join(",",changed));
        var frames=AssetDatabase.LoadAllAssetsAtPath(FramesAsset).OfType<Sprite>().ToArray();Require(frames.Length==20,"Expected 20 derived frames");
        var manifest=JArray.Parse(File.ReadAllText(Evidence+"elias-frames.json"));
        foreach(var row in manifest){var source=AssetDatabase.LoadAssetAtPath<Sprite>((string)row["source"]);var frame=frames.Single(s=>s.name==(string)row["name"]);
            Require(frame.texture==source.texture&&frame.rect==source.rect&&frame.pivot==source.pivot&&Mathf.Abs(frame.bounds.size.y/source.bounds.size.y-1.35f)<.0001f,"Scaled frame/pivot changed: "+frame.name);}
        var renderer=Player().GetComponent<SpriteRenderer>();Require(frames.Contains(renderer.sprite),"Renderer not using enlarged frames");
        var data=new SerializedObject(Player().GetComponent<EliasWalkAnimator>());Require(data.FindProperty("targetRenderer").objectReferenceValue==renderer,"Animator target changed");
        foreach(string direction in new[]{"down","left","right","up"}){var set=data.FindProperty(direction);Require(frames.Contains(set.FindPropertyRelative("idle").objectReferenceValue as Sprite),"Idle not enlarged");var walk=set.FindPropertyRelative("walk");for(int i=0;i<walk.arraySize;i++)Require(frames.Contains(walk.GetArrayElementAtIndex(i).objectReferenceValue as Sprite),"Walk frame not enlarged");}
        Require(Plaza().GetComponentsInChildren<TreeBreezeEffect>(true).Length==1,"Sample expanded beyond one tree");
        var effect=new SerializedObject(Tree().GetComponent<TreeBreezeEffect>());foreach(string field in new[]{"sourceRenderer","beforeSprite","afterSprite","petals"})Require(effect.FindProperty(field).objectReferenceValue,"Missing sample reference: "+field);
        var shaderErrors=new[]{Tree().sharedMaterial.shader,Plaza().transform.Find(TreePath+"/SamplePetals").GetComponent<ParticleSystemRenderer>().sharedMaterial.shader}.SelectMany(ShaderUtil.GetShaderMessages).Where(m=>m.severity.ToString()=="Error").Select(m=>m.message).ToArray();Require(shaderErrors.Length==0,string.Join(";",shaderErrors));
        var camera=Camera();Render(Evidence+"elias-enlarged.png",camera.transform.position.x,camera.transform.position.y,camera.orthographicSize,1280,720);
        var report=new { derivedFrames=frames.Length,visualFactor=1.35f,actualSpritePpu=renderer.sprite.pixelsPerUnit,actualVisualHeight=renderer.bounds.size.y,cameraSize=camera.orthographicSize,protectedChanges=changed,treeEffects=1,missingScripts=Plaza().GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)),shaderErrors,preview=PlazaPresentation.GetState(Scene()),sceneDirty=Scene().isDirty };
        File.WriteAllText(Evidence+"saved-validation.json",JsonConvert.SerializeObject(report,Formatting.Indented));return JsonConvert.SerializeObject(report);
    }
    public static string PreserveIdleName()
    {
        var frame=AssetDatabase.LoadAllAssetsAtPath(FramesAsset).OfType<Sprite>().SingleOrDefault(s=>s.name=="EliasVisual135");
        if(frame){frame.name=(string)JArray.Parse(File.ReadAllText(Evidence+"elias-frames.json"))[0]["name"];EditorUtility.SetDirty(frame);AssetDatabase.SaveAssets();}
        return ValidateSaved();
    }
    public static string ObserveBefore()
    {
        Require(Application.isPlaying,"Play Mode required");Application.runInBackground=true;
        var effect=Tree().GetComponent<TreeBreezeEffect>();effect.RefreshPresentation();var block=new MaterialPropertyBlock();Tree().GetPropertyBlock(block);
        var particles=Tree().transform.Find("SamplePetals").GetComponent<ParticleSystem>();
        Require(Tree().sprite.name.Contains("Before")&&particles.particleCount==0&&!particles.isPlaying&&block.GetFloat("_BreezeUv")>0,"Before effect incorrect");
        var report=new {frame=Time.frameCount,state="Before",petals=particles.particleCount,windUv=block.GetFloat("_BreezeUv"),visualHeight=Player().GetComponent<SpriteRenderer>().bounds.size.y,cameraSize=Camera().orthographicSize};
        var json=JsonConvert.SerializeObject(report,Formatting.Indented);File.WriteAllText(Evidence+"runtime-before.json",json);return json;
    }
    public static string RecordAfter()
    {
        Require(Application.isPlaying,"Play Mode required");
        var state=Plaza().GetComponentInChildren<InvestigationState>();var memory=AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Memory_friendship.asset");
        state.DiscoverMemory(memory);foreach(var clue in memory.RequiredClues)state.DiscoverClue(clue);Require(state.TryReconstruct(memory,"caio"),"Memory recovery failed");
        var effect=Tree().GetComponent<TreeBreezeEffect>();effect.RefreshPresentation();var particles=Tree().transform.Find("SamplePetals").GetComponent<ParticleSystem>();Require(particles.isPlaying,"After emitter not playing");
        // Runtime staging only, restored by leaving Play. The saved player and camera never move.
        var player=Player();var body=player.GetComponent<Rigidbody2D>();player.GetComponent<FoundationInputRouter>().enabled=false;player.GetComponent<PlayerInputReader>().enabled=false;
        body.position=new Vector2(24,-3.2f);player.transform.position=new Vector3(24,-3.2f,0);player.SetMoveInput(Vector2.zero);body.linearVelocity=Vector2.zero;
        var samples=new JArray();int captured=0;double start=EditorApplication.timeSinceStartup;double next=start;EditorApplication.CallbackFunction tick=null;
        tick=()=>{
            if(!Application.isPlaying){EditorApplication.update-=tick;return;}
            if(EditorApplication.timeSinceStartup<next)return;
            next=EditorApplication.timeSinceStartup+.12;
            try {
                var block=new MaterialPropertyBlock();Tree().GetPropertyBlock(block);
                Render(Work+"motion-"+captured.ToString("00")+".png",24.5f,-.1f,5.3f,640,480);
                samples.Add(new JObject { ["frame"]=Time.frameCount,["time"]=Time.time,["windTime"]=block.GetFloat("_BreezeTime"),["windUv"]=block.GetFloat("_BreezeUv"),["petals"]=particles.particleCount });
                captured++;if(captured<48)return;
                EditorApplication.update-=tick;Require(samples.Select(s=>(int)s["frame"]).Distinct().Count()>1,"Play frames did not advance");Require(samples.Max(s=>(int)s["petals"])>0,"No petals observed");
                var treeBefore=new SerializedObject(effect).FindProperty("beforeSprite").objectReferenceValue as Sprite;var after=Tree().sprite;
                Tree().sprite=treeBefore;effect.RefreshPresentation();Require(particles.particleCount==0&&!particles.isPlaying,"Before did not clear petals");
                Tree().sprite=after;effect.RefreshPresentation();effect.enabled=false;Tree().GetPropertyBlock(block);Require(particles.particleCount==0&&!particles.isPlaying&&block.GetFloat("_BreezeUv")==0,"Disable did not reset effect");effect.enabled=true;
                File.WriteAllText(Evidence+"runtime-after.json",new JObject { ["samples"]=samples,["beforeCleanupPassed"]=true,["disableCleanupPassed"]=true,["recording"]= "Temporary-camera render; runtime staging only; no physical route tested" }.ToString());
            } catch(Exception e){EditorApplication.update-=tick;File.WriteAllText(Evidence+"recording-error.txt",e.ToString());}
        };
        EditorApplication.update+=tick;
        return "Recording 48 real Play frames with After breeze/petals; completion writes runtime-after.json.";
    }
    public static string Finish()
    {
        Require(!Application.isPlaying,"Exit Play Mode first");Application.runInBackground=PlayerSettings.runInBackground;
        var result=JObject.Parse(ValidateSaved());Require(EditorSceneManager.SaveScene(Scene()),"Save final sample failed");result["sceneDirty"]=Scene().isDirty;
        File.WriteAllText(Evidence+"saved-validation.json",result.ToString());return result.ToString();
    }
}

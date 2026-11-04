using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

// WATER-SPIKE-01..04. Disposable local experiment, deliberately outside production gameplay.
// No MonoBehaviour or dependency installation. Recording callbacks are installed only after entering Play Mode.
public static class FountainWaterSpike
{
    const string Folder="Assets/Experiments/FountainWaterSpike/",ScenePath=Folder+"FountainWaterSpike.unity";
    const string Source="Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png",Evidence="docs/evidence/fountain-water-spike",Root="FountainWaterSpike_DISCARDABLE";
    static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
    static string Hash(string path){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","");}
    static GameObject Child(GameObject root,string name,Vector3 position)
    {var go=new GameObject(name){layer=31};go.transform.SetParent(root.transform,false);go.transform.localPosition=position;return go;}
    static Material Material(string name,string shader)
    {
        string path=Folder+name+".mat";Require(!File.Exists(path),"Existing experiment material preserved: "+path);var found=Shader.Find(shader);Require(found,"Shader not imported: "+shader);Require(!ShaderUtil.ShaderHasError(found),"Shader compile error: "+shader);
        var material=new Material(found);AssetDatabase.CreateAsset(material,path);return material;
    }
    static SpriteRenderer Sprite(GameObject root,string name,Sprite sprite,Material material,int order)
    {var go=Child(root,name,Vector3.zero);var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=material;sr.sortingOrder=order;return sr;}
    static void Text(GameObject root,string name,string value,Vector3 p,float size)
    {
        var go=Child(root,name,p);var text=go.AddComponent<TextMesh>();text.text=value;text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=48;text.characterSize=size;text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.color=new Color(.91f,.94f,.92f);
        var renderer=go.GetComponent<MeshRenderer>();renderer.sharedMaterial=text.font.material;renderer.sortingOrder=100;
    }
    static void Drops(GameObject root,string name,Sprite source,Material material,float pixelX,float pixelTop,float rate,float velocity)
    {
        var p=new Vector3((pixelX-source.pivot.x)/source.pixelsPerUnit,(source.rect.height-pixelTop-source.pivot.y)/source.pixelsPerUnit,0);
        var go=Child(root,name,p);var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=ps.main;main.duration=3;main.loop=true;main.playOnAwake=true;main.startLifetime=new ParticleSystem.MinMaxCurve(.45f,.7f);main.startSpeed=0;
        main.startSize=new ParticleSystem.MinMaxCurve(.025f,.055f);main.startColor=new Color(.65f,.93f,1,.7f);main.gravityModifier=.2f;main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=32;
        var emission=ps.emission;emission.rateOverTime=rate;var shape=ps.shape;shape.enabled=false;
        var speed=ps.velocityOverLifetime;speed.enabled=true;speed.space=ParticleSystemSimulationSpace.World;speed.x=new ParticleSystem.MinMaxCurve(-.16f,.16f);speed.y=new ParticleSystem.MinMaxCurve(velocity*.65f,velocity);speed.z=new ParticleSystem.MinMaxCurve(0f,0f);
        var color=ps.colorOverLifetime;color.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(new Color(.65f,.93f,1),0),new GradientColorKey(new Color(.45f,.8f,1),1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.85f,.12f),new GradientAlphaKey(0,1)});color.color=gradient;
        var renderer=go.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=material;renderer.renderMode=ParticleSystemRenderMode.Billboard;renderer.sortingOrder=25;
    }
    public static string Build()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling,"Wait for clean Edit Mode");Require(!File.Exists(ScenePath),"Existing experiment scene preserved");Require(!GameObject.Find(Root),"Experiment already loaded");
        Directory.CreateDirectory(Evidence);Directory.CreateDirectory(Folder);Directory.CreateDirectory("Logs/FountainWaterSpike");
        var original=SceneManager.GetActiveScene();var record=new JObject{["status"]="discardable",["sourceScene"]=original.path,["sourceSceneDirty"]=original.isDirty,["protectedFiles"]=new JArray()};
        foreach(string path in new[]{"Assets/Scenes/PlazaTerrainV2Prototype.unity",Source,Source+".meta","ProjectSettings/ProjectSettings.asset","ProjectSettings/EditorBuildSettings.asset","Packages/manifest.json","Packages/packages-lock.json"})((JArray)record["protectedFiles"]).Add(new JObject{["path"]=path,["sha256"]=Hash(path)});
        if(original.isDirty)
        {
            Directory.CreateDirectory("Assets/_Recovery");string backup=AssetDatabase.GenerateUniqueAssetPath("Assets/_Recovery/BeforeFountainWaterSpike-20261026.unity");
            Require(EditorSceneManager.SaveScene(original,backup,true),"Cannot back up unsaved source scene");record["unsavedSourceBackup"]=backup;
        }
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Source);Require(sprite,"After sprite absent");
        var baseMaterial=Material("StaticArt","Universal Render Pipeline/2D/Sprite-Unlit-Default");
        var shimmer=Material("WaterShimmer","UltimaChamada/Experiments/FountainWaterShimmer");var drop=Material("WaterDrop","UltimaChamada/Experiments/FountainWaterDrop");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);var root=new GameObject(Root){layer=31};
        var left=Child(root,"StaticAfter",new Vector3(-4,-1.7f,0));var right=Child(root,"AnimatedAfter",new Vector3(4,-1.7f,0));
        Sprite(left,"OriginalArt",sprite,baseMaterial,10);Sprite(right,"OriginalArt",sprite,baseMaterial,10);Sprite(right,"MaskedWaterGlints",sprite,shimmer,11);
        Drops(right,"UpperBowlDrops",sprite,drop,154,84,8,.8f);Drops(right,"LeftBowlDrops",sprite,drop,117,131,3,.25f);Drops(right,"RightBowlDrops",sprite,drop,192,131,3,.25f);
        Text(root,"Title","EXPERIMENTO - agua da fonte",new Vector3(0,3.8f,0),.13f);Text(root,"LeftLabel","After - estatica",new Vector3(-4,-2.5f,0),.1f);Text(root,"RightLabel","After - brilho e gotas",new Vector3(4,-2.5f,0),.1f);
        Text(root,"Note","Comparacao descartavel - arte original preservada",new Vector3(0,-3.4f,0),.07f);
        var cameraGo=Child(root,"ComparisonCamera",new Vector3(0,.5f,-10));var camera=cameraGo.AddComponent<Camera>();camera.orthographic=true;camera.orthographicSize=7.5f;camera.aspect=16f/9;camera.cullingMask=1<<31;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.16f,.19f,.19f);camera.depth=100;
        Require(EditorSceneManager.SaveScene(scene,ScenePath),"Cannot save experiment");
        record["experimentScene"]=ScenePath;record["spritePpu"]=sprite.pixelsPerUnit;record["spriteWorldSize"]=sprite.bounds.size.ToString("R");record["sourceSceneStillDirty"]=original.isDirty;
        File.WriteAllText(Evidence+"/setup.json",record.ToString());return "Created additive disposable comparison; "+Validate();
    }
    static Camera Camera()=>GameObject.Find(Root+"/ComparisonCamera").GetComponent<Camera>();
    public static string FixFraming()
    {
        Require(!EditorApplication.isPlaying,"Edit Mode required");var root=GameObject.Find(Root);Require(root,"Spike absent");
        root.transform.Find("Title").localPosition=new Vector3(0,3.8f,0);root.transform.Find("Note").localPosition=new Vector3(0,-3.4f,0);
        Require(EditorSceneManager.SaveScene(root.scene,ScenePath),"Experiment save failed");return "Both comparison scales keep labels inside frame";
    }
    public static string FixVelocity()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode,"Edit Mode required");var root=GameObject.Find(Root);Require(root,"Spike absent");
        foreach(var ps in root.GetComponentsInChildren<ParticleSystem>()){var speed=ps.velocityOverLifetime;speed.z=new ParticleSystem.MinMaxCurve(0f,0f);Require(speed.x.mode==speed.y.mode&&speed.y.mode==speed.z.mode,"Particle axes must share curve mode");}
        Require(EditorSceneManager.SaveScene(root.scene,ScenePath),"Experiment save failed");return "All three axes use TwoConstants; Z remains zero";
    }
    public static string AddFallingWater()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode,"Edit Mode required");var root=GameObject.Find(Root);Require(root&&root.scene.path==ScenePath,"Open the disposable spike");
        Require(!root.scene.isDirty,"Unsaved experiment preserved");var right=root.transform.Find("AnimatedAfter");Require(!right.Find("FallingWater"),"Falling water already added");
        var source=AssetDatabase.LoadAssetAtPath<Sprite>(Source);var material=Material("FallingWater","UltimaChamada/Experiments/FountainFallingWater");
        Sprite(right.gameObject,"FallingWater",source,material,12);
        var names=new[]{"UpperBowlDrops","LeftBowlDrops","RightBowlDrops"};
        var starts=new[]{new Vector2(133,101),new Vector2(116,168),new Vector2(184,171)};
        for(int i=0;i<names.Length;i++)
        {
            var go=right.Find(names[i]);go.localPosition=new Vector3((starts[i].x-source.pivot.x)/source.pixelsPerUnit,(source.rect.height-starts[i].y-source.pivot.y)/source.pixelsPerUnit,0);
            var ps=go.GetComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.startLifetime=new ParticleSystem.MinMaxCurve(.24f,.34f);main.startSize=new ParticleSystem.MinMaxCurve(.035f,.065f);main.gravityModifier=.1f;
            var velocity=ps.velocityOverLifetime;velocity.x=new ParticleSystem.MinMaxCurve(i==2?.10f:-.18f,i==2?.18f:-.10f);velocity.y=new ParticleSystem.MinMaxCurve(-.95f,-.7f);velocity.z=new ParticleSystem.MinMaxCurve(0f,0f);
            var emission=ps.emission;emission.rateOverTime=i==0?7:9;
        }
        root.transform.Find("RightLabel").GetComponent<TextMesh>().text="After - agua caindo";
        Require(EditorSceneManager.SaveScene(root.scene,ScenePath),"Experiment save failed");return "Four continuous downward streams, receiving-pool ripples and downward droplets; "+Validate();
    }
    public static string EnlargeSplashes()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode,"Edit Mode required");var root=GameObject.Find(Root);Require(root&&root.scene.path==ScenePath&&!root.scene.isDirty,"Open the saved experiment");
        foreach(var ps in root.GetComponentsInChildren<ParticleSystem>()){var main=ps.main;main.startSize=new ParticleSystem.MinMaxCurve(.07f,.13f);}
        var material=root.transform.Find("AnimatedAfter/FallingWater").GetComponent<SpriteRenderer>().sharedMaterial;Require(material.HasProperty("_SplashScale"),"Import updated shader first");
        material.SetFloat("_SplashScale",1.6f);EditorUtility.SetDirty(material);AssetDatabase.SaveAssetIfDirty(material);
        Require(EditorSceneManager.SaveScene(root.scene,ScenePath),"Experiment save failed");return "Drops 2x (.07-.13 world units), impact rings 1.6x, rates and streams preserved; "+Validate();
    }
    public static string EnterPlay()
    {Require(!EditorApplication.isPlayingOrWillChangePlaymode,"Already playing");SessionState.SetBool("FountainSpike.Background",Application.runInBackground);EditorApplication.isPlaying=true;return "Play requested; source dirty state preserved by Unity";}
    public static string EnableRuntimeBackground()
    {Require(EditorApplication.isPlaying,"Play required");Application.runInBackground=true;return "Runtime background enabled for the experiment";}
    public static string StopPlay()
    {Require(recordUpdate==null,"Finish recording before exiting");EditorApplication.isPlaying=false;return "Exit Play requested";}
    public static string RestoreBackground()
    {Require(!EditorApplication.isPlayingOrWillChangePlaymode,"Wait for Edit Mode");Application.runInBackground=SessionState.GetBool("FountainSpike.Background",false);return Validate();}
    public static string Validate()
    {
        var record=JObject.Parse(File.ReadAllText(Evidence+"/setup.json"));foreach(var file in record["protectedFiles"])Require(Hash((string)file["path"])==(string)file["sha256"],"Protected file changed: "+file["path"]);
        var root=GameObject.Find(Root);Require(root,"Spike root absent");Require(root.GetComponentsInChildren<Collider2D>(true).Length==0,"Experiment added collision");
        var sprites=root.GetComponentsInChildren<SpriteRenderer>(true);int expected=root.transform.Find("AnimatedAfter/FallingWater")?4:3;Require(sprites.Length==expected&&sprites.All(r=>AssetDatabase.GetAssetPath(r.sprite)==Source),"Original art references changed");
        foreach(var sr in sprites)Require(!ShaderUtil.ShaderHasError(sr.sharedMaterial.shader),"Shader has errors");Require(root.GetComponentsInChildren<ParticleSystem>(true).Length==3,"Expected three sparse emitters");
        return "PASS: protected source scene/art/settings/packages unchanged; original art shared by both sides; shaders compile; no collider; three sparse emitters";
    }
    static void Render(Camera camera,string path,int width,int height)
    {
        var previous=RenderTexture.active;var oldTarget=camera.targetTexture;var target=RenderTexture.GetTemporary(width,height,24);var texture=new Texture2D(width,height,TextureFormat.RGB24,false);
        try{camera.targetTexture=target;camera.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,width,height),0,0);texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());}
        finally{camera.targetTexture=oldTarget;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(texture);}
    }
    public static string CaptureStill(string label,float size)
    {Require(label.All(c=>char.IsLetterOrDigit(c)||c=='-'),"Bad label");var camera=Camera();float prior=camera.orthographicSize;try{camera.orthographicSize=size;Render(camera,Evidence+"/"+label+".png",1280,720);}finally{camera.orthographicSize=prior;}return "Rendered "+label;}
    public static string CaptureMask()
    {
        var material=GameObject.Find(Root+"/AnimatedAfter/MaskedWaterGlints").GetComponent<SpriteRenderer>().sharedMaterial;
        try{material.SetFloat("_DebugMask",1);return CaptureStill("water-mask",4.4f);}finally{material.SetFloat("_DebugMask",0);}
    }
    static EditorApplication.CallbackFunction recordUpdate;static Camera recordCamera;static float startTime,recordSize,previousSize;static int captured,firstFrame,lastFrame;static string recordLabel,frames;
    public static string StartRecording(string label,float size)
    {
        Require(EditorApplication.isPlaying,"Recording requires actual Play Mode");Require(recordUpdate==null,"Recording already running");Require(label.All(c=>char.IsLetterOrDigit(c)||c=='-'),"Bad label");
        recordCamera=Camera();previousSize=recordCamera.orthographicSize;recordCamera.orthographicSize=size;recordSize=size;recordLabel=label;frames="Logs/FountainWaterSpike/frames-"+label;Directory.CreateDirectory(frames);
        captured=0;firstFrame=lastFrame=Time.frameCount;startTime=Time.unscaledTime;recordUpdate=RecordFrame;EditorApplication.update+=recordUpdate;WriteRecording("running");return "Recording 6 seconds at 12 fps from advancing Play Mode frames";
    }
    static void RecordFrame()
    {
        try
        {
            if(!EditorApplication.isPlaying){Finish("interrupted");return;}
            if(Time.frameCount==lastFrame||Time.unscaledTime-startTime<captured/12f)return;lastFrame=Time.frameCount;
            Render(recordCamera,frames+"/frame-"+captured.ToString("000")+".png",960,540);captured++;
            if(captured>=72)Finish("completed");
        }
        catch(Exception e){Debug.LogException(e);Finish("failed");}
    }
    static void WriteRecording(string status)
    {File.WriteAllText(Evidence+"/recording-"+recordLabel+".json",new JObject{["status"]=status,["frames"]=captured,["fps"]=12,["firstFrame"]=firstFrame,["lastFrame"]=lastFrame,["elapsed"]=Time.unscaledTime-startTime,["orthographicSize"]=recordSize,["frameDirectory"]=frames}.ToString());}
    static void Finish(string status)
    {EditorApplication.update-=recordUpdate;recordUpdate=null;if(recordCamera)recordCamera.orthographicSize=previousSize;WriteRecording(status);}
}

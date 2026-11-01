using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UltimaChamada.EditorTools;
using UltimaChamada.World;
using Object=UnityEngine.Object;

// VAR-01..03: art import and explicit presentation references, not a runtime component.
public static class PlazaRestoredProps
{
    const string Root="Assets/Art/Environment/Plaza/";
    const string Evidence="docs/evidence/plaza-restored-props/";
    static readonly string[] Families={"Props/PlazaWoodenBarrel","Props/PlazaWoodenCrate","Structures/PlazaIronFence"};
    static GameObject Plaza()=>PlazaPresentation.FindOpenScene().GetRootGameObjects().Single(g=>g.name=="Plaza");
    static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    static string Pose(Transform t)=>t.localPosition.ToString("R")+t.localRotation.ToString("R")+t.localScale.ToString("R");
    static string PhysicsJson(Collider2D collider)
    {
        var json=JObject.Parse(EditorJsonUtility.ToJson(collider));
        foreach(var value in json.Properties().Select(p=>p.Value).OfType<JObject>())
            if((bool?)value["m_AutoTiling"]==false)value.Remove("m_SpriteTilingProperty");
        return json.ToString(Formatting.None);
    }
    static Texture2D Read(string path){var t=new Texture2D(2,2);t.LoadImage(File.ReadAllBytes(path));return t;}
    static Rect Ink(Texture2D t)
    {
        var pixels=t.GetPixels32();int minX=t.width,minY=t.height,maxX=-1,maxY=-1;
        for(int y=0;y<t.height;y++)for(int x=0;x<t.width;x++)if(pixels[y*t.width+x].a>100){minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);}
        Require(maxX>=minX&&maxY>=minY,"Sprite is empty");return new Rect(minX,minY,maxX-minX+1,maxY-minY+1);
    }
    static Sprite Import(string family)
    {
        string path=Root+family+"After.png";Require(File.Exists(path),"Variant missing: "+path);
        var before=AssetDatabase.LoadAssetAtPath<Sprite>(Root+family+"Before.png");Require(before,"Before missing");var old=Read(AssetDatabase.GetAssetPath(before));var image=Read(path);
        try{
            var from=Ink(old);var to=Ink(image);float ratio=to.width/from.width;
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=256;
            // Author PPU in original image pixels. Unity scales runtime PPU with texture downsampling.
            importer.spritePixelsPerUnit=before.pixelsPerUnit*ratio;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spriteMeshType=SpriteMeshType.FullRect;
            settings.spritePivot=new Vector2((to.center.x+(before.pivot.x-from.center.x)*ratio)/image.width,(to.yMin+(before.pivot.y-from.yMin)*ratio)/image.height);
            importer.SetTextureSettings(settings);importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }finally{Object.DestroyImmediate(old);Object.DestroyImmediate(image);}
    }
    public static string Apply()
    {
        Require(!Application.isPlaying,"Editor authoring only");var plaza=Plaza();var scene=plaza.scene;string preview=PlazaPresentation.GetState(scene);Directory.CreateDirectory(Evidence);
        var poses=plaza.GetComponentsInChildren<Transform>(true).ToDictionary(t=>t,Pose);
        var colliders=plaza.GetComponentsInChildren<Collider2D>(true).ToDictionary(c=>c,PhysicsJson);
        var roofs=plaza.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.name.StartsWith("Roof")).ToDictionary(r=>r,r=>EditorJsonUtility.ToJson(r));
        var world=plaza.GetComponentInChildren<PlazaNarrativePresentation>(true);Require(world,"Narrative presentation missing");var wd=new SerializedObject(world);var array=wd.FindProperty("sprites");
        const string configPath="Assets/Editor/Aurora/PlazaPresentationPairs.json";var config=JObject.Parse(File.ReadAllText(configPath));var pairs=(JArray)config["pairs"];var changed=new JArray();var imports=new JArray();
        foreach(string family in Families){
            var before=AssetDatabase.LoadAssetAtPath<Sprite>(Root+family+"Before.png");var after=Import(family);
            Require(after,"After failed to import");if(!pairs.Any(p=>(string)p["before"]==AssetDatabase.GetAssetPath(before)))pairs.Add(new JObject{["before"]=AssetDatabase.GetAssetPath(before),["after"]=AssetDatabase.GetAssetPath(after)});
            imports.Add(new JObject{["family"]=family,["beforeSize"]=before.bounds.size.ToString("R"),["afterSize"]=after.bounds.size.ToString("R"),["afterPPU"]=after.pixelsPerUnit,["afterPivot"]=after.pivot.ToString("R")});
            foreach(var renderer in plaza.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.sprite==before||r.sprite==after)){
                int index;for(index=0;index<array.arraySize;index++)if(array.GetArrayElementAtIndex(index).FindPropertyRelative("renderer").objectReferenceValue==renderer)break;
                if(index==array.arraySize)array.InsertArrayElementAtIndex(index);var item=array.GetArrayElementAtIndex(index);item.FindPropertyRelative("renderer").objectReferenceValue=renderer;item.FindPropertyRelative("before").objectReferenceValue=before;item.FindPropertyRelative("after").objectReferenceValue=after;
                renderer.sprite=preview=="After"?after:before;if(PrefabUtility.IsPartOfPrefabInstance(renderer))PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                changed.Add(new JObject{["path"]=PathOf(renderer.transform),["before"]=AssetDatabase.GetAssetPath(before),["after"]=AssetDatabase.GetAssetPath(after)});
            }
        }
        wd.ApplyModifiedProperties();File.WriteAllText(configPath,config.ToString());AssetDatabase.ImportAsset(configPath,ImportAssetOptions.ForceSynchronousImport);
        Require(poses.All(p=>p.Key&&p.Value==Pose(p.Key)),"Existing transform changed");Require(colliders.All(p=>p.Key&&p.Value==PhysicsJson(p.Key)),"Physics changed");Require(roofs.All(p=>p.Key&&p.Value==EditorJsonUtility.ToJson(p.Key)),"User roof changed");
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);Require(EditorSceneManager.SaveScene(scene),"Cannot save scene");
        var report=new JObject{["instances"]=changed,["count"]=changed.Count,["imports"]=imports,["preview"]=preview,["transformsPreserved"]=true,["physicsPreserved"]=true,["userRoofsPreserved"]=true};File.WriteAllText(Evidence+"authoring.json",report.ToString());return report.ToString(Formatting.None);
    }
    static void Capture(string path,Vector2 center,float size,int width,int height)
    {
        var source=Plaza().transform.Find("PlazaCamera").GetComponent<Camera>();var node=new GameObject("Restored props comparison"){hideFlags=HideFlags.HideAndDontSave};var camera=node.AddComponent<Camera>();camera.CopyFrom(source);camera.enabled=false;camera.transform.position=new Vector3(center.x,center.y,source.transform.position.z);camera.orthographicSize=size;camera.aspect=(float)width/height;
        var rt=RenderTexture.GetTemporary(width,height,24);var prior=RenderTexture.active;Texture2D image=null;
        try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());}
        finally{camera.targetTexture=null;RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);if(image)Object.DestroyImmediate(image);Object.DestroyImmediate(node);}
    }
    public static string VisualComparison()
    {
        Require(!Application.isPlaying,"Editor preview only");var plaza=Plaza();var scene=plaza.scene;string initial=PlazaPresentation.GetState(scene);
        var renderers=plaza.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.sprite&&Families.Any(f=>AssetDatabase.GetAssetPath(r.sprite)==Root+f+"Before.png"||AssetDatabase.GetAssetPath(r.sprite)==Root+f+"After.png")).ToArray();
        var positions=renderers.ToDictionary(r=>r, r=>Pose(r.transform));var states=new JArray();
        try{foreach(bool after in new[]{false,true}){
            PlazaPresentation.Apply(scene,after);foreach(var effect in plaza.GetComponentsInChildren<BlueButterflyFlight>(true))effect.RefreshPresentation();
            var wrong=renderers.Where(r=>!AssetDatabase.GetAssetPath(r.sprite).EndsWith(after?"After.png":"Before.png")).Select(r=>PathOf(r.transform)).ToArray();
            states.Add(new JObject{["state"]=after?"After":"Before",["instances"]=renderers.Length,["wrongState"]=new JArray(wrong)});
            Capture(Evidence+"barrels-"+(after?"after":"before")+".png",new Vector2(14f,12.2f),1.65f,560,480);
            Capture(Evidence+"crates-"+(after?"after":"before")+".png",new Vector2(27.6f,12.25f),1.65f,560,480);
            Capture(Evidence+"fences-"+(after?"after":"before")+".png",new Vector2(0,22.6f),1.65f,1200,400);
            // Buildings already occlude some props. Isolate each representative for art/footprint review only.
            var all=plaza.GetComponentsInChildren<Renderer>(true);var flags=all.ToDictionary(r=>r,r=>r.forceRenderingOff);
            for(int family=0;family<Families.Length;family++){
                var target=renderers.First(r=>AssetDatabase.GetAssetPath(r.sprite).StartsWith(Root+Families[family]));
                var before=AssetDatabase.LoadAssetAtPath<Sprite>(Root+Families[family]+"Before.png");
                var center=(Vector2)target.transform.TransformPoint(before.bounds.center);
                float size=before.bounds.size.y*Mathf.Abs(target.transform.lossyScale.y)*.65f;
                try{foreach(var r in all)r.forceRenderingOff=r!=target;
                    Capture(Evidence+new[]{"barrel","crate","fence"}[family]+"-isolated-"+(after?"after":"before")+".png",center,size,family==2?800:400,family==2?300:480);
                }finally{foreach(var flag in flags)if(flag.Key)flag.Key.forceRenderingOff=flag.Value;}
            }
        }}finally{PlazaPresentation.Apply(scene,initial=="After");foreach(var effect in plaza.GetComponentsInChildren<BlueButterflyFlight>(true))effect.RefreshPresentation();EditorSceneManager.SaveScene(scene);}
        Require(positions.All(p=>p.Key&&p.Value==Pose(p.Key.transform)),"Prop position changed");File.WriteAllText(Evidence+"visual-comparison.json",states.ToString());return states.ToString(Formatting.None);
    }
}

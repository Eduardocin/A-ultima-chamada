using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

// Disposable, unsaved dimensional illustration of the Task 3 stacking rule.
// No prefabs or scene content are saved. The red line is the available 4.5 units above y=19.5.
public static class PlazaBuildingFitPreview
{
    public static string Capture()
    {
        const string folder="docs/evidence/buildings-3a";
        var scene=UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
        if(scene.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Clean Edit Mode scene required");
        if(Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include).Any(r=>r.gameObject.layer==31))throw new InvalidOperationException("Preview layer already in use");
        var root=new GameObject("Disposable building fit preview"){hideFlags=HideFlags.HideAndDontSave};
        var material=new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
        var lineTexture=new Texture2D(1,1);lineTexture.SetPixel(0,0,Color.white);lineTexture.Apply();
        var lineSprite=Sprite.Create(lineTexture,new Rect(0,0,1,1),Vector2.one*.5f,1);
        var target=RenderTexture.GetTemporary(1280,720,24);var previous=RenderTexture.active;Texture2D pixels=null;
        try
        {
            foreach(string state in new[]{"Before","After"})
            {
                float x=state=="Before"?-2.7f:2.7f;
                var storefront=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/Buildings/"+state+"/Storefront02.png");
                var roof=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/Buildings/"+state+"/Roof01.png");
                if(!storefront||!roof)throw new InvalidOperationException("Preview assets missing");
                Add(root,material,storefront,x,0,0);Add(root,material,roof,x,storefront.bounds.size.y,1);
            }
            var baseline=Add(root,material,lineSprite,0,0,10);baseline.transform.localScale=new Vector3(14,.025f,1);baseline.color=new Color(.6f,.7f,.65f);
            var limit=Add(root,material,lineSprite,0,4.5f,10);limit.transform.localScale=new Vector3(14,.035f,1);limit.color=new Color(1,.15f,.15f);
            var cameraGo=new GameObject("Preview camera"){hideFlags=HideFlags.HideAndDontSave};cameraGo.transform.SetParent(root.transform);
            var camera=cameraGo.AddComponent<Camera>();camera.enabled=false;camera.orthographic=true;camera.orthographicSize=4.4f;camera.aspect=1280f/720;
            camera.transform.position=new Vector3(0,3.4f,-10);camera.cullingMask=1<<31;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.18f,.21f,.2f);
            camera.targetTexture=target;camera.Render();RenderTexture.active=target;
            pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,1280,720),0,0);pixels.Apply();
            Directory.CreateDirectory(folder);File.WriteAllBytes(folder+"/north-height-conflict.png",pixels.EncodeToPNG());
            var m=JObject.Parse(File.ReadAllText("docs/plaza-buildings-slices.json"));var accepted=m["slices"].Where(s=>(string)s["decision"]=="accepted").ToList();
            var heights=accepted.Where(s=>(string)s["state"]=="Before").Select(s=>new JObject{
                ["id"]=(string)s["id"],["role"]=(string)s["role"],
                ["maxPairHeight"]=Math.Max((int)s["height"],(int)accepted.Single(p=>(string)p["id"]==(string)s["pair"])["height"])/48.5f}).ToList();
            var stores=heights.Where(s=>(string)s["role"]=="storefront");var roofs=heights.Where(s=>(string)s["role"]=="roof");
            var report=new JObject{["status"]="decision-required",["northBaseY"]=19.5,["mapTopY"]=24,["availableHeight"]=4.5,
                ["minimumStackHeight"]=stores.Min(s=>(float)s["maxPairHeight"])+roofs.Min(s=>(float)s["maxPairHeight"]),
                ["maximumStackHeight"]=stores.Max(s=>(float)s["maxPairHeight"])+roofs.Max(s=>(float)s["maxPairHeight"]),["pieces"]=new JArray(heights)};
            File.WriteAllText(folder+"/north-height-conflict.json",report.ToString());
            return "Rendered unsaved Before/After stacking preview; "+report.ToString(Newtonsoft.Json.Formatting.None);
        }
        finally
        {
            RenderTexture.active=previous;if(pixels)Object.DestroyImmediate(pixels);Object.DestroyImmediate(root);Object.DestroyImmediate(material);Object.DestroyImmediate(lineSprite);Object.DestroyImmediate(lineTexture);RenderTexture.ReleaseTemporary(target);
            if(scene.isDirty)throw new InvalidOperationException("Preview unexpectedly dirtied scene; do not save");
        }
    }
    static SpriteRenderer Add(GameObject root,Material material,Sprite sprite,float x,float y,int order)
    {
        var go=new GameObject(sprite.name){hideFlags=HideFlags.HideAndDontSave,layer=31};go.transform.SetParent(root.transform);go.transform.localPosition=new Vector3(x,y,0);
        var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.sharedMaterial=material;renderer.sortingOrder=order;return renderer;
    }
}

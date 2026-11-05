using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using UltimaChamada.World;
using UltimaChamada.EditorTools;

public static class PlazaPairAudit
{
    const string Evidence="docs/evidence/plaza-pair-audit/";
    static GameObject Plaza()=>PlazaPresentation.FindOpenScene().GetRootGameObjects().Single(g=>g.name=="Plaza");
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    public static string Inspect()
    {
        Directory.CreateDirectory(Evidence);var plaza=Plaza();var config=JObject.Parse(File.ReadAllText("Assets/Editor/Aurora/PlazaPresentationPairs.json"));
        var pairs=config["pairs"].Select(p=>(before:AssetDatabase.LoadAssetAtPath<Sprite>((string)p["before"]),after:AssetDatabase.LoadAssetAtPath<Sprite>((string)p["after"]))).ToList();
        var decorBound=new Dictionary<SpriteRenderer,(Sprite before,Sprite after)>();
        foreach(var controller in plaza.GetComponentsInChildren<VillageDecorPresentation>(true)){
            var list=new SerializedObject(controller).FindProperty("bindings");for(int i=0;i<list.arraySize;i++){var e=list.GetArrayElementAtIndex(i);var r=e.FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer;var b=e.FindPropertyRelative("before").objectReferenceValue as Sprite;var a=e.FindPropertyRelative("after").objectReferenceValue as Sprite;if(r&&b&&a){decorBound[r]=(b,a);pairs.Add((b,a));}}
        }
        var runtime=new Dictionary<SpriteRenderer,(Sprite before,Sprite after)>();var presentation=plaza.GetComponentInChildren<PlazaNarrativePresentation>(true);var array=new SerializedObject(presentation).FindProperty("sprites");
        for(int i=0;i<array.arraySize;i++){var e=array.GetArrayElementAtIndex(i);var r=e.FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer;var b=e.FindPropertyRelative("before").objectReferenceValue as Sprite;var a=e.FindPropertyRelative("after").objectReferenceValue as Sprite;if(r&&b&&a){runtime[r]=(b,a);pairs.Add((b,a));}}
        pairs=pairs.Distinct().ToList();bool after=PlazaPresentation.GetState(plaza.scene)=="After";var rows=new JArray();
        foreach(var group in plaza.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.sprite&&r.enabled&&r.gameObject.activeInHierarchy).GroupBy(r=>r.sprite).OrderBy(g=>AssetDatabase.GetAssetPath(g.Key))){
            var sprite=group.Key;var matches=pairs.Where(p=>p.before==sprite||p.after==sprite).Distinct().ToArray();string path=AssetDatabase.GetAssetPath(sprite);string other=path.Contains("/Before/")?path.Replace("/Before/","/After/"):path.Contains("/After/")?path.Replace("/After/","/Before/"):path.Contains("Before")?path.Replace("Before","After"):path.Contains("After")?path.Replace("After","Before"):null;bool counterpart=other!=null&&AssetDatabase.LoadAssetAtPath<Sprite>(other);
            rows.Add(new JObject{["asset"]=path,["sprite"]=sprite.name,["count"]=group.Count(),["pairs"]=matches.Length,["counterpartExists"]=counterpart,["counterpart"]=counterpart?other:null,["runtimeUnbound"]=new JArray(group.Where(r=>!runtime.ContainsKey(r)&&!decorBound.ContainsKey(r)).Select(r=>PathOf(r.transform))),["wrongState"]=new JArray(group.Where(r=>matches.Length==1&&r.sprite!=(after?matches[0].after:matches[0].before)).Select(r=>PathOf(r.transform)))});
        }
        var tiles=new JArray();foreach(var map in plaza.GetComponentsInChildren<Tilemap>(true))foreach(var tile in map.GetUsedTilesCount()>0?Used(map):Array.Empty<TileBase>()){
            string path=AssetDatabase.GetAssetPath(tile);if(!path.Contains("/Before/")&&!path.Contains("/After/"))continue;string other=path.Contains("/Before/")?path.Replace("/Before/","/After/"):path.Replace("/After/","/Before/");if(!AssetDatabase.LoadAssetAtPath<TileBase>(other)||path.Contains(after?"/Before/":"/After/"))tiles.Add(new JObject{["map"]=map.name,["asset"]=path,["counterpartExists"]=AssetDatabase.LoadAssetAtPath<TileBase>(other)!=null});
        }
        var result=new JObject{["preview"]=after?"After":"Before",["runtimeBindings"]=runtime.Count,["decorBindings"]=decorBound.Count,["families"]=rows,["tileProblems"]=tiles};File.WriteAllText(Evidence+"inventory.json",result.ToString());
        return new JObject{["preview"]=result["preview"],["runtimeBindings"]=runtime.Count,["decorBindings"]=decorBound.Count,["problems"]=new JArray(rows.Where(r=>(int)r["pairs"]==0||r["wrongState"].Any()||((int)r["pairs"]>0&&r["runtimeUnbound"].Any()))),["tileProblems"]=tiles}.ToString(Formatting.None);
    }
    static TileBase[] Used(Tilemap map){var tiles=new TileBase[map.GetUsedTilesCount()];map.GetUsedTilesNonAlloc(tiles);return tiles;}
    public static string Repair()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Exit Play first");var plaza=Plaza();Directory.CreateDirectory(Evidence);Inspect();File.Copy(Evidence+"inventory.json",Evidence+"inventory-before-repair.json",true);
        var config=JObject.Parse(File.ReadAllText("Assets/Editor/Aurora/PlazaPresentationPairs.json"));var pairs=config["pairs"].Select(p=>(b:AssetDatabase.LoadAssetAtPath<Sprite>((string)p["before"]),a:AssetDatabase.LoadAssetAtPath<Sprite>((string)p["after"]))).ToList();
        var world=plaza.GetComponentInChildren<PlazaNarrativePresentation>(true);var wd=new SerializedObject(world);var sprites=wd.FindProperty("sprites");var controller=plaza.GetComponentInChildren<VillageDecorPresentation>(true);var dd=new SerializedObject(controller);var decor=dd.FindProperty("bindings");var bound=new HashSet<SpriteRenderer>();var invalid=new JArray();
        foreach(var array in new[]{sprites,decor})for(int i=0;i<array.arraySize;i++){
            var item=array.GetArrayElementAtIndex(i);var r=item.FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer;var b=item.FindPropertyRelative("before").objectReferenceValue as Sprite;var a=item.FindPropertyRelative("after").objectReferenceValue as Sprite;
            if(r&&b&&a){bound.Add(r);pairs.Add((b,a));}else invalid.Add(new JObject{["array"]=array.propertyPath,["index"]=i,["renderer"]=r?PathOf(r.transform):null,["before"]=b?b.name:null,["after"]=a?a.name:null});
        }
        pairs=pairs.Where(p=>p.b&&p.a).Distinct().ToList();var repaired=new JArray();var beforeTransforms=plaza.GetComponentsInChildren<Transform>(true).ToDictionary(t=>t,t=>t.localPosition.ToString("R")+t.localRotation.ToString("R")+t.localScale.ToString("R"));
        foreach(var renderer in plaza.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.enabled&&r.gameObject.activeInHierarchy&&r.sprite&&!bound.Contains(r))){
            var options=pairs.Where(p=>p.b==renderer.sprite||p.a==renderer.sprite).ToArray();if(options.Length!=1)continue;var pair=options[0];var light=renderer.GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>(true);var array=light?decor:sprites;int index=array.arraySize;array.InsertArrayElementAtIndex(index);var entry=array.GetArrayElementAtIndex(index);
            entry.FindPropertyRelative("renderer").objectReferenceValue=renderer;entry.FindPropertyRelative("before").objectReferenceValue=pair.b;entry.FindPropertyRelative("after").objectReferenceValue=pair.a;if(light)entry.FindPropertyRelative("light").objectReferenceValue=light;
            repaired.Add(new JObject{["path"]=PathOf(renderer.transform),["before"]=AssetDatabase.GetAssetPath(pair.b),["after"]=AssetDatabase.GetAssetPath(pair.a),["lightBound"]=light!=null});
        }
        // Empty renderer slots left by deleted scene objects carry no behavior; preserve real bindings.
        int removed=0;foreach(var array in new[]{sprites,decor})for(int i=array.arraySize-1;i>=0;i--)if(!array.GetArrayElementAtIndex(i).FindPropertyRelative("renderer").objectReferenceValue){array.DeleteArrayElementAtIndex(i);removed++;}
        wd.ApplyModifiedProperties();dd.ApplyModifiedProperties();controller.RefreshPresentation();
        if(beforeTransforms.Any(p=>!p.Key||p.Value!=p.Key.localPosition.ToString("R")+p.Key.localRotation.ToString("R")+p.Key.localScale.ToString("R")))throw new InvalidOperationException("Transform changed");
        EditorSceneManager.MarkSceneDirty(plaza.scene);EditorSceneManager.SaveScene(plaza.scene);var report=new JObject{["repaired"]=repaired,["count"]=repaired.Count,["removedEmptyRendererSlots"]=removed,["previousInvalidBindings"]=invalid,["transformsPreserved"]=true};File.WriteAllText(Evidence+"repair.json",report.ToString());Inspect();return report.ToString(Formatting.None);
    }
    static void Capture(string path,Vector2 center,float size,int width,int height)
    {
        var source=Plaza().transform.Find("PlazaCamera").GetComponent<Camera>();var go=new GameObject("Pair comparison camera"){hideFlags=HideFlags.HideAndDontSave};var camera=go.AddComponent<Camera>();camera.CopyFrom(source);camera.enabled=false;camera.transform.position=new Vector3(center.x,center.y,source.transform.position.z);camera.orthographicSize=size;camera.aspect=(float)width/height;
        var rt=RenderTexture.GetTemporary(width,height,24);var prior=RenderTexture.active;Texture2D image=null;
        try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());}
        finally{camera.targetTexture=null;RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);if(image)UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(go);}
    }
    public static string VisualComparison()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Editor preview only");var scene=Plaza().scene;string initial=PlazaPresentation.GetState(scene);var views=new[]{(name:"map",center:Vector2.zero,size:24.5f,w:2048,h:1536),(name:"west",center:new Vector2(-21f,3f),size:6f,w:960,h:720),(name:"east",center:new Vector2(24f,-3f),size:8f,w:960,h:720)};
        var states=new JArray();
        try{foreach(bool after in new[]{false,true}){
            PlazaPresentation.Apply(scene,after);foreach(var effect in Plaza().GetComponentsInChildren<BlueButterflyFlight>(true))effect.RefreshPresentation();Inspect();var inventory=JObject.Parse(File.ReadAllText(Evidence+"inventory.json"));File.Copy(Evidence+"inventory.json",Evidence+(after?"inventory-after.json":"inventory-before.json"),true);
            states.Add(new JObject{["state"]=after?"After":"Before",["wrongSprites"]=inventory["families"].Sum(r=>r["wrongState"].Count()),["pairedUnbound"]=inventory["families"].Where(r=>(int)r["pairs"]>0).Sum(r=>r["runtimeUnbound"].Count()),["tileProblems"]=inventory["tileProblems"].Count()});
            foreach(var view in views)Capture(Evidence+view.name+(after?"-after.png":"-before.png"),view.center,view.size,view.w,view.h);
        }}finally{PlazaPresentation.Apply(scene,initial=="After");foreach(var effect in Plaza().GetComponentsInChildren<BlueButterflyFlight>(true))effect.RefreshPresentation();EditorSceneManager.SaveScene(scene);}
        File.WriteAllText(Evidence+"visual-comparison.json",states.ToString());return states.ToString(Formatting.None);
    }
}

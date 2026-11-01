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
using Object = UnityEngine.Object;

// Local Editor authoring only; never rebuilds buildings, terrain or colliders.
public static class PlazaRestoredFauna
{
    const string Art="Assets/Art/Environment/Plaza/Vegetation/";
    const string Fauna="Assets/Art/Environment/Plaza/Fauna";
    const string Evidence="docs/evidence/plaza-restored-fauna/";
    static GameObject Plaza()=>PlazaPresentation.FindOpenScene().GetRootGameObjects().Single(g=>g.name=="Plaza");
    static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
    static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
    static string PhysicsJson(Collider2D collider)
    {
        var json=JObject.Parse(EditorJsonUtility.ToJson(collider));
        // With Auto Tiling disabled, Unity refreshes this sprite cache without changing physics.
        foreach(var value in json.Properties().Select(p=>p.Value).OfType<JObject>())
            if((bool?)value["m_AutoTiling"]==false)value.Remove("m_SpriteTilingProperty");
        return json.ToString(Formatting.None);
    }
    static void Set(Object obj,string field,Object value){var d=new SerializedObject(obj);d.FindProperty(field).objectReferenceValue=value;d.ApplyModifiedProperties();if(PrefabUtility.IsPartOfPrefabInstance(obj))PrefabUtility.RecordPrefabInstancePropertyModifications(obj);}
    static Rect Ink(Texture2D t)
    {
        var pixels=t.GetPixels32();int minX=t.width,minY=t.height,maxX=0,maxY=0;
        for(int y=0;y<t.height;y++)for(int x=0;x<t.width;x++)if(pixels[y*t.width+x].a>100){minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);}
        return new Rect(minX,minY,maxX-minX+1,maxY-minY+1);
    }
    static Texture2D Read(string path){var t=new Texture2D(2,2);t.LoadImage(File.ReadAllBytes(path));return t;}
    static Sprite ImportUrn()
    {
        string path=Art+"PlazaFlowerUrnAfter.png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var before=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"PlazaDryUrnBefore.png");var input=Read(path);var old=Read(AssetDatabase.GetAssetPath(before));
        try {
            var from=Ink(old);var to=Ink(input);var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
            importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=256;importer.textureCompression=TextureImporterCompression.Uncompressed;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spriteMeshType=SpriteMeshType.FullRect;
            float ratio=to.width/from.width;
            settings.spritePivot=new Vector2((to.center.x)/input.width,(to.yMin+(before.pivot.y-from.yMin)*ratio)/input.height);
            importer.SetTextureSettings(settings);importer.SaveAndReimport();
            // Unity scales runtime PPU together with maxTextureSize; author in source pixels.
            importer.spritePixelsPerUnit=before.pixelsPerUnit*ratio;importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        } finally {Object.DestroyImmediate(input);Object.DestroyImmediate(old);}
    }
    static Sprite ImportPlanter()
    {
        const string path=Art+"PlazaFlowerPlanterAfter.png";
        if(!File.Exists(path))File.Copy("Assets/Art/Environment/Plaza/VillageDressing/After/FlowerPlanter.png",path);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var before=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"PlazaDryPlanterBefore.png");
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
        importer.spritePixelsPerUnit=before.pixelsPerUnit;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=before.pivot/before.rect.size;importer.SetTextureSettings(settings);importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static Mesh Shape(string name, bool wing)
    {
        string path=Fauna+"/"+name+".asset";var found=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(found)return found;
        var vertices=new List<Vector3>();var colors=new List<Color>();var indices=new List<int>();
        void Polygon(Vector2[] points,Color color,float scale=1f){int start=vertices.Count;foreach(var point in points){vertices.Add((Vector3)(point*scale));colors.Add(color);}for(int i=1;i<points.Length-1;i++){indices.Add(start);indices.Add(start+i);indices.Add(start+i+1);}}
        var dark=new Color(.04f,.11f,.25f);var blue=new Color(.12f,.48f,1f);var pale=new Color(.38f,.84f,1f);
        if(wing){
            var upper=new[]{Vector2.zero,new Vector2(.03f,.12f),new Vector2(.12f,.16f),new Vector2(.19f,.12f),new Vector2(.17f,.02f),new Vector2(.08f,-.015f)};
            var lower=new[]{Vector2.zero,new Vector2(.09f,.005f),new Vector2(.14f,-.045f),new Vector2(.11f,-.115f),new Vector2(.045f,-.13f)};
            Polygon(upper,dark);Polygon(lower,dark);Polygon(upper,blue,.82f);Polygon(lower,blue,.8f);
            Polygon(new[]{new Vector2(.055f,.04f),new Vector2(.09f,.105f),new Vector2(.13f,.095f),new Vector2(.11f,.04f)},pale);
        }else{
            Polygon(new[]{new Vector2(-.017f,-.1f),new Vector2(.017f,-.1f),new Vector2(.02f,.1f),new Vector2(-.02f,.1f)},dark);
        }
        var mesh=new Mesh{name=name};mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);return mesh;
    }
    static Transform Part(Transform parent,string name,Mesh mesh,Material material)
    {
        var node=new GameObject(name);node.transform.SetParent(parent,false);node.AddComponent<MeshFilter>().sharedMesh=mesh;node.AddComponent<MeshRenderer>().sharedMaterial=material;return node.transform;
    }
    public static string Apply()
    {
        Require(!Application.isPlaying,"Edit Mode required");var plaza=Plaza();var scene=plaza.scene;Directory.CreateDirectory(Evidence);
        // Snapshots also cover the user's current roof geometry.
        var positions=plaza.GetComponentsInChildren<Transform>(true).ToDictionary(t=>t,t=>t.localPosition.ToString("R")+t.localRotation.ToString("R")+t.localScale.ToString("R"));
        var colliders=plaza.GetComponentsInChildren<Collider2D>(true).ToDictionary(c=>c,c=>PhysicsJson(c));
        var roofs=plaza.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.name.StartsWith("Roof")).ToDictionary(r=>r,r=>EditorJsonUtility.ToJson(r));
        string initial=PlazaPresentation.GetState(scene);var urn=ImportUrn();var planter=ImportPlanter();
        var pairs=new[]{(AssetDatabase.LoadAssetAtPath<Sprite>(Art+"PlazaDryUrnBefore.png"),urn),(AssetDatabase.LoadAssetAtPath<Sprite>(Art+"PlazaDryPlanterBefore.png"),planter)};
        const string configPath="Assets/Editor/Aurora/PlazaPresentationPairs.json";var config=JObject.Parse(File.ReadAllText(configPath));var list=(JArray)config["pairs"];
        foreach(var pair in pairs)if(!list.Any(p=>(string)p["before"]==AssetDatabase.GetAssetPath(pair.Item1)))list.Add(new JObject{["before"]=AssetDatabase.GetAssetPath(pair.Item1),["after"]=AssetDatabase.GetAssetPath(pair.Item2)});
        File.WriteAllText(configPath,config.ToString());AssetDatabase.ImportAsset(configPath,ImportAssetOptions.ForceSynchronousImport);
        var presentation=plaza.GetComponentInChildren<PlazaNarrativePresentation>(true);Require(presentation,"Narrative presentation absent");var data=new SerializedObject(presentation);var bindings=data.FindProperty("sprites");int pots=0;
        foreach(var renderer in plaza.GetComponentsInChildren<SpriteRenderer>(true)){
            var match=Array.FindIndex(pairs,p=>renderer.sprite==p.Item1||renderer.sprite==p.Item2);if(match<0)continue;pots++;var pair=pairs[match];
            int i;for(i=0;i<bindings.arraySize;i++)if(bindings.GetArrayElementAtIndex(i).FindPropertyRelative("renderer").objectReferenceValue==renderer)break;
            if(i==bindings.arraySize)bindings.InsertArrayElementAtIndex(i);var entry=bindings.GetArrayElementAtIndex(i);entry.FindPropertyRelative("renderer").objectReferenceValue=renderer;entry.FindPropertyRelative("before").objectReferenceValue=pair.Item1;entry.FindPropertyRelative("after").objectReferenceValue=pair.Item2;
            renderer.sprite=initial=="After"?pair.Item2:pair.Item1;if(PrefabUtility.IsPartOfPrefabInstance(renderer))PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
        }data.ApplyModifiedProperties();
        var trees=plaza.GetComponentsInChildren<TreeBreezeEffect>(true);foreach(var tree in trees){var d=new SerializedObject(tree);d.FindProperty("beforeDisplacement").floatValue=.06f;d.FindProperty("afterDisplacement").floatValue=.09f;d.ApplyModifiedProperties();tree.RefreshPresentation();}
        if(!AssetDatabase.IsValidFolder(Fauna))AssetDatabase.CreateFolder("Assets/Art/Environment/Plaza","Fauna");
        const string matPath=Fauna+"/BlueButterfly.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(matPath);if(!material){material=new Material(Shader.Find("UltimaChamada/Environment/ButterflyInk"));AssetDatabase.CreateAsset(material,matPath);}
        Require(!ShaderUtil.ShaderHasError(material.shader),"Butterfly shader failed");var wing=Shape("BlueButterflyWing",true);var body=Shape("BlueButterflyBody",false);
        var source=plaza.transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>();var fountainAfter=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png");var camera=plaza.transform.Find("PlazaCamera").GetComponent<Camera>();
        var fauna=plaza.transform.Find("RestoredButterflies");if(!fauna){fauna=new GameObject("RestoredButterflies").transform;fauna.SetParent(plaza.transform,false);}
        var centers=new[]{new Vector2(-22f,1.5f),new Vector2(25.5f,-1.8f),new Vector2(-4f,2.5f),new Vector2(5f,-4f)};
        for(int group=0;group<centers.Length;group++){
            var node=fauna.Find("Garden"+group);if(node)continue;node=new GameObject("Garden"+group).transform;node.SetParent(fauna,false);node.localPosition=centers[group];
            var entries=new List<BlueButterflyFlight.Butterfly>();
            for(int i=0;i<3;i++){
                var pivot=new GameObject("Butterfly"+i).transform;pivot.SetParent(node,false);var left=Part(pivot,"LeftWing",wing,material);left.localRotation=Quaternion.Euler(0,180,0);var right=Part(pivot,"RightWing",wing,material);Part(pivot,"Body",body,material);
                entries.Add(new BlueButterflyFlight.Butterfly{body=pivot,leftWing=left,rightWing=right,home=new Vector3((i-1)*.7f,(i%2)*.45f,0),phase=group*1.9f+i*2.39f});
            }
            var effect=node.gameObject.AddComponent<BlueButterflyFlight>();Set(effect,"sourceRenderer",source);Set(effect,"afterSprite",fountainAfter);Set(effect,"viewCamera",camera);var d=new SerializedObject(effect);var array=d.FindProperty("butterflies");array.arraySize=entries.Count;
            for(int i=0;i<entries.Count;i++){var e=array.GetArrayElementAtIndex(i);e.FindPropertyRelative("body").objectReferenceValue=entries[i].body;e.FindPropertyRelative("leftWing").objectReferenceValue=entries[i].leftWing;e.FindPropertyRelative("rightWing").objectReferenceValue=entries[i].rightWing;e.FindPropertyRelative("home").vector3Value=entries[i].home;e.FindPropertyRelative("phase").floatValue=entries[i].phase;}
            var renderers=node.GetComponentsInChildren<MeshRenderer>(true);array=d.FindProperty("renderers");array.arraySize=renderers.Length;for(int i=0;i<renderers.Length;i++)array.GetArrayElementAtIndex(i).objectReferenceValue=renderers[i];d.ApplyModifiedProperties();effect.RefreshPresentation();
        }
        Require(positions.All(p=>p.Key&&p.Value==p.Key.localPosition.ToString("R")+p.Key.localRotation.ToString("R")+p.Key.localScale.ToString("R")),"Existing transform changed");
        Require(colliders.All(p=>p.Key&&p.Value==PhysicsJson(p.Key)),"Existing collider changed");Require(roofs.All(p=>p.Key&&p.Value==EditorJsonUtility.ToJson(p.Key)),"User roof changed");
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);Require(EditorSceneManager.SaveScene(scene),"Save failed");
        var report=new{trees=trees.Length,pots,groups=4,butterflies=12,existingTransformsPreserved=true,collidersPreserved=true,userRoofsPreserved=true,preview=initial};File.WriteAllText(Evidence+"authoring.json",JsonConvert.SerializeObject(report,Formatting.Indented));return JsonConvert.SerializeObject(report);
    }
    static Texture2D Capture(string path,Vector2 center,float size,int width=640,int height=480)
    {
        var source=Plaza().transform.Find("PlazaCamera").GetComponent<Camera>();var node=new GameObject("Fauna evidence camera"){hideFlags=HideFlags.HideAndDontSave};var camera=node.AddComponent<Camera>();camera.CopyFrom(source);camera.enabled=false;camera.transform.position=new Vector3(center.x,center.y,source.transform.position.z);camera.orthographicSize=size;camera.aspect=(float)width/height;
        var texture=RenderTexture.GetTemporary(width,height,24);var prior=RenderTexture.active;
        try{camera.targetTexture=texture;camera.Render();RenderTexture.active=texture;var pixels=new Texture2D(width,height,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,width,height),0,0);pixels.Apply();File.WriteAllBytes(path,pixels.EncodeToPNG());return pixels;}
        finally{camera.targetTexture=null;RenderTexture.active=prior;RenderTexture.ReleaseTemporary(texture);Object.DestroyImmediate(node);}
    }
    public static string CheckEditorStates()
    {
        Require(!Application.isPlaying,"Edit Mode required");var scene=Plaza().scene;var initial=PlazaPresentation.GetState(scene);var groups=Plaza().GetComponentsInChildren<BlueButterflyFlight>(true);var pots=Plaza().GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.sprite&&(r.sprite.name.StartsWith("PlazaDryUrn")||r.sprite.name.StartsWith("PlazaFlowerUrn")||r.sprite.name.StartsWith("PlazaDryPlanter")||r.sprite.name.StartsWith("PlazaFlowerPlanter"))).ToArray();Require(pots.Length==9,"Expected nine paired pots");
        var report=new JArray();
        try{foreach(bool after in new[]{false,true,false}){
            PlazaPresentation.Apply(scene,after);foreach(var group in groups)group.RefreshPresentation();
            Require(pots.All(r=>r.sprite.name.Contains(after?"Flower":"Dry")),"Pot did not switch");Require(groups.SelectMany(g=>g.GetComponentsInChildren<MeshRenderer>(true)).All(r=>r.enabled==after),"Butterflies not exclusive to After");
            report.Add(new JObject{["after"]=after,["pots"]=pots.Length,["visibleButterflyRenderers"]=groups.SelectMany(g=>g.GetComponentsInChildren<MeshRenderer>(true)).Count(r=>r.enabled)});
            if(after||report.Count==1){var urn=pots.First(r=>r.sprite.name.Contains("Urn"));Object.DestroyImmediate(Capture(Evidence+(after?"urn-after.png":"urn-before.png"),(Vector2)urn.bounds.center,1.2f,400,400));}
        }}finally{PlazaPresentation.Apply(scene,initial=="After");foreach(var group in groups)group.RefreshPresentation();EditorSceneManager.SaveScene(scene);}
        File.WriteAllText(Evidence+"editor-states.json",report.ToString());return report.ToString(Formatting.None);
    }
    public static string ObserveMotion()
    {
        Require(Application.isPlaying,"Play Mode required");Application.runInBackground=true;var plaza=Plaza();var groups=plaza.GetComponentsInChildren<BlueButterflyFlight>();Require(groups.Length==4,"Missing butterfly groups");var group=groups.OrderBy(g=>Vector2.Distance(g.transform.position,new Vector2(-22f,1.5f))).First();
        var fountain=plaza.transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>();var original=fountain.sprite;Require(original.name.Contains("After"),"Recover memory first");
        var tree=plaza.GetComponentsInChildren<TreeBreezeEffect>().OrderBy(t=>Vector2.Distance(t.transform.position,group.transform.position)).First();var renderer=tree.GetComponent<SpriteRenderer>();
        var all=Object.FindObjectsByType<Renderer>();var flags=all.ToDictionary(r=>r,r=>r.forceRenderingOff);var observations=new JArray();int count=0;double next=EditorApplication.timeSinceStartup;Color32[] first=null;int changed=0,lowerChanged=0;var positions=new List<string>();
        EditorApplication.CallbackFunction tick=null;tick=()=>{
            if(!Application.isPlaying){EditorApplication.update-=tick;return;}if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.18;
            try{
                var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block);var butterfly=group.transform.GetChild(0);positions.Add(butterfly.localPosition.ToString("R"));
                observations.Add(new JObject{["frame"]=Time.frameCount,["time"]=Time.time,["windTime"]=block.GetFloat("_BreezeTime"),["windUv"]=block.GetFloat("_BreezeUv"),["butterflyPosition"]=butterfly.localPosition.ToString("R"),["wingScale"]=butterfly.GetChild(0).localScale.x,["visibleRenderers"]=group.GetComponentsInChildren<MeshRenderer>().Count(r=>r.enabled)});
                Object.DestroyImmediate(Capture(Evidence+"garden-motion-"+count.ToString("00")+".png",new Vector2(-22,2.5f),3.2f));
                try{foreach(var r in all)if(r&&r!=renderer)r.forceRenderingOff=true;var image=Capture(Evidence+"tree-motion-"+count.ToString("00")+".png",renderer.bounds.center,renderer.bounds.size.y*.55f,384,512);var pixels=image.GetPixels32();Object.DestroyImmediate(image);
                    if(first==null)first=pixels;else for(int i=0;i<pixels.Length;i++){int delta=Math.Abs(pixels[i].r-first[i].r)+Math.Abs(pixels[i].g-first[i].g)+Math.Abs(pixels[i].b-first[i].b);if(delta>15){changed++;if(i/384<512*.35f)lowerChanged++;}}
                }finally{foreach(var r in flags)if(r.Key)r.Key.forceRenderingOff=r.Value;}
                if(++count<8)return;EditorApplication.update-=tick;
                Require(observations.Select(o=>(int)o["frame"]).Distinct().Count()>1&&positions.Distinct().Count()>1,"Real movement did not advance");Require(observations.Select(o=>(float)o["windTime"]).Distinct().Count()>1&&changed>0,"Tree rendered motion absent");Require(lowerChanged==0,"Lower tree base moved");
                fountain.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainBefore.png");foreach(var g in groups)g.RefreshPresentation();Require(groups.SelectMany(g=>g.GetComponentsInChildren<MeshRenderer>()).All(r=>!r.enabled),"Before butterflies remained visible");fountain.sprite=original;foreach(var g in groups)g.RefreshPresentation();group.enabled=false;Require(group.GetComponentsInChildren<MeshRenderer>().All(r=>!r.enabled),"Disable did not hide butterflies");group.enabled=true;
                var report=new JObject{["samples"]=observations,["treeChangedPixelsAcrossSamples"]=changed,["lowerTreeChangedPixels"]=lowerChanged,["beforeAndDisableHide"]=true};File.WriteAllText(Evidence+"motion.json",report.ToString());
            }catch(Exception error){EditorApplication.update-=tick;foreach(var r in flags)if(r.Key)r.Key.forceRenderingOff=r.Value;if(fountain)fountain.sprite=original;File.WriteAllText(Evidence+"motion-error.txt",error.ToString());}
        };EditorApplication.update+=tick;return "Capturing eight advancing Play frames of the garden and isolated tree.";
    }
}

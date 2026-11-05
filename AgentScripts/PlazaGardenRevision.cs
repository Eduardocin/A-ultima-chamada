using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UltimaChamada.World;
using UltimaChamada.EditorTools;
using UltimaChamada.Investigation;

// Editor-only authoring and focused verification for JAR-01..04; not a runtime dependency.
public static class PlazaGardenRevision
{
    const string Evidence = "docs/evidence/plaza-garden-revision/";
    const string BeforeHouse = "Assets/Art/Environment/Plaza/LevelDesign/LDMarketStall.png";
    const string AfterHouse = "Assets/Art/Environment/Plaza/LevelDesign/LDMarketStallAfter.png";
    const string Config = "Assets/Editor/Aurora/PlazaPresentationPairs.json";
    static Scene Scene() => SceneManager.GetSceneByPath(PlazaPresentation.ScenePath);
    static GameObject Plaza() => Scene().GetRootGameObjects().Single(g => g.name == "Plaza");
    static Tilemap Ground() => Plaza().transform.Find("Grid/TerrainV2Ground").GetComponent<Tilemap>();
    static void Require(bool ok,string message) { if (!ok) throw new InvalidOperationException(message); }
    static IEnumerable<Vector3Int> Cells(Tilemap map) { foreach(var p in map.cellBounds.allPositionsWithin) yield return p; }
    static object Layout() => Plaza().GetComponentsInChildren<Transform>(true).Where(t=>!PathOf(t).Contains("/RequestedGardens")).Select(t=>new {
        path=PathOf(t),position=t.localPosition.ToString("R"),rotation=t.localRotation.ToString("R"),scale=t.localScale.ToString("R"),
        colliders=t.GetComponents<Collider2D>().Select(c=>EditorJsonUtility.ToJson(c)).ToArray() }).ToArray();
    // The existing presentation panel renames this marker when toggling states.
    static string NormalizeLayout(string json)
    {
        var records=JArray.Parse(json.Replace("Plaza/AuroraTerrainV2Revision/Presentation_Before","Plaza/AuroraTerrainV2Revision/Presentation_After"));
        foreach(var record in records) foreach(var value in record["colliders"].ToArray()) {
            var collider=JObject.Parse((string)value);
            // Unity refreshes this renderer-size cache after a sprite swap; retain all physical collider settings.
            foreach(var content in collider.Properties().Select(p=>p.Value).OfType<JObject>())content.Remove("m_SpriteTilingProperty");
            value.Replace(collider.ToString(Formatting.None));
        }
        return records.ToString(Formatting.None);
    }
    static string LayoutJson() => NormalizeLayout(JsonConvert.SerializeObject(Layout()));
    static string OriginalLayout() => NormalizeLayout(File.ReadAllText(Evidence+"original-layout.json"));
    static HashSet<Vector3Int> GardenCells()
    {
        var cells = new HashSet<Vector3Int>();
        // Tree garden: rounded 5x5 footprint. West garden: below the bench, clear of Caio/photo.
        foreach(var rect in new[]{new RectInt(24,-3,5,5),new RectInt(-27,-3,7,6)})
        for(int x=rect.xMin;x<rect.xMax;x++) for(int y=rect.yMin;y<rect.yMax;y++)
            if(!((x==rect.xMin||x==rect.xMax-1)&&(y==rect.yMin||y==rect.yMax-1))) cells.Add(new Vector3Int(x,y,0));
        return cells;
    }
    static Tile LoadTile(string state,string family,int index) => AssetDatabase.LoadAssetAtPath<Tile>("Assets/Tiles/AuroraTerrainV2/"+state+"/"+family+"/"+family+"_"+index.ToString("00")+".asset");
    static void ImportHouse()
    {
        AssetDatabase.ImportAsset(AfterHouse,ImportAssetOptions.ForceSynchronousImport);
        var before=AssetDatabase.LoadAssetAtPath<Sprite>(BeforeHouse); Require(before,"Original house absent");
        var importer=(TextureImporter)AssetImporter.GetAtPath(AfterHouse);
        importer.textureType=TextureImporterType.Sprite; importer.spriteImportMode=SpriteImportMode.Single;
        importer.filterMode=FilterMode.Point; importer.mipmapEnabled=false; importer.alphaIsTransparency=true;
        importer.textureCompression=TextureImporterCompression.Uncompressed; importer.npotScale=TextureImporterNPOTScale.None;
        importer.GetSourceTextureWidthAndHeight(out int sourceWidth,out int sourceHeight);
        // Unity scales sprite PPU along with importer max-size downsampling.
        importer.maxTextureSize=256; importer.spritePixelsPerUnit=sourceWidth/before.bounds.size.x;
        var settings=new TextureImporterSettings(); importer.ReadTextureSettings(settings);
        settings.spriteAlignment=(int)SpriteAlignment.Custom; settings.spritePivot=before.pivot/before.rect.size;
        settings.spriteMeshType=SpriteMeshType.FullRect; importer.SetTextureSettings(settings); importer.SaveAndReimport();
        var after=AssetDatabase.LoadAssetAtPath<Sprite>(AfterHouse);
        Require(after && Mathf.Abs(after.bounds.size.x-before.bounds.size.x)<.02f && Mathf.Abs(after.bounds.size.y-before.bounds.size.y)<.025f,"Restored house footprint mismatch");
    }
    static void AppendBinding(UnityEngine.Object component,string field,Action<SerializedProperty> configure)
    {
        Undo.RecordObject(component,"Bind requested gardens");var so=new SerializedObject(component);var list=so.FindProperty(field);
        list.arraySize++;configure(list.GetArrayElementAtIndex(list.arraySize-1));so.ApplyModifiedProperties();
    }
    static void AddFlowers(Transform parent,VillageDecorPresentation controller,string name,float x,float y)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/VillageDressing/FloweringShrub.prefab"); Require(prefab,"Flower prefab absent");
        var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent); Undo.RegisterCreatedObjectUndo(go,"Add requested garden flowers");
        go.name=name;go.transform.position=new Vector3(x,y,0);go.transform.localScale=Vector3.one*.58f;
        var renderer=go.GetComponent<SpriteRenderer>();
        var before=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/VillageDressing/Before/FloweringShrub.png");
        var after=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/VillageDressing/After/FloweringShrub.png");
        Require(before && after,"Flower pair absent"); renderer.sprite=before;renderer.sortingOrder=WorldDepthOrder.CalculateOrder(y,1);
        AppendBinding(controller,"bindings",p=>{p.FindPropertyRelative("renderer").objectReferenceValue=renderer;p.FindPropertyRelative("before").objectReferenceValue=before;p.FindPropertyRelative("after").objectReferenceValue=after;p.FindPropertyRelative("light").objectReferenceValue=null;});
        PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
    }
    public static string Apply()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode && Scene().isLoaded && !Scene().isDirty,"Loaded saved V2 in Edit Mode required; preserve unsaved edits first");
        var plaza=Plaza();Require(!plaza.transform.Find("Environment/VillageDressing/RequestedGardens"),"Gardens already present; do not duplicate");
        Directory.CreateDirectory(Evidence);Directory.CreateDirectory("Logs/PlazaGardenRevision");
        if(File.Exists("Logs/PlazaGardenRevision/before.unity")) Require(File.ReadAllBytes(PlazaPresentation.ScenePath).SequenceEqual(File.ReadAllBytes("Logs/PlazaGardenRevision/before.unity")),"Existing backup differs; preserved");
        else File.Copy(PlazaPresentation.ScenePath,"Logs/PlazaGardenRevision/before.unity");
        var state=PlazaPresentation.GetState(Scene());var layout=LayoutJson();File.WriteAllText(Evidence+"original-layout.json",layout);
        var ground=Ground();var details=plaza.transform.Find("Grid/TerrainV2Details").GetComponent<Tilemap>();
        var baseline=new JArray(Cells(ground).Where(ground.HasTile).Select(p=>new JObject { ["x"]=p.x,["y"]=p.y,["tile"]=AssetDatabase.GetAssetPath(ground.GetTile(p)),["color"]=ground.GetColor(p).ToString("F8"),["matrix"]=ground.GetTransformMatrix(p).ToString(),["flags"]=(int)ground.GetTileFlags(p) }));
        File.WriteAllText(Evidence+"ground-baseline.json",baseline.ToString());File.WriteAllText(Evidence+"original-state.txt",state);
        ImportHouse();
        var config=JObject.Parse(File.ReadAllText(Config));var pairs=(JArray)config["pairs"];
        Require(!pairs.Any(p=>(string)p["before"]==BeforeHouse),"House pair already exists; inspect before replacing");
        pairs.Add(new JObject { ["before"]=BeforeHouse,["after"]=AfterHouse });File.WriteAllText(Config,config.ToString());AssetDatabase.ImportAsset(Config,ImportAssetOptions.ForceSynchronousImport);
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Add two requested gardens and restore market stall");
        var narrative=plaza.GetComponentInChildren<PlazaNarrativePresentation>(true);
        var house=plaza.transform.Find("Environment/Landscape/TerraceMarketStall").GetComponent<SpriteRenderer>();
        AppendBinding(narrative,"sprites",p=>{p.FindPropertyRelative("renderer").objectReferenceValue=house;p.FindPropertyRelative("before").objectReferenceValue=AssetDatabase.LoadAssetAtPath<Sprite>(BeforeHouse);p.FindPropertyRelative("after").objectReferenceValue=AssetDatabase.LoadAssetAtPath<Sprite>(AfterHouse);});
        var green=new HashSet<Vector3Int>(Cells(ground).Where(p=>ground.GetTile(p)&&AssetDatabase.GetAssetPath(ground.GetTile(p)).Contains("/Grass")));
        var added=GardenCells();green.UnionWith(added);var directions=new[]{Vector3Int.up,Vector3Int.right,Vector3Int.down,Vector3Int.left};
        var affected=new HashSet<Vector3Int>(added);foreach(var p in added)foreach(var d in directions)if(green.Contains(p+d))affected.Add(p+d);
        Undo.RecordObject(ground,"Paint requested garden terrain");Undo.RecordObject(details,"Clear details under gardens");
        foreach(var p in affected){int mask=0;for(int i=0;i<4;i++)if(green.Contains(p+directions[i]))mask|=1<<i;var tile=LoadTile(state,mask==15?"Grass":"GrassOnStoneCurbed",mask==15?Math.Abs(p.x*7+p.y*11)%4:mask);Require(tile&&tile.colliderType==Tile.ColliderType.None,"Garden tile absent/nondecorative");ground.SetTile(p,tile);ground.SetTileFlags(p,TileFlags.None);ground.SetColor(p,Color.white);if(added.Contains(p))details.SetTile(p,null);}
        var data=new SerializedObject(narrative);var existing=data.FindProperty("tiles");var bound=new HashSet<TileBase>();for(int i=0;i<existing.arraySize;i++)bound.Add(existing.GetArrayElementAtIndex(i).FindPropertyRelative("before").objectReferenceValue as TileBase);
        foreach(var tile in affected.Select(ground.GetTile).Distinct()){string path=AssetDatabase.GetAssetPath(tile);var before=AssetDatabase.LoadAssetAtPath<TileBase>(path.Replace("/After/","/Before/"));var after=AssetDatabase.LoadAssetAtPath<TileBase>(path.Replace("/Before/","/After/"));Require(before&&after,"Unpaired garden tile");if(bound.Add(before))AppendBinding(narrative,"tiles",p=>{p.FindPropertyRelative("before").objectReferenceValue=before;p.FindPropertyRelative("after").objectReferenceValue=after;});}
        var controller=plaza.GetComponentsInChildren<VillageDecorPresentation>(true).First(c=>PathOf(c.transform).Contains("VillageDressing"));
        var root=new GameObject("RequestedGardens");Undo.RegisterCreatedObjectUndo(root,"Create requested gardens");root.transform.SetParent(plaza.transform.Find("Environment/VillageDressing"),false);
        AddFlowers(root.transform,controller,"TreeFlowersNW",24.6f,.55f);AddFlowers(root.transform,controller,"TreeFlowersNE",28.1f,.55f);
        AddFlowers(root.transform,controller,"TreeFlowersSW",24.6f,-2.45f);AddFlowers(root.transform,controller,"TreeFlowersSE",28.1f,-2.45f);
        AddFlowers(root.transform,controller,"WestFlowersNW",-26.4f,1.7f);AddFlowers(root.transform,controller,"WestFlowersNE",-21.6f,1.7f);
        AddFlowers(root.transform,controller,"WestFlowersSW",-26.4f,-2.3f);AddFlowers(root.transform,controller,"WestFlowersSE",-21.6f,-2.3f);
        PlazaPresentation.Apply(Scene(),state=="After");Require(LayoutJson()==layout,"Original transforms/colliders changed");
        File.WriteAllText(Evidence+"changed-cells.json",JsonConvert.SerializeObject(affected.Select(p=>new{p.x,p.y})));
        Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(Scene());AssetDatabase.SaveAssets();Require(EditorSceneManager.SaveScene(Scene()),"Save failed");
        return JsonConvert.SerializeObject(new {state,newGardenTiles=added.Count,affectedTiles=affected.Count,newFlowerObjects=8,houseBefore=BeforeHouse,houseAfter=AfterHouse,originalTransformsAndCollidersPreserved=true});
    }
    public static string Capture() { Render("overview",0,0,25.5f,1600,1200);return "Temporary-camera overview captured; saved camera unchanged."; }
    static void Render(string label,float x,float y,float size,int width=800,int height=600)
    {
        var source = GameObject.Find("Plaza/PlazaCamera").GetComponent<Camera>();
        var go = new GameObject("Garden reconnaissance camera") { hideFlags = HideFlags.HideAndDontSave };
        var cam = go.AddComponent<Camera>(); cam.CopyFrom(source); cam.enabled = false;
        cam.orthographicSize = size; cam.aspect = (float)width/height; cam.transform.position = new Vector3(x, y, source.transform.position.z);
        var rt = RenderTexture.GetTemporary(width, height, 24); var previous = RenderTexture.active; Texture2D pixels = null;
        try {
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            pixels = new Texture2D(width,height,TextureFormat.RGB24,false); pixels.ReadPixels(new Rect(0,0,width,height),0,0); pixels.Apply();
            Directory.CreateDirectory("docs/evidence/plaza-garden-revision");
            File.WriteAllBytes(Evidence+label+".png",pixels.EncodeToPNG());
        } finally { cam.targetTexture = null; RenderTexture.active = previous; if(pixels) UnityEngine.Object.DestroyImmediate(pixels); RenderTexture.ReleaseTemporary(rt); UnityEngine.Object.DestroyImmediate(go); }
    }
    public static string VerifyAndCapture()
    {
        Require(!Application.isPlaying && !Scene().isDirty,"Saved Edit Mode scene required");
        var initial=File.ReadAllText(Evidence+"original-state.txt");var added=GardenCells();var ground=Ground();var report=new JObject();
        var house=Plaza().transform.Find("Environment/Landscape/TerraceMarketStall").GetComponent<SpriteRenderer>();
        try {
            foreach(bool after in new[]{false,true,false}){
                PlazaPresentation.Apply(Scene(),after);string state=after?"After":"Before";
                Require(AssetDatabase.GetAssetPath(house.sprite)==(after?AfterHouse:BeforeHouse),"House did not switch to "+state);
                Require(added.All(p=>AssetDatabase.GetAssetPath(ground.GetTile(p)).Contains("/"+state+"/Grass")),"Garden did not switch to "+state);
                Require(LayoutJson()==OriginalLayout(),"Original layout/colliders changed in "+state);
                if(report[state]!=null)continue;
                Render("house-"+state.ToLowerInvariant(),24,-11.8f,4.8f);
                Render("tree-garden-"+state.ToLowerInvariant(),26,-.1f,4.7f);
                Render("west-garden-"+state.ToLowerInvariant(),-23.5f,1.6f,6.2f);
                report[state]=new JObject{["house"]=AssetDatabase.GetAssetPath(house.sprite),["gardenTiles"]=added.Count,["originalLayoutAndCollidersPreserved"]=true};
            }
        } finally { PlazaPresentation.Apply(Scene(),initial=="After");EditorSceneManager.SaveScene(Scene()); }
        int changedOutside=0;
        foreach(var row in JArray.Parse(File.ReadAllText(Evidence+"ground-baseline.json"))){var p=new Vector3Int((int)row["x"],(int)row["y"],0);if(added.Contains(p))continue;
            if(AssetDatabase.GetAssetPath(ground.GetTile(p))!=(string)row["tile"]||ground.GetColor(p).ToString("F8")!=(string)row["color"]||ground.GetTransformMatrix(p).ToString()!=(string)row["matrix"]||(int)ground.GetTileFlags(p)!=(int)row["flags"])changedOutside++;
        }
        Require(changedOutside==0,"External terrain changed");
        var narrative=new SerializedObject(Plaza().GetComponentInChildren<PlazaNarrativePresentation>(true));var pairs=narrative.FindProperty("tiles");var paired=new HashSet<TileBase>();
        for(int i=0;i<pairs.arraySize;i++){var p=pairs.GetArrayElementAtIndex(i);Require(p.FindPropertyRelative("before").objectReferenceValue&&p.FindPropertyRelative("after").objectReferenceValue,"Missing runtime tile pair");paired.Add(p.FindPropertyRelative("before").objectReferenceValue as TileBase);paired.Add(p.FindPropertyRelative("after").objectReferenceValue as TileBase);}
        Require(added.All(p=>paired.Contains(ground.GetTile(p))),"New terrain missing runtime bindings");
        var root=Plaza().transform.Find("Environment/VillageDressing/RequestedGardens");Require(root.GetComponentsInChildren<Collider2D>(true).Length==0,"New garden collision introduced");
        var missing=Plaza().GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));Require(missing==0,"Missing scripts");
        report["outsideTilesChanged"]=changedOutside;report["missingScripts"]=missing;report["newColliders"]=0;report["runtimeTilePairsValid"]=true;report["savedPreview"]=initial;report["sceneDirty"]=Scene().isDirty;
        File.WriteAllText(Evidence+"verification.json",report.ToString());return report.ToString();
    }
    public static string InspectLayoutChanges()
    {
        var original=JArray.Parse(OriginalLayout());
        var initial=PlazaPresentation.GetState(Scene());
        try { PlazaPresentation.Apply(Scene(),false);var now=JArray.Parse(LayoutJson());
            return new JObject { ["removed"]=new JArray(original.Where(o=>!now.Any(n=>(string)n["path"]==(string)o["path"])).Select(o=>o["path"])),
                ["added"]=new JArray(now.Where(n=>!original.Any(o=>(string)n["path"]==(string)o["path"])).Select(n=>n["path"])),
                ["changed"]=new JArray(original.Where(o=>now.Any(n=>(string)n["path"]==(string)o["path"]&&!JToken.DeepEquals(o,n)))) }.ToString();
        } finally { PlazaPresentation.Apply(Scene(),initial=="After");EditorSceneManager.SaveScene(Scene()); }
    }
    public static string ObserveRuntime(bool recover)
    {
        Require(Application.isPlaying,"Play Mode required");Application.runInBackground=true;
        var state=Plaza().GetComponentInChildren<InvestigationState>();var memory=AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Memory_friendship.asset");
        if(recover){foreach(var clue in memory.RequiredClues)state.DiscoverClue(clue);Require(state.TryReconstruct(memory,"caio"),"Memory reconstruction failed");}
        string target=recover?"After":"Before";
        var house=Plaza().transform.Find("Environment/Landscape/TerraceMarketStall").GetComponent<SpriteRenderer>();
        Require(AssetDatabase.GetAssetPath(house.sprite)==(recover?AfterHouse:BeforeHouse),"Runtime house presentation incorrect");
        Require(GardenCells().All(p=>AssetDatabase.GetAssetPath(Ground().GetTile(p)).Contains("/"+target+"/Grass")),"Runtime garden presentation incorrect");
        var flowers=Plaza().transform.Find("Environment/VillageDressing/RequestedGardens").GetComponentsInChildren<SpriteRenderer>();
        Require(flowers.All(r=>AssetDatabase.GetAssetPath(r.sprite).Contains("/"+target+"/")),"Runtime flower presentation incorrect");
        var report=new{frame=Time.frameCount,recovered=state.IsRecovered(memory),house=AssetDatabase.GetAssetPath(house.sprite),gardenTiles=GardenCells().Count,flowers=flowers.Length,allRuntimeBindingsCorrect=true};
        var json=JsonConvert.SerializeObject(report,Formatting.Indented);File.WriteAllText(Evidence+"runtime-"+target.ToLowerInvariant()+".json",json);return json;
    }
    public static string FinalizeHouse()
    {
        Require(!Application.isPlaying,"Exit Play Mode");
        Application.runInBackground=PlayerSettings.runInBackground;
        ImportHouse();
        var house=Plaza().transform.Find("Environment/Landscape/TerraceMarketStall").GetComponent<SpriteRenderer>();
        Require(AssetDatabase.GetAssetPath(house.sprite)==AfterHouse,"After preview expected");
        Require(LayoutJson()==OriginalLayout(),"Original layout changed");
        Render("house-after",24,-11.8f,4.8f);
        AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(Scene());
        return "Corrected opaque house imported; same GUID, dimensions, bindings, transforms and colliders. After preview saved outside Play.";
    }
    static string PathOf(Transform t) => t.parent ? PathOf(t.parent) + "/" + t.name : t.name;
    public static string Inspect()
    {
        var scene = SceneManager.GetSceneByPath("Assets/Scenes/PlazaTerrainV2Prototype.unity");
        if (!scene.isLoaded) throw new InvalidOperationException("Open V2 first.");
        var plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza");
        var renderers = plaza.GetComponentsInChildren<SpriteRenderer>(true);
        var narrative = plaza.GetComponentInChildren<PlazaNarrativePresentation>(true);
        var data = narrative ? new SerializedObject(narrative).FindProperty("sprites") : null;
        var bound = new System.Collections.Generic.HashSet<SpriteRenderer>();
        if (data != null) for (int i = 0; i < data.arraySize; i++)
            bound.Add(data.GetArrayElementAtIndex(i).FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer);
        return JsonConvert.SerializeObject(new { playing = Application.isPlaying, dirty = scene.isDirty,
            landmarks = renderers.Where(r => r.sprite && (r.sprite.name.IndexOf("Stall",StringComparison.OrdinalIgnoreCase)>=0
                || r.sprite.name.IndexOf("House",StringComparison.OrdinalIgnoreCase)>=0
                || r.name.Contains("Tree") || r.name.Contains("Bench"))).Select(r => new { path=PathOf(r.transform),
                sprite=AssetDatabase.GetAssetPath(r.sprite), position=r.transform.position.ToString("R"), paired=bound.Contains(r) }).ToArray() });
    }
}

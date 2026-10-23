using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UltimaChamada.Player;
using UltimaChamada.Camera;
using UltimaChamada.World;
using Object=UnityEngine.Object;

// Editor authoring utility; never included in the player's runtime assembly.
public static class PlazaExplorationSetup
{
    const string ScenePath="Assets/Scenes/PlazaExplorationPrototype.unity";
    const string PrefabPath="Assets/Prefabs/Player/PlazaPlayer.prefab";
    const string PlayerSprite="Assets/Art/Player/PlazaPlayerPlaceholder.png";
    const string Controls="Assets/Settings/FoundationControls.inputactions";
    static JObject Layout()=>JObject.Parse(File.ReadAllText("docs/plaza-exploration-layout.json"));
    static Vector2 V(JToken p)=>new Vector2((float)p["x"],(float)p["y"]);
    static void RequireSafeAuthoring()
    {
        if(GameObject.Find("Plaza/LayoutRevision_LD01"))throw new InvalidOperationException("LD01 revision active; historical authoring refused");
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode before authoring");
        for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)
            throw new InvalidOperationException("Unsaved scene preserved; authoring refused");
    }
    static GameObject Child(string name,Transform parent)
    {var go=new GameObject(name);if(parent)go.transform.SetParent(parent,false);return go;}
    static void Assign(Object obj,string field,Object value)
    {var data=new SerializedObject(obj);data.FindProperty(field).objectReferenceValue=value;data.ApplyModifiedPropertiesWithoutUndo();}
    static void Depth(GameObject go,SpriteRenderer sr,int priority)
    {
        var order=go.AddComponent<WorldDepthOrder>();Assign(order,"feetAnchor",go.transform);Assign(order,"targetRenderer",sr);
        var d=new SerializedObject(order);d.FindProperty("tiePriority").intValue=priority;d.ApplyModifiedPropertiesWithoutUndo();
        sr.sortingOrder=WorldDepthOrder.CalculateOrder(go.transform.position.y,priority);
    }
    public static string CreatePlayerPrefab()
    {
        RequireSafeAuthoring();
        if(File.Exists(PrefabPath)) {ValidatePlayer(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));return "Existing player prefab preserved";}
        Directory.CreateDirectory("Assets/Art/Player");Directory.CreateDirectory("Assets/Prefabs/Player");
        var texture=new Texture2D(24,40,TextureFormat.RGBA32,false);
        try
        {
            for(int y=0;y<40;y++)for(int x=0;x<24;x++)
            {
                bool shape=y>=30 ? x>=9&&x<=16 : y>=15 ? x>=7&&x<=18 : (x>=8&&x<=11)||(x>=14&&x<=17);
                texture.SetPixel(x,y,shape ? new Color(.68f,.88f,.96f,1):Color.clear);
            }
            texture.Apply();var bytes=texture.EncodeToPNG();
            if(File.Exists(PlayerSprite)&&!File.ReadAllBytes(PlayerSprite).SequenceEqual(bytes))throw new IOException("Divergent placeholder preserved");
            if(!File.Exists(PlayerSprite))File.WriteAllBytes(PlayerSprite,bytes);
        }finally{Object.DestroyImmediate(texture);}
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(PlayerSprite);
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
        importer.spritePixelsPerUnit=40;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
        settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=new Vector2(.5f,0);settings.spriteMeshType=SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);importer.SaveAndReimport();
        var references=AssetDatabase.LoadAllAssetsAtPath(Controls).OfType<InputActionReference>().Where(r=>r.action!=null).ToArray();
        foreach(string action in new[]{"Move","Interact","Cancel"})if(!references.Any(r=>r.action.name==action))throw new InvalidOperationException("Missing existing input subasset "+action);
        var go=new GameObject("PlazaPlayer");go.SetActive(false);
        try
        {
            var body=go.AddComponent<Rigidbody2D>();body.gravityScale=0;body.freezeRotation=true;body.interpolation=RigidbodyInterpolation2D.Interpolate;body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
            var collider=go.AddComponent<CapsuleCollider2D>();collider.size=new Vector2(.35f,.30f);collider.offset=new Vector2(0,.15f);collider.direction=CapsuleDirection2D.Horizontal;
            var sr=go.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(PlayerSprite);
            var reader=go.AddComponent<PlayerInputReader>();var movement=go.AddComponent<PlayerMovement>();var router=go.AddComponent<FoundationInputRouter>();
            Assign(reader,"moveAction",references.First(r=>r.action.name=="Move"));Assign(reader,"interactAction",references.First(r=>r.action.name=="Interact"));Assign(reader,"cancelAction",references.First(r=>r.action.name=="Cancel"));
            Assign(router,"inputReader",reader);Assign(router,"movement",movement);
            var data=new SerializedObject(movement);data.FindProperty("speed").floatValue=5;data.ApplyModifiedPropertiesWithoutUndo();
            Depth(go,sr,1);go.SetActive(true);
            var prefab=PrefabUtility.SaveAsPrefabAsset(go,PrefabPath);ValidatePlayer(prefab);
        }finally{Object.DestroyImmediate(go);}
        return "Created local player prefab with existing input references and speed 5";
    }
    static void ValidatePlayer(GameObject go)
    {
        if(!go||!go.GetComponent<Rigidbody2D>()||!go.GetComponent<Collider2D>()||!go.GetComponent<PlayerMovement>()||!go.GetComponent<PlayerInputReader>()||!go.GetComponent<FoundationInputRouter>()||!go.GetComponent<SpriteRenderer>()||!go.GetComponent<SpriteRenderer>().sprite)
            throw new InvalidOperationException("Invalid player prefab");
        if(new SerializedObject(go.GetComponent<PlayerMovement>()).FindProperty("speed").floatValue!=5)throw new InvalidOperationException("Wrong local player speed");
        var data=new SerializedObject(go.GetComponent<PlayerInputReader>());
        foreach(string key in new[]{"moveAction","interactAction","cancelAction"})
        {
            var reference=data.FindProperty(key).objectReferenceValue as InputActionReference;
            if(!reference||reference.action==null||AssetDatabase.GetAssetPath(reference)!=Controls)throw new InvalidOperationException("Missing/wrong player input reference");
        }
        var router=new SerializedObject(go.GetComponent<FoundationInputRouter>());
        if(router.FindProperty("movement").objectReferenceValue!=go.GetComponent<PlayerMovement>()||router.FindProperty("inputReader").objectReferenceValue!=go.GetComponent<PlayerInputReader>())throw new InvalidOperationException("Wrong player router references");
    }
    public static string CreatePrototype()
    {
        RequireSafeAuthoring();
        if(File.Exists(ScenePath))return "Existing scene preserved; open it and run ValidatePrototype";
        var layout=Layout();if((int)layout["width"]!=64||(int)layout["height"]!=48)throw new InvalidOperationException("Layout must remain 64x48");
        CreatePlayerPrefab();
        var tile=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/Environment/Plaza/Terrain/PlazaStoneFloor.asset");
        if(!tile||!tile.sprite)throw new InvalidOperationException("Missing validated ground tile");
        var catalog=(JArray)JObject.Parse(File.ReadAllText("docs/plaza-art-slices.json"))["slices"];
        var kinds=new[]{"fountain","bench","tree","lamp"};var ids=new[]{"PlazaFountainBefore","PlazaBenchBefore","CherryTreeBefore","StreetLampBefore"};
        var sprites=new Sprite[4];for(int i=0;i<4;i++)
        {var entry=catalog.Single(s=>(string)s["id"]==ids[i]);sprites[i]=AssetDatabase.LoadAssetAtPath<Sprite>((string)entry["destination"]);if(!sprites[i])throw new InvalidOperationException("Missing validated sprite "+ids[i]);}
        foreach(var prop in layout["props"])
        {var p=V(prop["position"]);if(!kinds.Contains((string)prop["kind"])||Mathf.Abs(p.x)>29||Mathf.Abs(p.y)>22)throw new InvalidOperationException("Invalid authored prop");}
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Plaza");var grid=Child("Grid",root.transform);grid.AddComponent<Grid>();
        var ground=Child("Ground",grid.transform);var map=ground.AddComponent<Tilemap>();ground.AddComponent<TilemapRenderer>().sortingOrder=-20000;
        PaintGround(map,layout);
        var environment=Child("Environment",root.transform);
        foreach(var prop in layout["props"])
        {
            int index=Array.IndexOf(kinds,(string)prop["kind"]);var go=Child((string)prop["id"],environment.transform);go.transform.position=V(prop["position"]);
            var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprites[index];Depth(go,sr,2);
            var foot=Child(go.name+"Footprint",go.transform);var size=V(prop["size"]);var offset=V(prop["offset"]);
            if(index==1){var c=foot.AddComponent<BoxCollider2D>();c.size=size;c.offset=offset;}
            else
            {
                var c=foot.AddComponent<PolygonCollider2D>();var points=new Vector2[20];
                for(int i=0;i<20;i++){float angle=i*2*Mathf.PI/20;points[i]=offset+new Vector2(Mathf.Cos(angle)*size.x/2,Mathf.Sin(angle)*size.y/2);}c.points=points;
            }
        }
        var limits=Child("Boundaries",root.transform);
        Boundary(limits.transform,"West",new Vector2(-31.5f,0),new Vector2(1,48));Boundary(limits.transform,"East",new Vector2(31.5f,0),new Vector2(1,48));
        Boundary(limits.transform,"South",new Vector2(0,-23.5f),new Vector2(64,1));Boundary(limits.transform,"North",new Vector2(0,23.5f),new Vector2(64,1));
        foreach(var region in layout["regions"])Label((string)region["id"],V(region["position"]),root.transform);
        var player=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));player.transform.SetParent(root.transform);player.transform.position=V(layout["spawn"]);
        var camera=Child("PlazaCamera",root.transform).AddComponent<UnityEngine.Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.orthographicSize=7.5f;
        camera.transform.position=new Vector3(0,-16.5f,-10);camera.backgroundColor=new Color(.055f,.065f,.085f);camera.clearFlags=CameraClearFlags.SolidColor;
        camera.gameObject.AddComponent<AudioListener>();Assign(camera.gameObject.AddComponent<PlazaCameraFollow>(),"target",player.transform);
        Hud(root.transform);
        if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new IOException("Could not save new plaza scene");AssetDatabase.SaveAssets();
        return ValidatePrototype();
    }
    static float DistanceToSegment(Vector2 p,Vector2 a,Vector2 b)
    {var delta=b-a;return Vector2.Distance(p,a+delta*Mathf.Clamp01(Vector2.Dot(p-a,delta)/delta.sqrMagnitude));}
    // Explicit repair/authoring pass for this new scene only; never rebuilds existing objects.
    public static string ApplyGroundAndLayout()
    {
        RequireSafeAuthoring();
        var scene=SceneManager.GetActiveScene();if(scene.path!=ScenePath)throw new InvalidOperationException("Wrong scene");
        var layout=Layout();var map=GameObject.Find("Plaza/Grid/Ground").GetComponent<Tilemap>();
        PaintGround(map,layout);
        foreach(var prop in layout["props"])
        {var go=GameObject.Find("Plaza/Environment/"+(string)prop["id"]);if(!go)throw new InvalidOperationException("Missing authored prop");go.transform.position=V(prop["position"]);}
        EditorUtility.SetDirty(map);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        return ValidatePrototype();
    }
    static void PaintGround(Tilemap map,JObject layout)
    {
        var tile=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/Environment/Plaza/Terrain/PlazaStoneFloor.asset");
        if(!tile||!tile.sprite)throw new InvalidOperationException("Missing ground tile");
        var tiles=Enumerable.Repeat<TileBase>(tile,3072).ToArray();
        map.SetTilesBlock(new BoundsInt(-32,-24,0,64,48,1),tiles);
        for(int x=-32;x<32;x++)for(int y=-24;y<24;y++)
        {
            var cell=new Vector3Int(x,y,0);map.SetTileFlags(cell,TileFlags.None);
            var color=new Color(.72f,.78f,.86f);var point=new Vector2(x+.5f,y+.5f);
            if(point.x<-13&&point.y>2)color=new Color(.62f,.76f,.71f);
            if(point.x>13&&point.y>4)color=new Color(.82f,.73f,.66f);
            bool path=point.magnitude<5.5f;
            foreach(var route in layout["routes"])for(int i=1;i<route["points"].Count();i++)path|=DistanceToSegment(point,V(route["points"][i-1]),V(route["points"][i]))<1.35f;
            if(path)color=new Color(.98f,.94f,.83f);
            if(x==-32||x==31||y==-24||y==23)color=new Color(.35f,.42f,.5f);
            map.SetColor(cell,color);
        }
        EditorUtility.SetDirty(map);
    }
    static void Boundary(Transform parent,string name,Vector2 center,Vector2 size)
    {var go=Child(name,parent);go.transform.position=center;go.AddComponent<BoxCollider2D>().size=size;}
    static void Label(string value,Vector2 position,Transform parent)
    {
        var go=Child("Region_"+value,parent);go.transform.position=position;var text=go.AddComponent<TextMesh>();text.text=value;
        text.fontSize=64;text.characterSize=.055f;text.anchor=TextAnchor.MiddleCenter;text.color=new Color(.95f,.92f,.8f);
        text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");var sr=go.GetComponent<MeshRenderer>();sr.sharedMaterial=text.font.material;sr.sortingOrder=15000;
    }
    static void Hud(Transform parent)
    {
        var canvasObject=Child("UI",parent);var canvas=canvasObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvasObject.AddComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
        var panel=new GameObject("Instructions",typeof(RectTransform),typeof(UnityEngine.UI.Image));panel.transform.SetParent(canvasObject.transform,false);
        var rect=panel.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(0,1);rect.pivot=new Vector2(0,1);rect.anchoredPosition=new Vector2(16,-16);rect.sizeDelta=new Vector2(340,68);
        var image=panel.GetComponent<UnityEngine.UI.Image>();image.color=new Color(.035f,.045f,.065f,.9f);image.raycastTarget=false;
        var textObject=new GameObject("Text",typeof(RectTransform),typeof(UnityEngine.UI.Text));textObject.transform.SetParent(panel.transform,false);
        var textRect=textObject.GetComponent<RectTransform>();textRect.anchorMin=Vector2.zero;textRect.anchorMax=Vector2.one;textRect.offsetMin=new Vector2(14,8);textRect.offsetMax=new Vector2(-14,-8);
        var text=textObject.GetComponent<UnityEngine.UI.Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=20;
        text.text="PRAÇA DE AURORA\nWASD / setas: mover";text.color=new Color(.94f,.94f,.88f);text.raycastTarget=false;text.alignment=TextAnchor.MiddleLeft;
    }
    public static string ValidatePrototype()
    {
        var scene=SceneManager.GetActiveScene();if(scene.path!=ScenePath)throw new InvalidOperationException("Open PlazaExplorationPrototype first");
        var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        foreach(var t in all)if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new InvalidOperationException("Missing script "+t.name);
        if(all.Any(t=>t.GetComponent<Collider>()))throw new InvalidOperationException("Unexpected 3D physics");
        var map=all.Select(t=>t.GetComponent<Tilemap>()).FirstOrDefault(t=>t);
        if(!map||map.GetUsedTilesCount()!=1)throw new InvalidOperationException("Invalid tile map");
        int count=0;foreach(var p in map.cellBounds.allPositionsWithin)if(map.HasTile(p))count++;
        if(count!=3072||map.cellBounds.size!=new Vector3Int(64,48,1))throw new InvalidOperationException("Incorrect map dimensions");
        if(map.cellBounds.position!=new Vector3Int(-32,-24,0)||map.GetComponentInParent<Grid>().cellSize!=Vector3.one||map.transform.position!=Vector3.zero)throw new InvalidOperationException("Incorrect map origin/cell size");
        var floor=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/Environment/Plaza/Terrain/PlazaStoneFloor.asset");
        if(!floor||!floor.sprite||map.GetTile(Vector3Int.zero)!=floor)throw new InvalidOperationException("Missing/wrong floor reference");
        var player=all.Select(t=>t.GetComponent<PlayerMovement>()).Single(t=>t);ValidatePlayer(player.gameObject);
        if(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(player.gameObject)!=PrefabPath)throw new InvalidOperationException("Player lost prefab connection");
        var camera=all.Select(t=>t.GetComponent<UnityEngine.Camera>()).Single(t=>t);
        if(!camera.orthographic||camera.orthographicSize!=7.5f||!camera.GetComponent<PlazaCameraFollow>())throw new InvalidOperationException("Invalid camera");
        var follow=new SerializedObject(camera.GetComponent<PlazaCameraFollow>());
        if(follow.FindProperty("target").objectReferenceValue!=player.transform||follow.FindProperty("mapBounds").rectValue!=new Rect(-32,-24,64,48))throw new InvalidOperationException("Invalid camera target/bounds");
        var layout=Layout();var catalog=(JArray)JObject.Parse(File.ReadAllText("docs/plaza-art-slices.json"))["slices"];
        foreach(var prop in layout["props"])
        {
            var go=GameObject.Find("Plaza/Environment/"+(string)prop["id"]);
            if(!go||Vector2.Distance(go.transform.position,V(prop["position"]))>.001f)throw new InvalidOperationException("Missing/moved prop");
            string kind=(string)prop["kind"];string id=kind=="fountain"?"PlazaFountainBefore":kind=="tree"?"CherryTreeBefore":kind=="bench"?"PlazaBenchBefore":"StreetLampBefore";
            var entry=catalog.Single(s=>(string)s["id"]==id);var sr=go.GetComponent<SpriteRenderer>();
            if(!sr||AssetDatabase.GetAssetPath(sr.sprite)!=(string)entry["destination"])throw new InvalidOperationException("Wrong Before sprite: "+go.name);
            var colliders=go.GetComponentsInChildren<Collider2D>();
            if(colliders.Length!=1||!colliders[0].enabled||colliders[0].isTrigger||colliders[0].attachedRigidbody)throw new InvalidOperationException("Missing/static footprint: "+go.name);
            var c=colliders[0];var expected=(Vector2)go.transform.position+V(prop["offset"]);
            if(Vector2.Distance(c.bounds.center,expected)>.01f||Vector2.Distance(c.bounds.size,V(prop["size"]))>.01f)throw new InvalidOperationException("Wrong footprint geometry: "+go.name);
        }
        string[] sides={"West","East","South","North"};
        Vector2[] centers={new Vector2(-31.5f,0),new Vector2(31.5f,0),new Vector2(0,-23.5f),new Vector2(0,23.5f)};
        for(int i=0;i<4;i++)
        {
            var boundary=GameObject.Find("Plaza/Boundaries/"+sides[i]);var c=boundary?boundary.GetComponent<BoxCollider2D>():null;
            if(!c||!c.enabled||c.isTrigger||(Vector2)c.bounds.center!=centers[i]||c.size!=(i<2?new Vector2(1,48):new Vector2(64,1)))throw new InvalidOperationException("Invalid perimeter: "+sides[i]);
        }
        var dressing=GameObject.Find("Plaza/Environment/Dressing");
        foreach(var sr in all.Select(t=>t.GetComponent<SpriteRenderer>()).Where(r=>r&&(!dressing||!r.transform.IsChildOf(dressing.transform))))
        {
            var order=sr.GetComponent<WorldDepthOrder>();if(!order)throw new InvalidOperationException("Missing feet sorting");
            var data=new SerializedObject(order);
            if(data.FindProperty("feetAnchor").objectReferenceValue!=sr.transform||data.FindProperty("targetRenderer").objectReferenceValue!=sr)throw new InvalidOperationException("Wrong feet sorting reference");
        }
        var canvas=all.Select(t=>t.GetComponent<Canvas>()).SingleOrDefault(c=>c);
        if(!canvas||canvas.renderMode!=RenderMode.ScreenSpaceOverlay||!canvas.GetComponent<UnityEngine.UI.CanvasScaler>()||!canvas.GetComponentInChildren<UnityEngine.UI.Text>())throw new InvalidOperationException("Invalid instructions HUD");
        return $"PASS: {count} cells (64x48), player prefab at speed5, orthographic7.5, 2D footprints, valid references. Visual and circulation checks required.";
    }
    public static string CheckSafeReruns()
    {
        RequireSafeAuthoring();ValidatePrototype();
        var paths=new[]{ScenePath,PrefabPath,ScenePath+".meta",PrefabPath+".meta"};
        var originals=paths.Select(File.ReadAllBytes).ToArray();
        CreatePrototype();CreatePlayerPrefab();
        for(int i=0;i<paths.Length;i++)if(!originals[i].SequenceEqual(File.ReadAllBytes(paths[i])))throw new InvalidOperationException("Rerun changed "+paths[i]);
        var active=SceneManager.GetActiveScene();
        var temporary=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        try
        {
            EditorSceneManager.MarkSceneDirty(temporary);
            bool refused=false;try{CreatePrototype();}catch(InvalidOperationException){refused=true;}
            if(!refused)throw new InvalidOperationException("Dirty scene was not protected");
        }
        finally{EditorSceneManager.CloseScene(temporary,true);SceneManager.SetActiveScene(active);}
        return "PASS: rerun preserved scene/prefab bytes and GUIDs; dirty scene refused before writes";
    }
    public static string CheckValidatorRejectsBadData()
    {
        ValidatePrototype();var failures=new System.Collections.Generic.List<string>();
        var camera=GameObject.Find("Plaza/PlazaCamera");var player=GameObject.Find("Plaza/PlazaPlayer");
        CheckPrivateReference(camera.GetComponent<PlazaCameraFollow>(),"target",null,"camera target",failures);
        CheckPrivateReference(player.GetComponent<FoundationInputRouter>(),"movement",null,"router movement",failures);
        CheckPrivateReference(player.GetComponent<WorldDepthOrder>(),"feetAnchor",null,"depth feet",failures);
        var collider=GameObject.Find("Plaza/Boundaries/North").GetComponent<Collider2D>();
        try{collider.enabled=false;ExpectRejection("disabled perimeter",failures);}finally{collider.enabled=true;}
        var canvas=GameObject.Find("Plaza/UI").GetComponent<Canvas>();var mode=canvas.renderMode;
        try{canvas.renderMode=RenderMode.WorldSpace;ExpectRejection("HUD mode",failures);}finally{canvas.renderMode=mode;}
        var sr=GameObject.Find("Plaza/Environment/CentralFountain").GetComponent<SpriteRenderer>();var sprite=sr.sprite;
        try{sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/Structures/PlazaFountainAfter.png");ExpectRejection("wrong world state",failures);}finally{sr.sprite=sprite;}
        if(failures.Count>0)throw new InvalidOperationException("Validator accepted: "+string.Join(", ",failures));
        return "PASS: validator rejects six broken-reference/state mutations; all originals restored";
    }
    static void CheckPrivateReference(Object component,string name,object value,string label,System.Collections.Generic.List<string> failures)
    {
        var field=component.GetType().GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);var original=field.GetValue(component);
        try{field.SetValue(component,value);ExpectRejection(label,failures);}finally{field.SetValue(component,original);}
    }
    static void ExpectRejection(string label,System.Collections.Generic.List<string> failures)
    {try{ValidatePrototype();failures.Add(label);}catch(InvalidOperationException){}}
}


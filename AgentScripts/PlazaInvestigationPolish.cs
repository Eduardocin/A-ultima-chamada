using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using Newtonsoft.Json;
using UltimaChamada.Investigation;
using UltimaChamada.Interaction;
using UltimaChamada.World;
using UltimaChamada.Player;
using UltimaChamada.NPC;
using UltimaChamada.EditorTools;

public static class PlazaInvestigationPolish
{
    private const string Evidence = "docs/evidence/plaza-investigation-polish/";
    private const string WavePath = "Assets/Art/Characters/Caio_Wave.png";
    private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
    {
        var data = new SerializedObject(target);
        data.FindProperty(field).objectReferenceValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
        if (PrefabUtility.IsPartOfPrefabInstance(target)) PrefabUtility.RecordPrefabInstancePropertyModifications(target);
    }

    public static string Apply()
    {
        if (Application.isPlaying) throw new InvalidOperationException("Edit Mode required.");
        var scene = SceneManager.GetActiveScene();
        if (scene.path != PlazaPresentation.ScenePath) throw new InvalidOperationException("Open V2.");
        var plaza = scene.GetRootGameObjects().Single(root=>root.name=="Plaza");
        Directory.CreateDirectory(Evidence);
        File.WriteAllText(Evidence+"baseline.json",Inspect());
        // Preserve the user's currently loaded edits before changing the approved objects.
        EditorSceneManager.SaveScene(scene);
        var gate = plaza.GetComponentInChildren<MemoryGate>(true).transform;
        var gatePose = gate.localPosition;
        var protectedRoofs = plaza.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.name.StartsWith("Roof",StringComparison.Ordinal))
            .ToDictionary(r=>r,r=>r.transform.localToWorldMatrix.ToString()+r.sprite?.name);
        var state = plaza.GetComponentInChildren<InvestigationState>(true);
        var memory = AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Memory_friendship.asset");
        var letter = plaza.GetComponentInChildren<MemoryPickup>(true);
        var oldBench = plaza.GetComponentsInChildren<ClueObject>(true).Single(c=>new SerializedObject(c).FindProperty("clue").objectReferenceValue.name=="Clue_note");
        var bank = plaza.transform.Find("Environment/InvestigationBench").gameObject;
        var note = bank.GetComponent<ClueObject>();
        if (!note)
        {
            note=Undo.AddComponent<ClueObject>(bank);
            EditorUtility.CopySerialized(oldBench,note);
            Set(note,"spriteRenderer",bank.GetComponent<SpriteRenderer>());
            Undo.DestroyObjectImmediate(oldBench);
        }
        var photo = plaza.GetComponentsInChildren<ClueObject>(true).Single(c=>new SerializedObject(c).FindProperty("clue").objectReferenceValue.name=="Clue_photo");
        Move(letter.transform,new Vector3(-5f,-16.4f,0));
        Move(photo.transform,new Vector3(-3.2f,.1f,0));
        ConfigureAura(letter.gameObject,state,AssetDatabase.LoadAssetAtPath<ClueData>("Assets/ScriptableObjects/Investigation/Clue_fragment.asset"),letter.GetComponent<SpriteRenderer>(),false,null);
        ConfigureAura(note.gameObject,state,AssetDatabase.LoadAssetAtPath<ClueData>("Assets/ScriptableObjects/Investigation/Clue_note.asset"),bank.GetComponent<SpriteRenderer>(),true,letter.GetComponent<SpriteRenderer>().sprite);
        ConfigureAura(photo.gameObject,state,AssetDatabase.LoadAssetAtPath<ClueData>("Assets/ScriptableObjects/Investigation/Clue_photo.asset"),photo.GetComponent<SpriteRenderer>(),false,null);
        ConfigureButterflies(plaza,state,memory);
        ConfigureWave();
        if (gate.localPosition!=gatePose || protectedRoofs.Any(pair=>!pair.Key || pair.Value!=pair.Key.transform.localToWorldMatrix.ToString()+pair.Key.sprite?.name))
            throw new InvalidOperationException("Protected gate/roof data changed.");
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        var report=Inspect();
        File.WriteAllText(Evidence+"authoring.json",report);
        return report;
    }

    private static void Move(Transform target,Vector3 position)
    {
        Undo.RecordObject(target,"Place narrative clue");
        target.position=position;
        if(PrefabUtility.IsPartOfPrefabInstance(target)) PrefabUtility.RecordPrefabInstancePropertyModifications(target);
    }

    private static void ConfigureAura(GameObject target,InvestigationState state,ClueData clue,SpriteRenderer renderer,bool bench,Sprite paper)
    {
        const string folder="Assets/Art/Environment/Plaza/Clues";
        if(!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Art/Environment/Plaza","Clues");
        string path=folder+(bench?"/BenchAura.asset":"/SmallClueAura.asset");
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!mesh)
        {
            mesh=new Mesh{name=bench?"BenchAuraSoft":"SmallClueAuraSoft"};
            var vertices=new List<Vector3>(); var colors=new List<Color>();var triangles=new List<int>();
            float[] radii={.72f,.81f,.9f,1f}; float[] alpha={0f,.36f,.23f,0f};const int segments=48;
            for(int band=0;band<4;band++)for(int i=0;i<segments;i++)
            {
                float angle=i*Mathf.PI*2f/segments;
                vertices.Add(new Vector3(Mathf.Cos(angle)*radii[band]*(bench?1.2f:.5f),Mathf.Sin(angle)*radii[band]*(bench?.47f:.27f),0));
                colors.Add(new Color(.55f,.9f,1f,alpha[band]));
                if(band==3)continue;
                int a=band*segments+i,b=band*segments+(i+1)%segments,c=a+segments,d=b+segments;
                triangles.AddRange(new[]{a,c,b,b,c,d});
            }
            mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetTriangles(triangles,0);mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);
        }
        var material=AssetDatabase.LoadAssetAtPath<Material>(folder+"/ClueAura.mat");
        if(!material){material=new Material(Shader.Find("UltimaChamada/Environment/ButterflyInk")){name="ClueAura"};AssetDatabase.CreateAsset(material,folder+"/ClueAura.mat");}
        var child=target.transform.Find("ClueAura");
        if(!child){child=new GameObject("ClueAura").transform;child.SetParent(target.transform,false);child.gameObject.AddComponent<MeshFilter>();child.gameObject.AddComponent<MeshRenderer>();}
        child.GetComponent<MeshFilter>().sharedMesh=mesh;child.GetComponent<MeshRenderer>().sharedMaterial=material;
        child.localPosition=new Vector3(0,.12f,0);
        SpriteRenderer marker=null;
        if(bench)
        {
            var t=target.transform.Find("MemoryNote");if(!t){t=new GameObject("MemoryNote").transform;t.SetParent(target.transform,false);}
            marker=t.GetComponent<SpriteRenderer>();if(!marker)marker=t.gameObject.AddComponent<SpriteRenderer>();
            marker.sprite=paper;marker.sharedMaterial=renderer.sharedMaterial;marker.color=new Color(1f,.94f,.7f,1f);
            t.localPosition=new Vector3(.3f,.5f,0);t.localRotation=Quaternion.Euler(0,0,-12);t.localScale=Vector3.one*(.35f/paper.bounds.size.x);
        }
        var aura=target.GetComponent<ClueAura>();if(!aura)aura=Undo.AddComponent<ClueAura>(target);
        Set(aura,"state",state);Set(aura,"clue",clue);Set(aura,"targetRenderer",renderer);Set(aura,"halo",child.GetComponent<MeshRenderer>());Set(aura,"paperMarker",marker);aura.RefreshPresentation();
    }

    private static void ConfigureButterflies(GameObject plaza,InvestigationState state,MemoryData memory)
    {
        var root=plaza.transform.Find("RestoredButterflies");
        var template=root.Find("Garden0");
        var centers=new[]{new Vector2(-22,1.5f),new Vector2(25.5f,-1.8f),new Vector2(-4,2.5f),new Vector2(5,-4),new Vector2(-18,-11),new Vector2(-6,-16),new Vector2(18,11),new Vector2(-16,13)};
        var homes=new[]{new Vector3(-1,-.3f,0),new Vector3(0,.4f,0),new Vector3(1,-.2f,0),new Vector3(.4f,.85f,0)};
        for(int group=0;group<centers.Length;group++)
        {
            var node=root.Find("Garden"+group);
            if(!node){node=UnityEngine.Object.Instantiate(template.gameObject,root).transform;node.name="Garden"+group;}
            node.localPosition=centers[group];
            var bodies=node.Cast<Transform>().Where(t=>t.name.StartsWith("Butterfly",StringComparison.Ordinal)).ToList();
            while(bodies.Count<4){var t=UnityEngine.Object.Instantiate(template.GetChild(0).gameObject,node).transform;t.name="Butterfly"+bodies.Count;bodies.Add(t);}
            var effect=node.GetComponent<BlueButterflyFlight>();Set(effect,"state",state);Set(effect,"memory",memory);
            var data=new SerializedObject(effect);var entries=data.FindProperty("butterflies");entries.arraySize=bodies.Count;
            for(int i=0;i<bodies.Count;i++)
            {
                var e=entries.GetArrayElementAtIndex(i);e.FindPropertyRelative("body").objectReferenceValue=bodies[i];
                e.FindPropertyRelative("leftWing").objectReferenceValue=bodies[i].Find("LeftWing");e.FindPropertyRelative("rightWing").objectReferenceValue=bodies[i].Find("RightWing");
                e.FindPropertyRelative("home").vector3Value=homes[i%4];e.FindPropertyRelative("phase").floatValue=group*1.9f+i*2.39f;
            }
            var renderers=node.GetComponentsInChildren<MeshRenderer>(true);var array=data.FindProperty("renderers");array.arraySize=renderers.Length;
            for(int i=0;i<renderers.Length;i++)array.GetArrayElementAtIndex(i).objectReferenceValue=renderers[i];
            data.ApplyModifiedPropertiesWithoutUndo();effect.RefreshBindings();effect.RefreshPresentation();
        }
    }

    private static void ConfigureWave()
    {
        AssetDatabase.ImportAsset(WavePath,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(WavePath);
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.spritePixelsPerUnit=360;
        importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=4096;
        importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(WavePath);
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
        var capability=provider.GetDataProvider<ISpriteFrameEditCapability>();
        if(capability==null || !capability.GetEditCapability().HasCapability(EEditCapability.EditPivot)
            || !capability.GetEditCapability().HasCapability(EEditCapability.EditSpriteRect)
            || !capability.GetEditCapability().HasCapability(EEditCapability.CreateAndDeleteSprite))
            throw new InvalidOperationException("Importer cannot safely slice and align greeting sprites.");
        var previous=provider.GetSpriteRects();var rects=new SpriteRect[4];
        for(int i=0;i<4;i++){rects[i]=previous.FirstOrDefault(r=>r.name=="Caio_Wave_"+i)??new SpriteRect{name="Caio_Wave_"+i,spriteID=GUID.Generate()};rects[i].rect=new Rect(i*(texture.width/4),0,texture.width/4,texture.height);rects[i].alignment=SpriteAlignment.Custom;rects[i].pivot=new Vector2(.5f,.1f);}
        provider.SetSpriteRects(rects);provider.Apply();importer.SaveAndReimport();
        AlignWaveFeet();
        var frames=AssetDatabase.LoadAllAssetsAtPath(WavePath).OfType<Sprite>().OrderBy(s=>s.name).ToArray();
        if(frames.Length!=4)throw new InvalidOperationException("Four Caio greeting frames required.");
        const string prefabPath="Assets/Prefabs/Narrative/CaioNarrative.prefab";
        var contents=PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            var animator=contents.GetComponentInChildren<CaioIdleAnimator>(true);
            var data=new SerializedObject(animator);var array=data.FindProperty("idleFrames");int[] order={0,1,2,1,2,3};array.arraySize=order.Length;
            for(int i=0;i<order.Length;i++)array.GetArrayElementAtIndex(i).objectReferenceValue=frames[order[i]];
            data.FindProperty("framesPerSecond").floatValue=5f;data.FindProperty("restSeconds").floatValue=2.6f;data.ApplyModifiedPropertiesWithoutUndo();
            animator.GetComponent<SpriteRenderer>().sprite=frames[0];PrefabUtility.SaveAsPrefabAsset(contents,prefabPath);
        }finally{PrefabUtility.UnloadPrefabContents(contents);}
    }

    public static string AlignWaveFeet()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Stop Play Mode before importing sprites.");
        var importer=(TextureImporter)AssetImporter.GetAtPath(WavePath);
        var factory=new SpriteDataProviderFactories();factory.Init();
        var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
        var edit=provider.GetDataProvider<ISpriteFrameEditCapability>();
        if(edit==null || !edit.GetEditCapability().HasCapability(EEditCapability.EditPivot))
            throw new InvalidOperationException("Importer does not support pivot editing; no metadata changed.");
        var rects=provider.GetSpriteRects().OrderBy(r=>r.name).ToArray();
        if(rects.Length!=4 || rects.Any(r=>r.rect.size!=rects[0].rect.size))
            throw new InvalidOperationException("Expected four equal Caio greeting cells.");
        var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
        try
        {
            if(!texture.LoadImage(File.ReadAllBytes(WavePath)))throw new InvalidOperationException("Cannot decode greeting sheet.");
            var pixels=texture.GetPixels32();var anchors=rects.Select(r=>MeasureFootAnchor(pixels,texture.width,r.rect)).ToArray();
            // Retain frame zero's existing position; compensate only the artwork offset in other cells.
            var reference=anchors[0]-Vector2.Scale(rects[0].pivot,rects[0].rect.size);
            var report=new List<object>();
            for(int i=0;i<rects.Length;i++)
            {
                var before=rects[i].pivot;
                rects[i].alignment=SpriteAlignment.Custom;
                rects[i].pivot=new Vector2((anchors[i].x-reference.x)/rects[i].rect.width,(anchors[i].y-reference.y)/rects[i].rect.height);
                report.Add(new{frame=rects[i].name,feetPixels=anchors[i].ToString("R"),pivotBefore=before.ToString("R"),pivotAfter=rects[i].pivot.ToString("R"),worldFootOffset=((anchors[i]-Vector2.Scale(rects[i].pivot,rects[i].rect.size))/importer.spritePixelsPerUnit).ToString("R"),spriteId=rects[i].spriteID.ToString()});
            }
            provider.SetSpriteRects(rects);provider.Apply();importer.SaveAndReimport();
            string json=JsonConvert.SerializeObject(report,Formatting.Indented);Directory.CreateDirectory(Evidence);File.WriteAllText(Evidence+"wave-pivot-alignment.json",json);return json;
        }
        finally{UnityEngine.Object.DestroyImmediate(texture);}
    }

    private static Vector2 MeasureFootAnchor(Color32[] pixels,int width,Rect rect)
    {
        int bottom=-1;
        for(int y=(int)rect.yMin;y<(int)rect.yMax && bottom<0;y++)
            for(int x=(int)rect.xMin;x<(int)rect.xMax;x++)
                if(pixels[y*width+x].a>=128){bottom=y;break;}
        if(bottom<0)throw new InvalidOperationException("Empty greeting cell.");
        int min=(int)rect.xMax,max=(int)rect.xMin;
        for(int y=bottom;y<Mathf.Min(bottom+20,(int)rect.yMax);y++)
            for(int x=(int)rect.xMin;x<(int)rect.xMax;x++)
                if(pixels[y*width+x].a>=128){min=Mathf.Min(min,x);max=Mathf.Max(max,x);}
        return new Vector2((min+max)*.5f-rect.xMin,bottom-rect.yMin);
    }

    public static string Preview()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Edit Mode required.");
        var scene=SceneManager.GetActiveScene();var initial=PlazaPresentation.GetState(scene);var report=new List<object>();
        try
        {
            foreach(bool after in new[]{false,true})
            {
                PlazaPresentation.Apply(scene,after);
                foreach(var effect in UnityEngine.Object.FindObjectsByType<BlueButterflyFlight>())effect.RefreshPresentation();
                foreach(var aura in UnityEngine.Object.FindObjectsByType<ClueAura>())aura.RefreshPresentation();
                string prefix=after?"after":"before";
                Capture(prefix+"-overview",Vector2.zero,26f,1280,960);
                Capture(prefix+"-letter",new Vector2(-5,-16.1f),2.5f);
                Capture(prefix+"-bench",new Vector2(-18,-11.6f),2.8f);
                Capture(prefix+"-photo",new Vector2(-1,-.5f),3.4f);
                Capture(prefix+"-caio",new Vector2(-20.69f,4.8f),2.2f);
                report.Add(new{after,visibleButterflyParts=UnityEngine.Object.FindObjectsByType<BlueButterflyFlight>().Sum(c=>c.GetComponentsInChildren<MeshRenderer>(true).Count(r=>r.enabled)),visibleAuras=VisibleAuras()});
            }
        }
        finally{PlazaPresentation.Apply(scene,initial=="After");foreach(var effect in UnityEngine.Object.FindObjectsByType<BlueButterflyFlight>())effect.RefreshPresentation();EditorSceneManager.SaveScene(scene);}
        string json=JsonConvert.SerializeObject(report,Formatting.Indented);File.WriteAllText(Evidence+"editor-preview.json",json);return json;
    }

    public static string InspectPhotoSites()
    {
        Physics2D.SyncTransforms();
        return string.Join("\n",new[]{new Vector2(-3.2f,.1f),new Vector2(-3.2f,-.5f),new Vector2(-2.4f,-1.4f)}.Select(p=>p+" overlaps="+string.Join(",",Physics2D.OverlapCircleAll(p,.25f).Select(c=>c.name))));
    }

    public static string SoftenPresentation()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Edit Mode required.");
        foreach(var name in new[]{"BenchAura","SmallClueAura"})
        {
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Art/Environment/Plaza/Clues/"+name+".asset");
            if(mesh.name.EndsWith("Soft",StringComparison.Ordinal))continue;
            var v=mesh.vertices;for(int i=0;i<v.Length;i++){v[i].x*=name=="BenchAura"?.75f:.5f/.65f;v[i].y*=name=="BenchAura"?.47f/.55f:.27f/.32f;}
            var colors=mesh.colors;for(int i=0;i<colors.Length;i++)colors[i].a*=.6f;
            mesh.vertices=v;mesh.colors=colors;mesh.RecalculateBounds();mesh.name=name+"Soft";EditorUtility.SetDirty(mesh);
        }
        var photo=UnityEngine.Object.FindObjectsByType<ClueObject>().Single(c=>new SerializedObject(c).FindProperty("clue").objectReferenceValue.name=="Clue_photo");
        Move(photo.transform,new Vector3(-3.2f,.1f,0));RepairExitContract();AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        File.WriteAllText(Evidence+"final-authoring.json",Inspect());return "Halo softened; photo on the clear west approach to the fountain.";
    }

    private static void RepairExitContract()
    {
        // Complete the earlier approved north-exit correction without moving the user's gate.
        var dialogue=AssetDatabase.LoadAssetAtPath<UltimaChamada.Dialogue.DialogueData>("Assets/ScriptableObjects/Investigation/AuroraV2/CaioReadyNorth.asset");
        var data=new SerializedObject(dialogue);var lines=data.FindProperty("lines");
        for(int i=0;i<lines.arraySize;i++){var line=lines.GetArrayElementAtIndex(i);line.stringValue=line.stringValue.Replace("portão ao sul","portão ao norte");}
        data.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(dialogue);
        var south=GameObject.Find("Plaza").GetComponentsInChildren<Transform>(true).Single(t=>t.name=="South");
        var colliders=south.GetComponents<BoxCollider2D>();
        if(colliders.Length==2 && colliders.All(c=>Mathf.Approximately(c.size.x,31f)&&Mathf.Approximately(Mathf.Abs(c.offset.x),16.5f)))
        {
            Undo.RecordObject(colliders[0],"Restore south boundary");colliders[0].size=new Vector2(64f,colliders[0].size.y);colliders[0].offset=new Vector2(0,colliders[0].offset.y);Undo.DestroyObjectImmediate(colliders[1]);
        }
    }

    private static int VisibleAuras()=>UnityEngine.Object.FindObjectsByType<ClueAura>().Count(a=>a.GetComponentInChildren<MeshRenderer>(true).enabled);

    public static string ObserveTransition()
    {
        if(!Application.isPlaying)throw new InvalidOperationException("Play Mode required.");
        Application.runInBackground=true;
        var state=UnityEngine.Object.FindAnyObjectByType<InvestigationState>();
        var memory=AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Memory_friendship.asset");
        var groups=UnityEngine.Object.FindObjectsByType<BlueButterflyFlight>();
        var fountain=GameObject.Find("Plaza/Environment/CentralFountain").GetComponent<SpriteRenderer>();
        foreach(var g in groups)g.RefreshPresentation();
        int before=groups.Sum(g=>g.GetComponentsInChildren<MeshRenderer>(true).Count(r=>r.enabled));
        var original=fountain.sprite;
        fountain.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png");
        foreach(var g in groups)g.RefreshPresentation();
        int previewCannotUnlock=groups.Sum(g=>g.GetComponentsInChildren<MeshRenderer>(true).Count(r=>r.enabled));fountain.sprite=original;
        Capture("runtime-before-bench",new Vector2(-18,-11.6f),2.8f);
        int initialAuras=VisibleAuras();var auraCounts=new List<int>();bool readyAfterTwo=false;
        state.DiscoverMemory(memory);
        for(int i=0;i<memory.RequiredClues.Count;i++)
        {
            state.DiscoverClue(memory.RequiredClues[i]);
            foreach(var aura in UnityEngine.Object.FindObjectsByType<ClueAura>())aura.RefreshPresentation();
            auraCounts.Add(VisibleAuras());if(i==1)readyAfterTwo=state.CanReconstruct(memory);
        }
        bool recovered=state.TryReconstruct(memory,"caio");
        var camera=GameObject.Find("Plaza/PlazaCamera").GetComponent<Camera>();var oldPosition=camera.transform.position;float oldSize=camera.orthographicSize;int after=0;
        try
        {
            camera.transform.position=new Vector3(0,0,oldPosition.z);camera.orthographicSize=26;
            foreach(var g in groups)g.RefreshPresentation();
            after=groups.Sum(g=>g.GetComponentsInChildren<MeshRenderer>(true).Count(r=>r.enabled));
            Capture("runtime-after-overview",Vector2.zero,26f,1280,960);
            Capture("runtime-after-entry",new Vector2(-6,-16),3f);
        }
        finally{camera.transform.position=oldPosition;camera.orthographicSize=oldSize;foreach(var g in groups)g.RefreshPresentation();}
        var report=new{frame=Time.frameCount,time=Time.time,groups=groups.Length,butterflies=groups.Sum(g=>new SerializedObject(g).FindProperty("butterflies").arraySize),beforeVisibleParts=before,unrecoveredWithAfterSpriteVisibleParts=previewCannotUnlock,initialAuras,aurasAfterClues=auraCounts,readyAfterTwo,recovered,afterVisibleParts=after,gateOpen=UnityEngine.Object.FindAnyObjectByType<MemoryGate>().IsOpen,playerMoved=false};
        string json=JsonConvert.SerializeObject(report,Formatting.Indented);File.WriteAllText(Evidence+"runtime-transition.json",json);
        if(before!=0||previewCannotUnlock!=0||initialAuras!=3||auraCounts.Last()!=0||readyAfterTwo||!recovered||after!=103)throw new InvalidOperationException("Directed transition observation failed: "+json);
        return json;
    }

    public static string ObserveMotion() => StartMotionObservation(false);
    public static string ObserveAlignedWave() => StartMotionObservation(true);

    private static string StartMotionObservation(bool aligned)
    {
        if(!Application.isPlaying)throw new InvalidOperationException("Play Mode required.");
        Application.runInBackground=true;
        var actor=UnityEngine.Object.FindAnyObjectByType<CaioIdleAnimator>();var renderer=actor.GetComponent<SpriteRenderer>();var home=actor.transform.position;
        var camera=GameObject.Find("Plaza/PlazaCamera").GetComponent<Camera>();
        var group=UnityEngine.Object.FindObjectsByType<BlueButterflyFlight>().OrderBy(g=>Vector2.Distance(g.transform.position,camera.transform.position)).First();
        var butterfly=group.transform.GetChild(0);var seen=new HashSet<string>();var samples=new List<object>();double deadline=EditorApplication.timeSinceStartup+12;
        var sheet=new Texture2D(2,2,TextureFormat.RGBA32,false);sheet.LoadImage(File.ReadAllBytes(WavePath));int sheetWidth=sheet.width;var pixels=sheet.GetPixels32();UnityEngine.Object.DestroyImmediate(sheet);
        EditorApplication.CallbackFunction tick=null;
        tick=()=>
        {
            if(!Application.isPlaying||!actor){EditorApplication.update-=tick;return;}
            if(EditorApplication.timeSinceStartup>deadline){EditorApplication.update-=tick;File.WriteAllText(Evidence+"motion-timeout.txt","Did not observe all greeting sprites.");return;}
            if(!seen.Add(renderer.sprite.name))return;
            var footPixels=MeasureFootAnchor(pixels,sheetWidth,renderer.sprite.rect);
            var footWorld=renderer.transform.TransformPoint((Vector3)((footPixels-renderer.sprite.pivot)/renderer.sprite.pixelsPerUnit));
            samples.Add(new{frame=Time.frameCount,time=Time.time,sprite=renderer.sprite.name,caioPosition=actor.transform.position.ToString(),feetWorld=footWorld.ToString("R"),spritePivot=renderer.sprite.pivot.ToString("R"),butterflyPosition=butterfly.localPosition.ToString("R"),wing=butterfly.Find("LeftWing").localScale.x});
            Capture((aligned?"aligned-wave-":"wave-")+renderer.sprite.name,new Vector2(home.x,home.y+.7f),2f,640,640);
            File.WriteAllText(Evidence+(aligned?"wave-aligned-motion.json":"runtime-motion.json"),JsonConvert.SerializeObject(samples,Formatting.Indented));
            if(seen.Count==4)EditorApplication.update-=tick;
        };
        EditorApplication.update+=tick;return "Observing four real greeting sprites and concurrent butterfly movement; player remains at spawn.";
    }

    public static string FreshBefore()
    {
        if(!Application.isPlaying)throw new InvalidOperationException("Play Mode required.");
        var groups=UnityEngine.Object.FindObjectsByType<BlueButterflyFlight>();foreach(var g in groups)g.RefreshPresentation();
        var state=UnityEngine.Object.FindAnyObjectByType<InvestigationState>();
        var report=new{frame=Time.frameCount,time=Time.time,clues=state.ClueCount,visibleButterflyParts=groups.Sum(g=>g.GetComponentsInChildren<MeshRenderer>(true).Count(r=>r.enabled)),visibleAuras=VisibleAuras()};
        Capture("runtime-before-bench",new Vector2(-18,-11.6f),2.8f);
        string json=JsonConvert.SerializeObject(report,Formatting.Indented);File.WriteAllText(Evidence+"fresh-before.json",json);return json;
    }

    public static string AuditSavedScene()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Edit Mode required.");
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        var plaza=GameObject.Find("Plaza");var state=plaza.GetComponentInChildren<InvestigationState>(true);
        var groups=plaza.GetComponentsInChildren<BlueButterflyFlight>(true);var auras=plaza.GetComponentsInChildren<ClueAura>(true);var caio=plaza.GetComponentInChildren<CaioIdleAnimator>(true);
        var d=new SerializedObject(caio);var frames=d.FindProperty("idleFrames");var south=plaza.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="South").GetComponents<BoxCollider2D>();
        var dialogue=new SerializedObject(AssetDatabase.LoadAssetAtPath<UltimaChamada.Dialogue.DialogueData>("Assets/ScriptableObjects/Investigation/AuroraV2/CaioReadyNorth.asset"));
        var report=new{
            scene=SceneManager.GetActiveScene().path,dirty=SceneManager.GetActiveScene().isDirty,
            clues=plaza.GetComponentsInChildren<ClueObject>(true).Select(c=>new{c.name,data=new SerializedObject(c).FindProperty("clue").objectReferenceValue.name,position=c.transform.position.ToString()}),
            auras=auras.Length,auraReferencesValid=auras.All(a=>{var s=new SerializedObject(a);return s.FindProperty("state").objectReferenceValue==state&&s.FindProperty("clue").objectReferenceValue&&s.FindProperty("targetRenderer").objectReferenceValue&&s.FindProperty("halo").objectReferenceValue;}),
            gardenBenchInteractive=plaza.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="GardenMemoryBench").GetComponent<ClueObject>()!=null,
            groups=groups.Length,butterflies=groups.Sum(g=>new SerializedObject(g).FindProperty("butterflies").arraySize),
            butterflyStateReferencesValid=groups.All(g=>new SerializedObject(g).FindProperty("state").objectReferenceValue==state),
            allButterflyPartsRegistered=groups.All(g=>{var s=new SerializedObject(g).FindProperty("renderers");return s.arraySize==g.GetComponentsInChildren<MeshRenderer>(true).Length;}),
            caioFrames=Enumerable.Range(0,frames.arraySize).Select(i=>frames.GetArrayElementAtIndex(i).objectReferenceValue.name),caioRestSeconds=d.FindProperty("restSeconds").floatValue,
            gatePosition=plaza.GetComponentInChildren<MemoryGate>(true).transform.position.ToString(),southColliders=south.Length,southWidth=south[0].size.x,
            exitDialogue=dialogue.FindProperty("lines").GetArrayElementAtIndex(4).stringValue
        };
        string json=JsonConvert.SerializeObject(report,Formatting.Indented);File.WriteAllText(Evidence+"final-audit.json",json);return json;
    }

    private static void Capture(string name,Vector2 center,float size,int width=800,int height=600)
    {
        Directory.CreateDirectory(Evidence);
        var source=GameObject.Find("Plaza/PlazaCamera").GetComponent<Camera>();
        var node=new GameObject("Investigation polish review"){hideFlags=HideFlags.HideAndDontSave};var camera=node.AddComponent<Camera>();camera.CopyFrom(source);camera.enabled=false;
        camera.transform.position=new Vector3(center.x,center.y,source.transform.position.z);camera.transform.rotation=source.transform.rotation;camera.orthographicSize=size;camera.aspect=(float)width/height;
        var target=RenderTexture.GetTemporary(width,height,24);var previous=RenderTexture.active;var pixels=new Texture2D(width,height,TextureFormat.RGB24,false);
        try{camera.targetTexture=target;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,width,height),0,0);pixels.Apply();File.WriteAllBytes(Evidence+name+".png",pixels.EncodeToPNG());}
        finally{camera.targetTexture=null;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);UnityEngine.Object.DestroyImmediate(pixels);UnityEngine.Object.DestroyImmediate(node);}
    }
    public static string InspectFauna()
    {
        return string.Join("\n",UnityEngine.Object.FindObjectsByType<BlueButterflyFlight>(FindObjectsInactive.Include).Select(c=>{
            var d=new SerializedObject(c);
            var a=d.FindProperty("renderers");
            return c.name+" configured="+a.arraySize+"\n"+string.Join("\n",c.GetComponentsInChildren<MeshRenderer>(true).Select(r=>r.transform.parent.name+"/"+r.name+" visible="+r.enabled+" registered="+Enumerable.Range(0,a.arraySize).Any(i=>a.GetArrayElementAtIndex(i).objectReferenceValue==r)));
        }));
    }
    public static string Inspect()
    {
        var scene = SceneManager.GetActiveScene();
        var roots = scene.GetRootGameObjects();
        var all = roots.SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToArray();
        return JsonConvert.SerializeObject(new {
            scene = scene.path, dirty = scene.isDirty, playing = Application.isPlaying,
            clues = all.SelectMany(t => t.GetComponents<ClueObject>()).Select(c => new {c.name, position=c.transform.position.ToString(), data=new SerializedObject(c).FindProperty("clue").objectReferenceValue.name}),
            letter = all.SelectMany(t => t.GetComponents<MemoryPickup>()).Select(c => new {c.name, position=c.transform.position.ToString()}),
            benches = all.SelectMany(t => t.GetComponents<SpriteRenderer>()).Where(r=>r.sprite && (r.sprite.name.IndexOf("bench",StringComparison.OrdinalIgnoreCase)>=0 || r.name.IndexOf("bench",StringComparison.OrdinalIgnoreCase)>=0)).Select(r=>new{r.name, position=r.transform.position.ToString(),sprite=r.sprite.name,parent=r.transform.parent?.name,scale=r.transform.lossyScale.ToString()}),
            actors=all.Where(t=>t.name=="Caio" || t.GetComponent<EliasWalkAnimator>()).Select(t=>new{t.name,position=t.position.ToString()}),
            butterflies=all.SelectMany(t=>t.GetComponents<BlueButterflyFlight>()).Select(c=>{var d=new SerializedObject(c); var r=(SpriteRenderer)d.FindProperty("sourceRenderer").objectReferenceValue; return new{c.name,position=c.transform.position.ToString(),source=r?.name,current=r?.sprite?.name,after=d.FindProperty("afterSprite").objectReferenceValue?.name,renderers=c.GetComponentsInChildren<MeshRenderer>(true).Count(x=>x.enabled),count=d.FindProperty("butterflies").arraySize};}),
            fountain=all.Where(t=>t.name=="CentralFountain").Select(t=>new{t.name,sprite=t.GetComponent<SpriteRenderer>()?.sprite?.name}),
            waveAssets = AssetDatabase.FindAssets("Elias t:Sprite").Length
        },Formatting.Indented);
    }
}

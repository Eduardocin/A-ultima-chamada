using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UltimaChamada.World;
using Object=UnityEngine.Object;

// Approved development contract: one fragment plus two clues, authored only on the current V2.
public static class PlazaDevelopmentMigration
{
    const string ScenePath="Assets/Scenes/PlazaTerrainV2Prototype.unity";
    const string Evidence="docs/evidence/plaza-tree-rollout/";
    static Scene Scene()=>SceneManager.GetSceneByPath(ScenePath);
    static GameObject Plaza()=>Scene().GetRootGameObjects().Single(g=>g.name=="Plaza");
    static void Require(bool ok,string text){if(!ok)throw new InvalidOperationException(text);}
    static void Set(Object target,string field,Object value){var data=new SerializedObject(target);var property=data.FindProperty(field);Require(property!=null,"Field absent: "+field);property.objectReferenceValue=value;data.ApplyModifiedProperties();if(PrefabUtility.IsPartOfPrefabInstance(target))PrefabUtility.RecordPrefabInstancePropertyModifications(target);}
    sealed class ClueSettings
    {
        public GameObject node;public ClueData clue;public DialogueData dialogue;public SpriteRenderer renderer;public Sprite examined;public bool collect;public PropertyModification[] overrides;
    }
    static ClueSettings Read(ClueInteractable old)
    {
        var data=new SerializedObject(old);return new ClueSettings {node=old.gameObject,clue=data.FindProperty("clue").objectReferenceValue as ClueData,dialogue=data.FindProperty("examineDialogue").objectReferenceValue as DialogueData,renderer=data.FindProperty("spriteRenderer").objectReferenceValue as SpriteRenderer,examined=data.FindProperty("examinedSprite").objectReferenceValue as Sprite,collect=data.FindProperty("collectOnExamine").boolValue,
            overrides=PrefabUtility.IsPartOfPrefabInstance(old)?(PrefabUtility.GetPropertyModifications(old.gameObject)??Array.Empty<PropertyModification>()).Where(p=>p.target&&!(p.target is ClueInteractable)).ToArray():null};
    }
    static void OwnPrefab(string path,bool fragment,MemoryData memory)
    {
        var root=PrefabUtility.LoadPrefabContents(path);
        try {var old=root.GetComponent<ClueInteractable>();if(!old)return;var fields=Read(old);
            if(fragment){var pickup=root.AddComponent<MemoryPickup>();Set(pickup,"memory",memory);Set(pickup,"pickupDialogue",fields.dialogue);Set(pickup,"spriteRenderer",fields.renderer);}
            else {var clue=root.AddComponent<ClueObject>();Set(clue,"clue",fields.clue);Set(clue,"examineDialogue",fields.dialogue);Set(clue,"spriteRenderer",fields.renderer);Set(clue,"examinedSprite",fields.examined);var d=new SerializedObject(clue);d.FindProperty("collectOnExamine").boolValue=fields.collect;d.ApplyModifiedProperties();}
            Object.DestroyImmediate(old);Require(PrefabUtility.SaveAsPrefabAsset(root,path),"Cannot save own narrative prefab");
        }finally{PrefabUtility.UnloadPrefabContents(root);}
    }
    public static string Apply()
    {
        Require(!Application.isPlaying&&Scene().isLoaded,"V2 Edit Mode required");
        var plaza=Plaza();var state=plaza.GetComponentInChildren<InvestigationState>(true);var controller=plaza.GetComponentInChildren<DialogueController>(true);
        var memory=AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Memory_friendship.asset");Require(memory&&memory.RequiredClues.Count==2,"development memory must contain note/photo only");
        var oldClues=plaza.GetComponentsInChildren<ClueInteractable>(true);Require(oldClues.Length==3,"Expected legacy V2 before migration");var fields=oldClues.Select(Read).ToArray();
        var manager=state.GetComponent<ClueManager>();if(!manager)manager=Undo.AddComponent<ClueManager>(state.gameObject);Set(manager,"state",state);
        OwnPrefab("Assets/Prefabs/Narrative/ClueLetter.prefab",true,memory);OwnPrefab("Assets/Prefabs/Narrative/CluePhoto.prefab",false,memory);
        foreach(var field in fields){if(field.overrides!=null)PrefabUtility.SetPropertyModifications(field.node,field.overrides);var old=field.node.GetComponent<ClueInteractable>();if(old)Undo.DestroyObjectImmediate(old);
            if(field.clue.Id=="fragment"){var pickup=field.node.GetComponent<MemoryPickup>();if(!pickup)pickup=Undo.AddComponent<MemoryPickup>(field.node);Set(pickup,"memory",memory);Set(pickup,"state",state);Set(pickup,"pickupDialogue",field.dialogue);Set(pickup,"dialogueController",controller);Set(pickup,"spriteRenderer",field.renderer);}
            else {var clue=field.node.GetComponent<ClueObject>();if(!clue)clue=Undo.AddComponent<ClueObject>(field.node);Set(clue,"clue",field.clue);Set(clue,"examineDialogue",field.dialogue);Set(clue,"clueManager",manager);Set(clue,"dialogueController",controller);Set(clue,"spriteRenderer",field.renderer);Set(clue,"examinedSprite",field.examined);var data=new SerializedObject(clue);data.FindProperty("collectOnExamine").boolValue=field.collect;data.ApplyModifiedProperties();if(PrefabUtility.IsPartOfPrefabInstance(clue))PrefabUtility.RecordPrefabInstancePropertyModifications(clue);}
        }
        var hud=plaza.GetComponentInChildren<InvestigationHudView>(true);var hd=new SerializedObject(hud);var clues=hd.FindProperty("clues");clues.arraySize=2;for(int i=0;i<2;i++)clues.GetArrayElementAtIndex(i).objectReferenceValue=memory.RequiredClues[i];hd.FindProperty("recoveredObjective").stringValue="Objetivo: atravesse o portão ao norte, rumo à Cafeteria.";hd.ApplyModifiedProperties();
        var player=plaza.GetComponentInChildren<PlayerMovement>(true);var interaction=player.GetComponent<PlayerInteraction>();var point=player.transform.Find("InteractionPoint");if(!point){var node=new GameObject("InteractionPoint");Undo.RegisterCreatedObjectUndo(node,"Add directional interaction anchor");point=node.transform;point.SetParent(player.transform,false);point.localPosition=new Vector3(0,-.5f,0);}Set(interaction,"interactionPoint",point);
        AssetDatabase.SaveAssets();Require(EditorSceneManager.SaveScene(Scene()),"Save V2 migration failed");
        var report=new{pickups=plaza.GetComponentsInChildren<MemoryPickup>(true).Length,clues=plaza.GetComponentsInChildren<ClueObject>(true).Length,legacyClues=plaza.GetComponentsInChildren<ClueInteractable>(true).Length,requiredClues=memory.RequiredClues.Select(c=>c.Id).ToArray(),playerAnimator=player.GetComponent<EliasWalkAnimator>()!=null,treeEffects=plaza.GetComponentsInChildren<TreeBreezeEffect>(true).Length,sceneDirty=Scene().isDirty};
        Directory.CreateDirectory(Evidence);File.WriteAllText(Evidence+"development-migration.json",JsonConvert.SerializeObject(report,Formatting.Indented));return JsonConvert.SerializeObject(report);
    }
    public static string ObserveIntegratedFlow()
    {
        Require(Application.isPlaying,"Play Mode required");Application.runInBackground=true;
        var plaza=Plaza();var state=plaza.GetComponentInChildren<InvestigationState>();var memory=AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Memory_friendship.asset");
        var controller=plaza.GetComponentInChildren<DialogueController>();var player=plaza.GetComponentInChildren<PlayerMovement>();var body=player.GetComponent<Rigidbody2D>();var interaction=player.GetComponent<PlayerInteraction>();var router=player.GetComponent<FoundationInputRouter>();
        Require(!state.IsDiscovered(memory)&&state.ClueCount==0&&!state.IsRecovered(memory),"New game must start empty");
        var effects=plaza.GetComponentsInChildren<TreeBreezeEffect>();Require(effects.Length==62,"Expected 62 tree effects");
        foreach(var effect in effects)effect.RefreshPresentation();
        var emitters=effects.Select(e=>new SerializedObject(e).FindProperty("petals").objectReferenceValue as ParticleSystem).ToArray();Require(emitters.All(p=>p&&!p.isPlaying&&p.particleCount==0),"Before must have no petals");
        var phases=effects.Select(e=>new SerializedObject(e).FindProperty("phaseOffset").floatValue).Distinct().Count();Require(phases==62,"Tree phases synchronized");
        var steps=new JArray();
        void Use(MonoBehaviour target,string label)
        {
            Require(!controller.IsOpen,"Close previous dialogue first");
            var position=(Vector2)target.transform.position+Vector2.down*.75f;body.position=position;player.transform.position=new Vector3(position.x,position.y,player.transform.position.z);body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
            interaction.SetFacingInput(Vector2.up);interaction.RefreshTarget();Require(ReferenceEquals(interaction.CurrentTarget,target),"Actual interaction query selected a different target: "+label);
            router.HandleInteractPressed();Require(controller.IsOpen&&!player.ControlEnabled,"Dialogue did not lock movement: "+label);
            steps.Add(new JObject{["step"]=label,["clues"]=state.ClueCount,["discovered"]=state.IsDiscovered(memory),["recovered"]=state.IsRecovered(memory),["movementLocked"]=!player.ControlEnabled});
            router.HandleCancelPressed();Require(!controller.IsOpen&&player.ControlEnabled,"Dialogue did not release movement: "+label);
        }
        Use(plaza.GetComponentInChildren<MemoryPickup>(),"letter-fragment");Require(state.IsDiscovered(memory)&&state.ClueCount==0,"Fragment incorrectly counted as clue");
        foreach(var clue in plaza.GetComponentsInChildren<ClueObject>().OrderBy(c=>new SerializedObject((Object)c).FindProperty("clue").objectReferenceValue.name))Use(clue,"clue:"+new SerializedObject(clue).FindProperty("clue").objectReferenceValue.name);
        Require(state.ClueCount==2&&state.CanReconstruct(memory),"Both clues must unlock reconstruction");
        var guest=new GameObject("Temporary ambient NPC contract check");
        try {var npc=guest.AddComponent<InvestigationNpc>();var nd=new SerializedObject(npc);nd.FindProperty("npcId").stringValue="osvaldo";nd.ApplyModifiedProperties();Set(npc,"memory",memory);Set(npc,"state",state);Set(npc,"dialogueController",controller);Set(npc,"readyDialogue",AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/ScriptableObjects/Investigation/CaioNoClues.asset"));Require(npc.Prompt=="Conversar","Ambient NPC must not offer to deliver Caio's clues");npc.Interact();Require(controller.IsOpen&&!state.IsRecovered(memory),"Ambient NPC must converse without recovering the memory");router.HandleCancelPressed();steps.Add(new JObject{["step"]="ambient-npc-ready-guard",["prompt"]=npc.Prompt,["didNotRecover"]=!state.IsRecovered(memory)});}finally{Object.Destroy(guest);}
        Use(plaza.GetComponentInChildren<InvestigationNpc>(),"caio-reconstruction");Require(state.IsRecovered(memory),"Memory not recovered");
        var gate=plaza.GetComponentInChildren<MemoryGate>();Require(gate.IsOpen&&!gate.GetComponent<BoxCollider2D>().enabled,"North gate remained blocked");
        foreach(var effect in effects)effect.RefreshPresentation();
        var hud=plaza.GetComponentInChildren<InvestigationHudView>();var hd=new SerializedObject(hud);var label=hd.FindProperty("label").objectReferenceValue as TMPro.TMP_Text;Require(label&&label.text.Contains("norte"),"V2 objective must point north");
        var report=new JObject{["steps"]=steps,["treeEffects"]=effects.Length,["distinctPhases"]=phases,["beforePetals"]=0,["gateOpen"]=gate.IsOpen,["hudObjectiveNorth"]=true,["method"]="Real interaction queries plus router E/Escape handlers; actor teleported between targets, not a manual physical route"};
        int samples=0;double next=EditorApplication.timeSinceStartup;var observations=new JArray();EditorApplication.CallbackFunction tick=null;
        tick=()=>{
            if(!Application.isPlaying){EditorApplication.update-=tick;return;}if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.75;
            try {foreach(var effect in effects)effect.RefreshPresentation();var camera=plaza.transform.Find("PlazaCamera").GetComponent<Camera>();
                var far=effects.Where(e=>Mathf.Abs(e.transform.position.y-camera.transform.position.y)>20||Mathf.Abs(e.transform.position.x-camera.transform.position.x)>40).Select(e=>new SerializedObject(e).FindProperty("petals").objectReferenceValue as ParticleSystem).ToArray();
                Require(far.All(p=>p.particleCount==0&&!p.isPlaying),"Far offscreen tree emitted petals");
                observations.Add(new JObject{["frame"]=Time.frameCount,["time"]=Time.time,["petals"]=emitters.Sum(p=>p.particleCount),["emittingTrees"]=emitters.Count(p=>p.isPlaying),["farEmitters"]=far.Length,["farPetals"]=far.Sum(p=>p.particleCount)});
                if(++samples<10)return;EditorApplication.update-=tick;Require(observations.Max(o=>(int)o["petals"])>0,"No After petals observed");Require(observations.Select(o=>(int)o["frame"]).Distinct().Count()>1,"Play did not advance");
                var selected=effects.First(e=>((ParticleSystem)new SerializedObject(e).FindProperty("petals").objectReferenceValue).particleCount>0);var source=(SpriteRenderer)new SerializedObject(selected).FindProperty("sourceRenderer").objectReferenceValue;var particles=(ParticleSystem)new SerializedObject(selected).FindProperty("petals").objectReferenceValue;var sprite=source.sprite;
                source.sprite=(Sprite)new SerializedObject(selected).FindProperty("beforeSprite").objectReferenceValue;selected.RefreshPresentation();Require(particles.particleCount==0&&!particles.isPlaying,"Before cleanup failed");source.sprite=sprite;selected.RefreshPresentation();selected.enabled=false;Require(particles.particleCount==0&&!particles.isPlaying,"Disable cleanup failed");selected.enabled=true;
                report["observations"]=observations;report["beforeAndDisableCleanup"]=true;report["perEmitterMax"]=emitters.Max(p=>p.main.maxParticles);report["ratePerTree"]=emitters[0].emission.rateOverTime.constant;File.WriteAllText(Evidence+"integrated-flow.json",report.ToString());
            }catch(Exception error){EditorApplication.update-=tick;File.WriteAllText(Evidence+"integrated-flow-error.txt",error.ToString());}
        };EditorApplication.update+=tick;return "Fragment, two real clue queries and Caio passed; observing camera culling/petals for 10 samples.";
    }
    public static string AdaptReviewedNarrative()
    {
        Require(!Application.isPlaying,"Edit Mode required");
        var source=JObject.Parse(File.ReadAllText(Evidence+"pr6-caioready-source.json"));const string folder="Assets/ScriptableObjects/Investigation/AuroraV2";
        if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/ScriptableObjects/Investigation","AuroraV2");
        const string path=folder+"/CaioReadyNorth.asset";var data=AssetDatabase.LoadAssetAtPath<DialogueData>(path);
        if(!data){data=ScriptableObject.CreateInstance<DialogueData>();AssetDatabase.CreateAsset(data,path);}
        data.Initialize((string)source["speaker"],source["lines"].Select(l=>((string)l).Replace("portão ao sul","portão ao norte")).ToArray());EditorUtility.SetDirty(data);
        Set(Plaza().GetComponentInChildren<InvestigationNpc>(true),"readyDialogue",data);
        var root=PrefabUtility.LoadPrefabContents("Assets/Prefabs/Narrative/CaioNarrative.prefab");try{var npc=root.GetComponent<InvestigationNpc>();if(npc){Set(npc,"readyDialogue",data);PrefabUtility.SaveAsPrefabAsset(root,"Assets/Prefabs/Narrative/CaioNarrative.prefab");}}finally{PrefabUtility.UnloadPrefabContents(root);}
        AssetDatabase.SaveAssets();Require(EditorSceneManager.SaveScene(Scene()),"Save narrative adaptation failed");return "PR6 Caio dialogue reused in a V2-owned asset with the approved north gate direction; shared legacy asset unchanged.";
    }
}

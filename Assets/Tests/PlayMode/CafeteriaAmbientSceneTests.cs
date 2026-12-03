#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Investigation;
using UltimaChamada.Interaction;
using UltimaChamada.Player;
using UltimaChamada.Dialogue;
using UltimaChamada.World;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.Tilemaps;

namespace UltimaChamada.Tests
{
    public sealed class CafeteriaAmbientSceneTests
    {
        private Scene scene;
        private bool previousBackground;
        private const string ScenePath = "Assets/Scenes/Cafeteria.unity";
        [UnitySetUp] public IEnumerator Load()
        {
            previousBackground=Application.runInBackground; Application.runInBackground=true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,new LoadSceneParameters(LoadSceneMode.Single));
            scene=SceneManager.GetSceneByPath(ScenePath); yield return null;
        }
        private T[] All<T>() where T:Component => scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
        private MemoryData Music => AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Cafeteria/Memory_music.asset");
        private TowerSpriteSequence[] Layers()
        {
            Assert.That(All<CafeteriaAmbientPresentation>().Length,Is.EqualTo(1),"Missing After presentation integration");
            var result=All<TowerSpriteSequence>(); Assert.That(result.Length,Is.GreaterThan(0));return result;
        }
        private void Recover()
        {
            var state=All<InvestigationState>().Single();state.DiscoverMemory(Music);
            foreach(var clue in Music.RequiredClues)state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(Music,"marta"),Is.True);
            Assert.That(state.IsPresented(Music),Is.False,"After must wait for the recovery video");
            state.CompletePresentation(Music);
        }
        [UnityTearDown] public IEnumerator Unload()
        {
            Application.runInBackground=previousBackground;
            foreach(var root in scene.GetRootGameObjects())root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("Cafeteria test cleanup"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }
        [UnityTest] public IEnumerator BeforeAndDiscoveryKeepAmbientLayersHidden()
        {
            var layers=Layers();var indices=layers.Select(s=>s.FrameIndex).ToArray();
            All<InvestigationState>().Single().DiscoverMemory(Music);
            foreach(var clue in Music.RequiredClues)All<InvestigationState>().Single().DiscoverClue(clue);
            yield return new WaitForSeconds(.4f);
            Assert.That(layers.All(s=>!s.GetComponent<SpriteRenderer>().enabled),Is.True);
            Assert.That(layers.Select(s=>s.FrameIndex),Is.EqualTo(indices));
        }
        [UnityTest] public IEnumerator ReloadStartsBefore()
        {
            Layers();Recover();yield return null;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,new LoadSceneParameters(LoadSceneMode.Single));
            scene=SceneManager.GetSceneByPath(ScenePath);yield return null;
            Assert.That(All<InvestigationState>().Single().IsRecovered(Music),Is.False);
            Assert.That(Layers().All(s=>!s.GetComponent<SpriteRenderer>().enabled),Is.True);
        }
        [UnityTest] public IEnumerator RecoveryReplacesVisualsWithoutMovingSupports()
        {
            var layers=Layers();var controller=new SerializedObject(All<CafeteriaAmbientPresentation>().Single());
            var refs=controller.FindProperty("staticSources");
            var sources=Enumerable.Range(0,refs.arraySize).Select(i=>refs.GetArrayElementAtIndex(i).objectReferenceValue as SpriteRenderer).Where(s=>s).ToArray();
            Assert.That(sources.Length,Is.GreaterThanOrEqualTo(2));
            var positions=sources.Select(s=>(s.transform.position,s.transform.rotation,s.transform.lossyScale,s.sharedMaterial)).ToArray();
            Recover();yield return null;
            Assert.That(layers.All(s=>s.GetComponent<SpriteRenderer>().enabled),Is.True);
            Assert.That(sources.All(s=>!s.enabled),Is.True);
            var animated=layers.Where(s=>new SerializedObject(s).FindProperty("frames").arraySize>1).ToArray();
            var frames=animated.Select(s=>s.GetComponent<SpriteRenderer>().sprite).ToArray();
            yield return new WaitForSeconds(.3f);
            for(int i=0;i<animated.Length;i++)Assert.That(animated[i].GetComponent<SpriteRenderer>().sprite,Is.Not.SameAs(frames[i]),animated[i].name);
            for(int i=0;i<sources.Length;i++)Assert.That((sources[i].transform.position,sources[i].transform.rotation,sources[i].transform.lossyScale,sources[i].sharedMaterial),Is.EqualTo(positions[i]),sources[i].name);
            yield return RecordMotionEvidence(layers);
        }
        private IEnumerator RecordMotionEvidence(TowerSpriteSequence[] layers)
        {
            var camera=All<UnityEngine.Camera>().Single();var follow=camera.GetComponent<UltimaChamada.Camera.CameraFollow>();
            bool wasFollowing=follow && follow.enabled;var cameraPosition=camera.transform.position;float cameraSize=camera.orthographicSize;
            if(follow)follow.enabled=false;
            var targets=new[]{("record-notes",All<Transform>().Single(t=>t.name=="ClueGramophone").GetComponent<SpriteRenderer>(),2.8f),
                ("machine",All<Transform>().Single(t=>t.name=="CoffeeMachine").GetComponent<SpriteRenderer>(),2.4f),
                ("cup",All<Transform>().Single(t=>t.name=="DeskTeacup").GetComponent<SpriteRenderer>(),1.3f),
                ("foliage",All<Transform>().First(t=>t.name.StartsWith("HangingVine_")).GetComponent<SpriteRenderer>(),1.5f)};
            var observations=new System.Text.StringBuilder("frame,time,indices\n");
            try
            {
                for(int i=0;i<32;i++)
                {
                    observations.Append(Time.frameCount).Append(',').Append(Time.time.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append(',')
                        .Append(string.Join(";",layers.Select(l=>l.FrameIndex))).Append('\n');
                    foreach(var target in targets)
                    {
                        var center=target.Item2.bounds.center+Vector3.up*.35f;
                        camera.transform.position=new Vector3(center.x,center.y,-20);camera.orthographicSize=target.Item3;
                        string directory=".superpowers/cafeteria-after-animation/runtime-"+target.Item1;Directory.CreateDirectory(directory);
                        var rt=RenderTexture.GetTemporary(640,560,24);var previous=RenderTexture.active;
                        var image=new Texture2D(640,560,TextureFormat.RGB24,false);
                        try
                        {
                            camera.targetTexture=rt;camera.aspect=640f/560f;camera.Render();RenderTexture.active=rt;
                            image.ReadPixels(new Rect(0,0,640,560),0,0);image.Apply();
                            File.WriteAllBytes(directory+"/frame-"+i.ToString("00")+".png",image.EncodeToPNG());
                        }
                        finally{camera.targetTexture=null;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);Object.Destroy(image);}
                    }
                    yield return new WaitForSeconds(.125f);
                }
                File.WriteAllText(".superpowers/cafeteria-after-animation/runtime-motion.csv",observations.ToString());
            }
            finally{camera.transform.position=cameraPosition;camera.orthographicSize=cameraSize;if(follow)follow.enabled=wasFollowing;}
        }
        [Test] public void LayersUseSupportDepthAndPreserveClues()
        {
            var layers=Layers();
            Assert.That(All<Transform>().Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)),Is.Zero);
            foreach(var layer in layers)
            {
                Assert.That(layer.GetComponent<Collider2D>(),Is.Null);
                var depth=layer.GetComponent<WorldDepthOrder>(); Assert.That(depth,Is.Not.Null,layer.name);
                Assert.That(new SerializedObject(depth).FindProperty("feetAnchor").objectReferenceValue,Is.Not.Null,layer.name);
            }
            foreach(var family in new[]{"Notes","MachineSteam","CupSteam","Record","Vine"})
                Assert.That(layers.Any(s=>AssetDatabase.GetAssetPath(s.GetComponent<SpriteRenderer>().sprite).Contains("/Animations/"+family+"/")),Is.True,"Missing "+family);
            var map=All<Tilemap>().Single();int painted=0;foreach(var cell in map.cellBounds.allPositionsWithin)if(map.HasTile(cell))painted++;Assert.That(painted,Is.EqualTo(768));
            var pairs=new SerializedObject(All<PlazaNarrativePresentation>().Single()).FindProperty("tiles");
            var registered=new HashSet<Object>();
            for(int i=0;i<pairs.arraySize;i++)foreach(var field in new[]{"before","after"})registered.Add(pairs.GetArrayElementAtIndex(i).FindPropertyRelative(field).objectReferenceValue);
            foreach(var p in map.cellBounds.allPositionsWithin)if(map.HasTile(p))Assert.That(registered.Contains(map.GetTile(p)),Is.True);
            Assert.That(All<MemoryPickup>().Length,Is.EqualTo(1));Assert.That(All<ClueInteractable>().Length,Is.EqualTo(2));
            Assert.That(All<InvestigationNpc>().Single().name,Is.EqualTo("DonaMarta"));
            Assert.That(All<DialogueView>().Length,Is.EqualTo(1));Assert.That(All<InteractionPromptView>().Length,Is.EqualTo(1));
            Assert.That(All<InvestigationHudView>().Length,Is.EqualTo(1));Assert.That(All<NotificationView>().Length,Is.EqualTo(1));
            Assert.That(All<SceneExit>().Any(e=>e.name=="PlazaReturnDoor"&&e.Destination=="PlazaTerrainV2Prototype"),Is.True);
        }
        private IEnumerator WalkTo(System.Func<Vector2,bool> goal, string description = "interaction")
        {
            var movement=All<PlayerMovement>().Single();
            var router=movement.GetComponent<FoundationInputRouter>();router.enabled=false;
            movement.SetControlEnabled(true);
            var body=movement.GetComponent<Rigidbody2D>();
            var collider=movement.GetComponent<Collider2D>();
            Physics2D.SyncTransforms();
            Vector2 offset=(Vector2)collider.bounds.center-body.position;
            Vector2 size=(Vector2)collider.bounds.size+Vector2.one*.06f;
            const int width=61,height=45;const float step=.5f;
            Vector2 Point(int id)=>new Vector2(-15+(id%width)*step,-11.5f+(id/width)*step);
            bool Free(int id)=>!Physics2D.OverlapBoxAll(Point(id)+offset,size,0).Any(c=>!c.isTrigger&&!c.transform.IsChildOf(movement.transform));
            int start=Enumerable.Range(0,width*height).Where(Free).OrderBy(id=>(Point(id)-body.position).sqrMagnitude).First();
            var queue=new Queue<int>();var parents=new Dictionary<int,int>{{start,-1}};queue.Enqueue(start);int found=-1;
            while(queue.Count>0)
            {
                int id=queue.Dequeue();if(goal(Point(id))){found=id;break;}
                foreach(int next in new[]{id-1,id+1,id-width,id+width})
                {
                    if(next<0||next>=width*height||Mathf.Abs(next%width-id%width)+Mathf.Abs(next/width-id/width)!=1||parents.ContainsKey(next)||!Free(next))continue;
                    parents[next]=id;queue.Enqueue(next);
                }
            }
            string blockers = found >= 0 ? "" : string.Join("; ", Enumerable.Range(0,width*height)
                .Where(id=>goal(Point(id))).Select(id=>Point(id)+": "+string.Join(", ",
                    Physics2D.OverlapBoxAll(Point(id)+offset,size,0).Where(c=>!c.isTrigger&&!c.transform.IsChildOf(movement.transform))
                        .Select(c=>c.name+" bounds="+c.bounds))));
            Assert.That(found,Is.GreaterThanOrEqualTo(0),"No physical route to "+description+" from "+body.position+". "+blockers);
            var path=new List<Vector2>();for(int n=found;n!=-1;n=parents[n])path.Add(Point(n));path.Reverse();
            foreach(var point in path)
            {
                int ticks=0;
                while(Vector2.Distance(body.position,point)>.11f)
                {
                    Assert.That(ticks++,Is.LessThan(120),"Movement blocked en route to "+point+" at "+body.position);
                    movement.SetMoveInput(Vector2.ClampMagnitude((point-body.position)*3,1));
                    yield return new WaitForFixedUpdate();
                }
            }
            movement.SetMoveInput(Vector2.zero);yield return new WaitForFixedUpdate();
        }
        [UnityTest] public IEnumerator GlobeCabinetChangesAfterAndGlobeRendersAboveTable()
        {
            var table=All<SpriteRenderer>().Single(r=>r.name=="LeftSideCabinet (1)");
            var globe=All<SpriteRenderer>().Single(r=>r.name=="AntiqueGlobe");
            const string before="Assets/Art/Environment/Cafeteria/Before/SideCabinet.png";
            const string after="Assets/Art/Environment/Cafeteria/After/SideCabinet.png";
            yield return null;
            Assert.That(AssetDatabase.GetAssetPath(table.sprite),Is.EqualTo(before));
            Assert.That(globe.sortingOrder,Is.GreaterThan(table.sortingOrder),"Globe must render over its support in Play Mode");
            Recover();yield return null;
            Assert.That(AssetDatabase.GetAssetPath(table.sprite),Is.EqualTo(after));
            Assert.That(globe.sortingOrder,Is.GreaterThan(table.sortingOrder));
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,new LoadSceneParameters(LoadSceneMode.Single));
            scene=SceneManager.GetSceneByPath(ScenePath);yield return null;
            Assert.That(AssetDatabase.GetAssetPath(All<SpriteRenderer>().Single(r=>r.name=="LeftSideCabinet (1)").sprite),Is.EqualTo(before));
        }
        [UnityTest] public IEnumerator DecorativeExaminationKeepsOriginalColorAndClueCount()
        {
            var state=All<InvestigationState>().Single();
            var dialogue=All<DialogueController>().Single();
            var music=Music;
            var initialClueCount=state.CountFound(music);
            foreach(var name in new[]{"AntiqueGlobe","StorageChest"})
            {
                var target=All<InspectableObject>().Single(x=>x.name==name);
                var renderer=target.GetComponent<SpriteRenderer>();
                var initial=renderer.color;
                Assert.That(target.CanInteract,Is.True,name);
                target.Interact();
                Assert.That(dialogue.IsOpen,Is.True,name);
                Assert.That(renderer.color,Is.EqualTo(initial),name+" changed color on first examination");
                dialogue.Close();
                yield return null;
                target.Interact();
                Assert.That(dialogue.IsOpen,Is.True,name+" cannot be reexamined");
                Assert.That(renderer.color,Is.EqualTo(initial),name+" changed color on second examination");
                dialogue.Close();
                yield return null;
                Assert.That(state.CountFound(music),Is.EqualTo(initialClueCount),name+" added a clue");
            }
        }
        [UnityTest] public IEnumerator ExistingInvestigationLoopStillCompletes()
        {
            var layers=Layers();var interaction=All<PlayerInteraction>().Single();var dialogue=All<DialogueController>().Single();
            var state=All<InvestigationState>().Single();
            var pickup=All<MemoryPickup>().Single();var photo=All<ClueInteractable>().Single(c=>c.name=="ClueCafePhoto");
            var hiddenRenderers=new[]{pickup.GetComponent<SpriteRenderer>(),photo.GetComponent<SpriteRenderer>()};
            var targets=new List<MonoBehaviour>{pickup};targets.AddRange(All<ClueInteractable>());targets.Add(All<InvestigationNpc>().Single());
            foreach(var target in targets)
            {
                var collider=target.GetComponent<Collider2D>();
                yield return WalkTo(p=>Vector2.Distance(p,collider.ClosestPoint(p))<.75f,target.name);
                interaction.SetFacingInput(target.transform.position-interaction.transform.position);interaction.RefreshTarget();
                Assert.That(interaction.CurrentTarget,Is.SameAs(target),"Cannot reach "+target.name);
                Assert.That(interaction.TryInteract(),Is.True);dialogue.Close();yield return null;
                if(target!=targets.Last())Assert.That(layers.All(s=>!s.GetComponent<SpriteRenderer>().enabled),Is.True);
            }
            Assert.That(state.CountFound(Music),Is.EqualTo(3));Assert.That(state.IsRecovered(Music),Is.True);
            Assert.That(All<SceneExit>().Any(e=>e.name=="PlazaReturnDoor"&&e.Destination=="PlazaTerrainV2Prototype"),Is.True);
            yield return new WaitForSeconds(.4f);
            Assert.That(hiddenRenderers.All(r=>!r.enabled),Is.True,"Collected clues must stay hidden");
            Assert.That(layers.All(s=>s.GetComponent<SpriteRenderer>().enabled),Is.True);
        }
    }
}
#endif

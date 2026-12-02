#if UNITY_EDITOR
using System.Collections;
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
    public sealed class TowerVisualRevisionSceneTests
    {
        private Scene scene;
        private bool previousBackground;
        [UnitySetUp] public IEnumerator Load()
        {
            previousBackground=Application.runInBackground;Application.runInBackground=true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Tower.unity", new LoadSceneParameters(LoadSceneMode.Single));
            scene = SceneManager.GetSceneByPath("Assets/Scenes/Tower.unity");
            yield return null;
        }
        private T[] All<T>() where T : Component => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();
        [UnityTearDown] public IEnumerator Unload()
        {
            Application.runInBackground=previousBackground;
            foreach (var root in scene.GetRootGameObjects()) root.SetActive(false);
            SceneManager.SetActiveScene(SceneManager.CreateScene("Tower test cleanup"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }
        [UnityTest] public IEnumerator StarryScrollCase_BlocksTheOpenBookAndKeepsTheFrontWalkable()
        {
            var box = All<BoxCollider2D>().Single(c => c.name == "StarryScrollCase");
            Physics2D.SyncTransforms();
            Assert.That(box.OverlapPoint(new Vector2(-10.1f, -2.9f)), Is.True, "The crate base remains solid.");
            Assert.That(box.OverlapPoint(new Vector2(-8.5f, -2.9f)), Is.True, "The open book is also solid.");
            Assert.That(box.OverlapPoint(new Vector2(-8.5f, -3.6f)), Is.False, "The approach in front stays open.");
            Assert.That(box.OverlapPoint(new Vector2(-7.9f, -2.9f)), Is.False, "The right corridor stays open.");
            var movement = All<PlayerMovement>().Single();
            movement.GetComponent<FoundationInputRouter>().enabled = false;
            var body = movement.GetComponent<Rigidbody2D>();
            body.position = new Vector2(-8.5f, -3.8f);
            movement.SetMoveInput(Vector2.up);
            for (var frame = 0; frame < 30; frame++) yield return new WaitForFixedUpdate();
            movement.SetMoveInput(Vector2.zero);
            Assert.That(body.position.y, Is.LessThan(-3.2f), "Elias cannot walk through the book.");
        }
        [Test] public void Ground_Has768CellsAndEveryTileHasBeforeAfterPair()
        {
            var map = All<Tilemap>().Single();
            int painted = 0;
            foreach (var cell in map.cellBounds.allPositionsWithin) if (map.HasTile(cell)) painted++;
            Assert.That(painted, Is.EqualTo(768));
            var presentation = new SerializedObject(All<PlazaNarrativePresentation>().Single());
            var pairs = presentation.FindProperty("tiles");
            Assert.That(pairs.arraySize, Is.EqualTo(16));
            var registered = new HashSet<TileBase>();
            for(int i=0;i<16;i++)
            {
                Assert.That(pairs.GetArrayElementAtIndex(i).FindPropertyRelative("before").objectReferenceValue, Is.Not.Null);
                Assert.That(pairs.GetArrayElementAtIndex(i).FindPropertyRelative("after").objectReferenceValue, Is.Not.Null);
                registered.Add((TileBase)pairs.GetArrayElementAtIndex(i).FindPropertyRelative("before").objectReferenceValue);
                registered.Add((TileBase)pairs.GetArrayElementAtIndex(i).FindPropertyRelative("after").objectReferenceValue);
            }
            foreach (var cell in map.cellBounds.allPositionsWithin)
                if (map.HasTile(cell)) Assert.That(registered.Contains(map.GetTile(cell)), Is.True, "Unregistered floor tile at " + cell);
        }
        [Test] public void Perimeter_HasClosedSidesAndCornerColliders()
        {
            Assert.That(GameObject.Find("Tower/Environment/VisualRevision"), Is.Not.Null);
            var boundary = GameObject.Find("Tower/Environment/VisualRevision/RoomBoundary");
            Assert.That(boundary, Is.Not.Null);
            Assert.That(boundary.GetComponentsInChildren<EdgeCollider2D>().Length, Is.GreaterThanOrEqualTo(7));
            Physics2D.SyncTransforms();
            foreach(var point in new[]{new Vector2(-13.55f,0),new Vector2(13.55f,0),new Vector2(-13.55f,3.5f),new Vector2(13.55f,3.5f),new Vector2(-12f,3.95f),new Vector2(12f,3.95f),new Vector2(-10f,-8.35f),new Vector2(10f,-8.35f)})
                Assert.That(Physics2D.OverlapCircle(point,.25f),Is.Not.Null,"Missing perimeter at "+point);
        }
        [Test] public void Scene_HasNoMissingReferencesAndPreservesNarrativeBaseline()
        {
            Assert.That(All<Transform>().Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)),Is.Zero);
            var memory=AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Tower/Memory_tower.asset");
            Assert.That(memory.RequiredClues.Select(c=>c.Id),Is.EquivalentTo(new[]{"clue_tower_parchment","clue_tower_hourglass_quill","clue_tower_framed_photos"}));
            Assert.That(All<TowerAnimationPresentation>().Length,Is.EqualTo(1));
            Assert.That(All<MemoryPickup>().Length,Is.EqualTo(1),"Missing the parchment memory pickup");
            Assert.That(All<DialogueView>().Length,Is.EqualTo(1));
            Assert.That(All<InteractionPromptView>().Length,Is.EqualTo(1));
            Assert.That(All<InvestigationHudView>().Length,Is.EqualTo(1));
            Assert.That(All<NotificationView>().Length,Is.EqualTo(1));
            foreach(var target in All<MemoryPickup>().Cast<Component>()
                .Concat(All<DialogueView>()).Concat(All<InteractionPromptView>())
                .Concat(All<InvestigationHudView>()).Concat(All<NotificationView>()))
            {
                var fields=new SerializedObject(target).GetIterator();
                while(fields.NextVisible(true))
                    if(fields.propertyType==SerializedPropertyType.ObjectReference)
                        Assert.That(fields.objectReferenceValue,Is.Not.Null,target.name+"."+fields.propertyPath);
            }
            Assert.That(new SerializedObject(All<PlayerInteraction>().Single()).FindProperty("promptView").objectReferenceValue,Is.Not.Null);
            foreach(var pair in new[]{(All<PlazaNarrativePresentation>().Single() as Component,"sprites","renderer"),
                (All<TowerAnimationPresentation>().Single() as Component,"materialTargets","")})
            {
                var items=new SerializedObject(pair.Item1).FindProperty(pair.Item2);
                for(int i=0;i<items.arraySize;i++)
                {
                    var value=items.GetArrayElementAtIndex(i);
                    if(pair.Item3.Length>0)value=value.FindPropertyRelative(pair.Item3);
                    Assert.That(value.objectReferenceValue,Is.Not.Null,pair.Item2+"["+i+"]");
                }
            }
        }
        [UnityTest] public IEnumerator Recovery_ActivatesSequencesAndPreservesSupports()
        {
            var sequences=All<TowerSpriteSequence>();
            Assert.That(sequences.Length,Is.GreaterThan(4));
            Assert.That(sequences.All(s=>!s.GetComponent<SpriteRenderer>().enabled),Is.True);
            var altar=GameObject.Find("Tower/Environment/CentralSanctuary/GreatBellAltar").transform;
            var pos=altar.position;var rot=altar.rotation;var scale=altar.lossyScale;
            var state=All<InvestigationState>().Single();
            var memory=AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Tower/Memory_tower.asset");
            state.DiscoverMemory(memory);foreach(var clue in memory.RequiredClues) state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory,"helena"),Is.True);
            Assert.That(state.IsPresented(memory),Is.False,"After must wait for the recovery video");
            state.CompletePresentation(memory);
            yield return null;
            Assert.That(sequences.All(s=>s.GetComponent<SpriteRenderer>().enabled),Is.True);
            var bell=sequences.SingleOrDefault(s=>s.name=="BellSwing");
            Assert.That(bell,Is.Not.Null,"Missing the PixelLab pendulum sequence");
            var anchor=bell.transform.position;var bellRotation=bell.transform.rotation;
            var first=bell.GetComponent<SpriteRenderer>().sprite;
            yield return new WaitForSeconds(.25f);
            Assert.That(bell.GetComponent<SpriteRenderer>().sprite,Is.Not.SameAs(first));
            Assert.That(bell.transform.position,Is.EqualTo(anchor));Assert.That(bell.transform.rotation,Is.EqualTo(bellRotation));
            Assert.That(altar.position,Is.EqualTo(pos));Assert.That(altar.rotation,Is.EqualTo(rot));Assert.That(altar.lossyScale,Is.EqualTo(scale));
        }
        [Test] public void Reload_StartsBeforeWithHiddenAfterEffects()
        {
            var memory=AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Tower/Memory_tower.asset");
            Assert.That(All<InvestigationState>().Single().IsRecovered(memory),Is.False);
            Assert.That(All<TowerSpriteSequence>().Length,Is.GreaterThan(0));
            Assert.That(All<TowerSpriteSequence>().All(s=>!s.GetComponent<SpriteRenderer>().enabled),Is.True);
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
            const int width=53,height=29;const float step=.5f;
            Vector2 Point(int id)=>new Vector2(-13+(id%width)*step,-8.5f+(id/width)*step);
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
        [UnityTest] public IEnumerator BothCompassSides_AllowPlayerPassage()
        {
            foreach(var destination in new[]{new Vector2(-6,-1),new Vector2(-11,-4.5f),new Vector2(6,-1),new Vector2(11,-4.5f)})
                yield return WalkTo(p=>Vector2.Distance(p,destination)<.2f, destination.ToString());
        }
        [UnityTest] public IEnumerator MovedClues_RemainReachableAndExistingFlowCompletes()
        {
            var interaction=All<PlayerInteraction>().Single();var dialogue=All<DialogueController>().Single();
            var memory=AssetDatabase.LoadAssetAtPath<MemoryData>("Assets/ScriptableObjects/Investigation/Tower/Memory_tower.asset");
            var state=All<InvestigationState>().Single();
            var targets=new List<MonoBehaviour>{All<MemoryPickup>().Single()};
            targets.AddRange(All<ClueInteractable>());targets.Add(All<InvestigationNpc>().Single());
            foreach(var target in targets)
            {
                var collider=target.GetComponent<Collider2D>();
                // UI12-REACH: the game's own reach, a point facingDistance ahead with a range radius (PlayerInteraction),
                // facing the target; the old fixed .75 failed the desk clue PR #25 moved against the back wall.
                var fields=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
                var ahead=(float)typeof(PlayerInteraction).GetField("facingDistance",fields).GetValue(interaction);
                var range=(float)typeof(PlayerInteraction).GetField("range",fields).GetValue(interaction)*.9f;
                yield return WalkTo(p=>{var facing=((Vector2)collider.bounds.center-p).normalized;var point=p+facing*ahead;
                    return Vector2.Distance(point,collider.ClosestPoint(point))<range;});
                interaction.SetFacingInput(collider.bounds.center-interaction.transform.position);interaction.RefreshTarget();
                Assert.That(interaction.CurrentTarget,Is.SameAs(target),"Actual interaction cannot reach "+target.name);
                Assert.That(interaction.TryInteract(),Is.True);dialogue.Close();yield return null;
            }
            Assert.That(state.CountFound(memory),Is.EqualTo(3));
            Assert.That(state.IsRecovered(memory),Is.True);
            // UI12-REACH: S06-RETURN-REV took the door's MemoryGate away and S06-ENDING-ALTAR moved the ending to the bell.
            Assert.That(All<MemoryGate>(),Is.Empty,"The way back to the plaza is never locked.");
            Assert.That(All<SceneEndingInteractable>().Single().CanInteract,Is.True,"The bell is there to end the game.");
        }
    }
}
#endif

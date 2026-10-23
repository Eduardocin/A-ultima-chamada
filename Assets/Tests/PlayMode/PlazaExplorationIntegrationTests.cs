#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UltimaChamada.Player;
using Object=UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("PlazaScene")]
    public class PlazaExplorationIntegrationTests : InputTestFixture
    {
        const string Prefab="Assets/Prefabs/Player/PlazaPlayer.prefab";
        const string Map="Assets/Scenes/PlazaExplorationPrototype.unity";
        Scene scene, loaded; GameObject player; Keyboard keyboard;
        InputActionAsset controls; InputActionReference moveRef,interactRef,cancelRef;
        [Serializable] public class Route { public string id; public Vector2[] points; }
        [Serializable] public class Layout { public Route[] routes; }
        [SetUp] public override void Setup()
        {
            base.Setup(); InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            keyboard=InputSystem.AddDevice<Keyboard>();
            scene=SceneManager.CreateScene("Plaza isolated test",new CreateSceneParameters(LocalPhysicsMode.Physics2D));
        }
        void MakePlayer()
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
            Assert.That(asset,Is.Not.Null,"Plaza player prefab must exist");
            // Prevent the prefab's shared native InputActions from enabling inside the isolated input runtime.
            var staging=new GameObject("Inactive prefab staging");staging.SetActive(false);
            try{player=Object.Instantiate(asset,staging.transform);player.SetActive(false);player.transform.SetParent(null,false);SceneManager.MoveGameObjectToScene(player,scene);}finally{Object.DestroyImmediate(staging);}
            controls=Object.Instantiate(AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Settings/FoundationControls.inputactions"));
            moveRef=InputActionReference.Create(controls.FindAction("Foundation/Move",true));
            interactRef=InputActionReference.Create(controls.FindAction("Foundation/Interact",true));
            cancelRef=InputActionReference.Create(controls.FindAction("Foundation/Cancel",true));
            var data=new SerializedObject(player.GetComponent<PlayerInputReader>());
            data.FindProperty("moveAction").objectReferenceValue=moveRef;
            data.FindProperty("interactAction").objectReferenceValue=interactRef;
            data.FindProperty("cancelAction").objectReferenceValue=cancelRef;data.ApplyModifiedPropertiesWithoutUndo();
            player.SetActive(true);player.GetComponent<PlayerInputReader>().SendMessage("OnApplicationFocus",true);
        }
        [TestCase(1,0)] [TestCase(1,1)] public void PrefabMovesFiveUnitsAndReleaseStops(float x,float y)
        {
            MakePlayer(); player.GetComponent<FoundationInputRouter>().enabled=false;
            var movement=player.GetComponent<PlayerMovement>();var body=player.GetComponent<Rigidbody2D>();body.position=Vector2.zero;
            for(int i=0;i<50;i++){movement.SetMoveInput(new Vector2(x,y));movement.SendMessage("FixedUpdate");scene.GetPhysicsScene2D().Simulate(.02f);}
            Assert.That(body.position.magnitude,Is.EqualTo(5).Within(.05));
            var end=body.position;movement.SetMoveInput(Vector2.zero);movement.SendMessage("FixedUpdate");scene.GetPhysicsScene2D().Simulate(.02f);
            Assert.That(Vector2.Distance(end,body.position),Is.LessThan(.001));
        }
        [Test] public void VirtualKeyboardRoutesToPhysicsAndFocusStops()
        {
            MakePlayer();Press(keyboard.dKey);player.SendMessage("Update");player.SendMessage("FixedUpdate");
            scene.GetPhysicsScene2D().Simulate(.02f);
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity.x,Is.EqualTo(5).Within(.001));
            player.GetComponent<PlayerInputReader>().SendMessage("OnApplicationFocus",false);player.SendMessage("Update");player.SendMessage("FixedUpdate");
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity,Is.EqualTo(Vector2.zero));Release(keyboard.dKey);
        }
        [UnityTest] public IEnumerator SavedMapHasClearRoutesAndNoBrokenScripts()
        {
            // Scene physics checks use native input; only prefab input tests need the mock runtime.
            base.TearDown();
            Assert.That(File.Exists(Map),Is.True,"Saved plaza scene must exist");
            loaded=EditorSceneManager.LoadSceneInPlayMode(Map,new LoadSceneParameters(LoadSceneMode.Additive,LocalPhysicsMode.Physics2D));
            yield return null; Physics2D.SyncTransforms();
            try
            {
                var roots=loaded.GetRootGameObjects();
                foreach(var t in roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)))
                    Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject),Is.Zero,t.name);
                var mapPlayer=roots.SelectMany(r=>r.GetComponentsInChildren<PlayerMovement>(true)).Single();
                var reader=mapPlayer.GetComponent<PlayerInputReader>();reader.enabled=false;mapPlayer.GetComponent<FoundationInputRouter>().enabled=false;
                var physics=loaded.GetPhysicsScene2D(); var hits=new Collider2D[32];var filter=new ContactFilter2D().NoFilter();
                var routes=JsonUtility.FromJson<Layout>(File.ReadAllText("docs/plaza-level-design-layout.json")).routes;
                foreach(var route in routes) for(int segment=1;segment<route.points.Length;segment++)
                {
                    var from=route.points[segment-1];var to=route.points[segment];int steps=Mathf.CeilToInt(Vector2.Distance(from,to)/.5f);
                    for(int i=0;i<=steps;i++)
                    {
                        Vector2 point=Vector2.Lerp(from,to,(float)i/steps);
                        int count=physics.OverlapBox(point,new Vector2(2,2),0,filter,hits);
                        for(int j=0;j<count;j++) Assert.That(hits[j].attachedRigidbody,Is.Not.Null,$"{route.id}: solid {hits[j].name} blocks 2-unit corridor at {point}");
                    }
                }
                var solids=roots.SelectMany(r=>r.GetComponentsInChildren<Collider2D>()).Where(c=>!c.attachedRigidbody).ToArray();
                var body=mapPlayer.GetComponent<Rigidbody2D>();var capsule=mapPlayer.GetComponent<Collider2D>();
                // Keep circulation/perimeter checks in the complete map. Probe each actual footprint
                // independently so a dense neighboring planter cannot invalidate a retreat measurement.
                MakePlayer();player.GetComponent<PlayerInputReader>().enabled=false;player.GetComponent<FoundationInputRouter>().enabled=false;
                var contactBody=player.GetComponent<Rigidbody2D>();var contactCapsule=player.GetComponent<Collider2D>();var contactMovement=player.GetComponent<PlayerMovement>();var contactPhysics=scene.GetPhysicsScene2D();
                foreach(var original in solids)
                {
                    if(Mathf.Max(original.bounds.extents.x,original.bounds.extents.y)>10)continue;
                    var clone=Object.Instantiate(original.gameObject);SceneManager.MoveGameObjectToScene(clone,scene);clone.transform.position=Vector3.zero;clone.transform.localScale=original.transform.lossyScale;Physics2D.SyncTransforms();var solid=clone.GetComponent<Collider2D>();
                    try {
                    foreach(var outward in new[]{Vector2.left,Vector2.right,Vector2.up,Vector2.down,new Vector2(1,1).normalized})
                    {
                        Vector2 contact=solid.bounds.center;
                        float radius=Mathf.Max(solid.bounds.extents.x,solid.bounds.extents.y);
                        contactBody.position=contact+outward*(radius+.8f)-contactCapsule.offset;
                        for(int i=0;i<60;i++) {contactMovement.SetMoveInput(-outward);contactMovement.SendMessage("FixedUpdate");contactPhysics.Simulate(.02f);Assert.That(contactCapsule.Distance(solid).distance,Is.GreaterThan(-.035f),solid.name);}
                        var start=contactBody.position;
                        for(int i=0;i<12;i++){contactMovement.SetMoveInput(outward);contactMovement.SendMessage("FixedUpdate");contactPhysics.Simulate(.02f);}
                        Assert.That(Vector2.Dot(contactBody.position-start,outward),Is.GreaterThan(.2f),"Cannot retreat from "+solid.name);
                    }
                    }finally{Object.DestroyImmediate(clone);}
                }
                foreach(var outward in new[]{Vector2.left,Vector2.right,Vector2.up,Vector2.down})
                {
                    body.position=new Vector2(outward.x*29,outward.y*21);
                    for(int i=0;i<100;i++){mapPlayer.SetMoveInput(outward);mapPlayer.SendMessage("FixedUpdate");physics.Simulate(.02f);}
                    Assert.That(body.position.x,Is.InRange(-31f,31f));Assert.That(body.position.y,Is.InRange(-23f,23f));
                    var start=body.position;for(int i=0;i<15;i++){mapPlayer.SetMoveInput(-outward);mapPlayer.SendMessage("FixedUpdate");physics.Simulate(.02f);}
                    Assert.That(Vector2.Dot(start-body.position,outward),Is.GreaterThan(.2f));
                }
            }
            finally { foreach(var root in loaded.GetRootGameObjects())Object.DestroyImmediate(root); }
            yield return SceneManager.UnloadSceneAsync(loaded);
        }
        [UnityTest] public IEnumerator InterruptedMapLoadCanAlwaysBeCleanedUp()
        {
            base.TearDown();
            loaded=EditorSceneManager.LoadSceneInPlayMode(Map,new LoadSceneParameters(LoadSceneMode.Additive,LocalPhysicsMode.Physics2D));
            yield return null; var originalScene=loaded;
            // Models an assertion/exception stopping the test body before its normal unload.
            yield return CleanupLoadedMap();
            Assert.That(originalScene.isLoaded,Is.False,"Interrupted test must not leave an additive map loaded");
        }
        IEnumerator CleanupLoadedMap()
        {
            if(loaded.IsValid()&&loaded.isLoaded)
            {
                foreach(var root in loaded.GetRootGameObjects())Object.DestroyImmediate(root);
                yield return SceneManager.UnloadSceneAsync(loaded);
            }
            loaded=default;
        }
        [UnityTearDown] public IEnumerator SceneCleanup(){if(player)Object.DestroyImmediate(player);yield return CleanupLoadedMap();yield return SceneManager.UnloadSceneAsync(scene);}
        [TearDown] public override void TearDown()
        {
            if(moveRef)Object.DestroyImmediate(moveRef);if(interactRef)Object.DestroyImmediate(interactRef);if(cancelRef)Object.DestroyImmediate(cancelRef);if(controls)Object.DestroyImmediate(controls);base.TearDown();
        }
    }
}
#endif


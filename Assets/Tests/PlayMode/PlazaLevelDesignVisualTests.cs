#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UltimaChamada.Player;
using Object=UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("PlazaVisual")]
    public class PlazaLevelDesignVisualTests
    {
        const string Evidence="docs/evidence/plaza-level-design";
        Scene loaded;PlayerInputReader reader;Rigidbody2D body;Keyboard keyboard;
        InputActionAsset controls;InputActionReference[] refs;bool background;
        static readonly MethodInfo DynamicUpdate=typeof(InputSystem).GetMethod("Update",BindingFlags.Static|BindingFlags.NonPublic,null,new[]{typeof(InputUpdateType)},null);
        InputSettings.UpdateMode originalUpdate;InputSettings.EditorInputBehaviorInPlayMode originalEditor;InputSettings.BackgroundBehavior originalFocus;
        [SetUp] public void Setup()
        {background=Application.runInBackground;originalUpdate=InputSystem.settings.updateMode;originalEditor=InputSystem.settings.editorInputBehaviorInPlayMode;originalFocus=InputSystem.settings.backgroundBehavior;
            Application.runInBackground=true;InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsInDynamicUpdate;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;}
        [UnitySetUp] public IEnumerator LoadMap()
        {
            loaded=EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/PlazaExplorationPrototype.unity",new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
            keyboard=InputSystem.AddDevice<Keyboard>();
            var root=loaded.GetRootGameObjects().Single(g=>g.name=="Plaza");reader=root.GetComponentInChildren<PlayerInputReader>();reader.enabled=false;
            controls=InputActionAsset.FromJson(File.ReadAllText("Assets/Settings/FoundationControls.inputactions"));
            refs=new[]{"Move","Interact","Cancel"}.Select(n=>InputActionReference.Create(controls.FindAction("Foundation/"+n,true))).ToArray();
            var data=new SerializedObject(reader);int i=0;foreach(string field in new[]{"moveAction","interactAction","cancelAction"})data.FindProperty(field).objectReferenceValue=refs[i++];data.ApplyModifiedPropertiesWithoutUndo();
            reader.enabled=true;reader.SendMessage("OnApplicationFocus",true);body=reader.GetComponent<Rigidbody2D>();yield return null;
        }
        void Send(params Key[] keys){InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));DynamicUpdate.Invoke(null,new object[]{InputUpdateType.Dynamic});reader.SendMessage("OnApplicationFocus",true);}
        [UnityTest] public IEnumerator RevisedPlazaInputProbe()
        {
            var start=body.position;int frame=Time.frameCount;float elapsed=0;
            Send(Key.W);
            while(elapsed<.5f){yield return new WaitForFixedUpdate();elapsed+=Time.fixedDeltaTime;Send(Key.W);}
            var moved=Vector2.Distance(start,body.position);
            var action=refs[0].action;var raw=action.ReadValue<Vector2>();
            File.WriteAllText(Evidence+"/input-diagnostic.json",JsonUtility.ToJson(new Diagnostic{key=keyboard.wKey.ReadValue(),moveX=reader.Move.x,moveY=reader.Move.y,velocityX=body.linearVelocity.x,velocityY=body.linearVelocity.y,simulated=body.simulated,physicsMode=Physics2D.simulationMode.ToString(),control=reader.GetComponent<PlayerMovement>().ControlEnabled,bodyType=body.bodyType.ToString(),rawX=raw.x,rawY=raw.y,actionEnabled=action.enabled,actionName=action.name,controls=string.Join(",",action.controls.Select(c=>c.path)),routerEnabled=reader.GetComponent<FoundationInputRouter>().enabled,deviceAdded=keyboard.added,deviceCount=InputSystem.devices.Count},true));
            Assert.That(Time.frameCount,Is.GreaterThan(frame));Assert.That(moved,Is.EqualTo(5*elapsed).Within(.15f),"Virtual keyboard must drive the real scene player");
            Send();yield return new WaitForFixedUpdate();yield return new WaitForFixedUpdate();Assert.That(body.linearVelocity.magnitude,Is.LessThan(.01f));
            File.WriteAllText(Evidence+"/input-probe.json",JsonUtility.ToJson(new Report{status="completed",visited=1,total=1,firstFrame=frame,lastFrame=Time.frameCount,elapsed=elapsed,displacement=moved},true));
        }
        [UnityTest] public IEnumerator RevisedPlazaLiveWalksRegionsAndCaptures()
        {
            var points=new[]{new Vector2(0,-3.3f),new Vector2(-4,-4),new Vector2(-4,0),new Vector2(-20,0),new Vector2(-20,8),new Vector2(-22,10.4f),new Vector2(-22,13),new Vector2(-22,10.4f),new Vector2(-20,0),new Vector2(-4,0),new Vector2(-4,4),new Vector2(0,6),new Vector2(4,4),new Vector2(4,0),new Vector2(20,0),new Vector2(20,11),new Vector2(20,9.5f),new Vector2(15.5f,9.5f),new Vector2(20,9.5f),new Vector2(20,13),new Vector2(15.5f,13),new Vector2(20,13),new Vector2(20,0),new Vector2(20,-10),new Vector2(18,-10),new Vector2(18,-18),new Vector2(0,-18),new Vector2(-18,-18),new Vector2(-18,-15),new Vector2(-18,-18),new Vector2(0,-18),new Vector2(0,-4),new Vector2(-4,-4),new Vector2(-4,4),new Vector2(0,6),new Vector2(0,21),new Vector2(0,6),new Vector2(-4,4),new Vector2(-4,-4),new Vector2(0,-4),new Vector2(0,-18)};
            var labels=new Dictionary<int,string>{{0,"fountain"},{5,"garden"},{6,"tree-behind"},{7,"tree-front"},{15,"commerce"},{17,"facade-front"},{20,"facade-behind"},{24,"terrace"},{28,"investigation"},{35,"exit"},{40,"returned"}};
            string phase=File.ReadAllText("docs/plaza-level-design-layout.json").Contains("\"art\"")?"art":"blockout";
            float start=Time.time,lastProgress=start;Vector2 previous=body.position;int firstFrame=Time.frameCount;
            for(int index=0;index<points.Length;index++)
            {
                while(Vector2.Distance(body.position,points[index])>.18f)
                {
                    if(Vector2.Distance(previous,body.position)>.08f){previous=body.position;lastProgress=Time.time;}
                    Assert.That(Time.time-lastProgress,Is.LessThan(4),"Live route blocked at "+index+" "+body.position);
                    Assert.That(Time.time-start,Is.LessThan(180),"Tour timeout");
                    var delta=points[index]-body.position;var keys=new List<Key>();if(delta.x>.09f)keys.Add(Key.D);else if(delta.x<-.09f)keys.Add(Key.A);if(delta.y>.09f)keys.Add(Key.W);else if(delta.y<-.09f)keys.Add(Key.S);Send(keys.ToArray());
                    yield return null;
                }
                if(labels.TryGetValue(index,out var label)){Send();yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Evidence+"/"+phase+"-"+label+".png");yield return null;}
                File.WriteAllText(Evidence+"/tour-"+phase+".json",JsonUtility.ToJson(new Report{status=index+1==points.Length?"completed":"running",visited=index+1,total=points.Length,firstFrame=firstFrame,lastFrame=Time.frameCount,elapsed=Time.time-start,x=body.position.x,y=body.position.y,aspect=reader.GetComponentInParent<Transform>().root.GetComponentInChildren<UnityEngine.Camera>().aspect},true));
            }
            Send();Assert.That(Time.frameCount,Is.GreaterThan(firstFrame));
        }
        [Serializable] public class Report {public string status;public int visited,total,firstFrame,lastFrame;public float elapsed,displacement,x,y,aspect;}
        [Serializable] public class Diagnostic {public float key,moveX,moveY,velocityX,velocityY,rawX,rawY;public bool simulated,control,actionEnabled,routerEnabled,deviceAdded;public int deviceCount;public string physicsMode,bodyType,actionName,controls;}
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(reader)reader.enabled=false;
            if(loaded.IsValid()&&loaded.isLoaded){foreach(var root in loaded.GetRootGameObjects())Object.DestroyImmediate(root);yield return SceneManager.UnloadSceneAsync(loaded);}
            if(refs!=null)foreach(var reference in refs)if(reference)Object.DestroyImmediate(reference);if(controls)Object.DestroyImmediate(controls);
        }
        [TearDown] public void TearDown(){if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);InputSystem.settings.updateMode=originalUpdate;InputSystem.settings.editorInputBehaviorInPlayMode=originalEditor;InputSystem.settings.backgroundBehavior=originalFocus;Application.runInBackground=background;}
    }
}
#endif

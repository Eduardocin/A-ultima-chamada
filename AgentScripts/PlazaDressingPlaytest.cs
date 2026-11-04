using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UltimaChamada.Player;

// Temporary live verification commands, not a runtime game system.
public static class PlazaDressingPlaytest
{
    const BindingFlags InstanceFlags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    const BindingFlags StaticFlags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.FlattenHierarchy;
    const string Evidence="docs/evidence/plaza-dressing";
    public static string CaptureOverview()
    {
        if(!EditorApplication.isPlaying||!GameObject.Find("Plaza/Environment/Dressing"))throw new InvalidOperationException("Open dressed plaza in Play Mode");
        var original=UnityEngine.Camera.main;if(!original)throw new InvalidOperationException("Missing main camera");
        var go=new GameObject("PlazaDressingOverview");go.hideFlags=HideFlags.HideAndDontSave;
        var camera=go.AddComponent<UnityEngine.Camera>();camera.CopyFrom(original);camera.enabled=false;camera.transform.position=new Vector3(0,0,-10);camera.orthographicSize=26;
        var target=RenderTexture.GetTemporary(1600,1200,24);var previous=RenderTexture.active;Texture2D pixels=null;
        try
        {
            camera.targetTexture=target;camera.Render();RenderTexture.active=target;
            pixels=new Texture2D(1600,1200,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,1600,1200),0,0);pixels.Apply();
            File.WriteAllBytes(Evidence+"/overview.png",pixels.EncodeToPNG());return "Captured complete map overview with temporary camera";
        }
        finally{camera.targetTexture=null;RenderTexture.active=previous;if(pixels)UnityEngine.Object.DestroyImmediate(pixels);RenderTexture.ReleaseTemporary(target);UnityEngine.Object.DestroyImmediate(go);}
    }
    public static string ProbeLayout()
    {
        var json=File.ReadAllText("docs/plaza-dressing-layout.json");
        var unity=JsonUtility.FromJson<VerificationLayout>(json);
        var reflected=Newtonsoft.Json.JsonConvert.DeserializeObject<VerificationLayout>(json);
        return "Unity detours="+(unity.verificationDetours==null?-1:unity.verificationDetours.Length)+"; Newtonsoft detours="+(reflected.verificationDetours==null?-1:reflected.verificationDetours.Length);
    }
    public static string SetAspect(string aspect)
    {
        var assembly=typeof(Editor).Assembly;var viewType=assembly.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(viewType);
        var selected=viewType.GetProperty("selectedSizeIndex",InstanceFlags);
        if(SessionState.GetInt("PlazaDressingOriginalSize",-1)<0)SessionState.SetInt("PlazaDressingOriginalSize",(int)selected.GetValue(view));
        var sizesType=assembly.GetType("UnityEditor.GameViewSizes");var instance=sizesType.GetProperty("instance",StaticFlags).GetValue(null);
        var group=sizesType.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});
        var texts=(string[])group.GetType().GetMethod("GetDisplayTexts").Invoke(group,null);
        int index=Array.FindIndex(texts,s=>s.StartsWith(aspect+" "));
        if(index<0&&aspect=="4:3")index=Array.FindIndex(texts,s=>s.StartsWith("Plaza dressing validation 4:3"));
        if(index<0&&aspect=="4:3")
        {
            var type=assembly.GetType("UnityEditor.GameViewSize");var mode=assembly.GetType("UnityEditor.GameViewSizeType");
            var size=Activator.CreateInstance(type,InstanceFlags,null,new object[]{Enum.Parse(mode,"AspectRatio"),4,3,"Plaza dressing validation 4:3"},null);
            group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});index=texts.Length;
            SessionState.SetInt("PlazaDressingCustomSize",index);
        }
        if(index<0)throw new InvalidOperationException("Missing Game View aspect "+aspect);
        selected.SetValue(view,index);view.Repaint();return "Selected actual Game View "+aspect;
    }
    public static string RestoreAspect()
    {
        var assembly=typeof(Editor).Assembly;var type=assembly.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(type);
        int original=SessionState.GetInt("PlazaDressingOriginalSize",-1);if(original>=0)type.GetProperty("selectedSizeIndex",InstanceFlags).SetValue(view,original);
        var sizes=assembly.GetType("UnityEditor.GameViewSizes");var instance=sizes.GetProperty("instance",StaticFlags).GetValue(null);
        var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});
        var texts=(string[])group.GetType().GetMethod("GetDisplayTexts").Invoke(group,null);
        // Unity 6.5 expects an absolute group index, including built-in entries.
        for(int custom=texts.Length-1;custom>=0;custom--)
            if(texts[custom].StartsWith("Plaza dressing validation"))group.GetType().GetMethod("RemoveCustomSize").Invoke(group,new object[]{custom});
        SessionState.SetInt("PlazaDressingOriginalSize",-1);SessionState.SetInt("PlazaDressingCustomSize",-1);view.Repaint();return "Restored original Game View preset";
    }
    public static string StartTour(string name)
    {
        if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play Mode first");
        var player=GameObject.Find("Plaza/PlazaPlayer");if(!player)throw new InvalidOperationException("Wrong scene");
        var body=player.GetComponent<Rigidbody2D>();if(Vector2.Distance(body.position,new Vector2(0,-18))>.5f)throw new InvalidOperationException("Reload scene: tour starts at authored spawn without teleports");
        var points=new[]{new Vector2(0,-4),new Vector2(-4,-4),new Vector2(-6,-4.4f),new Vector2(-4,-4.4f),new Vector2(-4,-6),new Vector2(-6,-6),new Vector2(-4,-6),new Vector2(-4,0),new Vector2(-20,0),new Vector2(-20,8),new Vector2(-23,8),new Vector2(-20,8),new Vector2(-20,5),new Vector2(-23,5),new Vector2(-20,5),new Vector2(-20,0),new Vector2(-4,0),new Vector2(-4,4),new Vector2(0,6),new Vector2(4,4),new Vector2(4,0),new Vector2(20,0),new Vector2(20,8),new Vector2(20,0),new Vector2(4,0),new Vector2(4,4),new Vector2(0,6),new Vector2(-4,4),new Vector2(-4,-4),new Vector2(0,-4),new Vector2(0,-18),new Vector2(-18,-18),new Vector2(-18,-15),new Vector2(-18,-18),new Vector2(0,-18),new Vector2(0,-4),new Vector2(-4,-4),new Vector2(-4,4),new Vector2(0,6),new Vector2(0,21),new Vector2(0,6),new Vector2(-4,4),new Vector2(-4,-4),new Vector2(0,-4),new Vector2(0,-18)};
        var captures=new Dictionary<int,string>{{0,"fountain"},{2,"bench-behind"},{5,"bench-front"},{9,"garden"},{10,"tree-behind"},{13,"tree-front"},{22,"commerce"},{32,"investigation"},{39,"exit"},{44,"returned"}};
        if(!name.EndsWith("-edges",StringComparison.Ordinal))
        {
            var detours=Newtonsoft.Json.JsonConvert.DeserializeObject<VerificationLayout>(File.ReadAllText("docs/plaza-dressing-layout.json")).verificationDetours;
            if(detours==null||detours.Any(d=>d.stops==null))throw new InvalidOperationException("Invalid verification detours");
            var extended=new List<Vector2>();var labels=new Dictionary<int,string>();
            for(int i=0;i<points.Length;i++)
            {
                extended.Add(points[i]);if(captures.TryGetValue(i,out var label))labels[extended.Count-1]=label;
                foreach(var detour in detours.Where(d=>d.afterWaypoint==i))foreach(var stop in detour.stops)
                {extended.Add(stop.point);if(!string.IsNullOrEmpty(stop.capture))labels[extended.Count-1]=stop.capture;}
            }
            points=extended.ToArray();captures=labels;
        }
        if(name.EndsWith("-edges",StringComparison.Ordinal))
        {
            points=new[]{new Vector2(-30,-18),new Vector2(-30,-22),new Vector2(30,-22),new Vector2(30,22),new Vector2(-30,22),new Vector2(-30,-18),new Vector2(0,-18)};
            captures=new Dictionary<int,string>{{1,"southwest"},{2,"southeast"},{3,"northeast"},{4,"northwest"},{6,"returned"}};
        }
        Directory.CreateDirectory(Evidence);Directory.CreateDirectory("Logs/PlazaDressing");
        var reader=player.GetComponent<PlayerInputReader>();reader.SendMessage("OnApplicationFocus",true);
        // Keep verification independent of cached InputAction state left by prior fixture runs.
        // References are replaced only on the live player and restored before leaving Play Mode.
        var fields=new[]{"moveAction","interactAction","cancelAction"}.Select(n=>typeof(PlayerInputReader).GetField(n,InstanceFlags)).ToArray();
        var originalReferences=fields.Select(f=>(InputActionReference)f.GetValue(reader)).ToArray();
        var controls=InputActionAsset.FromJson(originalReferences[0].asset.ToJson());
        var temporaryReferences=originalReferences.Select(r=>InputActionReference.Create(controls.FindAction(r.action.id.ToString(),true))).ToArray();
        reader.enabled=false;for(int i=0;i<fields.Length;i++)fields[i].SetValue(reader,temporaryReferences[i]);reader.enabled=true;
        // InputSystem.Update() chooses the Editor buffer when Game View lacks focus.
        // Dispatch Dynamic explicitly for this headless verification session (package 1.20).
        var dynamicUpdate=typeof(InputSystem).GetMethod("Update",StaticFlags,null,new[]{typeof(InputUpdateType)},null);
        if(dynamicUpdate==null)throw new InvalidOperationException("Dynamic verification update unavailable");
        Action focusAfterInput=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic&&reader)reader.SendMessage("OnApplicationFocus",true);};
        InputSystem.onAfterUpdate+=focusAfterInput;
        var keyboard=InputSystem.AddDevice<Keyboard>("PlazaDressingVerificationKeyboard");
        var originalEditorInput=InputSystem.settings.editorInputBehaviorInPlayMode;
        var originalInputBackground=InputSystem.settings.backgroundBehavior;
        SessionState.SetInt("PlazaDressingOriginalEditorInput",(int)originalEditorInput);
        SessionState.SetInt("PlazaDressingOriginalInputBackground",(int)originalInputBackground);
        SessionState.SetBool("PlazaDressingEditorInputOverridden",true);
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        int index=0,lastFrame=-1,firstFrame=Time.frameCount;double start=EditorApplication.timeSinceStartup,lastProgress=start,lastWritten=0;Vector2 previous=body.position;
        EditorApplication.CallbackFunction tick=null;
        Action<string> finish=status=>
        {
            EditorApplication.update-=tick;
            InputSystem.onAfterUpdate-=focusAfterInput;
            InputSystem.settings.editorInputBehaviorInPlayMode=originalEditorInput;
            InputSystem.settings.backgroundBehavior=originalInputBackground;
            SessionState.SetBool("PlazaDressingEditorInputOverridden",false);
            if(keyboard.added)InputSystem.RemoveDevice(keyboard);
            if(reader){reader.enabled=false;for(int i=0;i<fields.Length;i++)fields[i].SetValue(reader,originalReferences[i]);reader.enabled=true;}
            foreach(var reference in temporaryReferences)UnityEngine.Object.DestroyImmediate(reference);
            UnityEngine.Object.DestroyImmediate(controls);
            var position=body?body.position:previous;var camera=UnityEngine.Camera.main;
            File.WriteAllText("Logs/PlazaDressing/tour-"+name+".json",JsonUtility.ToJson(new TourResult{status=status,visited=index,total=points.Length,firstFrame=firstFrame,lastFrame=Time.frameCount,x=position.x,y=position.y,aspect=camera?camera.aspect:0,elapsed=EditorApplication.timeSinceStartup-start},true));
        };
        tick=()=>
        {
            try
            {
                if(!EditorApplication.isPlaying||!body){finish("interrupted");return;}
                if(Time.frameCount==lastFrame)return;lastFrame=Time.frameCount;
                double now=EditorApplication.timeSinceStartup;
                if(Vector2.Distance(body.position,previous)>.1f){lastProgress=now;previous=body.position;}
                if(now-start>150||now-lastProgress>12){finish("blocked");return;}
                Vector2 delta=points[index]-body.position;
                if(delta.magnitude<.18f)
                {
                    if(captures.TryGetValue(index,out var label))ScreenCapture.CaptureScreenshot(Evidence+"/"+name+"-"+label+".png");
                    index++;if(index>=points.Length){finish("completed");return;}delta=points[index]-body.position;
                }
                var keys=new List<Key>();if(delta.x>.09f)keys.Add(Key.D);else if(delta.x<-.09f)keys.Add(Key.A);
                if(delta.y>.09f)keys.Add(Key.W);else if(delta.y<-.09f)keys.Add(Key.S);
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys.ToArray()));
                dynamicUpdate.Invoke(null,new object[]{InputUpdateType.Dynamic});
                if(now-lastWritten>1)
                {
                    lastWritten=now;File.WriteAllText("Logs/PlazaDressing/tour-"+name+".json",JsonUtility.ToJson(new TourResult{status="running",visited=index,total=points.Length,firstFrame=firstFrame,lastFrame=Time.frameCount,x=body.position.x,y=body.position.y,aspect=UnityEngine.Camera.main.aspect,elapsed=now-start},true));
                }
            }
            catch(Exception ex){finish("error: "+ex.Message);}
        };
        EditorApplication.update+=tick;return "Started continuous keyboard tour; progress in Logs/PlazaDressing/tour-"+name+".json";
    }
    [Serializable] public class TourResult {public string status;public int visited,total,firstFrame,lastFrame;public float x,y,aspect;public double elapsed;}
    [Serializable] public class VerificationLayout {public Detour[] verificationDetours;}
    [Serializable] public class Detour {public int afterWaypoint;public Stop[] stops;}
    [Serializable] public class Stop {public Vector2 point;public string capture;}
}

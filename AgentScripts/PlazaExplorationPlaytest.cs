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
public static class PlazaExplorationPlaytest
{
    const BindingFlags InstanceFlags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    const BindingFlags StaticFlags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.FlattenHierarchy;
    const string Evidence="docs/evidence/plaza-exploration";
    public static string SetAspect(string aspect)
    {
        var assembly=typeof(Editor).Assembly;var viewType=assembly.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(viewType);
        var selected=viewType.GetProperty("selectedSizeIndex",InstanceFlags);
        if(SessionState.GetInt("PlazaExplorationOriginalSize",-1)<0)SessionState.SetInt("PlazaExplorationOriginalSize",(int)selected.GetValue(view));
        var sizesType=assembly.GetType("UnityEditor.GameViewSizes");var instance=sizesType.GetProperty("instance",StaticFlags).GetValue(null);
        var group=sizesType.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});
        var texts=(string[])group.GetType().GetMethod("GetDisplayTexts").Invoke(group,null);
        int index=Array.FindIndex(texts,s=>s.StartsWith(aspect+" "));
        if(index<0&&aspect=="4:3")index=Array.FindIndex(texts,s=>s.StartsWith("Plaza exploration validation 4:3"));
        if(index<0&&aspect=="4:3")
        {
            var type=assembly.GetType("UnityEditor.GameViewSize");var mode=assembly.GetType("UnityEditor.GameViewSizeType");
            var size=Activator.CreateInstance(type,InstanceFlags,null,new object[]{Enum.Parse(mode,"AspectRatio"),4,3,"Plaza exploration validation 4:3"},null);
            group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});index=texts.Length;
            SessionState.SetInt("PlazaExplorationCustomSize",index);
        }
        if(index<0)throw new InvalidOperationException("Missing Game View aspect "+aspect);
        selected.SetValue(view,index);view.Repaint();return "Selected actual Game View "+aspect;
    }
    public static string RestoreAspect()
    {
        var assembly=typeof(Editor).Assembly;var type=assembly.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(type);
        int original=SessionState.GetInt("PlazaExplorationOriginalSize",-1);if(original>=0)type.GetProperty("selectedSizeIndex",InstanceFlags).SetValue(view,original);
        var sizes=assembly.GetType("UnityEditor.GameViewSizes");var instance=sizes.GetProperty("instance",StaticFlags).GetValue(null);
        var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});
        var texts=(string[])group.GetType().GetMethod("GetDisplayTexts").Invoke(group,null);
        // Unity 6.5 expects an absolute group index, including built-in entries.
        for(int custom=texts.Length-1;custom>=0;custom--)
            if(texts[custom].StartsWith("Plaza exploration validation"))group.GetType().GetMethod("RemoveCustomSize").Invoke(group,new object[]{custom});
        SessionState.SetInt("PlazaExplorationOriginalSize",-1);SessionState.SetInt("PlazaExplorationCustomSize",-1);view.Repaint();return "Restored original Game View preset";
    }
    public static string StartTour(string name)
    {
        if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play Mode first");
        var player=GameObject.Find("Plaza/PlazaPlayer");if(!player)throw new InvalidOperationException("Wrong scene");
        var body=player.GetComponent<Rigidbody2D>();if(Vector2.Distance(body.position,new Vector2(0,-18))>.5f)throw new InvalidOperationException("Reload scene: tour starts at authored spawn without teleports");
        var reader=player.GetComponent<PlayerInputReader>();reader.SendMessage("OnApplicationFocus",true);
        var keyboard=InputSystem.AddDevice<Keyboard>("PlazaVerificationKeyboard");
        var points=new[]{new Vector2(0,-4),new Vector2(-4,-4),new Vector2(-6,-4.4f),new Vector2(-4,-4.4f),new Vector2(-4,-6),new Vector2(-6,-6),new Vector2(-4,-6),new Vector2(-4,0),new Vector2(-20,0),new Vector2(-20,8),new Vector2(-23,8),new Vector2(-20,8),new Vector2(-20,5),new Vector2(-23,5),new Vector2(-20,5),new Vector2(-20,0),new Vector2(-4,0),new Vector2(-4,4),new Vector2(0,6),new Vector2(4,4),new Vector2(4,0),new Vector2(20,0),new Vector2(20,8),new Vector2(20,0),new Vector2(4,0),new Vector2(4,4),new Vector2(0,6),new Vector2(-4,4),new Vector2(-4,-4),new Vector2(0,-4),new Vector2(0,-18),new Vector2(-18,-18),new Vector2(-18,-15),new Vector2(-18,-18),new Vector2(0,-18),new Vector2(0,-4),new Vector2(-4,-4),new Vector2(-4,4),new Vector2(0,6),new Vector2(0,21),new Vector2(0,6),new Vector2(-4,4),new Vector2(-4,-4),new Vector2(0,-4),new Vector2(0,-18)};
        var captures=new Dictionary<int,string>{{0,"fountain"},{2,"bench-behind"},{5,"bench-front"},{9,"garden"},{10,"tree-behind"},{13,"tree-front"},{22,"commerce"},{32,"investigation"},{39,"exit"},{44,"returned"}};
        if(name.EndsWith("-edges",StringComparison.Ordinal))
        {
            points=new[]{new Vector2(-30,-18),new Vector2(-30,-22),new Vector2(30,-22),new Vector2(30,22),new Vector2(-30,22),new Vector2(-30,-18),new Vector2(0,-18)};
            captures=new Dictionary<int,string>{{1,"southwest"},{2,"southeast"},{3,"northeast"},{4,"northwest"},{6,"returned"}};
        }
        Directory.CreateDirectory(Evidence);Directory.CreateDirectory("Logs/PlazaExploration");
        int index=0,lastFrame=-1,firstFrame=Time.frameCount;double start=EditorApplication.timeSinceStartup,lastProgress=start,lastWritten=0;Vector2 previous=body.position;
        EditorApplication.CallbackFunction tick=null;
        Action<string> finish=status=>
        {
            EditorApplication.update-=tick;
            if(keyboard.added)InputSystem.RemoveDevice(keyboard);
            File.WriteAllText("Logs/PlazaExploration/tour-"+name+".json",JsonUtility.ToJson(new TourResult{status=status,visited=index,total=points.Length,firstFrame=firstFrame,lastFrame=Time.frameCount,x=body.position.x,y=body.position.y,aspect=UnityEngine.Camera.main.aspect,elapsed=EditorApplication.timeSinceStartup-start},true));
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
                if(now-lastWritten>1)
                {
                    lastWritten=now;File.WriteAllText("Logs/PlazaExploration/tour-"+name+".json",JsonUtility.ToJson(new TourResult{status="running",visited=index,total=points.Length,firstFrame=firstFrame,lastFrame=Time.frameCount,x=body.position.x,y=body.position.y,aspect=UnityEngine.Camera.main.aspect,elapsed=now-start},true));
                }
            }
            catch(Exception ex){finish("error: "+ex.Message);}
        };
        EditorApplication.update+=tick;return "Started continuous keyboard tour; progress in Logs/PlazaExploration/tour-"+name+".json";
    }
    [Serializable] public class TourResult {public string status;public int visited,total,firstFrame,lastFrame;public float x,y,aspect;public double elapsed;}
}

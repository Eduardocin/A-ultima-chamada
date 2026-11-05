using System;
using System.IO;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

// Submit verification inside the supported NUnit/UnityTest context; no manual input-runtime reset.
public static class PlazaLevelDesignPlaytest
{
    public static string ProbeInput()=>Submit("RevisedPlazaInputProbe","probe");
    public static string StartTour(string name)=>Submit("RevisedPlazaLiveWalksRegionsAndCaptures",name);
    static string Submit(string method,string name)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode before starting the test runner");
        for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Dirty scene preserved");
        var api=ScriptableObject.CreateInstance<TestRunnerApi>();api.hideFlags=HideFlags.HideAndDontSave;
        api.RegisterCallbacks(new Results(api,name));
        try{api.Execute(new ExecutionSettings(new Filter{testMode=TestMode.PlayMode,testNames=new[]{"UltimaChamada.Tests.PlazaLevelDesignVisualTests."+method}}));}
        catch{UnityEngine.Object.DestroyImmediate(api);throw;}
        return "Submitted UnityTest "+method+"; inspect completed callback report before claiming success";
    }
    class Results : ICallbacks
    {
        readonly TestRunnerApi api;readonly string name;
        public Results(TestRunnerApi api,string name){this.api=api;this.name=name;}
        public void RunStarted(ITestAdaptor test){}
        public void TestStarted(ITestAdaptor test){}
        public void TestFinished(ITestResultAdaptor result){}
        public void RunFinished(ITestResultAdaptor result)
        {
            File.WriteAllText("docs/evidence/plaza-level-design/runner-"+name+".json",JsonConvert.SerializeObject(new{status="completed",result.ResultState,passed=result.PassCount,failed=result.FailCount,skipped=result.SkipCount,duration=result.Duration},Formatting.Indented));
            api.UnregisterCallbacks(this);UnityEngine.Object.DestroyImmediate(api);
        }
    }
}

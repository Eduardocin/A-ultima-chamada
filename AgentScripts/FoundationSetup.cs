using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

// Run through Unity Pipeline: run_script --file AgentScripts/FoundationSetup.cs --entry FoundationSetup.CreateControls
public static class FoundationSetup
{
    public static string CreateControls()
    {
        const string path = "Assets/Settings/FoundationControls.inputactions";
        if (File.Exists(path)) return "Preserved existing FoundationControls";
        var controls = ScriptableObject.CreateInstance<InputActionAsset>();
        try
        {
            controls.name = "FoundationControls";
            var map = controls.AddActionMap("Foundation");
            var move = map.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            AddMovementBindings(move);
            map.AddAction("Interact", InputActionType.Button, "<Keyboard>/e", interactions: "Press(behavior=0)");
            map.AddAction("Cancel", InputActionType.Button, "<Keyboard>/escape", interactions: "Press(behavior=0)");
            File.WriteAllText(path, controls.ToJson());
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return path;
        }
        finally { Object.DestroyImmediate(controls); }
    }

    public static string UnifyMovementBindings()
    {
        const string path = "Assets/Settings/FoundationControls.inputactions";
        var controls = InputActionAsset.FromJson(File.ReadAllText(path));
        try
        {
            var move = controls.FindAction("Foundation/Move", true);
            while (move.bindings.Count > 0) move.ChangeBinding(0).Erase();
            AddMovementBindings(move);
            File.WriteAllText(path, controls.ToJson());
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return "Unified Move bindings, preserving action IDs and asset GUID";
        }
        finally { Object.DestroyImmediate(controls); }
    }

    private static void AddMovementBindings(InputAction move)
    {
        move.AddCompositeBinding("2DVector(mode=1)")
            .With("Up", "<Keyboard>/w").With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/s").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/a").With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/d").With("Right", "<Keyboard>/rightArrow");
    }
}

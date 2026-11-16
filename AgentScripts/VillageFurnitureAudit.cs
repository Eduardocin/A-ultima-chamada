using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UltimaChamada.World;

// Read-only audit of the current V2; never opens, saves, or presents a scene.
public static class VillageFurnitureAudit
{
    public static string Audit()
    {
        var scene = SceneManager.GetSceneByPath("Assets/Scenes/PlazaTerrainV2Prototype.unity");
        if (!scene.isLoaded) throw new System.InvalidOperationException("Current V2 must already be loaded");
        var root = scene.GetRootGameObjects().Single(g => g.name == "Plaza");
        var presenter = root.GetComponentInChildren<VillageDecorPresentation>(true);
        var bindings = presenter ? new SerializedObject(presenter).FindProperty("bindings") : null;
        var items = new JArray();
        foreach (var renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
        {
            string asset = AssetDatabase.GetAssetPath(renderer.sprite);
            if (!new[] { "Bench", "Wall", "Fence" }.Any(s => asset.Contains(s))) continue;
            bool bound = false;
            if (bindings != null) for (int i = 0; i < bindings.arraySize; i++)
                bound |= bindings.GetArrayElementAtIndex(i).FindPropertyRelative("renderer").objectReferenceValue == renderer;
            items.Add(new JObject { ["path"] = AnimationUtility.CalculateTransformPath(renderer.transform, null), ["sprite"] = asset,
                ["position"] = renderer.transform.position.ToString("R"), ["size"] = renderer.bounds.size.ToString("R"), ["villageBinding"] = bound });
        }
        var report = new JObject { ["scene"] = scene.path, ["playing"] = Application.isPlaying, ["dirty"] = scene.isDirty,
            ["fountain"] = AssetDatabase.GetAssetPath(root.transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>().sprite), ["items"] = items };
        Directory.CreateDirectory("docs/evidence/village-furniture"); File.WriteAllText("docs/evidence/village-furniture/audit.json", report.ToString());
        return report.ToString();
    }
}

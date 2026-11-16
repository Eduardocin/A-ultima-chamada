using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class PlazaPresentationAudit
{
    const string Evidence = "docs/evidence/presentation-panel";
    static string Id(UnityEngine.Object value) => value ? GlobalObjectId.GetGlobalObjectIdSlow(value).ToString() : "null";
    public static string Snapshot(string name)
    {
        var scene = SceneManager.GetSceneByPath("Assets/Scenes/PlazaTerrainV2Prototype.unity");
        if (EditorApplication.isPlaying || !scene.IsValid() || !scene.isLoaded) throw new Exception("V2 Edit Mode required");
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Component>(true)).Where(c => c).ToArray();
        var protectedComponents = new JObject();
        foreach (var c in all)
        {
            if (c is SpriteRenderer || c is Tilemap || c is ParticleSystem || c is ParticleSystemRenderer
                || c.GetType().Name == "Light2D" || c is UnityEngine.Rendering.SortingGroup) continue;
            string json = EditorJsonUtility.ToJson(c);
            json = System.Text.RegularExpressions.Regex.Replace(json, "\\{\\\"instanceID\\\":(-?[0-9]+)\\}", match =>
                new JObject { ["globalId"] = Id(EditorUtility.EntityIdToObject((EntityId)int.Parse(match.Groups[1].Value))) }.ToString(Newtonsoft.Json.Formatting.None));
            protectedComponents[Id(c)] = JObject.Parse(json);
        }
        var sprites = new JObject(); foreach (var renderer in all.OfType<SpriteRenderer>()) sprites[Id(renderer)] = Id(renderer.sprite);
        var cells = new JObject();
        foreach (var map in all.OfType<Tilemap>()) foreach (var p in map.cellBounds.allPositionsWithin)
            if (map.HasTile(p)) cells[Id(map) + ":" + p] = new JObject { ["tile"] = Id(map.GetTile(p)),
                ["color"] = map.GetColor(p).ToString("R"), ["matrix"] = map.GetTransformMatrix(p).ToString("R"),
                ["flags"] = map.GetTileFlags(p).ToString() };
        Directory.CreateDirectory(Evidence);
        File.WriteAllText(Evidence + "/" + name + ".json", new JObject { ["scene"] = scene.path,
            ["dirty"] = scene.isDirty, ["protected"] = protectedComponents, ["sprites"] = sprites, ["cells"] = cells,
            ["transforms"] = all.OfType<Transform>().Count() }.ToString());
        return $"{name}: {protectedComponents.Count} protected components, {sprites.Count} sprites, {cells.Count} cells";
    }
}

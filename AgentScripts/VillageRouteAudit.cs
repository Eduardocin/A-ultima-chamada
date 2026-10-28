using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Read-only source for the route ornamentation proposal. No scene/save/presentation writes.
public static class VillageRouteAudit
{
    public static string Audit()
    {
        var scene = SceneManager.GetSceneByPath("Assets/Scenes/PlazaTerrainV2Prototype.unity");
        if (!scene.isLoaded) throw new System.InvalidOperationException("Current V2 must already be loaded");
        var plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza"); var ground = plaza.transform.Find("Grid/TerrainV2Ground").GetComponent<Tilemap>();
        var palette = JObject.Parse(File.ReadAllText("docs/aurora-ground-hierarchy-layout.json"))["tints"];
        var cells = new JArray();
        foreach (var p in ground.cellBounds.allPositionsWithin)
        {
            var tile = ground.GetTile(p); if (!tile) continue; string path = AssetDatabase.GetAssetPath(tile); var c = ground.GetColor(p); string kind = "green";
            if (path.Contains("/Stone/"))
            {
                kind = "unknown";
                foreach (JProperty state in palette) foreach (JProperty entry in state.Value)
                { var a = (JArray)entry.Value; if (Mathf.Abs(c.r-(float)a[0])+Mathf.Abs(c.g-(float)a[1])+Mathf.Abs(c.b-(float)a[2])<.005f) kind = entry.Name; }
            }
            var center = ground.GetCellCenterWorld(p); cells.Add(new JObject { ["x"] = p.x, ["y"] = p.y, ["wx"] = center.x, ["wy"] = center.y, ["kind"] = kind });
        }
        var sprites = new JArray(plaza.transform.Find("Environment").GetComponentsInChildren<SpriteRenderer>(true).Where(s => s.sprite && s.gameObject.activeInHierarchy).Select(s => new JObject {
            ["path"] = AnimationUtility.CalculateTransformPath(s.transform,null), ["asset"] = AssetDatabase.GetAssetPath(s.sprite), ["x"] = s.transform.position.x, ["y"] = s.transform.position.y,
            ["bounds"] = new JArray(s.bounds.min.x,s.bounds.min.y,s.bounds.max.x,s.bounds.max.y) }));
        var solids = new JArray(plaza.GetComponentsInChildren<Collider2D>(true).Where(c => c.enabled && c.gameObject.activeInHierarchy && !c.isTrigger).Select(c => new JObject {
            ["path"] = AnimationUtility.CalculateTransformPath(c.transform,null), ["bounds"] = new JArray(c.bounds.min.x,c.bounds.min.y,c.bounds.max.x,c.bounds.max.y) }));
        var report = new JObject { ["scene"] = scene.path, ["playing"] = Application.isPlaying, ["dirty"] = scene.isDirty, ["cells"] = cells, ["sprites"] = sprites, ["solids"] = solids };
        Directory.CreateDirectory("docs/evidence/village-route-borders"); File.WriteAllText("docs/evidence/village-route-borders/audit.json",report.ToString());
        return "Read-only current V2: " + cells.Count + " cells; " + string.Join(", ",cells.GroupBy(c=>(string)c["kind"]).Select(g=>g.Key+"="+g.Count())) + "; " + solids.Count + " solids; dirty=" + scene.isDirty;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UltimaChamada.World;
using Object = UnityEngine.Object;

namespace UltimaChamada.EditorTools
{
    // PAINEL-02..05: swaps the V2 presentation in place (sprites, tiles, decor bindings, water) without rebuilding layout.
    // Everything is resolved and validated first; only then one collapsed Undo group mutates the scene.
    public static class PlazaPresentation
    {
        public const string ScenePath = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
        const string ConfigPath = "Assets/Editor/Aurora/PlazaPresentationPairs.json";
        const string TileRoot = "/AuroraTerrainV2/";
        const float TintTolerance = .004f;

        [Serializable] class Pair { public string before, after; }
        [Serializable] class Tint { public float[] before, after; }
        [Serializable] class Config { public Pair[] pairs; public Tint[] tints; }

        struct DecorBinding { public SpriteRenderer renderer; public Sprite before, after; public Light2D light; }

        sealed class Plan
        {
            public GameObject plaza;
            public SpriteRenderer fountain;
            public Sprite fountainBefore, fountainAfter;
            public readonly List<(Tilemap map, Vector3Int cell, TileBase target)> cells = new List<(Tilemap, Vector3Int, TileBase)>();
            public readonly List<(SpriteRenderer renderer, Sprite target)> sprites = new List<(SpriteRenderer, Sprite)>();
            public readonly List<(Light2D light, bool enabled)> lights = new List<(Light2D, bool)>();
            public readonly List<VillageDecorPresentation> decor = new List<VillageDecorPresentation>();
            public readonly List<FountainWaterEffect> water = new List<FountainWaterEffect>();
            public (Color before, Color after)[] tints;
            public GameObject marker;
        }

        static InvalidOperationException Fail(string message) => new InvalidOperationException("Before/After: " + message);
        static Color Rgb(float[] c) => c != null && c.Length >= 3 ? new Color(c[0], c[1], c[2], 1) : throw Fail("tint inválido na configuração");
        static bool Near(Color a, Color b) => Mathf.Abs(a.r - b.r) < TintTolerance && Mathf.Abs(a.g - b.g) < TintTolerance
            && Mathf.Abs(a.b - b.b) < TintTolerance && Mathf.Abs(a.a - b.a) < TintTolerance;

        /// <summary>The loaded V2 scene, or an invalid Scene when it is not open.</summary>
        public static Scene FindOpenScene()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && scene.path == ScenePath) return scene;
            }
            return default;
        }

        /// <summary>"Before" or "After", read from the fountain sprite; throws when the scene is not a valid V2.</summary>
        public static string GetState(Scene scene)
        {
            var config = LoadConfig();
            var plaza = FindPlaza(scene);
            var (fountain, before, after) = FindFountain(plaza, config);
            if (fountain.sprite == after) return "After";
            if (fountain.sprite == before) return "Before";
            throw Fail("a fonte usa um sprite fora do par aprovado");
        }

        /// <summary>Switches the scene to Before (false) or After (true). Throws before any change when the context is invalid.</summary>
        public static void Apply(Scene scene, bool after)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw Fail("saia do Play Mode antes de trocar");
            var plan = Prepare(scene, after);
            Execute(plan, after);
        }

        static Config LoadConfig()
        {
            var text = AssetDatabase.LoadAssetAtPath<TextAsset>(ConfigPath);
            if (!text) throw Fail("configuração ausente em " + ConfigPath);
            var config = JsonUtility.FromJson<Config>(text.text);
            if (config?.pairs == null || config.pairs.Length == 0) throw Fail("configuração sem pares");
            return config;
        }

        static GameObject FindPlaza(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded) throw Fail("abra a PlazaTerrainV2Prototype");
            var roots = scene.GetRootGameObjects().Where(g => g.name == "Plaza").ToArray();
            if (roots.Length != 1) throw Fail("a cena precisa de exatamente uma raiz Plaza (é a PlazaTerrainV2Prototype?)");
            if (!roots[0].transform.Find("Grid/TerrainV2Ground")) throw Fail("Plaza/Grid/TerrainV2Ground ausente");
            return roots[0];
        }

        static Sprite LoadSprite(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (!sprite) throw Fail("sprite do par ausente: " + path);
            return sprite;
        }

        static (SpriteRenderer, Sprite, Sprite) FindFountain(GameObject plaza, Config config)
        {
            var node = plaza.transform.Find("Environment/CentralFountain");
            var fountain = node ? node.GetComponent<SpriteRenderer>() : null;
            if (!fountain) throw Fail("Environment/CentralFountain ausente");
            var pair = config.pairs.FirstOrDefault(p => p.before != null && p.before.Contains("Fountain"));
            if (pair == null) throw Fail("par da fonte ausente na configuração");
            return (fountain, LoadSprite(pair.before), LoadSprite(pair.after));
        }

        static Plan Prepare(Scene scene, bool after)
        {
            var config = LoadConfig();
            var plan = new Plan { plaza = FindPlaza(scene) };
            (plan.fountain, plan.fountainBefore, plan.fountainAfter) = FindFountain(plan.plaza, config);
            plan.tints = (config.tints ?? new Tint[0]).Select(t => (Rgb(t.before), Rgb(t.after))).ToArray();

            // Sprite pairs: approved config pairs plus the pairs carried by the decor bindings; ambiguous sources are dropped.
            var forward = new Dictionary<Sprite, Sprite>();
            var ambiguous = new HashSet<Sprite>();
            void AddPair(Sprite b, Sprite a)
            {
                if (!b || !a || b == a) return;
                if (forward.TryGetValue(b, out var known) && known != a) ambiguous.Add(b); else forward[b] = a;
            }
            foreach (var pair in config.pairs) AddPair(LoadSprite(pair.before), LoadSprite(pair.after));

            var bound = new HashSet<SpriteRenderer>();
            foreach (var controller in plan.plaza.GetComponentsInChildren<VillageDecorPresentation>(true))
            {
                plan.decor.Add(controller);
                var list = new SerializedObject(controller).FindProperty("bindings");
                for (int i = 0; i < list.arraySize; i++)
                {
                    var item = list.GetArrayElementAtIndex(i);
                    var binding = new DecorBinding
                    {
                        renderer = item.FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer,
                        before = item.FindPropertyRelative("before").objectReferenceValue as Sprite,
                        after = item.FindPropertyRelative("after").objectReferenceValue as Sprite,
                        light = item.FindPropertyRelative("light").objectReferenceValue as Light2D,
                    };
                    bool valid = binding.renderer && binding.before && binding.after;
                    if (binding.renderer)
                    {
                        bound.Add(binding.renderer);
                        var sprite = after && valid ? binding.after : binding.before;
                        if (sprite) plan.sprites.Add((binding.renderer, sprite));
                    }
                    if (valid) AddPair(binding.before, binding.after);
                    if (binding.light)
                        plan.lights.Add((binding.light, after && valid && binding.renderer.enabled && binding.renderer.gameObject.activeInHierarchy));
                }
            }
            foreach (var b in ambiguous) forward.Remove(b);
            var backward = new Dictionary<Sprite, Sprite>();
            var reverseClash = new HashSet<Sprite>();
            foreach (var kv in forward)
                if (backward.ContainsKey(kv.Value)) reverseClash.Add(kv.Value); else backward[kv.Value] = kv.Key;
            foreach (var a in reverseClash) backward.Remove(a);

            // Unbound renderers (fountain, trees, buildings, duplicates) follow the unambiguous pairs.
            var map = after ? forward : backward;
            foreach (var renderer in plan.plaza.GetComponentsInChildren<SpriteRenderer>(true))
                if (!bound.Contains(renderer) && renderer.sprite && map.TryGetValue(renderer.sprite, out var target))
                    plan.sprites.Add((renderer, target));
            if (!plan.sprites.Any(s => s.renderer == plan.fountain) && plan.fountain.sprite != (after ? plan.fountainAfter : plan.fountainBefore))
                throw Fail("a fonte não tem par reconhecido");

            // Tiles: every cell of the TerrainV2 tilemaps moves between the Before/After folders, keeping its own data.
            string from = TileRoot + (after ? "Before/" : "After/"), to = TileRoot + (after ? "After/" : "Before/");
            var tileCache = new Dictionary<TileBase, TileBase>();
            foreach (var tilemap in plan.plaza.GetComponentsInChildren<Tilemap>(true).Where(t => t.name.StartsWith("TerrainV2")))
            foreach (var cell in tilemap.cellBounds.allPositionsWithin)
            {
                var tile = tilemap.GetTile(cell);
                if (!tile) continue;
                if (!tileCache.TryGetValue(tile, out var target))
                {
                    string path = AssetDatabase.GetAssetPath(tile);
                    target = null;
                    if (path.Contains(from))
                    {
                        target = AssetDatabase.LoadAssetAtPath<TileBase>(path.Replace(from, to));
                        if (!target) throw Fail("tile sem par: " + path);
                    }
                    tileCache[tile] = target;
                }
                if (target) plan.cells.Add((tilemap, cell, target));
            }

            plan.water.AddRange(plan.plaza.GetComponentsInChildren<FountainWaterEffect>(true));
            var revision = plan.plaza.transform.Find("AuroraTerrainV2Revision");
            if (revision)
                plan.marker = revision.Cast<Transform>().FirstOrDefault(t => t.name.StartsWith("Presentation_"))?.gameObject;
            return plan;
        }

        static Color ConvertTint(Color color, (Color before, Color after)[] tints, bool after)
        {
            foreach (var (b, a) in tints)
            {
                var source = after ? b : a;
                if (Near(color, source)) return after ? a : b;
            }
            return color;
        }

        static void Execute(Plan plan, bool after)
        {
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(after ? "Aurora: apresentar After" : "Aurora: apresentar Before");

            foreach (var tilemap in plan.cells.Select(c => c.map).Distinct()) Undo.RegisterCompleteObjectUndo(tilemap, "Aurora tiles");
            var recorded = new HashSet<Object>();
            void Record(Object target) { if (target && recorded.Add(target)) Undo.RecordObject(target, "Aurora apresentação"); }
            foreach (var (renderer, _) in plan.sprites) Record(renderer);
            foreach (var (light, _) in plan.lights) Record(light);
            foreach (var water in plan.water)
            {
                var data = new SerializedObject(water);
                Record(data.FindProperty("sortingGroup").objectReferenceValue);
                var root = data.FindProperty("visualsRoot").objectReferenceValue as GameObject;
                Record(root);
                var overlays = data.FindProperty("overlayRenderers");
                for (int i = 0; i < overlays.arraySize; i++) Record(overlays.GetArrayElementAtIndex(i).objectReferenceValue);
            }
            if (plan.marker) Record(plan.marker);

            foreach (var (map, cell, target) in plan.cells)
            {
                var color = map.GetColor(cell);
                var matrix = map.GetTransformMatrix(cell);
                var flags = map.GetTileFlags(cell);
                map.SetTile(cell, target);
                map.SetTileFlags(cell, TileFlags.None);
                map.SetColor(cell, ConvertTint(color, plan.tints, after));
                map.SetTransformMatrix(cell, matrix);
                map.SetTileFlags(cell, flags);
            }
            foreach (var (renderer, sprite) in plan.sprites) if (renderer.sprite != sprite) renderer.sprite = sprite;
            foreach (var (light, enabled) in plan.lights) light.enabled = enabled;
            // Same rule as FountainWaterEffect: water shows only while its source uses the After sprite. Not calling
            // RefreshPresentation keeps this correct in preview scenes, where isActiveAndEnabled can be false.
            foreach (var water in plan.water)
            {
                var data = new SerializedObject(water);
                var source = data.FindProperty("sourceRenderer").objectReferenceValue as SpriteRenderer;
                var afterSprite = data.FindProperty("afterSprite").objectReferenceValue as Sprite;
                var root = data.FindProperty("visualsRoot").objectReferenceValue as GameObject;
                if (root) root.SetActive(source && afterSprite && source.sprite == afterSprite);
            }
            if (plan.marker) plan.marker.name = "Presentation_" + (after ? "After" : "Before");

            Undo.CollapseUndoOperations(group);
            if (!EditorSceneManager.IsPreviewScene(plan.plaza.scene)) EditorSceneManager.MarkSceneDirty(plan.plaza.scene);
        }
    }
}

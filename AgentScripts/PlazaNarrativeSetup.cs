using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TMPro;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UltimaChamada.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Editor-only authoring helper, compiled by Pipeline run_script outside Assets.
public static class PlazaNarrativeSetup
{
    const string ScenePath = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
    const string Evidence = "docs/evidence/aurora-narrative-integration";

    static Scene Scene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first.");
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var scene = SceneManager.GetSceneAt(i);
            if (scene.path == ScenePath) return scene;
        }
        return EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
    }

    static string PathOf(Transform node)
    {
        return node.parent ? PathOf(node.parent) + "/" + node.name : node.name;
    }

    public static string Baseline()
    {
        var scene = Scene();
        Directory.CreateDirectory(Evidence);
        string backup = "Assets/_Recovery/BeforeNarrativeIntegration-20261028.unity";
        if (File.Exists(Evidence + "/baseline.json") || File.Exists(backup))
            throw new InvalidOperationException("Baseline already exists; do not overwrite it.");
        if (!AssetDatabase.IsValidFolder("Assets/_Recovery")) AssetDatabase.CreateFolder("Assets", "_Recovery");
        var roots = scene.GetRootGameObjects();
        var transforms = roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
        var snapshot = new
        {
            scene = scene.path, dirty = scene.isDirty, backup,
            transforms = transforms.Select(t => new { path = PathOf(t), position = new[] { t.localPosition.x, t.localPosition.y, t.localPosition.z },
                rotation = new[] { t.localRotation.x, t.localRotation.y, t.localRotation.z, t.localRotation.w },
                scale = new[] { t.localScale.x, t.localScale.y, t.localScale.z }, active = t.gameObject.activeSelf,
                components = t.GetComponents<Component>().Select(c => c ? c.GetType().FullName : "MISSING").ToArray() }).ToArray(),
            tiles = transforms.Select(t => t.GetComponent<Tilemap>()).Where(m => m).Select(m => new { path = PathOf(m.transform),
                cells = Cells(m).Where(p => m.GetTile(p)).Select(p => new {
                    x = p.x, y = p.y, z = p.z, tile = AssetDatabase.GetAssetPath(m.GetTile(p)),
                    color = new[] { m.GetColor(p).r, m.GetColor(p).g, m.GetColor(p).b, m.GetColor(p).a }, matrix = m.GetTransformMatrix(p).ToString("R") }).ToArray() }).ToArray(),
            protectedFiles = new[] { "Assets/Scripts/Player/SpriteWalkAnimator.cs", "Assets/Scripts/Player/SpriteWalkAnimator.cs.meta",
                "Assets/Scripts/Player/PlayerMovement.cs", "Assets/Scripts/Player/PlayerInputReader.cs", "Assets/Scripts/Camera/PlazaCameraFollow.cs",
                "Assets/Prefabs/Player/PlazaPlayer.prefab", "Packages/manifest.json", "Packages/packages-lock.json" }
                .Concat(Directory.GetFiles("Assets/Art/Characters/Elias", "*", SearchOption.AllDirectories)).Select(p => new { path = p.Replace('\\','/'), hash = Hash(p) }).ToArray()
        };
        File.WriteAllText(Evidence + "/baseline.json", JsonConvert.SerializeObject(snapshot, Formatting.Indented));
        if (!EditorSceneManager.SaveScene(scene, backup, true)) throw new InvalidOperationException("Backup save failed");
        AssetDatabase.ImportAsset(backup);
        return JsonConvert.SerializeObject(new { baseline = Evidence + "/baseline.json", backup, transforms = transforms.Length,
            roots = roots.Select(r => r.name), missingScripts = transforms.Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)) });
    }

    public static string Inspect()
    {
        var scene = Scene();
        var plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza");
        string backup = "Assets/_Recovery/BeforeNarrativeResume-20261030.unity";
        if (!File.Exists(backup)) EditorSceneManager.SaveScene(scene, backup, true);
        var gate = plaza.transform.Find("Environment/Dressing/Exit/ClosedGate");
        var bank = plaza.transform.Find("Environment/Landscape/GardenMemoryBench");
        return JsonConvert.SerializeObject(new { scene = scene.path, dirty = scene.isDirty, backup,
            narrative = (bool)plaza.transform.Find("Narrative"),
            gate = new { position = gate.position.ToString("R"), collider = gate.GetComponent<BoxCollider2D>().size.ToString("R"),
                offset = gate.GetComponent<BoxCollider2D>().offset.ToString("R"), sprite = gate.GetComponent<SpriteRenderer>().sprite.name },
            bank = bank.position.ToString("R"), missingScripts = plaza.GetComponentsInChildren<Transform>(true).Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)) });
    }

    static T Content<T>(string name) where T : UnityEngine.Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>("Assets/ScriptableObjects/Investigation/" + name + ".asset");
        if (!asset) throw new InvalidOperationException("Content missing: " + name);
        return asset;
    }

    static void StringValue(UnityEngine.Object component, string field, string value)
    {
        var data = new SerializedObject(component);
        data.FindProperty(field).stringValue = value;
        data.ApplyModifiedProperties();
    }

    static void BoolValue(UnityEngine.Object component, string field, bool value)
    {
        var data = new SerializedObject(component);
        data.FindProperty(field).boolValue = value;
        data.ApplyModifiedProperties();
    }

    static void Depth(SpriteRenderer renderer, Transform feet)
    {
        var depth = Component<WorldDepthOrder>(renderer.gameObject);
        Set(depth, "feetAnchor", feet);
        Set(depth, "targetRenderer", renderer);
        renderer.sortingOrder = WorldDepthOrder.CalculateOrder(feet.position.y, 0);
    }

    static Vector3 FreeSpot(Scene scene, Vector3 seed)
    {
        Physics2D.SyncTransforms();
        for (int ring = 0; ring <= 6; ring++)
        for (int x = -ring; x <= ring; x++)
        for (int y = -ring; y <= ring; y++)
        {
            if (ring > 0 && Math.Max(Math.Abs(x), Math.Abs(y)) != ring) continue;
            var position = seed + new Vector3(x * .5f, y * .5f, 0);
            bool blocked = Physics2D.OverlapCircleAll(position, .55f).Any(c => c.gameObject.scene == scene && !c.isTrigger);
            if (!blocked) return position;
        }
        throw new InvalidOperationException("No accessible space near " + seed);
    }

    static void SaveNewPrefab(GameObject node, string name)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Narrative")) AssetDatabase.CreateFolder("Assets/Prefabs", "Narrative");
        string path = "Assets/Prefabs/Narrative/" + name + ".prefab";
        if (!File.Exists(path)) PrefabUtility.SaveAsPrefabAssetAndConnect(node, path, InteractionMode.AutomatedAction);
    }

    static void BindClue(ClueInteractable target, string clueName, string dialogueName, InvestigationState state, DialogueController controller)
    {
        Set(target, "clue", Content<ClueData>(clueName));
        Set(target, "examineDialogue", Content<DialogueData>(dialogueName));
        Set(target, "state", state);
        Set(target, "dialogueController", controller);
    }

    public static string WireInvestigation()
    {
        var scene = Scene();
        var plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza");
        var systems = plaza.transform.Find("Narrative").gameObject;
        var controller = systems.GetComponent<DialogueController>();
        var memory = Content<MemoryData>("Memory_friendship");
        if (memory.RequiredClues.Count != 3) throw new InvalidOperationException("Amizade must require three clues.");
        var player = plaza.GetComponentInChildren<PlayerMovement>(true);
        var bank = plaza.transform.Find("Environment/Landscape/GardenMemoryBench");
        systems.SetActive(false);
        var state = Component<InvestigationState>(systems);
        var actors = Node(systems.transform, "ActorsAndClues");
        bool newCaio = !actors.transform.Find("Caio");
        var caio = Node(actors.transform, "Caio");
        if (newCaio) caio.transform.position = FreeSpot(scene, bank.position + new Vector3(2.4f, -1.1f));
        var renderer = Component<SpriteRenderer>(caio);
        renderer.sprite = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Characters/Caio.png").OfType<Sprite>().Single(s => s.name == "Caio_Down_0");
        renderer.sharedMaterial = player.GetComponent<SpriteRenderer>().sharedMaterial;
        var body = Component<BoxCollider2D>(caio);
        body.size = new Vector2(.5f, .36f);
        body.offset = new Vector2(0, .18f);
        Depth(renderer, caio.transform);
        var npc = Component<InvestigationNpc>(caio);
        StringValue(npc, "npcId", "caio");
        Set(npc, "memory", memory);
        Set(npc, "noCluesDialogue", Content<DialogueData>("CaioNoClues"));
        Set(npc, "partialDialogue", Content<DialogueData>("CaioPartial"));
        Set(npc, "readyDialogue", Content<DialogueData>("CaioReady"));
        Set(npc, "recoveredDialogue", Content<DialogueData>("CaioRecovered"));
        SaveNewPrefab(caio, "CaioNarrative");
        Set(npc, "state", state);
        Set(npc, "dialogueController", controller);

        var benchClue = Component<ClueInteractable>(bank.gameObject);
        BindClue(benchClue, "Clue_note", "BenchExamine", state, controller);
        Set(benchClue, "spriteRenderer", bank.GetComponent<SpriteRenderer>());
        BoolValue(benchClue, "collectOnExamine", false);
        var seeds = new[] { player.transform.position + new Vector3(1.5f, 1.5f), bank.position + new Vector3(4f, -3f) };
        string[] names = { "ClueLetter", "CluePhoto" }, art = { "Carta_Normal", "Foto_Normal" }, ids = { "fragment", "photo" }, dialogue = { "LetterExamine", "PhotoExamine" };
        for (int i = 0; i < names.Length; i++)
        {
            bool created = !actors.transform.Find(names[i]);
            var node = Node(actors.transform, names[i]);
            if (created) node.transform.position = FreeSpot(scene, seeds[i]);
            var visual = Component<SpriteRenderer>(node);
            visual.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Items/" + art[i] + ".png");
            if (!visual.sprite) throw new InvalidOperationException("Item sprite missing: " + art[i]);
            visual.sharedMaterial = renderer.sharedMaterial;
            Depth(visual, node.transform);
            var trigger = Component<BoxCollider2D>(node);
            trigger.size = new Vector2(.6f, .6f);
            trigger.isTrigger = true;
            var clue = Component<ClueInteractable>(node);
            Set(clue, "clue", Content<ClueData>("Clue_" + ids[i]));
            Set(clue, "examineDialogue", Content<DialogueData>(dialogue[i]));
            Set(clue, "spriteRenderer", visual);
            BoolValue(clue, "collectOnExamine", true);
            SaveNewPrefab(node, names[i]);
            Set(clue, "state", state);
            Set(clue, "dialogueController", controller);
        }
        var ui = systems.transform.Find("NarrativeUI");
        var hudPanel = Panel(ui, "InvestigationHud", Vector2.one, Vector2.one, new Vector2(-24, -24), new Vector2(520, 310));
        var label = Label(hudPanel.transform, "Label", new Vector2(18, -16), new Vector2(484, 278), 24);
        var hud = Component<InvestigationHudView>(ui.gameObject);
        Set(hud, "state", state);
        Set(hud, "memory", memory);
        Set(hud, "label", label);
        var hudData = new SerializedObject(hud);
        var clues = hudData.FindProperty("clues");
        clues.arraySize = 3;
        for (int i = 0; i < 3; i++) clues.GetArrayElementAtIndex(i).objectReferenceValue = memory.RequiredClues[i];
        hudData.ApplyModifiedProperties();
        label.text = InvestigationHudView.Format(state, memory.RequiredClues.ToArray(), memory);
        var notificationPanel = Panel(ui, "Notification", new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -24), new Vector2(650, 76));
        var notification = Component<NotificationView>(ui.gameObject);
        Set(notification, "state", state);
        Set(notification, "contentRoot", notificationPanel);
        Set(notification, "label", Label(notificationPanel.transform, "Label", new Vector2(18, -15), new Vector2(614, 48), 25));
        notificationPanel.SetActive(false);
        systems.SetActive(true);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        var report = new { caio = caio.transform.position.ToString("R"), bank = bank.position.ToString("R"),
            items = names.Select(n => new { name = n, position = actors.transform.Find(n).position.ToString("R") }), requiredClues = memory.RequiredClues.Select(c => c.Id) };
        File.WriteAllText(Evidence + "/investigation-integration.json", JsonConvert.SerializeObject(report, Formatting.Indented));
        return JsonConvert.SerializeObject(report);
    }

    [Serializable] class ArtPair { public string before = ""; public string after = ""; }
    [Serializable] class ArtTint { public float[] before = Array.Empty<float>(); public float[] after = Array.Empty<float>(); }
    [Serializable] class ArtConfig { public ArtPair[] pairs = Array.Empty<ArtPair>(); public ArtTint[] tints = Array.Empty<ArtTint>(); }

    static void Field(UnityEngine.Object component, string field, object value)
    {
        Undo.RecordObject(component, "Configure narrative " + field);
        var info = component.GetType().GetField(field, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (info == null) throw new InvalidOperationException("Missing field " + field);
        info.SetValue(component, value);
        EditorUtility.SetDirty(component);
    }

    static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = path.Substring(0, path.LastIndexOf('/'));
        Folder(parent);
        AssetDatabase.CreateFolder(parent, path.Substring(path.LastIndexOf('/') + 1));
    }

    static Sprite PostSprite(Sprite source, int x, int width, string name)
    {
        string folder = "Assets/Art/Environment/Plaza/NarrativeGate";
        Folder(folder);
        string path = folder + "/" + name + ".asset";
        var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing) return existing;
        var sprite = Sprite.Create(source.texture, new Rect(source.rect.x + x, source.rect.y, width, source.rect.height),
            new Vector2(.5f, 0), source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
        sprite.name = name;
        AssetDatabase.CreateAsset(sprite, path);
        return sprite;
    }

    public static string WireWorld()
    {
        var scene = Scene();
        var plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza");
        var systems = plaza.transform.Find("Narrative").gameObject;
        var state = systems.GetComponent<InvestigationState>();
        if (!state) throw new InvalidOperationException("Wire investigation first.");
        var memory = Content<MemoryData>("Memory_friendship");
        var config = JsonConvert.DeserializeObject<ArtConfig>(File.ReadAllText("Assets/Editor/Aurora/PlazaPresentationPairs.json"));
        var pairs = config.pairs.Select(p => new PlazaNarrativePresentation.SpriteBinding {
            before = AssetDatabase.LoadAssetAtPath<Sprite>(p.before), after = AssetDatabase.LoadAssetAtPath<Sprite>(p.after) }).ToArray();
        if (pairs.Any(p => !p.before || !p.after)) throw new InvalidOperationException("Approved sprite pair missing.");
        var decor = plaza.GetComponentsInChildren<VillageDecorPresentation>(true);
        var bound = new HashSet<SpriteRenderer>();
        foreach (var controller in decor)
        {
            var bindings = new SerializedObject(controller).FindProperty("bindings");
            for (int i = 0; i < bindings.arraySize; i++)
            {
                var renderer = bindings.GetArrayElementAtIndex(i).FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer;
                if (renderer) bound.Add(renderer);
            }
        }
        var sprites = new List<PlazaNarrativePresentation.SpriteBinding>();
        foreach (var renderer in plaza.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (bound.Contains(renderer) || !renderer.sprite) continue;
            var candidates = pairs.Where(p => p.before == renderer.sprite || p.after == renderer.sprite)
                .GroupBy(p => new { p.before, p.after }).Select(g => g.First()).ToArray();
            if (candidates.Length != 1) continue;
            var binding = candidates[0];
            binding.renderer = renderer;
            sprites.Add(binding);
        }
        var maps = plaza.GetComponentsInChildren<Tilemap>(true).Where(m => m.name.StartsWith("TerrainV2")).ToArray();
        var tilePairs = new Dictionary<TileBase, PlazaNarrativePresentation.TilePair>();
        foreach (var map in maps)
        foreach (var cell in map.cellBounds.allPositionsWithin)
        {
            var tile = map.GetTile(cell);
            if (!tile || tilePairs.ContainsKey(tile)) continue;
            string path = AssetDatabase.GetAssetPath(tile);
            if (!path.Contains("/AuroraTerrainV2/")) continue;
            var before = AssetDatabase.LoadAssetAtPath<TileBase>(path.Replace("/After/", "/Before/"));
            var after = AssetDatabase.LoadAssetAtPath<TileBase>(path.Replace("/Before/", "/After/"));
            if (!before || !after) throw new InvalidOperationException("Tile pair missing: " + path);
            tilePairs[tile] = new PlazaNarrativePresentation.TilePair { before = before, after = after };
        }
        var presentation = Component<PlazaNarrativePresentation>(systems);
        Set(presentation, "state", state);
        Set(presentation, "memory", memory);
        Field(presentation, "sprites", sprites.ToArray());
        Field(presentation, "tilemaps", maps);
        Field(presentation, "tiles", tilePairs.Values.ToArray());
        Field(presentation, "tints", config.tints.Select(t => new PlazaNarrativePresentation.TintPair {
            before = new Color(t.before[0], t.before[1], t.before[2], 1),
            after = new Color(t.after[0], t.after[1], t.after[2], 1) }).ToArray());
        Field(presentation, "decor", decor);
        Field(presentation, "water", plaza.GetComponentsInChildren<FountainWaterEffect>(true));

        var gate = plaza.transform.Find("Environment/Dressing/Exit/ClosedGate").gameObject;
        var closed = gate.GetComponent<SpriteRenderer>();
        var blocker = gate.GetComponent<BoxCollider2D>();
        var source = closed.sprite;
        var open = Node(gate.transform, "OpenPosts");
        int width = Mathf.RoundToInt(source.rect.width), leftWidth = Mathf.RoundToInt(width * .26f), rightX = Mathf.RoundToInt(width * .74f);
        int[] starts = { 0, rightX }, widths = { leftWidth, width - rightX };
        string[] names = { "LeftPost", "RightPost" };
        for (int i = 0; i < 2; i++)
        {
            var node = Node(open.transform, names[i]);
            node.transform.localPosition = new Vector3((starts[i] + widths[i] * .5f - source.pivot.x) / source.pixelsPerUnit,
                -source.pivot.y / source.pixelsPerUnit, 0);
            var visual = Component<SpriteRenderer>(node);
            visual.sprite = PostSprite(source, starts[i], widths[i], names[i]);
            visual.sharedMaterial = closed.sharedMaterial;
            visual.sortingLayerID = closed.sortingLayerID;
            Depth(visual, gate.transform);
            var collider = Component<BoxCollider2D>(node);
            collider.size = new Vector2(widths[i] / source.pixelsPerUnit * .8f, blocker.size.y);
            collider.offset = new Vector2(0, blocker.offset.y - node.transform.localPosition.y);
        }
        open.SetActive(false);
        var memoryGate = Component<MemoryGate>(gate);
        Set(memoryGate, "state", state);
        Set(memoryGate, "memory", memory);
        Set(memoryGate, "dialogueController", systems.GetComponent<DialogueController>());
        Set(memoryGate, "lockedDialogue", Content<DialogueData>("GateLocked"));
        Set(memoryGate, "spriteRenderer", closed);
        Set(memoryGate, "closedSprite", source);
        Set(memoryGate, "blocker", blocker);
        Set(memoryGate, "openVisuals", open);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        var report = new { sprites = sprites.Count, tilemaps = maps.Length, tilePairs = tilePairs.Count, decor = decor.Length,
            gate = gate.transform.position.ToString("R"), openLeafWidth = (rightX - leftWidth) / source.pixelsPerUnit };
        File.WriteAllText(Evidence + "/world-integration.json", JsonConvert.SerializeObject(report, Formatting.Indented));
        return JsonConvert.SerializeObject(report);
    }

    public static string Validate()
    {
        var scene = Scene();
        var plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza");
        var baseline = JObject.Parse(File.ReadAllText(Evidence + "/baseline.json"));
        var transforms = plaza.GetComponentsInChildren<Transform>(true).ToDictionary(PathOf);
        var changed = new List<string>();
        var uiLayout = new List<string>();
        foreach (var original in baseline["transforms"])
        {
            string path = (string)original["path"];
            if (!transforms.TryGetValue(path, out var t)) { changed.Add("missing:" + path); continue; }
            var p = original["position"].ToObject<float[]>();
            var q = original["rotation"].ToObject<float[]>();
            var s = original["scale"].ToObject<float[]>();
            if (Vector3.Distance(t.localPosition, new Vector3(p[0], p[1], p[2])) > .00001f
                || Vector3.Distance(t.localScale, new Vector3(s[0], s[1], s[2])) > .00001f
                || Mathf.Abs(Quaternion.Dot(t.localRotation, new Quaternion(q[0], q[1], q[2], q[3]))) < .999999f
                || t.gameObject.activeSelf != (bool)original["active"])
            {
                if (t is RectTransform && path.StartsWith("Plaza/UI") && t.gameObject.activeSelf == (bool)original["active"]) uiLayout.Add(path);
                else changed.Add(path);
            }
        }
        int tileChanges = 0;
        foreach (var originalMap in baseline["tiles"])
        {
            var map = transforms[(string)originalMap["path"]].GetComponent<Tilemap>();
            foreach (var cell in originalMap["cells"])
            {
                var p = new Vector3Int((int)cell["x"], (int)cell["y"], (int)cell["z"]);
                var c = cell["color"].ToObject<float[]>();
                var expected = new Color(c[0], c[1], c[2], c[3]);
                var current = map.GetColor(p);
                if (AssetDatabase.GetAssetPath(map.GetTile(p)) != (string)cell["tile"]
                    || Vector4.Distance(new Vector4(current.r, current.g, current.b, current.a), new Vector4(expected.r, expected.g, expected.b, expected.a)) > .00001f
                    || map.GetTransformMatrix(p).ToString("R") != (string)cell["matrix"]) tileChanges++;
            }
        }
        var changedFiles = baseline["protectedFiles"].Where(f => Hash((string)f["path"]) != (string)f["hash"]).Select(f => (string)f["path"]).ToArray();
        var problems = new List<string>();
        void Required(UnityEngine.Object component, params string[] fields)
        {
            if (!component) { problems.Add("missing component"); return; }
            var serialized = new SerializedObject(component);
            foreach (var field in fields)
                if (!serialized.FindProperty(field).objectReferenceValue) problems.Add(component.name + ":" + field);
        }
        var systems = plaza.transform.Find("Narrative").gameObject;
        var state = systems.GetComponent<InvestigationState>();
        var memory = Content<MemoryData>("Memory_friendship");
        Required(plaza.GetComponentInChildren<FoundationInputRouter>(true), "inputReader", "movement", "interaction", "dialogueController");
        Required(plaza.GetComponentInChildren<PlayerInteraction>(true), "interactionPoint", "promptView");
        Required(plaza.GetComponentInChildren<DialogueView>(true), "dialogueController", "contentRoot", "speakerLabel", "lineLabel");
        Required(plaza.GetComponentInChildren<InvestigationNpc>(true), "state", "memory", "dialogueController", "noCluesDialogue", "partialDialogue", "readyDialogue", "recoveredDialogue");
        foreach (var clue in plaza.GetComponentsInChildren<ClueInteractable>(true)) Required(clue, "clue", "state", "dialogueController", "examineDialogue", "spriteRenderer");
        Required(systems.GetComponent<PlazaNarrativePresentation>(), "state", "memory");
        Required(plaza.GetComponentInChildren<MemoryGate>(true), "state", "memory", "dialogueController", "lockedDialogue", "spriteRenderer", "blocker", "openVisuals");
        var worldData = new SerializedObject(systems.GetComponent<PlazaNarrativePresentation>());
        var spriteBindings = worldData.FindProperty("sprites");
        for (int i = 0; i < spriteBindings.arraySize; i++)
        foreach (var name in new[] { "renderer", "before", "after" })
            if (!spriteBindings.GetArrayElementAtIndex(i).FindPropertyRelative(name).objectReferenceValue) problems.Add("world sprite:" + i + ":" + name);
        var report = new { missingScripts = transforms.Values.Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)),
            changedOriginalTransforms = changed, responsiveUiLayoutChanges = uiLayout, changedOriginalTileCells = tileChanges, changedProtectedFiles = changedFiles,
            missingReferences = problems, clueCount = plaza.GetComponentsInChildren<ClueInteractable>(true).Length,
            requiredClues = memory.RequiredClues.Select(c => c.Id), sceneDirty = scene.isDirty,
            gatePosition = plaza.GetComponentInChildren<MemoryGate>(true).transform.position.ToString("R") };
        File.WriteAllText(Evidence + "/final-validation.json", JsonConvert.SerializeObject(report, Formatting.Indented));
        return JsonConvert.SerializeObject(report);
    }

    static string Hash(string path)
    {
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
    }

    static IEnumerable<Vector3Int> Cells(Tilemap map)
    {
        foreach (var cell in map.cellBounds.allPositionsWithin) yield return cell;
    }

    static GameObject Node(Transform parent, string name, bool ui = false)
    {
        var existing = parent.Find(name);
        if (existing) return existing.gameObject;
        var node = ui ? new GameObject(name, typeof(RectTransform)) : new GameObject(name);
        Undo.RegisterCreatedObjectUndo(node, "Add narrative " + name);
        node.transform.SetParent(parent, false);
        return node;
    }

    static T Component<T>(GameObject node) where T : Component
    {
        var component = node.GetComponent<T>();
        return component ? component : Undo.AddComponent<T>(node);
    }

    static void Set(UnityEngine.Object component, string field, UnityEngine.Object value)
    {
        Undo.RecordObject(component, "Wire narrative " + field);
        var data = new SerializedObject(component);
        var property = data.FindProperty(field);
        if (property == null) throw new InvalidOperationException(component.GetType().Name + "." + field + " missing");
        property.objectReferenceValue = value;
        data.ApplyModifiedProperties();
        if (PrefabUtility.IsPartOfPrefabInstance(component)) PrefabUtility.RecordPrefabInstancePropertyModifications(component);
    }

    static RectTransform Rect(GameObject node, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        var rect = node.GetComponent<RectTransform>();
        Undo.RecordObject(rect, "Layout narrative UI");
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    static GameObject Panel(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        var panel = Node(parent, name, true);
        Rect(panel, anchor, pivot, position, size);
        var image = Component<UnityEngine.UI.Image>(panel);
        image.color = new Color(.025f, .035f, .055f, .94f);
        image.raycastTarget = false;
        return panel;
    }

    static TMP_Text Label(Transform parent, string name, Vector2 position, Vector2 size, int fontSize = 28)
    {
        var node = Node(parent, name, true);
        Rect(node, new Vector2(0, 1), new Vector2(0, 1), position, size);
        var text = Component<TextMeshProUGUI>(node);
        text.font = TMP_Settings.defaultFontAsset;
        if (!text.font) throw new InvalidOperationException("Import TMP Essentials before wiring UI.");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.alignment = TextAlignmentOptions.TopLeft;
        return text;
    }

    public static string WireDialogue()
    {
        var scene = Scene();
        if (!File.Exists(Evidence + "/baseline.json")) throw new InvalidOperationException("Capture baseline first.");
        if (!TMP_Settings.defaultFontAsset) throw new InvalidOperationException("Import TMP Essentials first.");
        var plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza");
        var player = plaza.GetComponentInChildren<PlayerMovement>(true);
        if (!player) throw new InvalidOperationException("V2 player missing");
        var systems = Node(plaza.transform, "Narrative");
        systems.SetActive(false);
        var controller = Component<DialogueController>(systems);
        var ui = Node(systems.transform, "NarrativeUI", true);
        var canvas = Component<Canvas>(ui);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        var scaler = Component<UnityEngine.UI.CanvasScaler>(ui);
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = .5f;
        Component<UnityEngine.UI.GraphicRaycaster>(ui);

        var panel = Panel(ui.transform, "DialoguePanel", new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 24), new Vector2(1120, 230));
        var speaker = Label(panel.transform, "Speaker", new Vector2(24, -18), new Vector2(1072, 42), 30);
        speaker.color = new Color(1f, .84f, .53f);
        var line = Label(panel.transform, "Line", new Vector2(24, -66), new Vector2(1072, 104));
        var help = Label(panel.transform, "Controls", new Vector2(24, -184), new Vector2(1072, 30), 22);
        help.text = "E — continuar    Esc — fechar";
        help.color = new Color(.78f, .82f, .87f);
        var view = Component<DialogueView>(ui);
        Set(view, "dialogueController", controller);
        Set(view, "contentRoot", panel);
        Set(view, "speakerLabel", speaker);
        Set(view, "lineLabel", line);

        var promptPanel = Panel(ui.transform, "InteractionPrompt", new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 274), new Vector2(520, 60));
        var prompt = Component<InteractionPromptView>(ui);
        Set(prompt, "contentRoot", promptPanel);
        Set(prompt, "label", Label(promptPanel.transform, "Label", new Vector2(18, -12), new Vector2(484, 38), 26));
        var interaction = Component<PlayerInteraction>(player.gameObject);
        Set(interaction, "interactionPoint", player.transform);
        Set(interaction, "promptView", prompt);
        var router = player.GetComponent<FoundationInputRouter>();
        Set(router, "interaction", interaction);
        Set(router, "dialogueController", controller);
        Set(router, "inputReader", player.GetComponent<PlayerInputReader>());
        Set(router, "movement", player);
        systems.SetActive(true);
        panel.SetActive(false);
        promptPanel.SetActive(false);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return "Dialogue and interaction wired on the existing V2 player; original map and Elias preserved.";
    }
}

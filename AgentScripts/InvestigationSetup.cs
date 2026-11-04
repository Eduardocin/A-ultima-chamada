using System;
using System.IO;
using System.Linq;
using TMPro;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UltimaChamada.NPC;
using UltimaChamada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Editor authoring only: sprint 2/3 content, prefabs and PracaTeste wiring.
// run_script --file AgentScripts/InvestigationSetup.cs --entry InvestigationSetup.CreateContent
// run_script --file AgentScripts/InvestigationSetup.cs --entry InvestigationSetup.BuildScene
public static class InvestigationSetup
{
    private const string Items = "Assets/Art/Items/";
    private const string Data = "Assets/ScriptableObjects/Investigation/";
    private const string Prefabs = "Assets/Prefabs/Interactables/";
    private const string ScenePath = "Assets/Scenes/PracaTeste.unity";

    public static string CreateContent()
    {
        foreach (var f in new[] { "Assets/ScriptableObjects/Investigation" })
            if (!AssetDatabase.IsValidFolder(f)) AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Investigation");

        foreach (var name in new[] { "Banco_Normal", "Banco_Examinar", "Banco_Examinado", "Foto_Normal", "Foto_Destaque" })
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(Items + name + ".png");
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = name.StartsWith("Banco") ? 100 : 128;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        var note = Clue("note", "Bilhete no banco", "Um bilhete dobrado: 'Aqui, ao pôr do sol.'");
        var photo = Clue("photo", "Fotografia da fonte", "Duas crianças diante da fonte, sorrindo.");
        Memory("friendship", "Amizade", "caio", note, photo);
        Dialogue("BenchExamine", "Você", "Um banco gasto pelo tempo.", "Sob o assento há um bilhete dobrado: \"Aqui, ao pôr do sol.\"");
        Dialogue("PhotoExamine", "Você", "Uma fotografia desbotada.", "Duas crianças diante da fonte, de mãos dadas. Uma delas parece o Caio.");
        Dialogue("CaioNoClues", "Caio", "Esta praça guarda algo que eu não consigo nomear.", "Procure pelos cantos. Alguém deixou coisas por aqui.");
        Dialogue("CaioPartial", "Caio", "Isso já é alguma coisa... mas a lembrança ainda está incompleta.", "Continue procurando.");
        Dialogue("CaioReady", "Caio", "Esse bilhete... essa fotografia. Éramos nós dois, aqui, ao pôr do sol.", "Eu me lembro. Tocávamos juntos até o sino bater.", "Memória recuperada: Amizade.");
        Dialogue("CaioRecovered", "Caio", "Obrigado por me ajudar a lembrar.", "A praça parece mais viva agora.");

        var bench = ItemPrefab("ClueBench", Items + "Banco_Normal.png", Items + "Banco_Examinado.png", new Vector2(1.4f, 0.5f), false, new Vector2(0f, 0.1f));
        var photoPrefab = ItemPrefab("CluePhoto", Items + "Foto_Normal.png", null, new Vector2(0.7f, 0.7f), true, Vector2.zero);
        AssetDatabase.SaveAssets();
        return "Content created: " + bench + ", " + photoPrefab;
    }

    public static string BuildScene()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var controller = Object.FindAnyObjectByType<DialogueController>();
        var stateObject = GameObject.Find("InvestigationState") ?? new GameObject("InvestigationState");
        var state = stateObject.GetComponent<InvestigationState>() ?? stateObject.AddComponent<InvestigationState>();
        var clueManager = stateObject.GetComponent<ClueManager>() ?? stateObject.AddComponent<ClueManager>();
        Set(clueManager, "state", state);

        var orange = GameObject.Find("InspectableObject");
        if (orange != null) Object.DestroyImmediate(orange);
        foreach (var old in new[] { "ClueBench", "CluePhoto" })
        {
            var existing = GameObject.Find(old);
            if (existing != null) Object.DestroyImmediate(existing);
        }

        var note = Load<ClueData>("Clue_note");
        var photo = Load<ClueData>("Clue_photo");
        var memory = Load<MemoryData>("Memory_friendship");

        var bench = Place(Prefabs + "ClueBench.prefab", new Vector2(-5.2f, 2.9f));
        Wire(bench.GetComponent<ClueObject>(), note, Load<DialogueData>("BenchExamine"), clueManager, controller);
        var photoObject = Place(Prefabs + "CluePhoto.prefab", new Vector2(2.6f, -2.2f));
        Wire(photoObject.GetComponent<ClueObject>(), photo, Load<DialogueData>("PhotoExamine"), clueManager, controller);

        var caio = GameObject.Find("Caio");
        var legacy = caio.GetComponent<NpcInteractable>();
        if (legacy != null) Object.DestroyImmediate(legacy);
        var npc = caio.GetComponent<InvestigationNpc>() ?? caio.AddComponent<InvestigationNpc>();
        Set(npc, "npcId", "caio");
        Set(npc, "memory", memory);
        Set(npc, "state", state);
        Set(npc, "dialogueController", controller);
        Set(npc, "noCluesDialogue", Load<DialogueData>("CaioNoClues"));
        Set(npc, "partialDialogue", Load<DialogueData>("CaioPartial"));
        Set(npc, "readyDialogue", Load<DialogueData>("CaioReady"));
        Set(npc, "recoveredDialogue", Load<DialogueData>("CaioRecovered"));

        // UI01: the checklist HUD was replaced by the memory card; run MemoryCardSetup.BuildScene afterwards.
        var dona = GameObject.Find("DonaMarta");
        if (dona != null) dona.transform.localPosition = new Vector2(-8.5f, 1.5f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return "PracaTeste wired.";
    }

    private static T Load<T>(string name) where T : Object
    {
        var guid = AssetDatabase.FindAssets(name + " t:" + typeof(T).Name, new[] { "Assets/ScriptableObjects/Investigation" }).FirstOrDefault();
        if (guid == null) throw new InvalidOperationException("Missing asset " + name);
        return AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
    }

    private static ClueData Clue(string id, string title, string description)
    {
        var path = Data + "Clue_" + id + ".asset";
        var asset = AssetDatabase.LoadAssetAtPath<ClueData>(path);
        if (asset != null) return asset;
        asset = ScriptableObject.CreateInstance<ClueData>();
        asset.Initialize(id, title, description);
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static void Memory(string id, string title, string npcId, params ClueData[] required)
    {
        var path = Data + "Memory_" + id + ".asset";
        if (AssetDatabase.LoadAssetAtPath<MemoryData>(path) != null) return;
        var asset = ScriptableObject.CreateInstance<MemoryData>();
        asset.Initialize(id, title, npcId, required);
        AssetDatabase.CreateAsset(asset, path);
    }

    private static void Dialogue(string name, string speaker, params string[] lines)
    {
        var path = Data + name + ".asset";
        if (AssetDatabase.LoadAssetAtPath<DialogueData>(path) != null) return;
        var asset = ScriptableObject.CreateInstance<DialogueData>();
        asset.Initialize(speaker, lines);
        AssetDatabase.CreateAsset(asset, path);
    }

    private static string ItemPrefab(string name, string spritePath, string examinedPath, Vector2 colliderSize, bool collect, Vector2 colliderOffset)
    {
        var path = Prefabs + name + ".prefab";
        if (File.Exists(path)) return path + " (kept)";
        var root = new GameObject(name);
        var renderer = root.AddComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/FoundationSprite.mat");
        renderer.sortingOrder = 5;
        var box = root.AddComponent<BoxCollider2D>();
        box.size = colliderSize;
        box.offset = colliderOffset;
        var clue = root.AddComponent<ClueObject>();
        Set(clue, "spriteRenderer", renderer);
        if (examinedPath != null) Set(clue, "examinedSprite", AssetDatabase.LoadAssetAtPath<Sprite>(examinedPath));
        var so = new SerializedObject(clue);
        so.FindProperty("collectOnExamine").boolValue = collect;
        so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return path;
    }

    private static GameObject Place(string prefabPath, Vector2 position)
    {
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));
        instance.transform.position = position;
        return instance;
    }

    private static void Wire(ClueObject clue, ClueData data, DialogueData dialogue, ClueManager clueManager, DialogueController controller)
    {
        Set(clue, "clue", data);
        Set(clue, "examineDialogue", dialogue);
        Set(clue, "clueManager", clueManager);
        Set(clue, "dialogueController", controller);
    }

    private static void Set(Object component, string field, object value)
    {
        var so = new SerializedObject(component);
        var prop = so.FindProperty(field);
        if (value is Object obj) prop.objectReferenceValue = obj;
        else if (value is string text) prop.stringValue = text;
        so.ApplyModifiedPropertiesWithoutUndo();
        if (PrefabUtility.IsPartOfPrefabInstance(component)) PrefabUtility.RecordPrefabInstancePropertyModifications(component);
    }
}

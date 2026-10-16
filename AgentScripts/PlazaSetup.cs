using System;
using System.IO;
using System.Linq;
using TMPro;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Editor authoring only: sprint 4 content and PracaTeste wiring (letter, objective HUD, notifications, transformation, gate).
// run_script --file AgentScripts/PlazaSetup.cs --entry PlazaSetup.CreateContent
// run_script --file AgentScripts/PlazaSetup.cs --entry PlazaSetup.BuildScene
public static class PlazaSetup
{
    private const string Items = "Assets/Art/Items/";
    private const string Data = "Assets/ScriptableObjects/Investigation/";
    private const string Prefabs = "Assets/Prefabs/Interactables/";
    private const string ScenePath = "Assets/Scenes/PracaTeste.unity";

    public static string CreateContent()
    {
        foreach (var (name, ppu) in new[] { ("Fonte_Normal", 48), ("Fonte_Restaurada", 48), ("Carta_Normal", 100), ("Poste_Normal", 64), ("Poste_Aceso", 64), ("Portao_Normal", 45), ("Portao_Aberto", 45) })
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(Items + name + ".png");
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = ppu;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        var fragment = Clue("fragment", "Carta rasgada", "Um pedaço de carta: '...nos vemos na praça quando o sino tocar...'");
        var memory = Load<MemoryData>("Memory_friendship");
        memory.Initialize("friendship", "Amizade", "caio", new[] { fragment, Load<ClueData>("Clue_note"), Load<ClueData>("Clue_photo") });
        EditorUtility.SetDirty(memory);

        Dialogue("LetterExamine", "Você", "Um pedaço de carta rasgada, quase apagado.", "\"...nos vemos na praça quando o sino tocar...\"");
        Dialogue("GateLocked", "Você", "O portão está trancado.", "Algo na praça precisa despertar antes que ele se abra.");
        Dialogue("CaioReady", "Caio", "Essa carta, esse bilhete, essa fotografia... éramos nós dois, aqui, ao pôr do sol.", "Eu me lembro. Tocávamos juntos até o sino bater.", "Memória recuperada: Amizade.");

        var path = Prefabs + "ClueLetter.prefab";
        if (!File.Exists(path))
        {
            var root = new GameObject("ClueLetter");
            var renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Items + "Carta_Normal.png");
            renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/FoundationSprite.mat");
            renderer.sortingOrder = 5;
            root.AddComponent<BoxCollider2D>().size = new Vector2(0.7f, 0.5f);
            var clue = root.AddComponent<ClueInteractable>();
            Set(clue, "spriteRenderer", renderer);
            var so = new SerializedObject(clue);
            so.FindProperty("collectOnExamine").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }
        AssetDatabase.SaveAssets();
        return "Sprint 4 content created.";
    }

    public static string BuildScene()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var controller = Object.FindAnyObjectByType<DialogueController>();
        var state = Object.FindAnyObjectByType<InvestigationState>();
        var memory = Load<MemoryData>("Memory_friendship");
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/FoundationSprite.mat");
        var environment = GameObject.Find("Environment").transform;

        foreach (var name in new[] { "ClueLetter", "PlazaFountain", "PlazaLampWest", "PlazaLampEast", "PlazaGate" })
        {
            var existing = GameObject.Find(name);
            if (existing != null) Object.DestroyImmediate(existing);
        }

        var letter = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "ClueLetter.prefab"));
        letter.transform.position = new Vector2(-1.8f, -3.2f);
        var letterClue = letter.GetComponent<ClueInteractable>();
        Set(letterClue, "clue", Load<ClueData>("Clue_fragment"));
        Set(letterClue, "examineDialogue", Load<DialogueData>("LetterExamine"));
        Set(letterClue, "state", state);
        Set(letterClue, "dialogueController", controller);

        Swap(environment, "PlazaFountain", new Vector2(0f, 0.05f), "Fonte_Normal", "Fonte_Restaurada", 0, state, memory, material);
        Swap(environment, "PlazaLampWest", new Vector2(-3.4f, -3.4f), "Poste_Normal", "Poste_Aceso", 6, state, memory, material);
        Swap(environment, "PlazaLampEast", new Vector2(3.8f, -3.8f), "Poste_Normal", "Poste_Aceso", 6, state, memory, material);

        var gate = new GameObject("PlazaGate");
        gate.transform.SetParent(environment, false);
        gate.transform.localPosition = new Vector2(1.1f, -6.2f);
        var gateRenderer = gate.AddComponent<SpriteRenderer>();
        gateRenderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Items + "Portao_Normal.png");
        gateRenderer.sharedMaterial = material;
        gateRenderer.sortingOrder = 5;
        var blocker = gate.AddComponent<BoxCollider2D>();
        blocker.size = new Vector2(2.3f, 0.7f);
        blocker.offset = new Vector2(0f, 0.9f);
        var memoryGate = gate.AddComponent<MemoryGate>();
        Set(memoryGate, "state", state);
        Set(memoryGate, "memory", memory);
        Set(memoryGate, "dialogueController", controller);
        Set(memoryGate, "lockedDialogue", Load<DialogueData>("GateLocked"));
        Set(memoryGate, "spriteRenderer", gateRenderer);
        Set(memoryGate, "openSprite", AssetDatabase.LoadAssetAtPath<Sprite>(Items + "Portao_Aberto.png"));
        Set(memoryGate, "blocker", blocker);

        BuildUi(state, memory);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return "PracaTeste sprint 4 wired.";
    }

    private static void Swap(Transform parent, string name, Vector2 position, string before, string after, int order,
        InvestigationState state, MemoryData memory, Material material)
    {
        var go = new GameObject(name);
        go.SetActive(false);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Items + before + ".png");
        renderer.sharedMaterial = material;
        renderer.sortingOrder = order - 10 + 1; // above the map, below characters
        var swap = go.AddComponent<StateSpriteSwap>();
        Set(swap, "state", state);
        Set(swap, "memory", memory);
        Set(swap, "spriteRenderer", renderer);
        Set(swap, "afterSprite", AssetDatabase.LoadAssetAtPath<Sprite>(Items + after + ".png"));
        go.SetActive(true);
    }

    private static void BuildUi(InvestigationState state, MemoryData memory)
    {
        var ui = GameObject.Find("FoundationUI").transform;
        foreach (var name in new[] { "InvestigationHud", "Notification" })
        {
            var old = ui.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
        }
        var clues = new[] { Load<ClueData>("Clue_fragment"), Load<ClueData>("Clue_note"), Load<ClueData>("Clue_photo") };

        var hudRoot = Panel(ui, "InvestigationHud", new Vector2(1, 1), new Vector2(-24, -24), new Vector2(580, 330), 0.8f);
        var hudLabel = Label(hudRoot.transform, 26, TextAlignmentOptions.TopLeft);
        hudRoot.SetActive(false);
        var hud = hudRoot.AddComponent<InvestigationHudView>();
        Set(hud, "state", state);
        Set(hud, "memory", memory);
        Set(hud, "label", hudLabel);
        var so = new SerializedObject(hud);
        var prop = so.FindProperty("clues");
        prop.arraySize = clues.Length;
        for (var i = 0; i < clues.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = clues[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        hudRoot.SetActive(true);

        var toastRoot = Panel(ui, "Notification", new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(760, 72), 0.9f);
        var toastLabel = Label(toastRoot.transform, 32, TextAlignmentOptions.Center);
        var host = new GameObject("NotificationHost", typeof(RectTransform));
        host.transform.SetParent(ui, false);
        host.SetActive(false);
        var view = host.AddComponent<NotificationView>();
        Set(view, "state", state);
        Set(view, "contentRoot", toastRoot);
        Set(view, "label", toastLabel);
        host.SetActive(true);
    }

    private static GameObject Panel(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, float alpha)
    {
        var root = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image));
        root.transform.SetParent(parent, false);
        var image = root.GetComponent<UnityEngine.UI.Image>();
        image.color = new Color(0.015f, 0.025f, 0.035f, alpha);
        image.raycastTarget = false;
        var rect = (RectTransform)root.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return root;
    }

    private static TMP_Text Label(Transform parent, float size, TextAlignmentOptions alignment)
    {
        var go = new GameObject("Label", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = alignment;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.raycastTarget = false;
        var rect = (RectTransform)go.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(16, 10);
        rect.offsetMax = new Vector2(-16, -10);
        return text;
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
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<ClueData>();
            AssetDatabase.CreateAsset(asset, path);
        }
        asset.Initialize(id, title, description);
        EditorUtility.SetDirty(asset);
        return asset;
    }

    // Creates or updates the asset in place so existing references keep working.
    private static void Dialogue(string name, string speaker, params string[] lines)
    {
        var path = Data + name + ".asset";
        var asset = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<DialogueData>();
            AssetDatabase.CreateAsset(asset, path);
        }
        asset.Initialize(speaker, lines);
        EditorUtility.SetDirty(asset);
    }

    private static void Set(Object component, string field, object value)
    {
        var so = new SerializedObject(component);
        var prop = so.FindProperty(field);
        if (value is Object obj) prop.objectReferenceValue = obj;
        so.ApplyModifiedPropertiesWithoutUndo();
        if (PrefabUtility.IsPartOfPrefabInstance(component)) PrefabUtility.RecordPrefabInstancePropertyModifications(component);
    }
}

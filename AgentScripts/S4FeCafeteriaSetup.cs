using System;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Run through unity-pipeline run_script. Scene and prefab serialization belongs to the Editor.
public static class S4FeCafeteriaSetup
{
    private const string CafeScene = "Assets/Scenes/Cafeteria.unity";
    private const string PlazaScene = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
    private const string DialogueFolder = "Assets/ScriptableObjects/Investigation/Cafeteria";
    private const string DoorPath = "Assets/Prefabs/Interactables/Door.prefab";

    public static void Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var globe = Dialogue("AntiqueGlobeExamine", "Um globo antigo. Algumas rotas marcadas já não aparecem nos mapas de Aurora.");
        var chest = Dialogue("StorageChestExamine", "O baú guarda lembranças da cafeteria, cobertas por uma fina camada de poeira.");
        var gramophone = Dialogue("GramophoneAfterPhoto", "É a vitrola da fotografia. O disco continua no prato, à espera de alguém que o faça tocar.");
        var door = EnsureDoor();
        ConfigureCafe(door, globe, chest, gramophone);
        ConfigurePlaza(door);
        AssetDatabase.SaveAssets();
        Debug.Log("S4-FE authoring complete.");
    }

    private static DialogueData Dialogue(string name, string line)
    {
        var path = DialogueFolder + "/" + name + ".asset";
        var asset = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<DialogueData>();
            AssetDatabase.CreateAsset(asset, path);
        }
        asset.Initialize("Você", new[] { line });
        EditorUtility.SetDirty(asset);
        return asset;
    }

    private static GameObject EnsureDoor()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Interactables"))
            AssetDatabase.CreateFolder("Assets/Prefabs", "Interactables");
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(DoorPath);
        if (prefab != null) return prefab;
        var root = new GameObject("Door");
        var trigger = root.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(2f, 1f);
        root.AddComponent<SceneExit>();
        prefab = PrefabUtility.SaveAsPrefabAsset(root, DoorPath);
        Object.DestroyImmediate(root);
        if (prefab == null) throw new InvalidOperationException("Door prefab creation failed.");
        return prefab;
    }

    private static void ConfigureCafe(GameObject door, DialogueData globe, DialogueData chest, DialogueData gramophone)
    {
        var scene = EditorSceneManager.OpenScene(CafeScene, OpenSceneMode.Single);
        var state = One<InvestigationState>();
        var controller = One<DialogueController>();
        var fader = One<SceneFader>();
        var player = One<PlayerMovement>().GetComponent<Rigidbody2D>();
        ConfigureExamine("AntiqueGlobe", globe, controller);
        ConfigureExamine("StorageChest", chest, controller);
        var gramophoneObject = Required("ClueGramophone").GetComponent<ClueInteractable>();
        var photo = Required("ClueCafePhoto").GetComponent<ClueInteractable>();
        Set(gramophoneObject, "conditionClue", new SerializedObject(photo).FindProperty("clue").objectReferenceValue);
        Set(gramophoneObject, "dialogueAfterCondition", gramophone);

        var entrance = Required("EntranceDoor");
        var musicGate = entrance.GetComponent<MemoryGate>();
        if (musicGate != null) Object.DestroyImmediate(musicGate);
        var blocker = entrance.GetComponent<BoxCollider2D>();
        if (blocker != null) Object.DestroyImmediate(blocker);
        entrance.GetComponent<SpriteRenderer>().enabled = true;

        var returnDoor = ExistingOrInstantiate("PlazaReturnDoor", door);
        returnDoor.transform.SetParent(entrance.transform, false);
        returnDoor.transform.localPosition = new Vector3(0f, -0.6f, 0f);
        var returnTrigger = returnDoor.GetComponent<BoxCollider2D>();
        returnTrigger.offset = Vector2.zero;
        returnTrigger.size = new Vector2(1.5f, 0.6f);
        ConfigureExit(returnDoor.GetComponent<SceneExit>(), null, fader, state,
            "PlazaTerrainV2Prototype", "", "from_cafe");
        EnsureArrival(player, "from_plaza", new Vector2(-11.4f, 3.25f));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void ConfigurePlaza(GameObject door)
    {
        var scene = EditorSceneManager.OpenScene(PlazaScene, OpenSceneMode.Single);
        var state = One<InvestigationState>();
        var gate = One<MemoryGate>();
        var fader = One<SceneFader>();
        var player = One<PlayerMovement>().GetComponent<Rigidbody2D>();
        var old = Required("GateExit");
        var oldPosition = old.transform.position;
        var oldSize = old.GetComponent<BoxCollider2D>().size;
        if (PrefabUtility.GetCorrespondingObjectFromSource(old) == null)
        {
            Object.DestroyImmediate(old);
            old = ExistingOrInstantiate("GateExit", door);
        }
        old.transform.position = oldPosition;
        old.GetComponent<BoxCollider2D>().size = oldSize;
        ConfigureExit(old.GetComponent<SceneExit>(), gate, fader, state,
            "Cafeteria", "CafeteriaEmBreve", "from_plaza");
        EnsureArrival(player, "from_cafe", new Vector2(0f, 20.5f));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void ConfigureExamine(string name, DialogueData data, DialogueController controller)
    {
        var gameObject = Required(name);
        var examine = gameObject.GetComponent<InspectableObject>();
        if (examine == null) examine = gameObject.AddComponent<InspectableObject>();
        Set(examine, "spriteRenderer", gameObject.GetComponent<SpriteRenderer>());
        Set(examine, "examineDialogue", data);
        Set(examine, "dialogueController", controller);
    }

    private static void ConfigureExit(SceneExit exit, MemoryGate gate, SceneFader fader,
        InvestigationState state, string target, string fallback, string arrival)
    {
        exit.Configure(gate, fader, target, fallback);
        Set(exit, "state", state);
        SetString(exit, "arrivalId", arrival);
        PrefabUtility.RecordPrefabInstancePropertyModifications(exit);
        PrefabUtility.RecordPrefabInstancePropertyModifications(exit.GetComponent<BoxCollider2D>());
        PrefabUtility.RecordPrefabInstancePropertyModifications(exit.transform);
    }

    private static void EnsureArrival(Rigidbody2D player, string id, Vector2 position)
    {
        var root = GameObject.Find("SceneArrival");
        if (root == null) root = new GameObject("SceneArrival");
        var component = root.GetComponent<SceneArrival>();
        if (component == null) component = root.AddComponent<SceneArrival>();
        var point = root.transform.Find("ArrivalPoint");
        if (point == null)
        {
            point = new GameObject("ArrivalPoint").transform;
            point.SetParent(root.transform);
        }
        point.position = position;
        var serialized = new SerializedObject(component);
        serialized.FindProperty("player").objectReferenceValue = player;
        var markers = serialized.FindProperty("markers");
        markers.arraySize = 1;
        markers.GetArrayElementAtIndex(0).FindPropertyRelative("id").stringValue = id;
        markers.GetArrayElementAtIndex(0).FindPropertyRelative("point").objectReferenceValue = point;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject ExistingOrInstantiate(string name, GameObject prefab)
    {
        var existing = GameObject.Find(name);
        if (existing != null) return existing;
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name = name;
        return instance;
    }

    private static GameObject Required(string name)
    {
        var result = GameObject.Find(name);
        if (result == null) throw new InvalidOperationException("Scene object missing: " + name);
        return result;
    }

    private static T One<T>() where T : Component
    {
        var values = Object.FindObjectsByType<T>(FindObjectsInactive.Include);
        if (values.Length != 1) throw new InvalidOperationException("Expected one " + typeof(T).Name + ", found " + values.Length);
        return values[0];
    }

    private static void Set(Object target, string property, Object value)
    {
        var data = new SerializedObject(target);
        data.FindProperty(property).objectReferenceValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetString(Object target, string property, string value)
    {
        var data = new SerializedObject(target);
        data.FindProperty(property).stringValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
    }
}

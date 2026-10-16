using System;
using System.IO;
using TMPro;
using UltimaChamada.Camera;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.NPC;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Editor authoring only; the saved scene has no runtime dependency on this file.
public static class FoundationSceneSetup
{
    private const string ScenePath = "Assets/Scenes/Foundation.unity";

    public static string CreateScene()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode before authoring a scene.");
        if (File.Exists(ScenePath)) return "Preserved existing Foundation; inspect before changing it.";
        for (var i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save the current user scene first.");
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Placeholders/Square.png");
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/FoundationSprite.mat");
        if (sprite == null || material == null) throw new InvalidOperationException("Create reusable foundation assets first.");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var environment = new GameObject("Environment").transform;
        Solid(environment, "Floor", Vector2.zero, new Vector2(48, 32), new Color(0.07f, 0.11f, 0.14f), sprite, material, false, -20);
        var wallColor = new Color(0.42f, 0.48f, 0.55f);
        Solid(environment, "WestWall", new Vector2(-12, 0), new Vector2(0.5f, 16.5f), wallColor, sprite, material);
        Solid(environment, "EastWall", new Vector2(12, 0), new Vector2(0.5f, 16.5f), wallColor, sprite, material);
        Solid(environment, "NorthWall", new Vector2(0, 8), new Vector2(24.5f, 0.5f), wallColor, sprite, material);
        Solid(environment, "SouthWall", new Vector2(0, -8), new Vector2(24.5f, 0.5f), wallColor, sprite, material);
        Solid(environment, "CentralObstacle", new Vector2(0, -2), new Vector2(3, 2), new Color(0.25f, 0.33f, 0.4f), sprite, material);
        var player = Instance("Assets/Prefabs/Player/Player.prefab", new Vector2(-5, 0));
        var npc = Instance("Assets/Prefabs/NPC/Caio.prefab", new Vector2(-2, 1));
        Instance("Assets/Prefabs/Interactables/InspectableObject.prefab", new Vector2(2, 1));
        var controller = new GameObject("DialogueSystem").AddComponent<DialogueController>();
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(-5, 0, -10);
        var camera = cameraObject.AddComponent<UnityEngine.Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.4f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.07f, 0.11f, 0.14f);
        Set(cameraObject.AddComponent<CameraFollow>(), "target", player.transform);

        var ui = new GameObject("FoundationUI", typeof(RectTransform), typeof(Canvas));
        ui.SetActive(false);
        ui.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = ui.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        var header = Text(ui.transform, "Controls", "WASD / Setas: mover | E: interagir", 30);
        Horizontal(header.rectTransform, true, new Vector2(0, -24), new Vector2(-48, 56));
        header.alignment = TextAlignmentOptions.TopLeft;

        var promptRoot = Panel(ui.transform, "PromptContent");
        var promptRect = (RectTransform)promptRoot.transform;
        promptRect.anchorMin = promptRect.anchorMax = new Vector2(0.5f, 0);
        promptRect.pivot = new Vector2(0.5f, 0);
        promptRect.anchoredPosition = new Vector2(0, 306);
        promptRect.sizeDelta = new Vector2(600, 60);
        var promptLabel = Text(promptRoot.transform, "PromptLabel", "", 30);
        Stretch(promptLabel.rectTransform, 12);
        promptLabel.alignment = TextAlignmentOptions.Center;
        var promptView = ui.AddComponent<InteractionPromptView>();
        Set(promptView, "contentRoot", promptRoot);
        Set(promptView, "label", promptLabel);

        var dialogueRoot = Panel(ui.transform, "DialogueContent");
        Horizontal((RectTransform)dialogueRoot.transform, false, new Vector2(0, 24), new Vector2(-64, 260));
        var speaker = Text(dialogueRoot.transform, "SpeakerLabel", "", 32);
        Horizontal(speaker.rectTransform, true, new Vector2(0, -16), new Vector2(-48, 48));
        var line = Text(dialogueRoot.transform, "LineLabel", "", 32);
        Horizontal(line.rectTransform, true, new Vector2(0, -70), new Vector2(-48, 110));
        line.alignment = TextAlignmentOptions.TopLeft;
        var footer = Text(dialogueRoot.transform, "DialogueControls", "E: continuar | Esc: fechar", 26);
        Horizontal(footer.rectTransform, false, new Vector2(0, 16), new Vector2(-48, 40));
        var view = ui.AddComponent<DialogueView>();
        Set(view, "dialogueController", controller);
        Set(view, "contentRoot", dialogueRoot);
        Set(view, "speakerLabel", speaker);
        Set(view, "lineLabel", line);
        Set(player.GetComponent<FoundationInputRouter>(), "dialogueController", controller);
        Set(player.GetComponent<PlayerInteraction>(), "promptView", promptView);
        Set(npc.GetComponent<NpcInteractable>(), "dialogueController", controller);
        promptRoot.SetActive(false);
        dialogueRoot.SetActive(false);
        ui.SetActive(true);
        if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new InvalidOperationException("Foundation save failed.");
        return ScenePath;
    }

    private static GameObject Instance(string path, Vector2 position)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) throw new InvalidOperationException("Missing prefab: " + path);
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.transform.position = position;
        PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
        return instance;
    }

    private static void Solid(Transform parent, string name, Vector2 position, Vector2 size, Color color,
        Sprite sprite, Material material, bool collision = true, int order = 0)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = position;
        var renderer = root.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sharedMaterial = material;
        renderer.drawMode = SpriteDrawMode.Sliced;
        renderer.size = size;
        renderer.color = color;
        renderer.sortingOrder = order;
        if (collision) root.AddComponent<BoxCollider2D>().size = size;
    }

    private static GameObject Panel(Transform parent, string name)
    {
        var root = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image));
        root.transform.SetParent(parent, false);
        var image = root.GetComponent<UnityEngine.UI.Image>();
        image.color = new Color(0.015f, 0.025f, 0.035f, 0.98f);
        image.raycastTarget = false;
        return root;
    }

    private static TextMeshProUGUI Text(Transform parent, string name, string content, float size)
    {
        var root = new GameObject(name, typeof(RectTransform));
        root.transform.SetParent(parent, false);
        var text = root.AddComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.text = content;
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static void Horizontal(RectTransform rect, bool top, Vector2 position, Vector2 size)
    {
        var y = top ? 1f : 0f;
        rect.anchorMin = new Vector2(0, y);
        rect.anchorMax = new Vector2(1, y);
        rect.pivot = new Vector2(0.5f, y);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void Stretch(RectTransform rect, float padding)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * padding;
        rect.offsetMax = Vector2.one * -padding;
    }

    private static void Set(Object component, string field, Object value)
    {
        var serialized = new SerializedObject(component);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        if (PrefabUtility.IsPartOfPrefabInstance(component)) PrefabUtility.RecordPrefabInstancePropertyModifications(component);
    }
}
